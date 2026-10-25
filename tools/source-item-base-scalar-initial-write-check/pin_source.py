#!/usr/bin/env python3
"""Pure source/static ELF audit. Usage: pin_source.py REPO_ROOT DATA_ONLY_ELF OUTPUT_DIR. Never executes ELF."""
from pathlib import Path
import collections,gzip,hashlib,json,re,struct,subprocess,sys
root,elf,out=map(Path,sys.argv[1:]);out.mkdir(parents=True,exist_ok=True)
sha=lambda b:hashlib.sha256(b).hexdigest()
blob=lambda b:hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
data=elf.read_bytes();elf_sha='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf';assert sha(data)==elf_sha
ph=struct.unpack_from('<Q',data,32)[0];size,count=struct.unpack_from('<HH',data,54);segments=[]
for i in range(count):
 kind,_,offset,va,_,n,_,_=struct.unpack_from('<IIQQQQQQ',data,ph+i*size)
 if kind==1:segments.append((offset,va,n))
def read(va,n):
 o=next(o+va-a for o,a,z in segments if a<=va and va+n<=a+z);return data[o:o+n]
frames=subprocess.check_output(['readelf','-wf',str(elf)],text=True)
ranges={(int(a,16),int(b,16)) for a,b in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',frames)}
functions=[]
starts=[0x78a040,0x78a288,0x77aea6,0x74cfd6,0x4b306a,0x74ad5a,0x74d12c,0x74cf32,0x74cf68,0x74cf9e,0x78c678,0xf64d1c,0xf5add4]
disassembly={'producer':[],'constructor':[],'initial-write-helpers':[]}
for start in starts:
 end=next(b for a,b in ranges if a==start);raw=read(start,end-start)
 functions.append(dict(start=hex(start),endExclusive=hex(end),bytes=len(raw),sha256=sha(raw)))
 text=subprocess.check_output(['objdump','-d','-M','intel',f'--start-address={start}',f'--stop-address={end}',str(elf)],text=True)
 text=re.sub(r' <[^>]+>','',text).replace(str(elf),'hash-verified-data-only-ELF')
 group='producer' if start in (0x78a040,0x78a288) else 'constructor' if start==0x77aea6 else 'initial-write-helpers'
 disassembly[group].append(text)
# Exhaustive fixed output destinations of the 81 virtual getter calls in this complete loader.
# This is a static address/width audit, not parser or original function execution.
producer_lines='\n'.join(disassembly['producer']).splitlines();getter_writes=[];direct_writes=[]
for i,line in enumerate(producer_lines):
 if 'call   rbx' in line:
  w='\n'.join(producer_lines[max(0,i-18):i+1])
  slots=list(re.finditer(r'add\s+rdx,0x(38|50)\b',w));pointers=list(re.finditer(r'lea\s+rdx,\[rbp-0x([0-9a-f]+)\]',w))
  assert slots and pointers
  additions=list(re.finditer(r'add\s+rdx,0x([0-9a-f]+)\b',w[pointers[-1].end():]))
  offset=0x410-int(pointers[-1][1],16)+(int(additions[-1][1],16) if additions else 0)
  width=4 if slots[-1][1]=='50' else int(re.findall(r'mov\s+r9d,0x([0-9a-f]+)',w)[-1],16)
  address=int(line.strip().split(':')[0],16)
  getter_writes.append(dict(callVa=hex(address),destinationRelativeToTemplate=offset,maximumWriteBytes=width,slot='0x'+slots[-1][1]))
 m=re.search(r'\t(?:mov|add|sub|or|and|xor|inc|dec)\s+(BYTE|WORD|DWORD|QWORD) PTR \[rbp-0x([0-9a-f]+)\]',line)
 if m:
  offset=0x410-int(m[2],16);width={'BYTE':1,'WORD':2,'DWORD':4,'QWORD':8}[m[1]]
  if 0<=offset<0x114:direct_writes.append(dict(instructionVa='0x'+line.strip().split(':')[0],templateOffset=offset,widthBytes=width))
assert len(getter_writes)==81
assert [w['callVa'] for w in getter_writes if w['destinationRelativeToTemplate']<0xb0 and w['destinationRelativeToTemplate']+w['maximumWriteBytes']>0xa8]==['0x78a4bc','0x78a4fb']
assert not [w for w in direct_writes if w['templateOffset']<0xb0 and w['templateOffset']+w['widthBytes']>0xa8]

closure=json.loads((root/'docs/item-configuration/native-restrictions/CLOSURE_PINS.json').read_bytes());assert closure['derivedElfSha256']==elf_sha
reused=[]
for pin in closure['functions']:
 start,end=int(pin['start'],16),int(pin['endExclusive'],16);assert sha(read(start,end-start))==pin['sha256'];reused.append(pin)
assert struct.unpack('<Q',read(0x1c269b0+0x50,8))[0]==0xf5afd8
assert struct.unpack('<Q',read(0x1c269b0+0x38,8))[0]==0xf5add4
calls=json.loads((root/'docs/source-monster-drop-item-reference/native-initializer/evidence.json').read_bytes())['calls'];assert len(calls)==30
for c in calls:
 literal=(c['literal']+'\0').encode();assert read(int(c['literalVa'],16),len(literal))==literal and sha(literal)==c['literalBytesIncludingNulSha256']
 va=int(c['callVa'],16);b=read(va,5);assert b[0]==0xe8 and va+5+struct.unpack_from('<i',b,1)[0]==int(c['loaderVa'],16)
windows=[]
for name,start,end in [
 ('column5-default-zero-to-template-AC',0x78a47f,0x78a4be),
 ('column6-default-zero-to-template-A8',0x78a4be,0x78a4fd),
 ('later-A8-read-other-field-write-not-overwrite',0x78bf30,0x78bf56),
 ('template-map-staging-copy',0x78c03e,0x78c090),
 ('constructor-template-114-byte-local-copy',0x77aef7,0x77af23),
 ('constructor-source-derived-initial-write-4CC-16-bits',0x77afdd,0x77aff3),
 ('constructor-source-derived-initial-write-4D0-32-bits',0x77b022,0x77b035),
 ('prior-item-reset-zero-writes-not-source-derived',0x74ae57,0x74ae72)]:
 raw=read(start,end-start);windows.append(dict(name=name,start=hex(start),endExclusive=hex(end),sha256=sha(raw),hex=raw.hex()))
base=root/'config/item-configuration';manifest=json.loads((base/'all-source-items.v1.parts.json').read_bytes());parts=[]
for i,p in enumerate(manifest['parts']):
 assert p['index']==i and p['name']==f'part-{i:03d}';b=(base/'chunks'/(p['name']+'.bin')).read_bytes();assert len(b)==p['bytes'] and sha(b)==p['sha256'];parts.append(b)
z=b''.join(parts);assert len(z)==manifest['compressedBytes'] and sha(z)==manifest['compressedSha256']
raw=gzip.decompress(z);assert sha(raw)==manifest['expandedSha256']=='a4f4073cfd22aee0d745783259a505680ece0322a80fe8c52d5c3d2a92c7bed7'
corpus=json.loads(raw);assert corpus['commit']=='5988037fa7f800370581c30c23d3b12a37655a9c'
pins=json.loads((root/'docs/source-monster-drop-item-reference/native-template-keys/source-audit.json').read_bytes())['tables'];assert len(pins)==29
results=[];total=collections.Counter();combined=hashlib.sha256();values={5:[],6:[]}
def tup(k):return ','.join(str(k[x]) for x in ('genre','detail','particular')) if k else '~'
for pin in pins:
 table=next(t for t in corpus['tables'] if t['sourcePath']==pin['sourcePath']);path=pin['sourcePath'];counts=collections.Counter();table_hash=hashlib.sha256();byte_rows=[]
 call=next(c for c in calls if c['path']==path);assert call['order']==pin['initializerOrder'] and call['loaderVa']=='0x78a288'
 for k in ('bytes','sha256','gitBlob'):assert pin[k]==table[k]
 assert pin['lineEnding']==('LF' if path=='settings/item/left_pearl.txt' else 'CRLF') and pin['finalLineEnding']
 for row in table['rows']:
  b='\t'.join(row['cells']).encode('gb18030');assert sha(b)==row['rawRowSha256'];byte_rows.append(b)
  if row['physicalLine']==1:continue
  cells=row['cells'];declared=len(cells)>=4 and all(re.fullmatch('[0-9]+',s) and int(s)<=2147483647 for s in cells[1:4])
  prefix=[path,str(row['physicalLine']),row['rawRowSha256'],tup(row['sourceKey'])]
  if not declared:
   counts['unsupportedKeyRows']+=1;record=prefix+['UnsupportedKeyDeclaration']
  else:
   counts['initialWriteRows']+=1;counts['canonicalRows' if row['sourceKey'] else 'nativeOnlyRows']+=1
   key=list(map(int,cells[1:4]));record=prefix+['InitialWriteEvidence',','.join(map(str,key)),','.join(map(str,(key[0]&255,key[1]&255,key[2]&65535)))]
   for col,offset,item,width in [(5,172,1228,16),(6,168,1232,32)]:
    text=cells[col-1]
    if text=='':status='EmptyCellDefaultZero';strict='~';v=0;counts[f'column{col}Blank']+=1
    else:
     v=int(text);assert str(v)==text and -(2**31)<=v<2**31;status='CanonicalSignedInt32';strict=str(v);counts[f'column{col}Parsed']+=1
    values[col].append(v);record += [str(col),text,status,strict,str(v),str(v),str(offset),'32',str(item),str(width),str(v&((1<<width)-1))]
  line=('\t'.join(record)+'\n').encode();table_hash.update(line);combined.update(line)
 nl=b'\n' if pin['lineEnding']=='LF' else b'\r\n';source=nl.join(byte_rows)+nl
 assert len(source)==pin['bytes'] and sha(source)==pin['sha256'] and blob(source)==pin['gitBlob']
 assert counts['initialWriteRows']==pin['supportedRows'] and counts['unsupportedKeyRows']==pin['unsupportedRows']
 total.update(counts);wrong_nl=b'\r\n' if nl==b'\n' else b'\n';wrong=wrong_nl.join(byte_rows)+wrong_nl
 results.append(dict(**pin,projectionSha256=table_hash.hexdigest(),counts=dict(counts),oppositeLineEndingBytes=len(wrong),oppositeLineEndingSha256=sha(wrong)))
assert total['initialWriteRows']==30216 and total['canonicalRows']==30132 and total['nativeOnlyRows']==84 and total['unsupportedKeyRows']==127
assert total['column5Blank']==837 and total['column6Blank']==13764
result=dict(schemaVersion=1,status='PASS',sourceRevision=corpus['commit'],canonicalExpandedSha256=sha(raw),derivedElfSha256=elf_sha,
 authority='initial_source_derived_writes_only_not_first_reset_stores_or_final_native_values',laterFamilyHelperPreservation='Unknown',originalExecuted=False,rngExecuted=False,
 functions=functions,reverifiedExistingClosure=reused,windows=windows,loaderStaticWriterAudit=dict(getterOutputWrites=getter_writes,directTemplateWrites=direct_writes,scalarOverlappingGetterCalls=["0x78a4bc","0x78a4fb"],scalarOverlappingLaterWrites=0),commonInitializerCalls=[c for c in calls if c['loaderVa']=='0x78a288'],
 tables=results,counts=dict(total),projectionSha256=combined.hexdigest(),fieldRanges={str(k):dict(min=min(v),max=max(v)) for k,v in values.items()},
 column6AboveSignedInt16=sum(v>32767 for v in values[6]),canonicalDescriptors=38339,restrictionPartialRowsUnchanged=18021,restrictionUnsupportedRowsUnchanged=20318)
(out/'BASE_SCALAR_INITIAL_WRITE_PINS.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n')
for k,v in disassembly.items():(out/(k+'-disassembly.txt')).write_text('\n'.join(v))
print(json.dumps({k:result[k] for k in ('status','counts','projectionSha256','fieldRanges','column6AboveSignedInt16')}))
