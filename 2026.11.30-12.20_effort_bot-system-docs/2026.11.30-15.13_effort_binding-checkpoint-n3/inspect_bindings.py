#!/usr/bin/env python3
"""Inspect candidate native bindings without executing or hashing the game.

Writes fresh evidence only. No DLL loading, process attachment, Ghidra import,
server launch, game-file modification, or hash computation occurs here.
"""
import argparse
import importlib.util
import json
import re
from pathlib import Path


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--root', type=Path, default=Path.cwd())
    parser.add_argument('--output', type=Path, required=True,
                        help='New JSON file; existing files are refused')
    args = parser.parse_args()
    helper = args.root / '2026.11.25-23.37_effort_native-bot-reuse/binary/pe_static.py'
    spec = importlib.util.spec_from_file_location('pe_static', helper)
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    binary = Path('bot-6883/server/game/citadel/bin/win64/server.dll')
    pe = module.PE(args.root / binary)
    section = next(row for row in pe.sections if row['name'] == '.text')
    code = pe.b[section['raw']:section['raw'] + section['rawsize']]

    # These patterns identify this inspected build. Layout, ABI, behavior, and
    # portability across future builds require additional checks.
    candidates = [
        ('AimUpdate', 0x8705D0, 25, []),
        ('NavigatorSetGoal', 0x697770, 24, []),
        ('NavigatorMove', 0x6952F0, 21, []),
        ('MovementTaskGate', 0x8411D0, 24, []),
        ('GoalSpecConstructor', 0x67D0D0, 31, list(range(27, 31))),
    ]
    result = {
        'binary': str(binary),
        'preferred_image_base': hex(pe.base),
        'evidence': 'Static binary inspection; no runtime validation',
        'hashes_computed': False,
        'patterns': [],
        'navigator_vtables': [],
        'owner_callbacks': [],
    }
    for label, rva, length, mask in candidates:
        entry = pe.base + rva
        offset = pe.off(entry)
        prefix = pe.b[offset:offset + length]
        pattern = b''.join(b'.' if i in mask else re.escape(bytes([byte]))
                           for i, byte in enumerate(prefix))
        matches = [section['va'] + match.start() - pe.base
                   for match in re.finditer(b'(?=(' + pattern + b'))', code, re.S)]
        chunks = pe.chunks(entry)
        root = pe.root_function(entry)
        assert matches == [rva], (label, matches)
        assert root and root[0] == entry, (label, root)
        result['patterns'].append({
            'name': label,
            'expected_rva': hex(rva),
            'pattern': ' '.join('??' if i in mask else f'{byte:02x}'
                                for i, byte in enumerate(prefix)),
            'text_matches': [hex(address) for address in matches],
            'unwind_chunks': [{'begin_rva': hex(a-pe.base),
                               'end_rva_exclusive': hex(z-pe.base)}
                              for a, z, _ in chunks],
        })

    for name in ['CAI_Navigator', 'CAI_CitadelPlayerBotNavigator']:
        for row in pe.rtti(name):
            if row['offset'] == 0x48:
                goal = row['entries'][0x60 // 8] - pe.base
                assert goal == 0x697770
                result['navigator_vtables'].append({
                    'class': name,
                    'this_adjustment': '0x48',
                    'vtable_rva': hex(row['vtable'] - pe.base),
                    'goal_slot_byte_offset': '0x60',
                    'goal_entry_rva': hex(goal),
                })

    brain = next(row for row in pe.rtti('CCitadelPlayerBotNPCBrain')
                 if row['offset'] == 0)
    for slot in [0xCC8, 0xDF8, 0xF18]:
        result['owner_callbacks'].append({
            'owner_class': brain['name'],
            'vtable_rva': hex(brain['vtable'] - pe.base),
            'slot_byte_offset': hex(slot),
            'entry_rva': hex(brain['entries'][slot // 8] - pe.base),
        })
    vtable = pe.base + 0x2B293C8
    col = pe.u64(vtable - 8)
    descriptor = pe.base + pe.u32(col + 12)
    result['goal_rtti_name'] = pe.string(descriptor + 16)
    result['profiler_names'] = {
        'NavigatorSetGoal': pe.string(pe.base + 0x2B3CAA8),
        'NavigatorMove': pe.string(pe.base + 0x2B3CC00),
    }
    assert result['goal_rtti_name'] == '.?AUAI_NavGoal_t@@'
    with args.output.open('x') as stream:
        json.dump(result, stream, indent=2)
        stream.write('\n')
    print(f"Verified {len(candidates)} unique candidate patterns and "
          f"{len(result['navigator_vtables'])} adjusted navigator vtables; "
          'static inspection only.')


if __name__ == '__main__':
    main()
