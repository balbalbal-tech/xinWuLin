#!/usr/bin/env python3
"""Check the committed disassembly instructions used by the pure C# leaf.
This does not retrieve, execute or newly disassemble the original ELF.
"""
import hashlib
import json
import pathlib
import re
import sys

root = pathlib.Path(sys.argv[1])
path = 'docs/source-monster-skill-caller/selected-skill-lookup.asm'
raw = (root / path).read_bytes()
instructions = {}
for line in raw.decode().splitlines():
    match = re.match(r'\s*([0-9a-f]+):\s+((?:[0-9a-f]{2}\s+)+)\s*(.*)', line)
    if match:
        instructions[match.group(1)] = (' '.join(match.group(2).split()), match.group(3).strip())
expected = {
    '6c0493': ('83 7d dc 00', 'cmp    DWORD PTR [rbp-0x24],0x0'),
    '6c0497': ('7f 0a', 'jg     6c04a3'),
    '6c0499': ('b8 00 00 00 00', 'mov    eax,0x0'),
    '6c04a3': ('83 7d c0 00', 'cmp    DWORD PTR [rbp-0x40],0x0'),
    '6c04a7': ('7e 31', 'jle    6c04da'),
    '6c04d2': ('8b 40 30', 'mov    eax,DWORD PTR [rax+0x30]'),
    '6c04d5': ('3b 45 c0', 'cmp    eax,DWORD PTR [rbp-0x40]'),
    '6c04d8': ('7d 0a', 'jge    6c04e4'),
    '6c04da': ('b8 00 00 00 00', 'mov    eax,0x0'),
}
for pc, instruction in expected.items():
    assert instructions.get(pc) == instruction, (pc, instructions.get(pc), instruction)
print(json.dumps({'status':'PASS','instructionChecks':len(expected),'path':path,
    'sha256':hashlib.sha256(raw).hexdigest(),
    'scope':'Committed disassembly text/bytes only; not fresh ELF validation or execution'}, indent=2))
