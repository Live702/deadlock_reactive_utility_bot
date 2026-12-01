#!/usr/bin/env python3
"""Extract Valve's original movement routines (6883 server.dll) for the offline benchmark.

Writes reference_slices.h: the bytes of each audited function and constant range, to be
mapped at their original RVAs by movement_reference_test.cpp and executed there in a
standalone address space. The source binary is only read: it is not loaded, hashed or
changed. The generated header contains Valve's code and must stay outside the repository.

Every direct call or jump that leaves an included function must land in another included
function or in a declared stub (an engine or not-yet-reconstructed routine whose result the
benchmark replays). Anything else stops the extraction, so the closure is explicit.
"""
import argparse
import json
import re
import struct
import subprocess
from pathlib import Path

BASE = 0x180000000

# name, begin RVA, end RVA (exclusive), expected first bytes (hex)
CODE = [
    ('update_movement', 0x854810, 0x854ec1, '40554156488d6c24e8'),
    ('movement_gate', 0x8411d0, 0x84126e, '40534883ec20488d99080e0000'),
    ('schedule_id', 0x6f3070, 0x6f30a8, '488b41604885c0'),
    ('task_id', 0x6f30e0, 0x6f312b, '4c8b41604d85c0'),
    ('direction', 0x82ab70, 0x82adf6, '48895c24205541564157'),
    ('abs_origin', 0xe39490, 0xe394bb, '40534883ec20488b9970020000'),
    ('abs_velocity', 0xe394f0, 0xe395ca, '48895c240857'),
    ('get_enemy', 0x5f6000, 0x5f6066, '488b91400d0000'),
    ('node_transform', 0xe38640, 0xe38668, '40534883ec20488b9970020000'),
    ('motor_entry_find', 0x6514e0, 0x65155c, '48895c2408'),
    ('normalize', 0x24d240, 0x24d314, '40534883ec30'),
    ('normalize_double', 0x25f4da0, 0x25f4e69, '40534883ec50'),
    ('angle_vectors', 0x25f38b0, 0x25f3a28, '488bc448895808'),
    ('vec_to_yaw', 0x1d3fbf0, 0x1d3fc4c, '4883ec38f30f105104'),
    ('time_compare', 0x257500, 0x25753d, 'f30f1001f3410f1008'),
    ('time_equal', 0x2559c0, 0x2559d1, 'f30f1001'),
    ('nav_interface', 0x5f8e80, 0x5f8e95, '488b91d00e0000'),
    ('nav_get_path', 0x686f80, 0x686f96, '80fa01'),
    ('nav_owner', 0x686f60, 0x686f65, '488b4138c3'),
    ('path_cur_waypoint', 0x6ca490, 0x6ca495, '488b4110c3'),
    ('path_cur_waypoint_pos', 0x6c0060, 0x6c00b6, '48895c240857'),
    ('path_tolerance', 0x6cc980, 0x6cc99d, 'f30f1081fc010000'),
    ('pawn_alive', 0x28cc40, 0x28cc4b, '80b9d802000000'),
    ('motorpath_waypoint', 0x650390, 0x650397, '488b0148ff6010'),
    ('motorpath_waypoint_impl', 0x6503a0, 0x6503cc, '488b5108'),
    ('motorpath_tolerance', 0x6521d0, 0x6521e0, '488b4908'),
    ('motorpath_reached', 0x6531e0, 0x65324b, '48895c2408'),
    ('ground_step', 0x847b40, 0x847db8, '4055535657'),
    ('climb_step', 0x8479b0, 0x847b3c, '48895c2410'),
    ('jump_step', 0x847dc0, 0x847ffd, '48895c2410'),
    ('move_parent', 0xe3bf80, 0xe3bf97, '488b8170020000'),
    ('segment_closest', 0x25ed730, 0x25ed81e, '4883ec38'),
]

# Routines the benchmark replaces with recorded values (trampolines at these RVAs).
STUBS = {
    0xb911a0: 'step height (pawn movement VData, engine)',
    0xa1deb0: 'GetCurTime for a world group (engine)',
    0x80d290: 'Mantle ability readiness (ability system query)',
    0xc3f1b0: 'zipline finder (engine zipline data)',
    0xc41720: 'zipline node lookup',
    0xc5a760: 'team helper for the zipline lookup',
    0x6bad30: 'nav-mesh distance to waypoint (not reconstructed)',
    0x26f9f0: 'ConVar float read',
    0x619ad0: 'navigator notification after a climb (0x697e90)',
    0x1cca360: 'scene node recompute (must not run: dirty flag clear)',
    0x1d6a4a0: 'velocity recompute (must not run)',
    0x28ffc88: 'sqrtf of a negative value (must not run)',
    0x290097c: 'sqrt of a negative double (must not run)',
    0x1cd1810: 'scene-node parent to owner entity (engine)',
}

# Read-only constant ranges: (name, begin, end)
CONSTANTS = [
    ('rdata_time_zero', 0x29ec460, 0x29ec470),
    ('rdata_zero_vectors', 0x29ece00, 0x29ece80),
    ('rdata_floats', 0x29fb500, 0x29fb780),
    ('rdata_segment_eps', 0x2b39bd0, 0x2b39be0),
    ('rdata_flt_max2', 0x2a2cb20, 0x2a2cb30),
    ('rdata_flt_max_double', 0x311a030, 0x311a038),
]

