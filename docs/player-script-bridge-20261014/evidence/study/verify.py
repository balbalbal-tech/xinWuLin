"""Read-only bridge/resource evidence verification. No original code or Lua execution."""
from pathlib import Path
import base64,hashlib,json,re,struct
R=Path(__file__).resolve().parent;pins=json.loads((R/'PINS.json').read_text())
def blob(b):return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
for row in pins['files']:
    b=(R/row['path']).read_bytes();assert len(b)==row['bytes'] and hashlib.sha256(b).hexdigest()==row['sha256'],row['path']
elf=Path(pins['elfPath']).read_bytes();assert hashlib.sha256(elf).hexdigest()==pins['elfSha256']
phoff=struct.unpack_from('<Q',elf,32)[0];ents,count=struct.unpack_from('<HH',elf,54);loads=[]
for i in range(count):
    kind,flags,off,va,pa,fs,ms,align=struct.unpack_from('<IIQQQQQQ',elf,phoff+i*ents)
    if kind==1:loads.append((off,va,fs))
ranges=json.loads((R/'ASM_RANGES.json').read_text());total=0
for row in ranges:
    start,end=int(row['start'],16),int(row['endExclusive'],16)
    off,va,fs=next(x for x in loads if x[1]<=start and end<=x[1]+x[2]);raw=elf[off+start-va:off+end-va]
    assert hashlib.sha256(raw).hexdigest()==row['machineBytesSha256']
    asm=(R/'source'/(row['name']+'.asm')).read_text();assert '.byte' not in asm and '(bad)' not in asm
    cursor=start;joined=bytearray();count=0
    for line in asm.splitlines():
        m=re.match(r'\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}\s+)+)\s*(.*)',line)
        if m:
            assert int(m[1],16)==cursor;v=bytes.fromhex(m[2]);joined+=v;cursor+=len(v);count+=1
    assert cursor==end and joined==raw and count==row['instructionCount'];total+=len(raw)
assert len(ranges)==3 and total==658
fdes=(R/'source/function_ranges.txt').read_text()
for start,end in [('4b1c86','4b1dad'),('6f648c','6f654b'),('f5680b','f568b7'),('4b1dae','4b223a')]:
    assert f'pc={int(start,16):016x}..{int(end,16):016x}' in fdes
strings=json.loads((R/'LITERAL_STRINGS.json').read_text());assert len(strings)==7 and sum(x['bytes'] for x in strings)==225
for row in strings:
    start,end=int(row['address'],16),int(row['endExclusive'],16)
    off,va,fs=next(x for x in loads if x[1]<=start and end<=x[1]+x[2]);raw=elf[off+start-va:off+end-va]
    assert off+start-va==row['fileOffset'] and raw.hex()==row['hex'] and raw[-1:]==b'\0'
    assert raw[:-1].decode('ascii')==row['ascii'] and hashlib.sha256(raw).hexdigest()==row['sha256']
main=json.loads((R/'MAIN_IDENTITIES.json').read_text());assert len(main['files'])==9
for row in main['files']:
    b=(R/row['path']).read_bytes();assert hashlib.sha256(b).hexdigest()==row['sha256'] and blob(b)==row['gitBlobSha1']
    receipt=json.loads((R/'remote-main'/(row['path'][5:].replace('/','__')+'.json')).read_text())
    assert base64.b64decode(receipt['content'])==b and receipt['sha']==row['gitBlobSha1']
resources=json.loads((R/'SCRIPT_RESOURCES.json').read_text());assert len(resources)==2
for row in resources:
    name=Path(row['repositoryPath']).name;receipt=json.loads((R/'remote'/(name+'.json')).read_text());preview=base64.b64decode(receipt['content'])
    assert receipt['sha']==row['officialGitBlob'] and blob(preview)==row['connectorGitBlob']
    assert hashlib.sha256(preview).hexdigest()==row['connectorSha256'] and preview.decode('utf8').count('\ufffd')==row['connectorReplacementCount']
    if row['status']=='exact-original-blob':
        b=(R/row['localPath']).read_bytes();assert blob(b)==row['officialGitBlob'] and hashlib.sha256(b).hexdigest()==row['sha256']
        assert preview.decode('utf8').encode('gbk')==b and len(b)==1145
    else:
        assert row['status']=='original-blob-exists-but-raw-bytes-unavailable' and row['notForExecutionOrSourceAdmission']
        assert (R/row['previewPath']).read_bytes()==preview and blob(preview)!=row['officialGitBlob'] and row['connectorReplacementCount']==6
        assert not (R/'scripts'/'standin_doll.lua').exists()
for row in json.loads((R/'INPUT_IDENTITIES.json').read_text()):
    b=Path(row['path']).read_bytes();assert len(b)==row['bytes'] and hashlib.sha256(b).hexdigest()==row['sha256']
calls=json.loads((R/'CALLS.json').read_text());assert [len(x['calls']) for x in calls]==[5,4,0]
print('PASS',len(pins['files']),'pins; 3 complete FDE windows / 658 ELF bytes; 7 literals / 225 bytes; 9 official main blobs; exact mate and explicitly rejected lossy standin preview; three input identities. No original/VM/SDK execution.')
