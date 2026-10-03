#!/usr/bin/env python3
"""Static byte/operand and finite symbolic local-write proof; never executes original code."""
import argparse,hashlib,importlib.util,json,os,re,struct,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
PATH_SHA='dfe0b94e158cc8cc0b8343aa67aea2141bfc0cc3c33feb7de3eb0474aba46b8d'
CACHE={}
def load(name,path):
 spec=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m);return m
def verify_paths(e,elf,functions):
 for entry,path in functions.items():
  end=path[-1][0]+len(bytes.fromhex(path[-1][1]));key=(str(elf),entry,end)
  if key not in CACHE:
   raw=subprocess.check_output(['objdump','-d','--insn-width=16','-M','intel',f'--start-address={entry}',f'--stop-address={end}',str(elf)],text=True);d={}
   for l in raw.splitlines():
    m=re.match(r'\s*([0-9a-f]+):\s*((?:[0-9a-f]{2} )+)\s*([^ ].*)?',l)
    if m and m[3]:d[int(m[1],16)]=(bytes.fromhex(m[2]).hex(),m[3].split('#')[0].strip())
   CACHE[key]=d
  pc=entry
  for site,h,op in path:
   assert site==pc and e.read(site,len(bytes.fromhex(h)))==bytes.fromhex(h),'instruction bytes/PC'
   assert CACHE[key].get(site)==(h,op),'decoded operand mismatch'
   assert op.split()[0] in ['push','pop','mov','add','sub','call','leave','ret'],'unsupported normal operation'
   if op.startswith('call'):
    b=bytes.fromhex(h);assert b[0]==0xe8 and len(b)==5 and site+5+struct.unpack('<i',b[1:])[0] in functions,'unclosed direct callee'
   pc+=len(bytes.fromhex(h))
  assert path[-1][2]=='ret','normal return boundary'
def derive(functions,entry):
 writes=[];calls=[];active=set()
 def visit(a,base):
  assert a in functions and a not in active,'unclosed/recursive function';active.add(a)
  regs={'rdi':('this',base)};stack={}
  def value(src):
   if re.fullmatch(r'(0x[0-9a-f]+|[0-9]+)',src):return ('constant',int(src,0))
   if '[' not in src:
    assert src in regs,'unknown register';return regs[src]
   mem=src[src.index('[')+1:src.index(']')];assert mem.startswith('rbp-') and mem in stack,'unproved object/global read';return stack[mem]
  for site,h,op in functions[a]:
   mn=op.split()[0];ops=[x.strip() for x in op[len(mn):].strip().split(',')]
   if mn in ['push','pop','leave','ret']:continue
   if mn in ['add','sub']:
    if ops[0]=='rsp':continue
    assert mn=='add' and value(ops[0])[0]=='this','nonlocal arithmetic';regs[ops[0]]=('this',value(ops[0])[1]+int(ops[1],0));continue
   if mn=='mov':
    if ops==['rbp','rsp']:continue
    dst,src=ops;val=value(src)
    if '[' not in dst:regs[dst]=val;continue
    mem=dst[dst.index('[')+1:dst.index(']')]
    if mem.startswith('rbp-'):stack[mem]=val;continue
    m=re.fullmatch(r'(rax|rdi)(\+0x[0-9a-f]+)?',mem);assert m,'write address';ptr=regs[m[1]];assert ptr[0]=='this','foreign write'
    assert dst.startswith('BYTE PTR') and val==('constant',0),'not a proved byte-zero store'
    off=ptr[1]+(int(m[2][1:],16) if m[2] else 0);writes.append(dict(site=site,offset=off,width=1,value=0));continue
   if mn=='call':
    target=site+5+int.from_bytes(bytes.fromhex(h)[1:],'little',signed=True);ptr=regs.get('rdi');assert ptr and ptr[0]=='this','foreign call'
    calls.append(dict(site=site,target=target,thisOffset=ptr[1]));visit(target,ptr[1]);regs.pop('rax',None);regs.pop('rdi',None);continue
   raise ValueError('unproved transfer '+op)
  active.remove(a)
 visit(entry,0);return dict(entry=entry,writes=writes,calls=calls)
def build(elf,reader):
 r=load('child1388_reader',reader);assert r.PIN==PIN;e=r.Elf(elf)
 raw=(ROOT/'docs/gs-foundation/npc-child-1388/evidence/functions.json').read_bytes();assert hashlib.sha256(raw).hexdigest()==PATH_SHA,'function catalog pin'
 functions={f['entry']:f['path'] for f in json.loads(raw)};assert set(functions)=={0x5d7bbe,0x5d758e,0x5da9e8,0x5dab2a}
 verify_paths(e,elf,functions);a=derive(functions,0x5d7bbe);b=derive(functions,0x5da9e8)
 assert a['writes']==[dict(site=0x5d759a,offset=0xb9,width=1,value=0),dict(site=0x5d75a2,offset=0xbc,width=1,value=0)]
 assert b['writes']==[dict(site=0x5dab36,offset=0x78,width=1,value=0),dict(site=0x5dab3e,offset=0x79,width=1,value=0)]
 assert a['calls']==[dict(site=0x5d7bd7,target=0x5d758e,thisOffset=0xb8)] and b['calls']==[dict(site=0x5da9fb,target=0x5dab2a,thisOffset=0)]
 assert e.read(0x5a9023,18)==bytes.fromhex('488b45e84805881300004889c7e889eb0200'),'NPC +1388 call block'
 assert e.read(0x5a9035,18)==bytes.fromhex('488b45e848054c1400004889c7e8a1190300'),'NPC +144c call block'
 names={f'{p:x}':[s['symbol'] for s in e.symbols if s['address']==p and s['symbolType']==2] for p in functions}
 return json.dumps(dict(schemaVersion=1,elfSha256=PIN,authority='GS_STATIC_FINITE_FRESH_CONSTRUCTOR_WRITES',exactEntrySymbols=names,
  constructors=[dict(**a,npcOffset=0x1388,representedExtent=0xbd,unknownOffsets=[i for i in range(0xbd) if i not in [0xb9,0xbc]]),dict(**b,npcOffset=0x144c,representedExtent=0x7a,unknownOffsets=list(range(0x78)))],
  preservation=dict(noObjectOrGlobalRead=True,noExternalCallee=True,allWritesWithinOwnPrefix=True,earlierSiblingsUntouchedByTheseCalls=True,nativeSizeofClaimed=False),
  queueRepresentation=dict(existingRawFifoReused=True,initialManagedInactiveSlots='NEW CLR zeros, not source observations',sourceConstructorSnapshot='immutable historical knownness; not a live tracker after store/pop/clear',cursorDomain='existing NEW signed count/head guards retained; native zero init writes only two bytes'),
  boundaries=dict(nonemptyInitializationInferred=False,npcComplete=False,poolReady=False,admissionOrExecutionBound=False,nativeOrLuaExecuted=False,worlddbUsed=False)),indent=2)+'\n'
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--network-verifier',type=Path,default=os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'));p.add_argument('--write',action='store_true');a=p.parse_args()
 if a.elf is None:p.error('--elf or GS_ELF required')
 out=build(a.elf,a.network_verifier);p=ROOT/'docs/gs-foundation/npc-child-1388/evidence/constructor-contract.json'
 if a.write:p.write_text(out)
 else:assert p.read_text()==out,'contract mismatch'
 print('PASS 4 complete function bodies, 2 direct local calls, 4 byte stores; 187/120 bounded unknown bytes')
if __name__=='__main__':main()
