"""Verify native code receipts as data. Never executes or loads the ELF."""
import hashlib, json, pathlib, struct, sys
receipt = json.loads(pathlib.Path(sys.argv[1]).read_text())
original = pathlib.Path(sys.argv[2]).read_bytes()
b = pathlib.Path(sys.argv[3]).read_bytes()
assert len(original) == receipt['originalBytes']
assert hashlib.sha256(original).hexdigest() == receipt['originalSha256']
assert hashlib.sha1(b'blob '+str(len(original)).encode()+b'\0'+original).hexdigest() == receipt['originalBlob']
assert len(b) == receipt['expectedDerivedBytes']
assert hashlib.sha256(b).hexdigest() == receipt['expectedDerivedSha256']
assert b[:6] == b'\x7fELF\x02\x01'
ph = struct.unpack_from('<Q', b, 32)[0]
size, count = struct.unpack_from('<HH', b, 54)
segments = [struct.unpack_from('<IIQQQQQQ', b, ph+i*size) for i in range(count)]
def offset(va, length=1):
    for kind,flags,file,addr,physical,filesize,memsize,align in segments:
        if kind == 1 and addr <= va and va+length <= addr+filesize:
            return file+va-addr
    raise ValueError('unmapped range')
def cstring(va):
    pos = offset(va)
    return b[pos:b.index(b'\0',pos)].decode('ascii')
pair = receipt['registration']
pos = offset(int(pair['pairVA'],16),16)
assert pos == int(pair['pairFileOffset'],16)
assert hashlib.sha256(b[pos:pos+16]).hexdigest() == pair['pairSha256']
name, function = struct.unpack_from('<QQ', b, pos)
assert name == int(pair['nameVA'],16) and function == int(pair['functionVA'],16)
assert cstring(name) == 'LinearValue'
for item in receipt['codeRanges']:
    start,end = int(item['start'],16),int(item['end'],16)
    pos = offset(start,end-start)
    assert pos == item['fileOffset'] and end-start == item['bytes']
    assert hashlib.sha256(b[pos:pos+end-start]).hexdigest() == item['sha256']
assert [cstring(struct.unpack_from('<Q',b,offset(0x1c1dc60+8*i,8))[0]) for i in range(6)] == receipt['typeNames']
assert struct.unpack_from('<d',b,offset(0x1551048,8))[0] == receipt['keyConstant'] == 1.0
print(json.dumps({'status':'NATIVE_LINEAR_CODE_RECEIPTS_PASS','ranges':len(receipt['codeRanges']),'originalExecuted':False}))
