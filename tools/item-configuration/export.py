"""Generic configuration export only. Never execute source scripts or enable capabilities."""
import argparse,base64,gzip,hashlib,json,pathlib,re
p=argparse.ArgumentParser();p.add_argument('inventory');p.add_argument('source_directory');p.add_argument('output');a=p.parse_args();inventory=json.loads(pathlib.Path(a.inventory).read_text());root=pathlib.Path(a.source_directory);output=pathlib.Path(a.output)
if output.exists():raise ValueError('output_must_be_new')
def sha(b):return hashlib.sha256(b).hexdigest()
def blob(b):return hashlib.sha1(f'blob {len(b)}\0'.encode()+b).hexdigest()
def numeric(s):return int(s) if re.fullmatch(r'[0-9]+',s) and int(s)<=2147483647 else None
presentation={'smallIcon':'在界面上显示的小图','largeIcon':'在界面上显示的大图','equipmentDisplay':'装备在身上的时候，使用的显示类型名字','dropDisplay':'丢落在地面的时候，使用哪一个物件资源','script':'脚本文件'}
tables=[];typed=0;source_rows=0;decoded_count=0;opaque_count=0;missing=[];counts=[]
for e in inventory['entries']:
 path=e['path'];f=root/path;entry=dict(sourcePath=path,gitBlob=e['gitBlob'],bytes=e['bytes'])
 if not f.exists():
  missing.append(path);entry.update(status='unsupported-source-bytes-unavailable',reason='connector-transcoding-loss-raw-blob-endpoint-rejected-non-UTF8',sha256=None,encoding=None,columns=[],rows=[],opaqueBase64=None);tables.append(entry);continue
 b=f.read_bytes();assert len(b)==e['bytes'] and blob(b)==e['gitBlob'],path
 text=None;encoding=None
 for enc in ['gb18030','utf-8-sig']:
  try:
   candidate=b.decode(enc,errors='strict')
   if candidate.encode(enc)==b:text=candidate;encoding=enc;break
  except UnicodeError:pass
 entry.update(sha256=sha(b),encoding=encoding)
 if text is None:
  opaque_count+=1;entry.update(status='unsupported-text-encoding-bytes-retained',columns=[],rows=[],opaqueBase64=base64.b64encode(b).decode());tables.append(entry);continue
 decoded_count+=1
 # Physical LF lines only, retaining an optional preceding CR as line-ending metadata.
 rawlines=b.split(b'\n');rawlines=rawlines[:-1] if rawlines[-1]==b'' else rawlines
 rawlines=[line[:-1] if line.endswith(b'\r') else line for line in rawlines]
 lines=[line.decode(encoding) for line in rawlines]
 columns=lines[0].split('\t') if lines and '\t' in lines[0] else []
 item_schema=all(k in columns for k in ['大类型','副类型','详细类别'])
 indexes=[columns.index(k) for k in ['大类型','副类型','详细类别']] if item_schema else None
 entry.update(status='raw-configuration-imported-no-capabilities',format='tab-separated-physical-lines' if columns else 'raw-physical-lines',columns=columns,opaqueBase64=None)
 rows=[];numeric_count=0
 for i,(line,rawline) in enumerate(zip(lines,rawlines),1):
  cells=line.split('\t');key=None
  if i>1 and indexes and len(cells)==len(columns):
   vals=[numeric(cells[j]) for j in indexes]
   if all(v is not None for v in vals):key=dict(genre=vals[0],detail=vals[1],particular=vals[2]);typed+=1;numeric_count+=1
  def cell(header):
   j=columns.index(header) if header in columns else -1
   return cells[j] if i>1 and j>=0 and j<len(cells) and cells[j] else None
  links={kind:dict(raw=cell(header),resolvedClientAsset=None) for kind,header in presentation.items()} if key else None
  rows.append(dict(physicalLine=i,rawRowSha256=sha(rawline),cells=cells,sourceKey=key,presentation=links))
 source_rows+=len(rows);entry['rows']=rows;tables.append(entry);counts.append(dict(sourcePath=path,physicalRows=len(rows),numericDescriptorRows=numeric_count))
result=dict(schemaVersion=1,authority='full-item-source-configuration-not-capability',repository=inventory['repository'],commit=inventory['commit'],scope='settings/item recursive pinned inventory',runtimeAdmissionChanged=False,issuancePlanChanged=False,unknownPolicy='null-or-explicit-unsupported-never-default-stats-or-client-assets',coverage=dict(inventoriedFiles=len(tables),exactByteFiles=decoded_count+opaque_count,decodedFiles=decoded_count,opaqueByteFiles=opaque_count,unavailableFiles=len(missing),physicalRowsIncludingHeaders=source_rows,numericDescriptorRows=typed,missingSources=missing),tables=tables)
raw=json.dumps(result,ensure_ascii=False,separators=(',',':')).encode();assert len(raw)<=128*1024*1024
encoded=bytearray(gzip.compress(raw,compresslevel=9,mtime=0));encoded[9]=255;assert len(encoded)<=8*1024*1024;output.mkdir(parents=True);(output/'chunks').mkdir();parts=[]
for i,start in enumerate(range(0,len(encoded),200*1024)):
 chunk=encoded[start:start+200*1024];name=f'part-{i:03}';(output/'chunks'/(name+'.bin')).write_bytes(chunk);parts.append(dict(index=i,name=name,bytes=len(chunk),sha256=sha(chunk)))
manifest=dict(schemaVersion=1,compressedBytes=len(encoded),compressedSha256=sha(encoded),expandedBytes=len(raw),expandedSha256=sha(raw),parts=parts)
(output/'all-source-items.v1.parts.json').write_text(json.dumps(manifest,separators=(',',':')))

print(json.dumps(dict(status=('CONFIGURATION_EXPORT_WITH_EXPLICIT_SOURCE_GAPS' if missing else 'CONFIGURATION_EXACT_BYTES_COMPLETE_WITH_OPAQUE_SOURCES' if opaque_count else 'CONFIGURATION_EXACT_BYTES_AND_TEXT_COMPLETE'),coverage=result['coverage'],rawSha256=sha(raw),rawBytes=len(raw),gzipSha256=sha(encoded),gzipBytes=len(encoded),perTable=counts,runtimeAdmissionChanged=False,issuancePlanChanged=False),ensure_ascii=False,indent=2))
