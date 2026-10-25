#!/usr/bin/env python3
"""Authenticate source and statically disassemble a supplied data-only ELF. Never execute it.
Usage: python pin_source.py REPO_ROOT DERIVED_ELF OUTPUT_DIRECTORY
"""
from pathlib import Path
import collections,gzip,hashlib,json,re,struct,subprocess,sys
root,elf,output=map(Path,sys.argv[1:]);digest=lambda b:hashlib.sha256(b).hexdigest()
blob=lambda b:hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
expected_elf='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
data=elf.read_bytes();assert digest(data)==expected_elf
ph=struct.unpack_from('<Q',data,32)[0];size,count=struct.unpack_from('<HH',data,54)
segments=[]
for i in range(count):
 kind,_,offset,va,_,file_size,_,_=struct.unpack_from('<IIQQQQQQ',data,ph+i*size)
 if kind==1:segments.append((offset,va,file_size))
def read(va,length):
 offset=next(o+va-a for o,a,n in segments if a<=va and va+length<=a+n)
 return data[offset:offset+length]
literal=b'\\settings\\item\\left_pearl.txt\0';assert read(0x13ef159,len(literal))==literal
call=read(0x78a281,5);assert call[0]==0xe8 and 0x78a281+5+struct.unpack_from('<i',call,1)[0]==0x78a288
frames=subprocess.check_output(['readelf','-wf',str(elf)],text=True)
ranges={(int(a,16),int(z,16)) for a,z in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',frames)}
functions=[
 (0x78a040,0x78a288,'ef88d4fde181b1052d8fd47ae3b60dd461876d30c66809a3f928d6fb6e120914'),
 (0x78a288,0x78c11d,'b9dc5d4c55e53de9a73ed5da8404e9ec020f10b0fa1d4b1ad51fcb020b33994a'),
 (0x77aea6,0x77c0cc,'4d6b550ff07e9973846eb9f8bbb02e6288b249dfba110b62910a13531d0a027d')]
pins=[];disassembly=[]
for start,end,expected in functions:
 assert (start,end) in ranges and digest(read(start,end-start))==expected
 pins.append(dict(start=hex(start),endExclusive=hex(end),bytes=end-start,sha256=expected))
 text=subprocess.check_output(['objdump','-d','-M','intel',f'--start-address={start}',f'--stop-address={end}',str(elf)],text=True)
 disassembly.append(re.sub(r' <[^>]+>','',text).replace(str(elf),'hash-verified-data-only-ELF'))
closure=json.loads((root/'docs/item-configuration/native-restrictions/CLOSURE_PINS.json').read_bytes())
assert closure['derivedElfSha256']==expected_elf
reused=[]
for pin in closure['functions']+closure['windows']:
 start,end=int(pin['start'],16),int(pin['endExclusive'],16)
 assert digest(read(start,end-start))==pin['sha256'];reused.append(dict(start=pin['start'],endExclusive=pin['endExclusive'],sha256=pin['sha256']))
assert struct.unpack('<Q',read(0x1c269b0+0x50,8))[0]==0xf5afd8
windows=[]
for name,start,end in [
 ('left-pearl-path-call',0x78a273,0x78a286),
 ('left-pearl-loader-domain-genre0-detail122',0x78b4bf,0x78b4dd),
 ('left-pearl-dedicated-properties-and-jump-to-restrictions',0x78b4dd,0x78b627),
 ('common-sex-column16-default-zero-genre1-scaling-bypassed',0x78b87f,0x78b8de),
 ('common-body-column17-default-zero-and-decrement',0x78b8de,0x78b92c),
 ('common-route-column28-default-zero',0x78bdb6,0x78bdf5),
 ('left-pearl-constructor-domain',0x77b5ac,0x77b5b9),
 ('left-pearl-constructor-three-copies',0x77b60f,0x77b648),
 ('left-pearl-constant100-fields-and-direct-return-jump',0x77b648,0x77b66d),
 ('constructor-return-no-further-field-writes',0x77c0c2,0x77c0cc)]:
 raw=read(start,end-start);windows.append(dict(name=name,start=hex(start),endExclusive=hex(end),sha256=digest(raw),hex=raw.hex()))
relocations=subprocess.check_output(['readelf','-rW',str(elf)],text=True)
relocation=next(line.strip() for line in relocations.splitlines() if re.match(r'0*1e896c0\s',line))
assert 'R_X86_64_GLOB_DAT' in relocation and '0000000001e96400 g_nItemEquipMap + 0' in relocation
slot_bytes=read(0x1e96400,72);assert digest(slot_bytes)=='5baebd7f923a35ebc7affedd0878b98e91a0ca0df12b5bbbddb1826b529f2848'
slots=[i for i,x in enumerate(struct.unpack('<36h',slot_bytes)) if x==122];assert slots==list(range(29,36))
base=root/'config/item-configuration';manifest_bytes=(base/'all-source-items.v1.parts.json').read_bytes();manifest=json.loads(manifest_bytes)
compressed=[]
for i,part in enumerate(manifest['parts']):
 assert part['index']==i and part['name']==f'part-{i:03d}'
 raw=(base/'chunks'/(part['name']+'.bin')).read_bytes();assert len(raw)==part['bytes'] and digest(raw)==part['sha256'];compressed.append(raw)
compressed=b''.join(compressed);assert len(compressed)==manifest['compressedBytes'] and digest(compressed)==manifest['compressedSha256']
expanded=gzip.decompress(compressed);assert len(expanded)==manifest['expandedBytes'] and digest(expanded)==manifest['expandedSha256']
corpus=json.loads(expanded);assert corpus['commit']=='5988037fa7f800370581c30c23d3b12a37655a9c'
table=next(t for t in corpus['tables'] if t['sourcePath']=='settings/item/left_pearl.txt')
assert table['sha256']=='d67cd2dbce78df56327c9c2e2d208af25fcc40e424bd82af08d7c92d96b04c05' and table['gitBlob']=='0b581f96b93e27880a86e9ceed189597febceb51'
rows=[];raw_rows=[];counts=collections.Counter()
for row in table['rows']:
 raw='\t'.join(row['cells']).encode('gb18030');assert digest(raw)==row['rawRowSha256'];raw_rows.append(raw)
 if not row['sourceKey']:continue
 assert row['sourceKey']['genre']==0 and row['sourceKey']['detail']==122 and len(row['cells'])==30
 fields=[]
 for i in (15,16,27):
  text=row['cells'][i]
  if text=='':value=0;kind='EmptyCellDefaultZero'
  else:value=int(text);assert str(value)==text and -(2**31)<=value<2**31;kind='CanonicalSignedInt32'
  counts[kind]+=1;fields.append(dict(column=i+1,rawText=text,kind=kind,getterInt32=value))
 signed16=lambda v:((v+32768)&65535)-32768
 rows.append(dict(physicalLine=row['physicalLine'],rawRowSha256=row['rawRowSha256'],sourceKey=row['sourceKey'],fields=fields,
  nativeSex=signed16(fields[0]['getterInt32']),nativeBody=signed16(fields[1]['getterInt32']-1),nativeRoute=signed16(fields[2]['getterInt32'])))
raw=b'\n'.join(raw_rows)+b'\n'
wrong_crlf=b'\r\n'.join(raw_rows)+b'\r\n'
assert len(wrong_crlf)==178975 and digest(wrong_crlf)=='e49b9df508709b0ce82c780d0f557f1699e11c083b924a076382ca29fe37a827'
assert len(raw)==table['bytes']==178095 and digest(raw)==table['sha256'] and blob(raw)==table['gitBlob']
assert len(rows)==879 and len(raw_rows)==880 and dict(counts)=={'EmptyCellDefaultZero':2637}
assert sum(bool(r.get('sourceKey')) for t in corpus['tables'] for r in t.get('rows',[]))==38339
output.mkdir(parents=True,exist_ok=True)
row_bytes=json.dumps(dict(schemaVersion=1,sourcePath=table['sourcePath'],rows=rows),ensure_ascii=False,separators=(',',':')).encode()
row_gzip=gzip.compress(row_bytes,compresslevel=9,mtime=0);row_file='left-pearl-row-projections.v1.json.gz';(output/row_file).write_bytes(row_gzip)
result=dict(sourceRevision=corpus['commit'],elfSha256=expected_elf,originalExecuted=False,functions=pins,reverifiedExistingClosure=reused,windows=windows,
 equipmentClassification=dict(mapVa='0x1e96400',relocation=relocation,mapSha256=digest(slot_bytes),leftPearlSlotIndices=slots,notEquipApproval=True),
 pathLiteral=dict(va='0x13ef159',callVa='0x78a281',loaderVa='0x78a288',sha256=digest(literal)),
 sourceIdentity={k:table[k] for k in ('sourcePath','sha256','gitBlob','bytes')},physicalRowsIncludingHeader=len(raw_rows),descriptors=len(rows),authoredRestrictionCells=len(rows)*3,
 lineEnding=dict(exact='LF with final LF',bytes=len(raw),sha256=digest(raw),wrongCrlfBytes=len(wrong_crlf),wrongCrlfSha256=digest(wrong_crlf)),
 fieldCounts=dict(counts),canonicalDescriptors=38339,previousRecoveredDescriptors=17122,newRecoveredDescriptors=18001,remainingUnsupportedDescriptors=20338,
 rowProjectionArtifact=dict(file=row_file,rows=len(rows),compressedBytes=len(row_gzip),expandedBytes=len(row_bytes),compressedSha256=digest(row_gzip),expandedSha256=digest(row_bytes)))
(output/'LEFT_PEARL_PINS.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n');(output/'left-pearl-disassembly.txt').write_text('\n'.join(disassembly))
print(json.dumps({k:result[k] for k in ('sourceIdentity','physicalRowsIncludingHeader','descriptors','authoredRestrictionCells','fieldCounts','originalExecuted')}))
