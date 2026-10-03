#!/usr/bin/env python3
"""Static exact operand/dataflow check, never executing original GS code."""
import argparse,hashlib,importlib.util,json,re,struct,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/player-child-268/evidence'
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
def require(ok,msg):
 if not ok:raise ValueError(msg)
def load(name,path):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
def decode(elf,path,a,b):
 out=subprocess.check_output(['objdump','-d','-M','intel','--insn-width=16',f'--start-address={a}',f'--stop-address={b}',str(path)],text=True);rows=[]
 for line in out.splitlines():
  m=re.match(r'^\s*([0-9a-f]+):\s+((?:[0-9a-f]{2} )+)\s+(.+)$',line)
  if not m:continue
  va=int(m[1],16);h=bytes.fromhex(m[2]);op=re.sub(r'\s*<.*>$','',m[3].split('#')[0]).strip();require(elf.read(va,len(h))==h,'decoder bytes');rows.append([va,h.hex(),' '.join(op.split())])
 require(rows[0][0]==a and rows[-1][0]+len(bytes.fromhex(rows[-1][1]))==b,'function extent')
 require(all(x[0]+len(bytes.fromhex(x[1]))==y[0] for x,y in zip(rows,rows[1:])),'decode continuity')
 return rows

def build(elf,path):
 rows=decode(elf,path,0xadd244,0xadd278)
 expected=['push rbp','mov rbp,rsp','sub rsp,0x10','mov QWORD PTR [rbp-0x8],rdi','mov QWORD PTR [rbp-0x10],rsi','mov rax,QWORD PTR [rbp-0x8]','mov edx,0x2','mov esi,0x0','mov rdi,rax','call 44b268','mov rax,QWORD PTR [rbp-0x8]','mov rdx,QWORD PTR [rbp-0x10]','mov QWORD PTR [rax+0x8],rdx','leave','ret']
 require([x[2] for x in rows]==expected,'complete constructor operands/control changed')
 require(not [s for s in elf.symbols if s['address']==0xadd244 and s['symbol']],'unexpected exact constructor symbol')
 b=elf.read(0x44b268,6);require(b[:2]==b'\xff\x25','memset PLT');got=0x44b268+6+struct.unpack('<i',b[2:])[0];r=elf.relocations[got];require(r['type']==7 and r['symbol']=='memset' and r['addend']==0,'memset import binding')
 call=decode(elf,path,0x4d9071,0x4d908b)
 want=['mov rax,QWORD PTR [rbp-0x18]','lea rdx,[rax+0x268]','mov rax,QWORD PTR [rbp-0x18]','mov rsi,rax','mov rdi,rdx','call add244']
 require([x[2] for x in call]==want,'real same-owner call arguments changed')
 b=elf.read(0x4d9086,5);require(b[0]==0xe8 and 0x4d908b+struct.unpack('<i',b[1:])[0]==0xadd244,'real call binding')
 b=elf.read(0xadd265,5);require(b[0]==0xe8 and 0xadd26a+struct.unpack('<i',b[1:])[0]==0x44b268,'memset direct call binding')
 # The full checked operand list saves RSI before memset clobbers caller registers, then
 # reads only the saved stack parameter. It never reads through the parameter or this.
 return dict(schemaVersion=1,authority='GS_STATIC_ELF_ONLY',elfSha256=PIN,entry=0xadd244,endExclusive=0xadd278,playerOffset=0x268,representedExtent=16,sourceSizeUnknown=True,sourceOriginalType=None,sourceOriginalMethod=None,
  callProof=dict(site=0x4d9086,thisArgument='Player+0x268',secondArgument='same Player this identity',witness=call),
  normal=dict(functionCount=1,callCount=1,objectReadCount=0,ownerDereferenceCount=0,branchCount=0,allocationCount=0,memsetBinding=dict(plt=0x44b268,got=got,symbol='memset'),witness=rows,
   writes=[dict(site=0xadd265,offset=0,width=2,kind='constant',value=0),dict(site=0xadd272,offset=8,width=8,kind='argumentIdentity',argumentIndex=1)],
   knownScalarOffsets=[0,1],unknownOffsets=list(range(2,8)),ownerReferenceOffsets=list(range(8,16)),ownerIsKnownAfterConstruction=True,acceptsNullSecondArgument=True),
  hashes=[dict(start=a,endExclusive=b,sha256=hashlib.sha256(elf.read(a,b-a)).hexdigest()) for a,b in [(0xadd244,0xadd278),(0x4d9071,0x4d908b)]],
  boundaries=dict(nativeOwnerAddressFabricated=False,ownerValidated=False,ownerFieldsRead=False,playerConstructed=False,poolMaterialized=False,originalExecuted=False,worlddbRead=False))
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,required=True);p.add_argument('--reader',type=Path,default=ROOT/'tools/gs_network/verify_elf.py');p.add_argument('--write',action='store_true');a=p.parse_args();m=json.loads((E/'source-manifest.json').read_text());require(hashlib.sha256(a.reader.read_bytes()).hexdigest()==next(x['sha256'] for x in m['publishedDependencies'] if x['path']=='tools/gs_network/verify_elf.py'),'reader hash');v=load('reader',a.reader);j=build(v.Elf(a.elf),a.elf);s=json.dumps(j,indent=2)+'\n';f=E/'player-child-268-contract.json'
 if a.write:f.write_text(s)
 else:require(f.read_text()==s,'contract mismatch')
 print('PASS: entire 15-instruction leaf, real same-owner call, 1 memset, 2 writes, no object/owner reads; 2 known scalar/6 unknown/8 typed-owner bytes')
if __name__=='__main__':main()
