"""Verify raw fixed sources and a conditional region index, not runtime admission."""
import hashlib, json, pathlib, re
p = pathlib.Path(__file__).resolve().parent
for pin in json.loads((p/'SOURCE_RESOURCES.json').read_text()):
    b = (p/pin['file']).read_bytes()
    assert len(b) == pin['bytes']
    assert hashlib.sha256(b).hexdigest() == pin['sha256']
    assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest() == pin['git_blob']
maplist = (p/'map_list.original.ini').read_bytes()
section = None
pairs = []
for line in maplist.splitlines():
    if line.startswith(b'['): section = line.strip()
    if section == b'[List]' and line.startswith(b'8013='): pairs.append(line.split(b'=',1)[1])
assert pairs == ['世界地图\\栈道战场'.encode('gbk')]
wor = (p/'stack_battle.original.wor').read_bytes()
rect = tuple(map(int, re.search(rb'^rect=([0-9,]+)\r?$', wor, re.M)[1].split(b',')))
assert rect == (92,83,158,122)
width = rect[2]-rect[0]+1
col,row = 147-rect[0],90-rect[1]
assert width == 67 and col == 55 and row == 7 and row*width+col == 524
worldset = (p/'worldset_1.original.ini').read_bytes()
assert not re.search(rb'^World_8013\s*=', worldset, re.M)
print('PASS: original map 8013 -> source path; conditional region index 524; World_8013 absent from source worldset_1. Not live admission.')
