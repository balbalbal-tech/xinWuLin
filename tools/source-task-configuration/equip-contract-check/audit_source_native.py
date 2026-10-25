#!/usr/bin/env python3
"""Read-only static inputs; writes evidence only. Never loads or executes GS/Lua."""
import hashlib, json, pathlib, re, struct, subprocess, sys
if len(sys.argv)!=5:
    raise SystemExit('usage: audit_source_native.py packed-GS-bytes derived-ELF-bytes source-root output-dir')
packed_path,elf_path,source_root,out=map(pathlib.Path,sys.argv[1:]);out.mkdir(parents=True,exist_ok=True)
def sha(b):return hashlib.sha256(b).hexdigest()
def blob(b):return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
packed=packed_path.read_bytes();elf=elf_path.read_bytes()
assert len(packed)==4940324 and sha(packed)=='882c89f3d328fbfcabe0d80746c3c6ee122270928dcc71a3c1a4ab5e27dbe884'
assert blob(packed)=='dc8bf07d56e203fba4999f2c08d2f87ad8c903cc'
assert len(elf)==26589960 and sha(elf)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
ph=struct.unpack_from('<Q',elf,32)[0];size,count=struct.unpack_from('<HH',elf,54)
segments=[struct.unpack_from('<IIQQQQQQ',elf,ph+i*size) for i in range(count)]
def offset(va,size):return next(o+va-v for ty,fl,o,v,_,fs,ms,al in segments if ty==1 and v<=va and va+size<=v+fs)
def span(va,size):return elf[offset(va,size):offset(va,size)+size]
symbols=subprocess.check_output(['readelf','-Ws',str(elf_path)],text=True)
assert re.search(r'0000000001e98900\s+15936\s+OBJECT\s+GLOBAL\s+DEFAULT\s+32\s+GameScriptFuns\b',symbols)
table=0x1e98900;entry=table+382*16;pair=span(entry,16)
assert struct.unpack('<QQ',pair)==(0x154ceb4,0xe3ec5b)
assert span(0x154ceb4,19)==b'GetPlayerEquipInfo\0'
assert span(0x154a79e,12)==b'PlayerIndex\0'
frames=subprocess.check_output(['readelf','-wf',str(elf_path)],text=True)
ranges=[(int(a,16),int(z,16)) for a,z in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',frames)]
starts=[(0xe3ec5b,'registered wrapper'),(0xe3526a,'player-context helper'),(0x4d4f3c,'player pointer-array lookup'),
    (0x76997c,'slot-to-item-record resolver'),(0x74401a,'grid anchor lookup'),(0x4f3e80,'item pointer-array lookup'),
    (0x74cf50,'genre unsigned8 getter'),(0x74cf86,'detail unsigned8 getter'),(0x74cfbe,'particular unsigned16 getter'),
    (0xf84cf7,'Lua stack argument count'),(0xf8569a,'Lua numeric conversion API'),(0xf84c0e,'Lua stack-index resolver'),
    (0xf921cc,'Lua nonnumber conversion helper'),(0xf85a04,'Lua numeric push')]
windows=[];disassembly=[]
for start,label in starts:
    ends=[z for a,z in ranges if a==start];assert len(ends)==1
    end=ends[0];raw=span(start,end-start)
    windows.append(dict(analyticalLabel=label,start=hex(start),endExclusive=hex(end),fileOffset=hex(offset(start,len(raw))),bytes=len(raw),sha256=sha(raw)))
    text=subprocess.check_output(['objdump','-d',f'--start-address={start}',f'--stop-address={end}',str(elf_path)],text=True)
    disassembly.append(re.sub(r' <[^>]+>','',text).replace(str(elf_path),'verified-derived-ELF'))
assert windows[0]['sha256']=='eedb1be1e7f27c3f307d6ea00e75cfd5e2a83dd408efc110ebdca0df66ada0b2'
assert span(0xe3ed13,4).hex()=='f20f2cc0' # cvttsd2si double->Int32; NOT integer-input validation
assert span(0xe3ed24,4).hex()=='837df023' # converted slot upper limit35
assert span(0x74cf5c,7).hex()=='0fb6802c060000'
assert span(0x74cf92,7).hex()=='0fb6802d060000'
assert span(0x74cfca,7).hex()=='0fb7802e060000'
resource=source_root/'server-business/Online/StarterStory/Resources/original'
sources=[]
for path,expected in [('script/task/global_task/gtask_head.lua','5a6eca0e91455ccaa047e3aea7362813789d733047ce1d39199bdb455f528026'),
 ('settings/gtask/gtask_condition.txt','07142c8fc043276b71d4c61b16cfaadc86f86006f7c07672938e90ecc93af025'),
 ('settings/gtask/gtask_main.txt','7cdfe0a965c935fa7805b99f6277025f040a5f49cdcd98eae350f26b4842f926')]:
    b=(resource/path).read_bytes();assert sha(b)==expected
    sources.append(dict(path=path,bytes=len(b),sha256=sha(b),gitBlob=blob(b)))
host=[]
for path in ['server-business/Online/StarterStory/StarterStoryConditionRules.cs','server-business/Online/StarterStory/StarterStoryCatalog.cs',
 'server-business/Online/StarterStory/StarterStoryService.cs','server-business/Online/StarterStory/StarterStoryService.MobileV2.cs',
 'server-business/Online/MobileTaskEquipmentPolicy.cs','server-business/Online/SourceItems/SourceEquipmentCatalog.cs']:
    b=(source_root/path).read_bytes();host.append(dict(path=path,bytes=len(b),sha256=sha(b),gitBlob=blob(b)))
condition=(resource/'settings/gtask/gtask_condition.txt').read_bytes().splitlines()
main=(resource/'settings/gtask/gtask_main.txt').read_bytes().splitlines()
rows=[(n,b.split(b'\t')) for n,b in enumerate(condition,1) if re.fullmatch(rb'[0-9]+',b.split(b'\t')[0])]
mains=[(n,b.split(b'\t')) for n,b in enumerate(main,1) if len(b.split(b'\t'))>1 and re.fullmatch(rb'[0-9]+',b.split(b'\t')[1])]
equips=[(n,c) for n,c in rows if c[1]==b'Equip']
assert len(rows)==1870 and len(mains)==1272 and len(equips)==1
assert equips[0][0]==1860 and equips[0][1]==[b'7000',b'Equip',b'2',b'0',b'0',b'10015',b'',b'',b'',b'']
refs=[(n,int(c[1]),col+1,c[col].decode()) for n,c in mains for col in [5,6] if b'7000' in re.findall(rb'[0-9]+',c[col])]
assert refs==[(218,263,7,'7000')]
evidence=dict(schema='source-task-equip-native/v1',repository='balbalbal-tech/gs',sourceRevision='5988037fa7f800370581c30c23d3b12a37655a9c',
 original=dict(path='SO2GameSvrD',bytes=len(packed),gitBlob=blob(packed),sha256=sha(packed)),
 derivedElf=dict(bytes=len(elf),sha256=sha(elf),derivation='Existing verified data-only LZMA extraction; never loaded or executed.'),
 registration=dict(table='GameScriptFuns',tableVA=hex(table),entryIndex=382,entryVA=hex(entry),fileOffset=hex(offset(entry,16)),rawHex=pair.hex(),sha256=sha(pair),
  nameVA='0x154ceb4',name='GetPlayerEquipInfo',functionVA='0xe3ec5b'),windows=windows,originalSources=sources,hostSourcePins=host,
 sourceCounts=dict(numericMain=1272,numericCondition=1870,Equip=1,acceptReferences=0,finishReferences=1),
 caller=dict(path='script/task/global_task/gtask_head.lua',functionLines=[1477,1489],registrationLine=1507),
 findings=[
  'The wrapper converts Lua argument1 to a double, then CVTTSD2SI truncates to signed Int32, then checks0..35; it is not a strict integer-input validator.',
  'The player container at+0x3a8 routes slot through its grid at+0x68, coordinate(0,convertedSlot), then a positive record and positive item index, then item pointer resolution.',
  'Grid lookup rejects null/out-of-range coordinates and duplicate neighboring nonanchor cells;0..35 does not prove every slot is available or establish all slot names.',
  'Resolved item getters return zero-extended unsigned8 at+0x62c, unsigned8 at+0x62d, unsigned16 at+0x62e, pushed in that order as three numeric Lua values.',
  'Every explicit normal fallback guard in the wrapper pushes numeric(0,0,0) and returns3. This does not distinguish missing equipment, invalid context, absent argument, rejected slot or failed item lookup.',
  'Faults, exceptions, VM/global lifetime and arbitrary corrupted-memory behavior are not covered by the normal-guard result.',
  'Source check_equip uses exact three-number equality; no DROP genre alias, forced particular, truncation of expected query or wildcard is applied.',
  'The source converts slot with tonumber then compares that converted value to an empty string, not nil. Broader coercion behavior is not silently fixed or imported into the existing canonical-integer compiler.',
  'Existing compiler slot domain0..11 is narrower than native post-conversion0..35, but the sole pinned source slot2 and tuple(0,0,10015) map exactly.'
 ],originalExecuted=False,productionChanges=False,livePredicateAdded=False)
(out/'native-evidence.json').write_text(json.dumps(evidence,indent=2)+'\n')
(out/'bounded-native-disassembly.txt').write_text('\n'.join(disassembly))
print(json.dumps(dict(status='Pass',nativeWindows=len(windows),registeredEntry='GetPlayerEquipInfo',EquipRows=1,finishReferences=1,originalExecuted=False)))
