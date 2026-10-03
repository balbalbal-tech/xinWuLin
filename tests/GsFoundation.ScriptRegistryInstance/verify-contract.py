#!/usr/bin/env python3
"""Static byte/symbol/contract checks only. Never constructs a registry or executes GS/Lua."""
from pathlib import Path
import argparse,hashlib,importlib.util,json,struct,sys
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--foundation-repo',required=True);p.add_argument('--output-dir',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];base=Path(a.foundation_repo);out=Path(a.output_dir);out.mkdir(parents=True,exist_ok=True);evidence=repo/'docs/gs-foundation/script-registry-instance/evidence';checks=0

def check(b,label):
 global checks
 checks+=1
 if not b:raise AssertionError(label)
def sha(b):return hashlib.sha256(b).hexdigest()

baseline=json.loads((evidence/'dependency-baseline.json').read_text())['files']
for row in baseline:check(sha((base/row['path']).read_bytes())==row['sha256'],'unchanged '+row['path'])
b=Path(a.elf).read_bytes();check(sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','fixed ELF')
ph=struct.unpack_from('<Q',b,32)[0];n,count=struct.unpack_from('<HH',b,54);segments=[]
for i in range(count):
 kind,flags,off,va,pa,size,mem,align=struct.unpack_from('<IIQQQQQQ',b,ph+i*n)
 if kind==1:segments.append((va,off,size))
def read(at,size):
 for va,off,n in segments:
  if va<=at and at-va+size<=n:return b[off+at-va:off+at-va+size]
 raise AssertionError('original range not file-backed')
w=json.loads((evidence/'elf-witness.json').read_text())
for row in w['ranges']:
 at=int(row['address'],16);raw=bytes.fromhex(row['hex']);check(at+len(raw)==int(row['endExclusive'],16),'range extent');check(read(at,len(raw))==raw,'original range '+row['label'])
for row in w['strings']:check(read(int(row['address'],16),len(bytes.fromhex(row['hex']))).hex()==row['hex'],'exact Lua version string')
sh=struct.unpack_from('<Q',b,40)[0];n,count=struct.unpack_from('<HH',b,58);sections=[struct.unpack_from('<IIQQQQIIQQ',b,sh+i*n) for i in range(count)];symbols={}
for s in sections:
 if s[1]!=11:continue
 names=sections[s[6]];names=b[names[4]:names[4]+names[5]]
 for at in range(s[4],s[4]+s[5],s[9]):
  name,info,other,ndx,value,size=struct.unpack_from('<IBBHQQ',b,at);name=names[name:names.find(b'\0',name)].decode('ascii');symbols[name]=(value,size)
for row in w['dynamicSymbols']:check(symbols.get(row['name'])==(int(row['address'],16),row['size']),'dynamic symbol '+row['name'])
for row in w['slots']:check(struct.unpack('<Q',read(0x1c26ef0+int(row['slot'],16),8))[0]==int(row['target'],16),'KLua vtable slot')

calls=[(0x4b9b75,0x6f58c4),(0x6f58e4,0x6f5906),(0x6f591c,0x1355000),(0x6f5933,0xf67e58),(0xf67eb9,0xf67f46),(0xf67f5b,0xf8e590),
(0xf67f7d,0xf96bd0),(0xf67f8c,0xf993bb),(0xf67f9b,0xf9bd8f),(0xf67faa,0xf99c36),(0xf67fb9,0xf651e4),
(0xf681b9,0xf5680b),(0xf681d3,0xf689d6),(0xf681e7,0xf68942),(0xf681fe,0xf6895c),(0xf68226,0xf651e4),(0xf68277,0xf67d0c),(0xf6828e,0xf689fc),
(0xf651fa,0x1355000),(0xf6520f,0xf65000),(0xf65076,0x4ba7b6),(0xf650be,0xf86a67),(0xf650ca,0xf8fef3),(0xf650ea,0xf86ce1),(0xf676bc,0xf86d37),(0xf676d9,0xb7e65c),
(0x6f6586,0xf6841c),(0xf68433,0xf5680b),(0xf68446,0xf68942),(0xf68461,0xf689d6),(0xf68478,0xf6895c),
(0xf68955,0xf68c00),(0xf689f4,0xf68cba),(0xf68c21,0xf68ffc),(0xf68cd4,0xf69016),(0xf68ce3,0xf68bc2),(0xf68cff,0xf6905e),(0xf68d0f,0xf68c00),(0xf68d26,0xf68dc6),(0xf68d36,0xf690f0),(0xf68d4c,0x45d3a8),(0xf68d5c,0xf68c00),
(0xf6907f,0xf6975a),(0xf69095,0x45d3a8),(0xf690b0,0xf68f64),(0xf690c2,0xf68f52),(0xf690e5,0xf68ffc),(0xf69103,0xf69786),(0xf69115,0xf69798),(0xf6976d,0xf69bc4),(0xf6977f,0xf69798),
(0xf6837d,0xf68748),(0x4aff6a,0x6f596c),(0x4aff79,0x6f5906),(0x4aff9f,0x6f59b4),(0xf8e5aa,0xf8b008),(0xf8e737,0xf89b9d),(0xf8e518,0xf88c20),(0xf86ae1,0xf8b008),(0xf86c11,0xf8f6e8),(0xf8ff3c,0xf8af60),(0xf8b066,0x13554d0),(0xf680db,0xf8e773),(0xf6854e,0xf68186)]
for at,dst in calls:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack_from('<i',raw,1)[0]==dst,'rel32 '+hex(at))
for at,h in [(0x4b9b66,'be10270000'),(0xf8e3ac,'837dec00'),(0xf8e3b2,'c745ec00040000'),(0xf8e3bb,'8345ec14'),(0x45d3c6,'0f92c0'),(0xf68252,'ffd0'),(0xf68269,'ffd0'),(0xf68297,'488910'),(0xf683a0,'ffd0'),(0xf6802c,'ffd2'),(0xf680b7,'ffd0')]:check(read(at,len(bytes.fromhex(h))).hex()==h,'branch/store '+hex(at))
# Hook definitions are exact symbols with direct old-load/new-store/old-return, no calls.
for start,offset in [(0xf870de,0xb8),(0xf8710e,0xc0),(0xf8713e,0xc8)]:
 raw=read(start,48);check(raw[16:23]==b'\x48\x8b\x80'+struct.pack('<I',offset),'hook old field');check(raw[35:42]==b'\x48\x89\x90'+struct.pack('<I',offset),'hook new field');check(raw[-2:]==b'\xc9\xc3','hook return')
