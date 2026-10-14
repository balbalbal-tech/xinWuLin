#!/usr/bin/env python3
"""Read-only source/fixture verification. Never executes or emulates the GS ELF.
Default evidence is adjacent to this script. --elf additionally validates full
ELF digest and PT_LOAD VA/file mapping, rather than trusting stated offsets.
"""
import argparse, copy, hashlib, importlib.util, json, re, struct
from pathlib import Path
ROOT=Path(__file__).resolve().parent
ELF_SHA='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
PINS={
 '6cfab6':dict(start=0x6cfab6,endExclusive=0x6d048b,fileOffset=0x2cfab6,bytes=2517,sha256='89f69edf7978dddcf3d8c26459f0368dc84b0791b9e33957c82d66006985ea69',asmSha256='dbb3f56c4e331c8cee1e0bd3a24cdf94f3d7b97088baa7ccf553a140e50a39df'),
 '6d048c':dict(start=0x6d048c,endExclusive=0x6d0e58,fileOffset=0x2d048c,bytes=2508,sha256='dc005f327be096e2eb350d88e7f42c29c6d95a60de0b0638c1f03b906e0c663c',asmSha256='ab57daa041c8f57d93aaeaed4aa288ddbc139821f9a6a9fec377739e55ac492c')}
def require(ok,msg):
    if not ok: raise ValueError(msg)
def unique(pairs):
    out={}
    for key,value in pairs:
        require(key not in out,'Duplicate JSON key: '+key); out[key]=value
    return out
def parse(data): return json.loads(data,object_pairs_hook=unique)
def sha(data): return hashlib.sha256(data).hexdigest()
def verify_source(files):
    for name,p in PINS.items():
        raw=files[name+'.bin']; asm=files[name+'.asm']
        require(len(raw)==p['bytes'] and sha(raw)==p['sha256'],'Raw pin '+name)
        require(sha(asm)==p['asmSha256'],'ASM pin '+name)
        cursor=p['start']; unpacked=bytearray()
        for line in asm.decode().splitlines():
            m=re.match(r'^\s*([0-9a-f]+):\s*\t([0-9a-f ]+)\t?(.*)$',line)
            if not m: continue
            chunk=bytes.fromhex(m[2]); require(int(m[1],16)==cursor,'ASM hole/overlap '+name)
            unpacked.extend(chunk); cursor+=len(chunk)
            require(not re.search(r'\bcall\b',m[3]),'Unexpected call in leaf '+name)
        require(cursor==p['endExclusive'] and unpacked==raw,'Complete ASM/raw equality '+name)
def expected_fixtures():
    spec=importlib.util.spec_from_file_location('independent_fixture_author',ROOT/'author_fixtures.py')
    mod=importlib.util.module_from_spec(spec); spec.loader.exec_module(mod)
    return mod.DOCUMENT
def verify_fixtures(data):
    actual=parse(data); expected=expected_fixtures()
    # Structural equality is exact object-key membership, types, order of cases,
    # array lengths, literal before/after values, and every authored case.
    require(type(actual) is dict and actual==expected,'Exact independent fixture membership/value mismatch')
    require(sha(data)==FIXTURE_SHA,'Frozen fixture byte digest mismatch')
    require(f'const string FixtureSha256 = "{FIXTURE_SHA}";' in (ROOT/'Program.cs').read_text(),'C# fixture pin mismatch')
def verify_elf(path,files):
    with path.open('rb') as f:
        digest=hashlib.file_digest(f,'sha256').hexdigest()
        require(digest==ELF_SHA,'Full ELF SHA256 mismatch')
        f.seek(0); head=f.read(64)
        require(head[:6]==b'\x7fELF\x02\x01','Expected little endian ELF64')
        require(struct.unpack_from('<H',head,18)[0]==62,'Expected x86-64 machine')
        phoff=struct.unpack_from('<Q',head,32)[0]; entsize,num=struct.unpack_from('<HH',head,54)
        require(entsize>=56,'Program-header entry too short')
        segments=[]
        for i in range(num):
            f.seek(phoff+i*entsize); ph=f.read(56)
            ptype,flags,offset,va,pa,fs,ms,align=struct.unpack('<IIQQQQQQ',ph)
            if ptype==1: segments.append((offset,va,fs,flags))
        for name,p in PINS.items():
            matches=[o+p['start']-v for o,v,s,flags in segments if flags&1 and v<=p['start'] and p['endExclusive']<=v+s]
            require(matches==[p['fileOffset']],'Unique executable PT_LOAD mapping '+name)
            f.seek(matches[0]); require(f.read(p['bytes'])==files[name+'.bin'],'ELF mapped bytes '+name)
def tamper_negatives(files,fixtures):
    count=0
    def rejects(action,label):
        nonlocal count
        try: action()
        except (ValueError,KeyError,TypeError,json.JSONDecodeError): count+=1; return
        raise ValueError('Tamper unexpectedly accepted: '+label)
    for name in files:
        changed=dict(files); b=bytearray(changed[name]); b[len(b)//2]^=1; changed[name]=bytes(b)
        rejects(lambda:verify_source(changed),name)
    doc=parse(fixtures)
    for label,mutate in [
        ('remove case',lambda d:d['cases'].pop()),
        ('duplicate case',lambda d:d['cases'].append(d['cases'][0])),
        ('extra field',lambda d:d['cases'][0].update(fake=True)),
        ('remove expected field',lambda d:d['cases'][0]['steps'][0].pop('sourceReturn')),
        ('wrong expectation',lambda d:d['cases'][0]['steps'][0].update(sourceReturn=0)),
        ('trace order',lambda d:d['cases'][0]['steps'][0]['accesses'].reverse()),
        ('unknown becomes zero',lambda d:d['cases'][0]['defaults'].__setitem__(0,0)),
        ('rename case',lambda d:d['cases'][0].update(id='tampered'))]:
        d=copy.deepcopy(doc); mutate(d); rejects(lambda:verify_fixtures(json.dumps(d).encode()),label)
    rejects(lambda:parse(b'{"schema":1,"schema":1}'),'duplicate object key')
    return count
FIXTURE_SHA='3ac377161e2fb0d91346b472f07c01bf4fb398528d139e63f52c18642250f175'
if __name__=='__main__':
    ap=argparse.ArgumentParser(); ap.add_argument('--elf',type=Path); ap.add_argument('--tamper-tests',action='store_true'); args=ap.parse_args()
    files={n+s:(ROOT/'evidence'/(n+s)).read_bytes() for n in PINS for s in ['.bin','.asm']}
    verify_source(files); fixtures=(ROOT/'fixtures.json').read_bytes(); verify_fixtures(fixtures)
    if args.elf: verify_elf(args.elf,files)
    n=tamper_negatives(files,fixtures) if args.tamper_tests else 0
    print(json.dumps(dict(sourceFunctions=2,rawBytes=5025,fixtures=94,steps=100,elfMappingVerified=bool(args.elf),tamperNegatives=n,gsExecuted=False)))
