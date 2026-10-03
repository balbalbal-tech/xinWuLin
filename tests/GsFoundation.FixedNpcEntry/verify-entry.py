#!/usr/bin/env python3
"""Portable independent original-byte and finite record-prefix oracle. No native execution."""
from pathlib import Path
import argparse,hashlib,importlib.util,json,struct,sys
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--foundation-repo',required=True);p.add_argument('--pak-inputs',required=True);p.add_argument('--output-dir',required=True);a=p.parse_args()
repo=Path(__file__).resolve().parents[2];base=Path(a.foundation_repo);out=Path(a.output_dir);checks=0

def check(b,s):
 global checks
 checks+=1
 if not b:raise AssertionError(s)
def sha(b):return hashlib.sha256(b).hexdigest()

deps=json.loads((repo/'docs/gs-foundation/fixed-npc-entry/evidence/dependency-baseline.json').read_text())['files']
for row in deps:check(sha((base/row['path']).read_bytes())==row['sha256'],'unchanged '+row['path'])
e=Path(a.elf).read_bytes();check(sha(e)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','ELF identity');ph=struct.unpack_from('<Q',e,32)[0];n,count=struct.unpack_from('<HH',e,54);segments=[]
for i in range(count):
 t,flags,offset,va,pa,sz,mem,align=struct.unpack_from('<IIQQQQQQ',e,ph+i*n)
 if t==1:segments.append((va,offset,sz))
def original(at,size):
 for va,off,sz in segments:
  if va<=at and at-va+size<=sz:return e[off+at-va:off+at-va+size]
 raise AssertionError('outside original file-backed segment')
witness=json.loads((repo/'docs/gs-foundation/fixed-npc-entry/evidence/elf-witness.json').read_text())
for row in witness['ranges']:
 b=bytes.fromhex(row['hex']);check(original(int(row['address'],16),len(b))==b,'original '+row['label'])
shoff=struct.unpack_from('<Q',e,40)[0];shsize,shcount=struct.unpack_from('<HH',e,58)
sections=[struct.unpack_from('<IIQQQQIIQQ',e,shoff+i*shsize) for i in range(shcount)];symbols={}
for section in sections:
 if section[1]!=11:continue
 strings=sections[section[6]];names=e[strings[4]:strings[4]+strings[5]]
 for off in range(section[4],section[4]+section[5],section[9]):
  name,info,other,ndx,value,size=struct.unpack_from('<IBBHQQ',e,off);end=names.find(b'\0',name)
  symbols[names[name:end].decode('ascii')]=(value,size)
for row in witness['dynamicSymbols']:check(symbols.get(row['name'])==(int(row['address'],16),row['size']),'exact dynamic symbol')
for at,expected in [(0x6ce510,'ffd0'),(0x6ce544,'ffd0'),(0x6ce582,'ffd0'),(0x6ce54d,'6683f87f'),(0x6ce551,'7774'),(0x6ce656,'0f9fc0'),(0x6ce5c7,'c68550ffffff00')]:check(original(at,len(bytes.fromhex(expected))).hex()==expected,'exact branch/write instruction')
for at,target in [(0x6ce5b0,0x6f654c),(0x6f6586,0xf6841c),(0xf68433,0xf5680b),(0x6ce5fc,0x4ce256),(0x6ce626,0x4ca85e),(0x6ce647,0x5a9398),(0x4ca8b3,0x4b306a),(0x4ca8d2,0x4cb242),(0x4cb2a5,0x6d9ade),(0x4cb2dd,0x4ca9f6),(0x4caa2c,0x4d5220),(0x4cab1a,0x5ad3f6),(0x5a94b5,0x609580)]:
 b=original(at,5);check(b[0]==0xe8 and at+5+struct.unpack_from('<i',b,1)[0]==target,'dependency call target')

vectors=json.loads((out/'record-vectors.json').read_text())
for v in vectors:
 b=bytes.fromhex(v['inputHex']);at=v['initialPosition'];data=[0xa5 if v['priorKnown'] else None]*208;ev=['ExplicitPrior' if v['priorKnown'] else 'Unknown']*208;calls=0;length=ret=checkpoint=unsupported=None
 if len(b)-at<80:phase='NewInsufficientReadObservation';unsupported=0x6ce544
 else:
  data[:80]=b[at:at+80];ev[:80]=['CompleteRecordReadAt6ce544']*80;at+=80;calls=1;checkpoint=0x6ce544;length=struct.unpack_from('<H',bytes(data[:80]),78)[0]
  if length>127:data[80]=0;ev[80]='OverlongClearAt6ce5c7';phase='PendingNameReplacementAt6ce5fc';checkpoint=0x6ce5c7
  elif len(b)-at<length:phase='NewInsufficientReadObservation';unsupported=0x6ce582;checkpoint=0x6ce551
  else:
   data[80:80+length]=b[at:at+length];ev[80:80+length]=['CompleteTailReadAt6ce582']*length;at+=length;calls=2;data[80+length]=0;ev[80+length]='TerminatorAt6ce590';checkpoint=0x6ce590
   if data[80]==0:ret=0;ev[80]='EmptyLookupClearAt6ce5be';checkpoint=0x6ce5be;phase='PendingNameReplacementAt6ce5fc'
   else:phase='PendingRegistryLookupAt6ce5b0'
 for key,val in [('phase',phase),('cursor',at),('length',length),('readCalls',calls),('scriptReturn',ret),('checkpoint',checkpoint),('unsupported',unsupported)]:check(v[key]==val,'independent prefix '+key)
 for i in range(208):check(v['workspace'][i]=={'value':data[i],'evidence':ev[i]},'every workspace byte and provenance')

spec=importlib.util.spec_from_file_location('original_pak',base/'docs/gs-foundation/pak/gs_pak.py');mod=importlib.util.module_from_spec(spec);sys.modules[spec.name]=mod;spec.loader.exec_module(mod)
b=(Path(a.pak_inputs)/'maps_s.pak').read_bytes();check(sha(b)=='97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585','maps input');pak=mod.PakArchive(b);report=json.loads((out/'map100-fixed-entry.json').read_text());check(len(report['records'])==38 and report['npcMembers']==36 and report['present']==301,'actual source counts');seen=set();members=set()
for row in report['records']:
 path=bytes.fromhex(row['pathHex']);entry=pak.lookup(path);member=pak.extract(entry);at=row['fileOffset'];length=struct.unpack_from('<H',member,at+78)[0];payload=member[at+80:at+80+length];identity=(entry.file_id,at);check(identity not in seen,'independent unique record');seen.add(identity);members.add(entry.file_id)
 check(row['fileId']==f'{entry.file_id:08x}' and row['memberSha256']==sha(member),'member hash/id');check(bytes.fromhex(row['raw80Hex'])==member[at:at+80],'exact80 original bytes');check(bytes.fromhex(row['scriptPayloadHex'])==payload,'exact original tail');check(bytes.fromhex(row['scriptPathHex'])==payload.split(b'\0')[0],'raw first-NUL script path');check(row['cursorAfter']==at+80+length and row['phase']=='PendingRegistryLookupAt6ce5b0','preparation stop/consumption');check(row['originalScriptValidationReturn'] is None and not row['originalNpcCreated'],'no fake registry or NPC');
 # Recompute the original NPC section and independent index offset; do not trust supplied fileOffset alone.
 h=4+8*struct.unpack_from('<I',member)[0];relative,size=struct.unpack_from('<II',member,20);start=h+relative;count=struct.unpack_from('<i',member,start)[0];pos=start+12
 for i in range(row['recordIndex']):pos+=80+struct.unpack_from('<H',member,pos+78)[0]
 check(0<=row['recordIndex']<count and pos==at,'raw source section index mapping')
check(len(members)==36 and not report['originalLoopCompleted'],'independent preparations not source loop execution')
x=report['editResult'];member=bytearray(pak.extract(pak.lookup(bytes.fromhex(x['pathHex']))));check(sha(member)==x['originalSha256'],'edit base');struct.pack_into('<H',member,x['byteOffset'],128);check(sha(member)==x['editedSha256'] and x['cursorAfter']==x['recordOffset']+80 and x['phase']=='PendingNameReplacementAt6ce5fc','reproduce edited unsigned skip branch')
source=(repo/'server/GS/FixedNpcEntry/Recovered_FixedNpcEntry.cs').read_text();check('Action<' not in source and 'Func<' not in source and 'DllImport' not in source and 'System.IO' not in source,'no arbitrary callbacks/native/host source');check('scriptReturn=0' in source and 'scriptReturn=1' not in source,'no invented positive registry result');check('cursor.HasCompleteRead(length)' in source and 'ObservedBytesConsumed' in source,'explicit successful-read domain')
result={'status':'PASS','checks':checks,'unchangedDependencies':len(deps),'elfRanges':len(witness['ranges']),'dynamicSymbols':len(witness['dynamicSymbols']),'rel32Targets':13,'instructionChecks':7,'independentVectors':len(vectors),'originalRecords':38,'originalMembersWithRecords':36,'originalGsExecuted':False,'originalNpcLoopExecuted':False}
(out/'entry-evidence.json').write_text(json.dumps(result,indent=2)+'\n');print('FIXED_ENTRY_EVIDENCE_PASS '+json.dumps(result,separators=(',',':')))
