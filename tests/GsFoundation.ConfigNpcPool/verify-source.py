#!/usr/bin/env python3
"""Pinned ELF read-only proof for fixed config to actual NPC pool; executes no original code."""
import hashlib,json,pathlib,struct,sys
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
class Elf:
 def __init__(self,path):
  self.data=pathlib.Path(path).read_bytes()
  if hashlib.sha256(self.data).hexdigest()!=PIN:raise ValueError('unrecognized ELF SHA256')
  if self.data[:6]!=b'\x7fELF\x02\x01' or struct.unpack_from('<H',self.data,18)[0]!=62:raise ValueError('ELF64 x86-64 required')
  phoff=struct.unpack_from('<Q',self.data,32)[0];size,count=struct.unpack_from('<HH',self.data,54)
  self.segments=[struct.unpack_from('<IIQQQQQQ',self.data,phoff+i*size) for i in range(count)]
 def read(self,address,size):
  hits=[s for s in self.segments if s[0]==1 and s[3]<=address and address+size<=s[3]+s[5]]
  if len(hits)!=1:raise ValueError('non-unique file-backed range')
  s=hits[0];off=s[2]+address-s[3];return self.data[off:off+size]
def run(elf,root,out):
 e=Elf(elf);checks=2;w=json.loads((root/'docs/gs-foundation/config-npc-pool/evidence/elf-witness.json').read_text())
 for r in w['ranges']:
  assert hashlib.sha256(e.read(r['start'],r['endExclusive']-r['start'])).hexdigest()==r['sha256'];checks+=1
 for r in w['instructions']:
  expected=bytes.fromhex(r['bytes']);assert e.read(r['address'],len(expected))==expected;checks+=1
 for r in w['calls']:
  b=e.read(r['address'],5);assert b[0]==0xe8 and r['address']+5+struct.unpack('<i',b[1:])[0]==r['target'];checks+=1
 for r in w['strings']:
  expected=r['ascii'].encode()+b'\0';assert e.read(r['address'],len(expected))==expected;checks+=1
 # ELF dynamic relocation associates the field base with actual g_GlobalValue, no guessed global address.
 shoff=struct.unpack_from('<Q',e.data,40)[0];size,count=struct.unpack_from('<HH',e.data,58)
 sections=[struct.unpack_from('<IIQQQQIIQQ',e.data,shoff+i*size) for i in range(count)]
 matched=[]
 for section in sections:
  if section[1]!=4:continue
  symbols=sections[section[6]];strings=sections[symbols[6]]
  for p in range(section[4],section[4]+section[5],section[9]):
   address,info,addend=struct.unpack_from('<QQq',e.data,p)
   if address!=0x1e8b250:continue
   off=symbols[4]+(info>>32)*symbols[9];name,_,_,_,value,_=struct.unpack_from('<IBBHQQ',e.data,off)
   n=strings[4]+name;end=e.data.index(b'\0',n);matched.append((info&0xffffffff,addend,e.data[n:end].decode(),value))
 assert matched==[(6,0,'g_GlobalValue',0x2e595a0)];checks+=1
 assert struct.unpack('<Q',e.read(0x1c26620,8))[0]==0xf57e12;checks+=1 # KIniFile vtable+10+50
 assert struct.unpack('<Q',e.read(0x1c1cad8,8))[0]==0x8a34df;checks+=1 # .ctors slot static producer
 reports=[(out/f'tests-{name}.json').read_bytes() for name in ['Debug','Release','default']]
 assert reports[0]==reports[1]==reports[2];checks+=1
 r=json.loads(reports[0]);assert r['scenarios']==9 and r['assertions']>=225;checks+=1
 real=r['realEvidence'];m=real['member'];assert (m['SourceMaximum'],m['SignedDivisionStride'],m['RequestedFirstBlockRoots'])==(60000,6000,5999);checks+=1
 assert m['IntegerGetterStatus']==1 and m['OpenedBytesSha256']=='d23ccd853b3b1f3372d82257155a7208414f827c5b438f5a9087824b6589d264';checks+=1
 assert [(x['maximum'],x['heldRoots'],x['released']) for x in real['edits']]==[(20,1,1),(30,2,2)];checks+=1
 src=(root/'server/GS/ConfigNpcPool/Recovered_ConfigNpcPool.cs').read_text()
 keys=['MaxSubWorldCount','MaxPlayerCount','MaxNpcCount','MaxItemCount','MaxObjCount','MaxMissleCount','MaxWeaponEffectCount']
 positions=[src.index('"'+x+'"u8') for x in keys];assert positions==sorted(positions);checks+=1
 assert 'Recovered_InitializeConfiguredAt4b08c7(observation.SourceMaximum!.Value,limits)' in src;checks+=1
 assert 'ReadAll' not in src and 'Recovered_SetupIndexAt5ae3ee(' not in src and 'Heartbeat' not in src;checks+=1
 (out/'source-verification.json').write_text(json.dumps({'checks':checks,'elfSha256':PIN,'boundedRanges':len(w['ranges']),'instructionSpans':len(w['instructions']),'calls':len(w['calls']),'strings':len(w['strings']),'actualMaximum':60000,'sourceDefault':30000,'nativeExecution':False,'originalStartupExecuted':False,'defaultGraphByteIdentical':True},indent=2)+'\n')
 print(f'CONFIG_NPC_SOURCE_PASS checks={checks}; fixed path/getter/default/cold input proved; no native execution')
if __name__=='__main__':run(pathlib.Path(sys.argv[1]),pathlib.Path(sys.argv[2]),pathlib.Path(sys.argv[3]))
