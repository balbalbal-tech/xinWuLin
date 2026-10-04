#!/usr/bin/env python3
"""Static-only complete getter/query/section-parser ranges and operation mapping."""
import argparse,hashlib,importlib.util,json,re,struct,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
E=ROOT/'docs/gs-foundation/ini-momentum-getters/evidence'
RANGES={0xf57192:0xf572cf,0xf5744e:0xf574d0,0xf574d0:0xf57587,0xf57c12:0xf57d6f,0xf57d70:0xf57e11,0xf57f06:0xf57fbd}
def require(ok,label):
 if not ok:raise ValueError(label)
def load(path):
 s=importlib.util.spec_from_file_location('reader',path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m

def decode(elf,path,start,end):
 out=subprocess.run(['objdump','-d','-M','intel','--insn-width=16',f'--start-address={start}',f'--stop-address={end}',str(path)],check=True,capture_output=True,text=True).stdout;rows=[]
 for line in out.splitlines():
  m=re.match(r'^\s*([0-9a-f]+):\s+((?:[0-9a-f]{2} )+)\s+(.+)$',line)
  if m:
   a=int(m[1],16);raw=bytes.fromhex(m[2]);require(raw==elf.read(a,len(raw)),'objdump bytes');rows.append([a,raw.hex(),re.sub(r'\s*<.*>$','',m[3].split('#')[0]).strip()])
 require(rows and rows[0][0]==start and rows[-1][0]+len(bytes.fromhex(rows[-1][1]))==end,'complete function bounds')
 require(all(x[0]+len(bytes.fromhex(x[1]))==y[0] for x,y in zip(rows,rows[1:])),'instruction gap')
 return rows

def validate(d):
 require(d['schemaVersion']==1 and d['implementedScope']=='two-managed-getters-only','scope')
 require(d['elfSha256']=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','ELF identity')
 require(d['pair']==dict(entry=0xf57f06,query=0xf57c12,capacity=64,maximumDataBytes=63,firstCommaOnly=True,missingStatus=0,missingOutputWrites=[],noCommaStatus=0,noCommaOutputWrites=['first'],commaStatus=1,commaOutputWrites=['second','first'],sameOutputAliasFinal='first',managedFailureAtomic=False,unknownPriorDefaultProvided=False),'pair semantic mapping')
 require(d['section']==dict(entry=0xf574d0,slot=0x30,hash=0xf5744e,hashOnlyIdentity=True,found=1,missing=0,emptyHeadingCreatesNode=False),'section mapping')
 require(d['newPolicy']==dict(numericDomain='ASCII bytes and defined signed-32 decimal prefixes',rejectHighBytesPerExecutedConversion=True,overflowThrows=True,partialEarlierWritesRetained=True,nativeProviderExecuted=False,sourceMemoryABIRecovered=False,momentumLoaderClosed=False),'NEW boundaries')
 fs={f['entry']:f for f in d['functions']};require(set(fs)==set(RANGES),'complete range inventory')
 rows={}
 for a,z in RANGES.items():
  f=fs[a];require(f['endExclusive']==z,'range end');rr=f['instructions'];require(rr[0][0]==a and rr[-1][0]+len(bytes.fromhex(rr[-1][1]))==z,'range bounds');raw=b''.join(bytes.fromhex(r[1]) for r in rr);require(hashlib.sha256(raw).hexdigest()==f['sha256'],'function hash');rows.update({x[0]:x for x in rr})
 def op(a,expected):require(rows[a][2]==expected,f'operation {a:x}')
 def call(a,target):
  b=bytes.fromhex(rows[a][1]);require(len(b)==5 and b[0]==0xe8 and a+5+struct.unpack('<i',b[1:])[0]==target,f'call {a:x}')
 for a,t in [(0xf57501,0x44b3e8),(0xf57518,0x44b908),(0xf5752d,0x44b3e8),(0xf5754c,0xf5744e),(0xf57f45,0xf57c12),(0xf57f5f,0x44b5c8),(0xf57f81,0x44b298),(0xf57f96,0x44b298),(0xf57d51,0x44b008),(0xf5727e,0xf578d6)]:call(a,t)
 for a,s in {0xf574e7:'cmp    al,0x5b',0xf57536:'mov    rax,QWORD PTR [rax+0x38]',0xf5755c:'cmp    eax,DWORD PTR [rbp-0x4]',0xf5756c:'mov    rax,QWORD PTR [rax+0x30]',0xf57561:'mov    eax,0x1',0xf57580:'mov    eax,0x0',0xf57f39:'mov    r8d,0x40',0xf57f51:'je     f57fae',0xf57f57:'mov    esi,0x2c',0xf57f6d:'je     f57f8f',0xf57f73:'mov    BYTE PTR [rax],0x0',0xf57f1e:'mov    QWORD PTR [rbp-0x80],rcx',0xf57f22:'mov    QWORD PTR [rbp-0x88],r8',0xf57f86:'mov    rdx,QWORD PTR [rbp-0x88]',0xf57f9b:'mov    rdx,QWORD PTR [rbp-0x80]',0xf57f8d:'mov    DWORD PTR [rdx],eax',0xf57f9f:'mov    DWORD PTR [rdx],eax',0xf57fa6:'setne  al',0xf57fae:'mov    eax,0x0',0xf57d65:'mov    BYTE PTR [rax],0x0',0xf5728c:'jne    f572aa',0xf572a6:'mov    BYTE PTR [rbp-0x31],0x0'}.items():op(a,s)
 require([(x['slot'],x['target']) for x in d['vtable']['slots']]==[(0x30,0xf574d0),(0x48,0xf57d70),(0x60,0xf57f06)],'vtable getter slots')
 require([x['symbol'] for x in d['imports']]==['strcpy','strcat','strncpy','strchr','atoi'],'external imported identities')
 require(d['vtable']['symbol']['symbol']=='_ZTV8KIniFile' and d['vtable']['symbol']['address']==0x1c265c0,'original class identity')
 return True

def build(path,reader):
 elf=load(reader).Elf(path);fs=[]
 for a,z in RANGES.items():
  rows=decode(elf,path,a,z);calls=[];branches=[]
  for va,h,op in rows:
   raw=bytes.fromhex(h)
   if op.startswith('call'):
    require(raw[0]==0xe8,'unresolved indirect call');calls.append(dict(site=va,target=va+5+struct.unpack('<i',raw[1:])[0]))
   if op.split()[0].startswith('j'):branches.append(dict(site=va,operation=op))
  fs.append(dict(entry=a,endExclusive=z,sha256=hashlib.sha256(elf.read(a,z-a)).hexdigest(),instructions=rows,allCalls=calls,allBranches=branches))
 imports=[]
 for plt,name in [(0x44b3e8,'strcpy'),(0x44b908,'strcat'),(0x44b008,'strncpy'),(0x44b5c8,'strchr'),(0x44b298,'atoi')]:
  raw=elf.read(plt,6);require(raw[:2]==b'\xff\x25','PLT indirect jump');got=plt+6+struct.unpack('<i',raw[2:])[0];r=elf.relocations[got];require(r['symbol']==name,'import name');imports.append(dict(plt=plt,got=got,symbol=name,relocation=r))
 d=dict(schemaVersion=1,implementedScope='two-managed-getters-only',elfSha256=hashlib.sha256(elf.data).hexdigest(),vtable=dict(symbol=elf.named('_ZTV8KIniFile'),addressPoint=0x1c265d0,slots=[dict(slot=s,target=struct.unpack('<Q',elf.read(0x1c265d0+s,8))[0]) for s in [0x30,0x48,0x60]]),imports=imports,functions=fs,
 pair=dict(entry=0xf57f06,query=0xf57c12,capacity=64,maximumDataBytes=63,firstCommaOnly=True,missingStatus=0,missingOutputWrites=[],noCommaStatus=0,noCommaOutputWrites=['first'],commaStatus=1,commaOutputWrites=['second','first'],sameOutputAliasFinal='first',managedFailureAtomic=False,unknownPriorDefaultProvided=False),section=dict(entry=0xf574d0,slot=0x30,hash=0xf5744e,hashOnlyIdentity=True,found=1,missing=0,emptyHeadingCreatesNode=False),newPolicy=dict(numericDomain='ASCII bytes and defined signed-32 decimal prefixes',rejectHighBytesPerExecutedConversion=True,overflowThrows=True,partialEarlierWritesRetained=True,nativeProviderExecuted=False,sourceMemoryABIRecovered=False,momentumLoaderClosed=False))
 validate(d);return d

def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--reader',type=Path,default=ROOT/'tools/gs_network/verify_elf.py');p.add_argument('--write',action='store_true');a=p.parse_args();d=build(a.elf,a.reader);text=json.dumps(d,indent=2)+'\n';path=E/'getter-contract.json'
 if a.write:path.write_text(text)
 else:require(path.read_text()==text,'frozen source evidence mismatch')
 print('PASS: two getter bodies, complete query/hash/parser ranges, 3 concrete slots and 5 import identities; static bytes only')
if __name__=='__main__':main()
