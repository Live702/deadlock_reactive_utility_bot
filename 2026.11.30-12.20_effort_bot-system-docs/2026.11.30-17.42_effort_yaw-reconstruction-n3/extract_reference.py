#!/usr/bin/env python3
"""Extract the bounded yaw reference and its finite-input dependencies.

No source DLL is changed, loaded as a library, or hashed. The generated test
fixture is executed only by the standalone benchmark, never in the game.
"""
import argparse
import importlib.util
import json
import struct
from pathlib import Path


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--root', type=Path, required=True)
    parser.add_argument('--binary', type=Path, required=True)
    parser.add_argument('--output', type=Path, required=True)
    args = parser.parse_args()
    helper = args.root / '2026.11.25-23.37_effort_native-bot-reuse/binary/pe_static.py'
    spec = importlib.util.spec_from_file_location('pe_readonly', helper)
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    pe = module.PE(args.binary)

    # Audited objdump ranges. The floor helper's NaN branch leaves this set;
    # the benchmark refuses nonfinite input/output intermediates.
    floor_site = pe.base + 0x3c1a07
    floor_offset = pe.off(floor_site)
    if pe.b[floor_offset] != 0xe8:
        raise ValueError('Expected direct floor call in normalization helper')
    floor_entry = 0x3c1a07 + 5 + struct.unpack_from('<i', pe.b, floor_offset + 1)[0]
    floor_bytes = pe.b[pe.off(pe.base + floor_entry):pe.off(pe.base + floor_entry) + 0x7c]
    if floor_bytes[:9] != bytes.fromhex('4533c0f30f11442408') or floor_bytes[-1] != 0xc3:
        raise ValueError('Unexpected finite floor helper boundary')
    angle_site = pe.off(pe.base + 0x870a16)
    if pe.b[angle_site] != 0xe8:
        raise ValueError('Expected direct angle-approach call in AimUpdate')
    angle_entry = 0x870a16 + 5 + struct.unpack_from('<i', pe.b, angle_site + 1)[0]
    angle_bytes = pe.b[pe.off(pe.base + angle_entry):pe.off(pe.base + angle_entry) + 0x161]
    if angle_bytes[:10] != bytes.fromhex('488bc44881ec98000000') or angle_bytes[-1] != 0xc3:
        raise ValueError('Unexpected angle-approach helper boundary')
    ranges = [
        ('yaw_approach', 0x80e9f0, 0x80ea68, True),
        ('normalize_yaw', 0x3c19d0, 0x3c1a46, True),
        ('angle_approach', angle_entry, angle_entry + 0x161, True),
        ('floor_finite', floor_entry, floor_entry + 0x7c, True),
        ('constants', 0x29fb5a0, 0x29fb770, False),
        ('minus360', 0x2b419b4, 0x2b419b8, False),
    ]
    constants = {
        'plus180': (0x29fb684, 180.0),
        'minus180': (0x29fb6d0, -180.0),
        'plus360': (0x29fb68c, 360.0),
        'minus360': (0x2b419b4, -360.0),
        'half': (0x29fb5e0, 0.5),
        'minus1': (0x29fb6bc, -1.0),
        'plus1': (0x29fb604, 1.0),
    }
    for name, (rva, expected) in constants.items():
        value = struct.unpack_from('<f', pe.b, pe.off(pe.base + rva))[0]
        if value != expected:
            raise ValueError(f'{name}: expected {expected}, got {value}')
    prefix = pe.b[pe.off(pe.base + 0x80e9f0):pe.off(pe.base + 0x80e9f0) + 9]
    if prefix != bytes.fromhex('0f28e90f28e00f2eea'):
        raise ValueError('Unexpected yaw function prefix')

    args.output.mkdir(parents=True, exist_ok=False)
    records = []
    text = ['#pragma once', '#include <cstddef>', '#include <cstdint>',
            'struct ReferenceSlice { std::size_t rva; const unsigned char* data; '
            'std::size_t size; bool executable; };']
    text.append(f'inline constexpr std::size_t kAngleApproachRva = 0x{angle_entry:x};')
    for name, begin, end, executable in ranges:
        data = pe.b[pe.off(pe.base + begin):pe.off(pe.base + begin) + end - begin]
        assert len(data) == end - begin
        text.append(f'inline constexpr unsigned char {name}[] = {{')
        for i in range(0, len(data), 16):
            text.append('  ' + ','.join(f'0x{b:02x}' for b in data[i:i+16]) + ',')
        text.append('};')
        records.append({'name': name, 'begin_rva': hex(begin),
                        'end_rva_exclusive': hex(end), 'executable': executable})
    text.append('inline constexpr ReferenceSlice reference_slices[] = {')
    for (name, begin, _, executable) in ranges:
        text.append(f'  {{0x{begin:x}, {name}, sizeof({name}), '
                    f'{str(executable).lower()}}},')
    text.append('};')
    (args.output / 'reference_slices.h').write_text('\n'.join(text) + '\n')
    reciprocal = pe.u32(pe.base + 0x29fb5ac)
    (args.output / 'reference_manifest.json').write_text(json.dumps({
        'binary': args.binary.as_posix(), 'preferred_image_base': hex(pe.base),
        'ranges': records, 'reciprocal_360_bits': hex(reciprocal),
        'hashes_computed': False, 'instructions_modified': False,
        'scope': 'Standalone finite-input yaw-helper benchmark, not game parity',
    }, indent=2) + '\n')
    print(f'Extracted {len(ranges)} bounded reference slices to {args.output}')


if __name__ == '__main__':
    main()
