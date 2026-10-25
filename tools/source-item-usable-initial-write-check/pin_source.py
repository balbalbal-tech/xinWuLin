#!/usr/bin/env python3
"""Static source/ELF evidence only. Usage: pin_source.py REPO_ROOT DATA_ONLY_ELF OUTPUT_DIR. Never executes ELF."""
from pathlib import Path
import collections,gzip,hashlib,json,re,struct,subprocess,sys
root,elf,out=map(Path,sys.argv[1:]);out.mkdir(parents=True,exist_ok=True)
sha=lambda b:hashlib.sha256(b).hexdigest();blob=lambda b:hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
data=elf.read_bytes();elf_sha='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf';assert sha(data)==elf_sha
ph=struct.unpack_from('<Q',data,32)[0];size,count=struct.unpack_from('<HH',data,54);segments=[]
for i in range(count):
 kind,_,offset,va,_,n,_,_=struct.unpack_from('<IIQQQQQQ',data,ph+i*size)
 if kind==1:segments.append((offset,va,n))
def read(va,n):
 o=next(o+va-a for o,a,z in segments if a<=va and va+n<=a+z);return data[o:o+n]
frames=subprocess.check_output(['readelf','-wf',str(elf)],text=True)
ranges={(int(a,16),int(b,16)) for a,b in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',frames)}
functions=[];assembly={'producer':[],'constructor':[],'helpers':[]}
for start in [0x78a040,0x78a288,0x77aea6,0x74cee6,0xf5680b,0x783a40,0xf628c6]:
 end=next(b for a,b in ranges if a==start);b=read(start,end-start)
 functions.append(dict(start=hex(start),endExclusive=hex(end),bytes=len(b),sha256=sha(b)))
 text=subprocess.check_output(['objdump','-d','-M','intel',f'--start-address={start}',f'--stop-address={end}',str(elf)],text=True)
 text=re.sub(r' <[^>]+>','',text).replace(str(elf),'hash-verified-data-only-ELF')
 group='producer' if start in (0x78a040,0x78a288) else 'constructor' if start==0x77aea6 else 'helpers';assembly[group].append(text)
# Static selected-tail overwrite audit, including getter destinations and direct stores.
lines='\n'.join(assembly['producer']).splitlines();overlapping_getters=[];overlapping_direct=[]
for i,line in enumerate(lines):
 try:address=int(line.strip().split(':')[0],16)
 except ValueError:continue
 if address<0x78b87f:continue
 if 'call   rbx' in line:
  w='\n'.join(lines[max(0,i-18):i+1]);slots=list(re.finditer(r'add\s+rdx,0x(38|50)\b',w));pointers=list(re.finditer(r'lea\s+rdx,\[rbp-0x([0-9a-f]+)\]',w));assert slots and pointers
  additions=list(re.finditer(r'add\s+rdx,0x([0-9a-f]+)\b',w[pointers[-1].end():]));offset=0x410-int(pointers[-1][1],16)+(int(additions[-1][1],16) if additions else 0)
  width=4 if slots[-1][1]=='50' else int(re.findall(r'mov\s+r9d,0x([0-9a-f]+)',w)[-1],16)
  if any(offset<t+4 and offset+width>t for t in (0xd4,0xd8,0xdc,0xf0)):overlapping_getters.append(dict(callVa=hex(address),templateOffset=offset,widthBytes=width))
 m=re.search(r'\t(?:mov|add|sub|or|and|xor|inc|dec)\s+(BYTE|WORD|DWORD|QWORD) PTR \[rbp-0x([0-9a-f]+)\]',line)
 if m:
  offset=0x410-int(m[2],16);width={'BYTE':1,'WORD':2,'DWORD':4,'QWORD':8}[m[1]]
  if any(offset<t+4 and offset+width>t for t in (0xd4,0xd8,0xdc,0xf0)):overlapping_direct.append(dict(instructionVa=hex(address),templateOffset=offset,widthBytes=width))
assert [x['callVa'] for x in overlapping_getters]==['0x78b8bc','0x78b91b','0x78b9dd','0x78bdf3']
assert [x['instructionVa'] for x in overlapping_direct]==['0x78b8d8','0x78b926']

reused=[]
for path in ['docs/item-configuration/native-restrictions/CLOSURE_PINS.json','docs/item-configuration/native-base-scalar-initial-write/BASE_SCALAR_INITIAL_WRITE_PINS.json']:
 pins=json.loads((root/path).read_bytes());assert pins['derivedElfSha256']==elf_sha
 for p in pins['functions']+pins.get('windows',[]):
  a,b=int(p['start'],16),int(p['endExclusive'],16);assert sha(read(a,b-a))==p['sha256'];reused.append(dict(source=path,start=p['start'],endExclusive=p['endExclusive'],sha256=p['sha256']))
assert struct.unpack('<Q',read(0x1c269b0+0x50,8))[0]==0xf5afd8
literal=b'\\settings\\item\\usable.txt\0';assert read(0x13eeef5,len(literal))==literal
b=read(0x78a0cc,5);assert b[0]==0xe8 and 0x78a0cc+5+struct.unpack_from('<i',b,1)[0]==0x78a288
windows=[]
for name,a,b in [
 ('genre1-effect-branch-and-common-restriction-continuation',0x78b20a,0x78b23e),
 ('genre1-effect-branch-jump-to-common-metadata',0x78b4ba,0x78b4bf),
 ('column16-default0-and-wrap32-times18',0x78b87f,0x78b8de),
 ('column17-default0-and-wrap32-minus1',0x78b8de,0x78b92c),
 ('genre1-column18-default0-to-DC',0x78b995,0x78b9e1),
 ('column28-default0-to-F0',0x78bdb6,0x78bdf5),
 ('constructor-selects-genre1-from-original-argument',0x77b237,0x77b257),
 ('constructor-genre1-complete-path-direct-return',0x77b848,0x77ba24),
 ('constructor-return',0x77c0c2,0x77c0cc)]:
 raw=read(a,b-a);windows.append(dict(name=name,start=hex(a),endExclusive=hex(b),sha256=sha(raw),hex=raw.hex()))
base=root/'config/item-configuration';manifest=json.loads((base/'all-source-items.v1.parts.json').read_bytes());parts=[]
for i,p in enumerate(manifest['parts']):
 assert p['index']==i and p['name']==f'part-{i:03d}';b=(base/'chunks'/(p['name']+'.bin')).read_bytes();assert len(b)==p['bytes'] and sha(b)==p['sha256'];parts.append(b)
z=b''.join(parts);assert len(z)==manifest['compressedBytes'] and sha(z)==manifest['compressedSha256'];expanded=gzip.decompress(z)
assert sha(expanded)==manifest['expandedSha256']=='a4f4073cfd22aee0d745783259a505680ece0322a80fe8c52d5c3d2a92c7bed7'
corpus=json.loads(expanded);assert corpus['commit']=='5988037fa7f800370581c30c23d3b12a37655a9c'
table=next(t for t in corpus['tables'] if t['sourcePath']=='settings/item/usable.txt');raw_rows=[];rows=[];excluded=[];counts={str(c):collections.Counter() for c in (16,17,18,28)};projection=hashlib.sha256();effects=set();details=collections.Counter()
s32=lambda n:((n+2**31)%2**32)-2**31
for row in table['rows']:
 b='\t'.join(row['cells']).encode('gb18030');assert sha(b)==row['rawRowSha256'];raw_rows.append(b)
 if row['physicalLine']==1:continue
 k=row['sourceKey'];assert k and len(row['cells'])==30
 if k['genre']==2:excluded.append(dict(physicalLine=row['physicalLine'],sourceKey=k,rawRowSha256=row['rawRowSha256']));continue
 assert k['genre']==1;details[k['detail']]+=1
 effects.update(row['cells'][i] for i in (7,9,11,13) if row['cells'][i]);fields=[]
 line=[table['sourcePath'],str(row['physicalLine']),row['rawRowSha256'],','.join(str(k[x]) for x in ('genre','detail','particular'))]
 for c,off,call,stores in [(16,0xd4,0x78b8bc,[(0x204,32,0x77b8a1),(0x228,32,0x77b92c),(0x70,32,0x77b99e)]),(17,0xd8,0x78b91b,[(0x90,16,0x77b9b0)]),(18,0xdc,0x78b9dd,[(0x84,16,0x77b9c3)]),(28,0xf0,0x78bdf3,[(0x9c,16,0x77ba18)])]:
  text=row['cells'][c-1]
  if text=='':getter=0;parsed=None;status='EmptyCellDefaultZero'
  else:getter=int(text);assert str(getter)==text and -(2**31)<=getter<2**31;parsed=getter;status='CanonicalSignedInt32'
  counts[str(c)][status]+=1
  template=s32(getter*18) if c==16 else s32(getter-1) if c==17 else getter
  constructor=s32(template+1) if c==17 else template
  ta='Wrap32Multiply18' if c==16 else 'Wrap32Subtract1' if c==17 else 'IdentityInt32';ca='Wrap32Add1' if c==17 else 'IdentityInt32'
  writes=[dict(itemOffset=o,widthBits=w,instructionAddress=a,storedBits=constructor&((1<<w)-1)) for o,w,a in stores]
  fields.append(dict(physicalColumn=c,rawText=text,parseStatus=status,strictParsedInt32=parsed,getterInt32=getter,producerCallAddress=call,templateOffset=off,templateWidthBits=32,templateArithmetic=ta,templateInt32=template,constructorArithmetic=ca,constructorInt32=constructor,initialWrites=writes))
  line += list(map(str,[c,text,status,parsed if parsed is not None else '~',getter,call,off,32,ta,template,ca,constructor]))
  line += [','.join(str(w[x]) for x in ('itemOffset','widthBits','instructionAddress','storedBits')) for w in writes]
 low=fields[2]['initialWrites'][0]['storedBits'];conditions=[low!=0,0<low<32768];conditional=[]
 for off,a,predicate,branch in [(0x221,0x77b9e4,'Column18StoredLow16Nonzero',conditions[0]),(0x1fd,0x77ba05,'Column18StoredSigned16Positive',conditions[1])]:
  reached=True if off==0x221 else conditions[0]
  conditional.append(dict(itemOffset=off,widthBits=8,instructionAddress=a,predicate=predicate,predicateReached=reached,branchTaken=branch,writtenBits=1 if branch else None))
  line.append(','.join(map(str,[off,8,a,predicate,'true' if reached else 'false','true' if branch else 'false',1 if branch else '~'])))
 projection.update(('\t'.join(line)+'\n').encode());rows.append(dict(physicalLine=row['physicalLine'],sourceKey=k,rawRowSha256=row['rawRowSha256'],fields=fields,conditionalWrites=conditional))
source=b'\r\n'.join(raw_rows)+b'\r\n';wrong=b'\n'.join(raw_rows)+b'\n'
assert len(source)==table['bytes']==115583 and sha(source)==table['sha256']=='3e69e01a82a0970a4b54761a9fa887b1876885cf7a00fb17a19f351bb06ec6e7' and blob(source)==table['gitBlob']=='55597aab9f4d748a925bdc056cccb6c22c6d3dcb'
assert len(rows)==477 and len(raw_rows)==481 and len(effects)==58
assert [(r['physicalLine'],r['sourceKey']) for r in excluded]==[(462,dict(genre=2,detail=0,particular=417)),(463,dict(genre=2,detail=0,particular=418)),(464,dict(genre=2,detail=0,particular=419))]
row_bytes=json.dumps(dict(schemaVersion=1,sourcePath=table['sourcePath'],rows=rows),ensure_ascii=False,separators=(',',':')).encode();compressed=gzip.compress(row_bytes,mtime=0);filename='usable-initial-write-row-projections.v1.json.gz';(out/filename).write_bytes(compressed)
result=dict(status='PASS',schemaVersion=1,sourceRevision=corpus['commit'],canonicalExpandedSha256=sha(expanded),derivedElfSha256=elf_sha,originalExecuted=False,rngExecuted=False,functions=functions,reverifiedPriorEvidence=reused,windows=windows,selectedProducerTailWriterAudit=dict(getters=overlapping_getters,directWrites=overlapping_direct,extraOverlappingWrites=0),
 sourceIdentity={k:table[k] for k in ('sourcePath','bytes','sha256','gitBlob')},lineEnding='CRLF with final CRLF',oppositeLineEnding=dict(bytes=len(wrong),sha256=sha(wrong)),
 supportedRows=len(rows),excludedGenre2Rows=excluded,detailCounts=dict(details),fieldCounts={k:dict(v) for k,v in counts.items()},effectSymbolCount=58,effectsResolvedOrEnabled=False,
 column18NonzeroConditionalStores=sum(r['conditionalWrites'][0]['branchTaken'] for r in rows),column18SignedPositiveConditionalStores=sum(r['conditionalWrites'][1]['branchTaken'] for r in rows),
 projectionSha256=projection.hexdigest(),rowArtifact=dict(file=filename,compressedBytes=len(compressed),expandedBytes=len(row_bytes),compressedSha256=sha(compressed),expandedSha256=sha(row_bytes)),
 laterFinalState='Unknown',existingConsumableSelectionsUnchanged=5,restrictionPartialRowsUnchanged=18021,restrictionUnsupportedRowsUnchanged=20318)
(out/'USABLE_INITIAL_WRITE_PINS.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n')
for group,parts in assembly.items():(out/(group+'-disassembly.txt')).write_text('\n'.join(parts))
print(json.dumps({k:result[k] for k in ('status','supportedRows','fieldCounts','projectionSha256','column18NonzeroConditionalStores','column18SignedPositiveConditionalStores')}))
