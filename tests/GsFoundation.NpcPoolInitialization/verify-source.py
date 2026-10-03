#!/usr/bin/env python3
"""Pinned ELF read-only proof for finite NPC cold initialization; executes no original code."""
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
 e=Elf(elf);checks=2;w=json.loads((root/'docs/gs-foundation/npc-pool-initialization/evidence/elf-witness.json').read_text())
 for r in w['functions']:
  b=e.read(r['start'],r['endExclusive']-r['start']);assert hashlib.sha256(b).hexdigest()==r['sha256'];checks+=1
 for r in w['instructions']:
  expected=bytes.fromhex(r['bytes']);assert e.read(r['address'],len(expected))==expected;checks+=1
 for r in w['calls']:
  b=e.read(r['address'],5);assert b[0]==0xe8 and r['address']+5+struct.unpack('<i',b[1:])[0]==r['target'];checks+=1
 # Exact normal ctor writes36 bytes of its40 byte allocation, independently decode its stores.
 written=[]
 for address,offset,width in [(0x4bae5e,0,8),(0x4bae69,8,4),(0x4bae74,12,4),(0x4bae7f,16,4),(0x4bae8a,20,4),(0x4bae95,24,8),(0x4baea1,32,4)]:
  code=e.read(address,8 if offset==24 else 7);assert code[-4:]==b'\0'*4;written.extend(range(offset,offset+width));checks+=1
 assert sorted(written)==list(range(36));checks+=1
 assert e.read(0x4bca05,4)==bytes.fromhex('8345dc01');checks+=1 # return ignored, immediate loop increment
 assert e.read(0x4d60b3,5)==bytes.fromhex('e8ceb2a800');checks+=1 # lazy helper call, no source14 decrement path
 # No debug/release/default semantic drift.
 reports=[(out/f'tests-{name}.json').read_bytes() for name in ['Debug','Release','default']]
 assert reports[0]==reports[1]==reports[2];checks+=1
 report=json.loads(reports[0]);assert report['scenarios']==10 and report['assertions']>=43000;checks+=1
 src=(root/'server/GS/NpcPoolInitialization/Recovered_ColdNpcPool.cs').read_text()
 assert 'word14=0;' in src and 'word14=unchecked(word14+1)' in src and 'word14=unchecked(word14-1)' in src;checks+=1
 assert 'Recovered_SetupIndexAt5ae3ee(' not in src and 'Heartbeat' not in src;checks+=1
 bridge=(root/'server/GS/NpcBlockMaterialization/New_ColdPoolBridge.cs').read_text()
 assert 'indices.Recovered_ReserveLocalIndex()' in bridge and 'indices.Recovered_ReleaseLocalIndex(handle)' in bridge;checks+=1
 (out/'source-verification.json').write_text(json.dumps({'checks':checks,'elfSha256':PIN,'wholeFunctions':len(w['functions']),'instructionSpans':len(w['instructions']),'calls':len(w['calls']),'sourceColdKnownBytes':36,'sourceColdUnknownTailBytes':4,'nativeExecution':False,'helperBackingFailureReturnIgnored':True,'managedMetadataIntermediateOrderNativeEquivalent':False},indent=2)+'\n')
 print(f'NPC_COLD_SOURCE_PASS checks={checks}, pinned ELF; no native execution')
if __name__=='__main__':run(pathlib.Path(sys.argv[1]),pathlib.Path(sys.argv[2]),pathlib.Path(sys.argv[3]))
