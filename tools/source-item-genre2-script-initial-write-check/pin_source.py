#!/usr/bin/env python3
"""Read cached source + data-only ELF; rederive bytes/bits without native or Lua execution.
Usage: pin_source.py REPO_ROOT DATA_ONLY_ELF OUTPUT_DIRECTORY
"""
from pathlib import Path
import collections, gzip, hashlib, json, re, struct, subprocess, sys
root, elf, out = map(Path, sys.argv[1:]); out.mkdir(parents=True, exist_ok=True)
sha = lambda b: hashlib.sha256(b).hexdigest()
blob = lambda b: hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
data = elf.read_bytes(); elf_sha = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
assert sha(data) == elf_sha
ph = struct.unpack_from('<Q', data, 32)[0]; size, count = struct.unpack_from('<HH', data, 54); segments = []
for i in range(count):
    kind, _, offset, va, _, n, _, _ = struct.unpack_from('<IIQQQQQQ', data, ph+i*size)
    if kind == 1: segments.append((offset, va, n))
def read(va,n):
    offset = next(o+va-a for o,a,z in segments if a <= va and va+n <= a+z)
    return data[offset:offset+n]
frames = subprocess.check_output(['readelf','-wf',str(elf)], text=True)
ranges = {(int(a,16),int(b,16)) for a,b in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',frames)}
functions=[]; assembly={'producer':[], 'constructor':[], 'helpers':[]}
for a in [0x78a040,0x78a288,0x77aea6,0xf5680b,0xf5add4,0xf5b6f0,0x74cfd6,0x4bab46,0x78c5c2,0x792988]:
    b=next(end for start,end in ranges if start==a)
    functions.append(dict(start=hex(a),endExclusive=hex(b),bytes=b-a,sha256=sha(read(a,b-a))))
    text=subprocess.check_output(['objdump','-d','-M','intel',f'--start-address={a}',f'--stop-address={b}',str(elf)],text=True)
    text=re.sub(r' <[^>]+>','',text).replace(str(elf),'hash-verified-data-only-ELF')
    group='producer' if a in (0x78a040,0x78a288) else 'constructor' if a==0x77aea6 else 'helpers'
    assembly[group].append(text)
assert struct.unpack('<Q',read(0x1c269b0+0x38,8))[0] == 0xf5add4
assert read(0x13ef177,1)==b'\0'
relocs=subprocess.check_output(['readelf','-rW',str(elf)],text=True)
relocation_lines=[line for line in relocs.splitlines() if '_ZTV8KTabFile' in line or ' memcpy@' in line or ' strncpy@' in line]
assert len(relocation_lines)==3
assert read(0x44b008,2)==b'\xff\x25' and 0x44b008+6+struct.unpack('<i',read(0x44b00a,4))[0]==0x1e8e6a8
assert read(0x44bfc8,2)==b'\xff\x25' and 0x44bfc8+6+struct.unpack('<i',read(0x44bfca,4))[0]==0x1e8ee88
windows=[]
for name,a,b in [('column24_getter_capacity80_default_empty',0x78bc40,0x78bc84),
 ('constructor_selected_template_copy_0x114',0x77aed9,0x77af23),
 ('constructor_conditional_initial_574',0x77b1f9,0x77b237),
 ('constructor_original_genre2_branch',0x77b237,0x77b257),
 ('getter_empty_source_and_copy_limits',0xf5b774,0xf5b7f3),
 ('getter_default_fallback_and_forced_null',0xf5ae23,0xf5ae5b),
 ('memcpy_plt',0x44bfc8,0x44bfd8),('strncpy_plt',0x44b008,0x44b018)]:
    raw=read(a,b-a); windows.append(dict(name=name,start=hex(a),endExclusive=hex(b),sha256=sha(raw),hex=raw.hex()))
# Reverify previous complete constructor/loader/helper evidence, not a new claim of later state preservation.
reused=[]
for path in ['docs/item-configuration/native-restrictions/CLOSURE_PINS.json',
             'docs/item-configuration/native-base-scalar-initial-write/BASE_SCALAR_INITIAL_WRITE_PINS.json']:
    pins=json.loads((root/path).read_bytes()); assert pins['derivedElfSha256']==elf_sha
    for p in pins['functions']+pins.get('windows',[]):
        a,b=int(p['start'],16),int(p['endExclusive'],16); assert sha(read(a,b-a))==p['sha256']
        reused.append(dict(source=path,start=p['start'],endExclusive=p['endExclusive'],sha256=p['sha256']))
# Exact producer destination audit after column24: only its getter overlaps template [+58,+A8).
lines='\n'.join(assembly['producer']).splitlines(); getters=[]; direct=[]
for i,line in enumerate(lines):
    try: address=int(line.strip().split(':')[0],16)
    except ValueError: continue
    if not 0x78bc40<=address<0x78bfa7: continue
    if 'call   rbx' in line:
        w='\n'.join(lines[max(0,i-18):i+1]); slots=list(re.finditer(r'add\s+rdx,0x(38|50)\b',w)); pointers=list(re.finditer(r'lea\s+rdx,\[rbp-0x([0-9a-f]+)\]',w)); assert slots and pointers
        additions=list(re.finditer(r'add\s+rdx,0x([0-9a-f]+)\b',w[pointers[-1].end():]))
        offset=0x410-int(pointers[-1][1],16)+(int(additions[-1][1],16) if additions else 0)
        width=4 if slots[-1][1]=='50' else int(re.findall(r'mov\s+r9d,0x([0-9a-f]+)',w)[-1],16)
        getters.append(dict(callVa=hex(address),templateRelativeOffset=offset,capacityBytes=width,overlap=offset<0xa8 and offset+width>0x58))
    m=re.search(r'\t(?:mov|add|sub|or|and|xor|inc|dec)\s+(BYTE|WORD|DWORD|QWORD) PTR \[rbp-0x([0-9a-f]+)\]',line)
    if m:
        offset=0x410-int(m[2],16); width={'BYTE':1,'WORD':2,'DWORD':4,'QWORD':8}[m[1]]
        if offset<0xa8 and offset+width>0x58: direct.append(hex(address))
assert [x['callVa'] for x in getters if x['overlap']]==['0x78bc82'] and not direct
constructor_local_writes=[]
for line in '\n'.join(assembly['constructor']).splitlines():
    try: address=int(line.strip().split(':')[0],16)
    except ValueError: continue
    if not 0x77af23<=address<0x77b237:continue
    m=re.search(r'\t(?:mov|add|sub|or|and|xor|inc|dec)\s+(BYTE|WORD|DWORD|QWORD) PTR \[rbp-0x([0-9a-f]+)\]',line)
    if m:
        offset=0x140-int(m[2],16);width={'BYTE':1,'WORD':2,'DWORD':4,'QWORD':8}[m[1]]
        if offset<0xa8 and offset+width>0x58:constructor_local_writes.append(hex(address))
assert not constructor_local_writes

base=root/'config/item-configuration'; manifest=json.loads((base/'all-source-items.v1.parts.json').read_bytes());parts=[]
for i,p in enumerate(manifest['parts']):
    raw=(base/'chunks'/(p['name']+'.bin')).read_bytes()
    assert p['index']==i and p['name']==f'part-{i:03d}' and len(raw)==p['bytes'] and sha(raw)==p['sha256'];parts.append(raw)
compressed=b''.join(parts);assert len(compressed)==manifest['compressedBytes'] and sha(compressed)==manifest['compressedSha256']
expanded=gzip.decompress(compressed);assert sha(expanded)==manifest['expandedSha256']=='a4f4073cfd22aee0d745783259a505680ece0322a80fe8c52d5c3d2a92c7bed7'
corpus=json.loads(expanded); assert corpus['commit']=='5988037fa7f800370581c30c23d3b12a37655a9c'
owner=(root/'server-business/Online/SourceItems/SourceNativeItemTemplateKeyConfiguration.cs').read_text()
table_pins=re.findall(r'new\("(settings/item/[^"\n]+)", (\d+), "([a-f0-9]{64})", "([a-f0-9]{40})", (\d+), (\d+), (\d+), (\d+), "(CRLF|LF)", true\)',owner)
assert len(table_pins)==29
def field(text):
    raw=text.encode('gb18030'); assert not any(c in raw for c in (0,9,10,13))
    payload=raw[:79]; folded=bytes(c+32 if 65<=c<=90 else 92 if c==47 else c for c in payload)
    state=0
    for i,c in enumerate(folded,1):
        state=(state+i*(c if c<128 else c-256))&0xffffffff
        if state>=0x8000000b:state-=0x8000000b
        state=(-17*state)&0xffffffff
    bits=state^0x12345678 if payload else 0
    return dict(rawBytesHex=raw.hex(),rawByteCount=len(raw),getterResult=1 if raw else -1,emptyDefaultFallback=not raw,
        rawCopyBytesBeforeForcedNull=min(len(raw),80),forcedNullByteOffset=79 if not raw or len(raw)>=80 else len(raw),
        wasTruncated=len(raw)>=80,templatePayloadBytesHex=payload.hex(),templateCStringBytesHex=(payload+b'\0').hex(),
        hashInputBytesHex=folded.hex(),branch='NonemptyTemplateHashCall' if payload else 'EmptyTemplateDirectZero',initialStoredBits=bits)
rows=[];tables=[];excluded=collections.Counter();maxbytes=0;projection=hashlib.sha256()
for path,size,digest,git,order,physical,declared,unsupported,newline in table_pins:
    table=next(t for t in corpus['tables'] if t['sourcePath']==path)
    assert table['encoding']=='gb18030' and table['sha256']==digest and table['gitBlob']==git
    source_rows=[];declared_count=unsupported_count=genre2_count=canonical_count=nonempty_count=0
    for r in table['rows']:
        raw='\t'.join(r['cells']).encode('gb18030');assert sha(raw)==r['rawRowSha256'];source_rows.append(raw)
        if r['physicalLine']==1:continue
        k=r['cells'][1:4]
        valid=len(k)==3 and all(re.fullmatch('0|[1-9][0-9]*',x) and int(x)<2**31 for x in k)
        if not valid:unsupported_count+=1;excluded['unsupported']+=1;continue
        declared_count+=1
        if k[0]!='2':excluded['genre'+k[0]]+=1;continue
        f=field(r['cells'][23]);genre2_count+=1;canonical_count+=r['sourceKey'] is not None;nonempty_count+=bool(r['cells'][23]);maxbytes=max(maxbytes,f['rawByteCount'])
        record=dict(sourcePath=path,physicalLine=r['physicalLine'],rawRowSha256=r['rawRowSha256'],parsedKey=','.join(k),canonical=r['sourceKey'] is not None,authoredText=r['cells'][23],**f)
        rows.append(record)
        line=[path,str(r['physicalLine']),r['rawRowSha256'],','.join(k),'true' if r['sourceKey'] else 'false',r['cells'][23]]
        line += ['true' if x is True else 'false' if x is False else str(x) for x in f.values()]
        projection.update(('\t'.join(line)+'\n').encode())
    sep=b'\n' if newline=='LF' else b'\r\n';source=sep.join(source_rows)+sep;wrong=(b'\r\n' if newline=='LF' else b'\n').join(source_rows)+(b'\r\n' if newline=='LF' else b'\n')
    assert len(source)==int(size)==table['bytes'] and sha(source)==digest and blob(source)==git
    assert len(source_rows)==int(physical) and declared_count==int(declared) and unsupported_count==int(unsupported)
    tables.append(dict(sourcePath=path,bytes=len(source),sha256=digest,gitBlob=git,initializerOrder=int(order),physicalRows=len(source_rows),lineEnding=newline,finalLineEnding=True,
        oppositeLineEndingSha256=sha(wrong),genre2Rows=genre2_count,canonicalRows=canonical_count,nativeOnlyRows=genre2_count-canonical_count,nonemptyRows=nonempty_count))
assert len(rows)==11275 and sum(r['canonical'] for r in rows)==11239 and sum(bool(r['authoredText']) for r in rows)==8320 and maxbytes==76
assert excluded==dict(genre0=18464,genre1=477,unsupported=127)
def duplicates(key):
    groups=collections.defaultdict(list)
    for i,r in enumerate(rows):groups[key(r)].append(i)
    return [(k,v) for k,v in groups.items() if len(v)>1]
raw_groups=duplicates(lambda r:r['authoredText']);template_groups=duplicates(lambda r:r['templatePayloadBytesHex']);hash_groups=duplicates(lambda r:format(r['initialStoredBits'],'08x'))
collisions=lambda groups,key:[dict(identity=k,rowIndices=v) for k,v in groups if len({key(rows[i]) for i in v})>1]
group_counts=dict(rawTextDuplicateGroups=len(raw_groups),templatePayloadDuplicateGroups=len(template_groups),initialHashDuplicateGroups=len(hash_groups))
collision_groups=dict(truncation=collisions(template_groups,lambda r:r['rawBytesHex']),byteFoldAliases=collisions(duplicates(lambda r:r['hashInputBytesHex']),lambda r:r['templatePayloadBytesHex']),
    hash=collisions(hash_groups,lambda r:r['branch']+':'+r['hashInputBytesHex']))
assert all(not v for v in collision_groups.values())
fixtures=['','A','a','/','\\','aa','cr','中文','A'*78+'中','A'*79,'A'*80,'A'*79+'X','A'*79+'Y',bytes.fromhex('8141').decode('gb18030')]
vectors=[dict(authoredText=s,**field(s)) for s in fixtures]
assert field('aa')['initialStoredBits']==field('cr')['initialStoredBits']
result=dict(schemaVersion=1,status='PASS',sourceRevision=corpus['commit'],canonicalExpandedSha256=sha(expanded),derivedElfSha256=elf_sha,originalExecuted=False,luaExecuted=False,
    functions=functions,windows=windows,vtableStringGetter=dict(addressPoint='0x1c269b0',slot='0x38',target='0xf5add4'),relocations=relocation_lines,
    reverifiedPriorEvidence=reused,producerTailGetterDestinations=getters,producerTailOverlappingDirectWrites=direct,constructorBeforeHashOverlappingLocalWrites=constructor_local_writes,tables=tables,
    rows=len(rows),canonicalRows=11239,nativeOnlyRows=36,nonemptyRows=8320,emptyRows=2955,nonemptyDistinctAuthoredTexts=len({r['authoredText'] for r in rows if r['authoredText']}),
    maxSourceBytes=maxbytes,truncatedRows=0,excludedCounts=dict(excluded),groupCounts=group_counts,collisionGroups=collision_groups,projectionSha256=projection.hexdigest(),fixtures=vectors,
    laterFinalState='Unknown',scriptFileExistence='Unknown',scriptRegistrationOrExecution='Unknown',nativeDuplicateOutcome='Unknown',runtimeEnabled=False)
(out/'GENRE2_SCRIPT_INITIAL_WRITE_PINS.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n')
for group,texts in assembly.items():(out/(group+'-disassembly.txt')).write_text('\n'.join(texts))
print(json.dumps({k:result[k] for k in ['status','rows','canonicalRows','nativeOnlyRows','nonemptyRows','emptyRows','groupCounts','collisionGroups','projectionSha256']}))
