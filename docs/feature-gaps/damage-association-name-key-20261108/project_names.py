"""Static source-data projection, not GS/KTab execution or a live actor registry."""
import hashlib, json
from pathlib import Path

def name_key(value):
    value = value.split(b'\0', 1)[0]
    if not value:
        return 0
    h = 0
    for position, byte in enumerate(value, 1):
        if 65 <= byte <= 90:
            byte += 32
        signed_byte = byte if byte < 128 else byte - 256
        x = (h + signed_byte * position) & 0xffffffff
        if x >= 0x8000000b:
            x -= 0x8000000b
        h = (-17 * x) & 0xffffffff
    return h ^ 0x12345678

base = Path(__file__).resolve().parent
raw = (base.parent / 'damage-association-class-producer-20261108/corpse_revival.original.txt').read_bytes()
assert hashlib.sha1(b'blob ' + str(len(raw)).encode() + b'\0' + raw).hexdigest() == '81fa1b4784d39b491213bea3c47a21a3a383cda2'
assert name_key(b'') == name_key(b'\0ABC') == 0
assert name_key(b'A') == name_key(b'a') == 0xedcbaff7
assert name_key(b'\x80') == 0x92345f43
rows = raw.splitlines()
header = rows[0].split(b'\t')
ni, ci = header.index(b'NpcTemplateName'), header.index(b'CorpseType')
result = []
for line, row in enumerate(rows[1:], 2):
    cells = row.split(b'\t'); name = cells[ni]
    # Prove this snapshot fits a 32-byte name buffer with a NUL, rather than guessing truncation.
    assert b'\0' not in name and len(name) < 32
    result.append(dict(line=line, name_hex=name.hex(), name_gbk=name.decode('gbk'), key=f'{name_key(name):08x}', corpse_type=int(cells[ci])))
keys = [x['key'] for x in result]
output = dict(scope='Raw GBK cells fit buffer; not proof of original KTab conversion or live loading', rows=len(result), distinct_keys=len(set(keys)), max_name_bytes=max(len(bytes.fromhex(x['name_hex'])) for x in result), entries=result)
print(json.dumps(output, ensure_ascii=False, indent=2))