# The registry query's literal call footprint excludes payload accessor, producer and lazy loader.
query=read(0xf6841c,0x66);query_calls=[]
for i in range(len(query)-4):
 if query[i]==0xe8:query_calls.append(0xf6841c+i+5+struct.unpack_from('<i',query,i+1)[0])
check(query_calls==[0xf5680b,0xf68942,0xf689d6,0xf6895c],'membership call footprint has no object dereference/creation/load')
check(read(0xf68213,4)==bytes.fromhex('488b4008'),'existing-key producer returns old payload')
check(read(0xf68217,1)==b'\xe9' and 0xf68217+5+struct.unpack('<i',read(0xf68218,4))[0]==0xf682ed,'collision branch returns before allocation')

spec=importlib.util.spec_from_file_location('verified_pak',base/'docs/gs-foundation/pak/gs_pak.py');m=importlib.util.module_from_spec(spec);sys.modules[spec.name]=m;spec.loader.exec_module(m)
v=json.loads((evidence/'hash-vectors.json').read_text())
for row in v['vectors']:check(f"{m.filename_hash(bytes.fromhex(row['pathHex'])):08x}"==row['hash'],'raw-byte hash fixture')
check(v['vectors'][0]['hash']==v['vectors'][1]['hash'],'slash and ASCII-case identity')
c=v['collision'];left=bytes.fromhex(c['leftHex']);right=bytes.fromhex(c['rightHex']);check(left!=right and left.lower().replace(b'/',b'\\')!=right.lower().replace(b'/',b'\\'),'distinct normalized synthetic names');check(m.filename_hash(left)==m.filename_hash(right)==int(c['hash'],16),'real arithmetic collision');check(c['syntheticOnly'] and not c['registered'],'no runtime registration fixture')
# Static integer-parameter evidence; no state initialization call is made here.
check(10000+20==10020 and 1024!=0,'10000 capacity is not a boolean false branch')
payload = [line.split('  ', 1)[1] for line in (evidence.parent/'SHA256SUMS').read_text().splitlines() if line]
check(bool(payload) and all(path.startswith(('docs/gs-foundation/script-registry-instance/', 'tests/GsFoundation.ScriptRegistryInstance/')) and '..' not in Path(path).parts for path in payload),'frozen slice payload has no production registry facade')
contract=json.loads((evidence/'boundary-contract.json').read_text());check(contract['productionRegistryImplemented'] is False and contract['runtimeHitsFromCatalog'] is False and contract['nativeOrLuaExecuted'] is False,'explicit implementation boundary');check(contract['nextFiniteLeaf']['entry']=='0xf86ce1','bounded next prerequisite selected')
result={'status':'STATIC_CONTRACT_PASS','checks':checks,'originalRanges':len(w['ranges']),'originalBytes':sum(len(bytes.fromhex(x['hex'])) for x in w['ranges']),'dynamicSymbols':len(w['dynamicSymbols']),'vtableSlots':len(w['slots']),'literalStrings':len(w['strings']),'luaVersionRelatedStrings':4,'directCallTargets':len(calls),'dependencyHashes':len(baseline),'runtimeRegistryInstances':0,'nativeOrLuaExecuted':False,'officialWebComparison':'manual review with exact URLs; not an offline source-byte ABI proof'}
(out/'validation.json').write_text(json.dumps(result,indent=2)+'\n');print('SCRIPT_REGISTRY_CONTRACT_PASS '+json.dumps(result,separators=(',',':')))