# Data the benchmark itself fills (globals in .data/.bss and the two tier0 IAT slots).
GLOBALS = {
    'kIatAtan2': 0x29c7270, 'kIatSinCos': 0x29c74f0,
    'kMovementConVar': 0x3c9a320, 'kEntityList': 0x3a00140, 'kZiplineSystem': 0x37615d0,
    'kFacingAxis': 0x44f7fd0, 'kSchedNone': 0x3c66820, 'kTaskInvalid': 0x3c66d88,
    'kTaskTest': 0x3c99960, 'kTaskPathEnemy': 0x3c99900, 'kTaskPathTarget': 0x3c99908,
    'kTaskPathLocation': 0x3c99910, 'kTaskWaitForMovement': 0x3c66df0,
    'kTaskWaitRetreat': 0x3c99920, 'kTaskWaitZipline': 0x3c99930,
    'kTaskExecuteZipline': 0x3c99938, 'kTaskMoveWithoutGoal': 0x3c99918,
    'kSchedTest': 0x3c9a408,
}


class Image:
    def __init__(self, path):
        self.path = path
        self.b = path.read_bytes()
        pe = struct.unpack_from('<I', self.b, 0x3c)[0]
        count, optsz = struct.unpack_from('<H12xH', self.b, pe + 6)
        opt = pe + 24
        if struct.unpack_from('<Q', self.b, opt + 24)[0] != BASE:
            raise ValueError('unexpected image base')
        self.sections = []
        for i in range(count):
            o = opt + optsz + i * 40
            vs, va, size, raw = struct.unpack_from('<IIII', self.b, o + 8)
            self.sections.append((va, size, raw))

    def read(self, rva, size):
        for va, rawsize, raw in self.sections:
            if va <= rva and rva + size <= va + rawsize:
                return self.b[raw + rva - va:raw + rva - va + size]
        raise ValueError(f'RVA 0x{rva:x} not in file data')


def branch_targets(binary, begin, end):
    out = subprocess.run(['objdump', '-d', '-M', 'intel', '--no-show-raw-insn',
                          f'--start-address={BASE + begin}', f'--stop-address={BASE + end}', str(binary)],
                         check=True, capture_output=True, text=True).stdout
    targets = []
    for line in out.splitlines():
        m = re.match(r'\s*([0-9a-f]+):\s+(call|jmp|j[a-z]+)\s+0x([0-9a-f]+)\s*$', line)
        if m:
            targets.append((int(m.group(1), 16) - BASE, m.group(2), int(m.group(3), 16) - BASE))
    return targets


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--binary', type=Path, required=True)
    parser.add_argument('--output', type=Path, required=True)
    args = parser.parse_args()
    image = Image(args.binary)

    for name, begin, end, prefix in CODE:
        if image.read(begin, len(prefix) // 2).hex() != prefix:
            raise ValueError(f'{name}: unexpected first bytes at 0x{begin:x}')
    included = [(begin, end) for _, begin, end, _ in CODE]

    def inside(rva):
        return any(b <= rva < e for b, e in included)

    closure = []
    for name, begin, end, _ in CODE:
        for site, kind, target in branch_targets(args.binary, begin, end):
            if begin <= target < end:
                continue
            if inside(target):
                closure.append((name, hex(site), kind, hex(target), 'included'))
            elif target in STUBS:
                closure.append((name, hex(site), kind, hex(target), 'stub'))
            else:
                raise ValueError(f'{name}: {kind} at 0x{site:x} leaves the closure to 0x{target:x}')
    for stub in STUBS:
        if inside(stub) or any(b < stub + 12 and stub < e for b, e in included):
            raise ValueError(f'stub 0x{stub:x} overlaps included code')

    args.output.mkdir(parents=True, exist_ok=False)
    text = ['#pragma once', '// GENERATED from Valve server.dll 6883 by extract_movement_reference.py.',
            '// Contains Valve code bytes: benchmark-only, never part of the bot or the repository.',
            '#include <cstddef>', '#include <cstdint>',
            'struct ReferenceSlice { std::size_t rva; const unsigned char* data; std::size_t size; bool executable; };']
    slices = [(n, b, e, True) for n, b, e, _ in CODE] + [(n, b, e, False) for n, b, e in CONSTANTS]
    for name, begin, end, _ in slices:
        data = image.read(begin, end - begin)
        text.append(f'inline constexpr unsigned char {name}[] = {{')
        for i in range(0, len(data), 16):
            text.append('  ' + ','.join(f'0x{x:02x}' for x in data[i:i + 16]) + ',')
        text.append('};')
    text.append('inline constexpr ReferenceSlice reference_slices[] = {')
    for name, begin, _, executable in slices:
        text.append(f'  {{0x{begin:x}, {name}, sizeof({name}), {str(executable).lower()}}},')
    text.append('};')
    text.append('inline constexpr std::size_t reference_stubs[] = {' +
                ', '.join(f'0x{s:x}' for s in STUBS) + '};')
    for name, rva in GLOBALS.items():
        text.append(f'inline constexpr std::size_t {name} = 0x{rva:x};')
    (args.output / 'reference_slices.h').write_text('\n'.join(text) + '\n')
    (args.output / 'reference_manifest.json').write_text(json.dumps({
        'binary': args.binary.as_posix(), 'preferred_image_base': hex(BASE),
        'code': [{'name': n, 'begin_rva': hex(b), 'end_rva_exclusive': hex(e)} for n, b, e, _ in CODE],
        'constants': [{'name': n, 'begin_rva': hex(b), 'end_rva_exclusive': hex(e)} for n, b, e in CONSTANTS],
        'stubs': {hex(k): v for k, v in STUBS.items()},
        'closure': closure,
        'hashes_computed': False, 'instructions_modified': False,
        'scope': 'Standalone benchmark of Valve movement routines against the reconstruction; not game parity',
    }, indent=2) + '\n')
    print(f'Extracted {len(CODE)} functions, {len(CONSTANTS)} constant ranges, {len(STUBS)} stubs, '
          f'{len(closure)} external branches audited, to {args.output}')


if __name__ == '__main__':
    main()
