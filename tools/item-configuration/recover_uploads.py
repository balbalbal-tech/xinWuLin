"""Recover two pinned original files into the authenticated canonical base.
Usage: recover_uploads.py BASE_CHECKOUT WITNESS_DIRECTORY NEW_OUTPUT_DIRECTORY
The base must be the original e1dcc2d2 or identical 21b59d2 configuration.
"""
import argparse,gzip,hashlib,json,pathlib,subprocess,sys,tempfile
BASE_MANIFEST_SHA256='5f1e3fb9bf13e0c2d0944a7e3c6859f5618708427e49a271049440faf24395bc'
BASE_RAW_SHA256='5950adb79031913c3a4fd70549aafb96dc6f9b5ee1b76decf1d6ccc02d8d6717'
EXPECTED={'settings/item/item_use_add.ini':('13ba90c9293e558b479e60d8c154fea362b8042d',1673),'settings/item/pet_summon.txt':('0592b5900113290a74d67b4ebd1177e622e98c78',1198)}
def encode(v):return json.dumps(v,ensure_ascii=False,separators=(',',':')).encode()
def sha(v):return hashlib.sha256(v).hexdigest()
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('repository_root',type=pathlib.Path);p.add_argument('witness_directory',type=pathlib.Path);p.add_argument('output',type=pathlib.Path);a=p.parse_args()
 root=a.repository_root.resolve();config=root/'config/item-configuration';m=json.loads((config/'all-source-items.v1.parts.json').read_bytes())
 if a.output.exists():raise ValueError('output_must_be_new')
 if sha(encode(m))!=BASE_MANIFEST_SHA256:raise ValueError('unexpected_base_manifest')
 compressed=bytearray()
 for i,part in enumerate(m['parts']):
  if part['index']!=i or part['name']!=f'part-{i:03}':raise ValueError('base_part_identity')
  b=(config/'chunks'/(part['name']+'.bin')).read_bytes()
  if len(b)!=part['bytes'] or sha(b)!=part['sha256']:raise ValueError('base_part_integrity')
  compressed.extend(b)
 if len(compressed)!=m['compressedBytes'] or sha(compressed)!=m['compressedSha256']:raise ValueError('base_compressed_integrity')
 raw=gzip.decompress(compressed)
 if len(raw)!=m['expandedBytes'] or sha(raw)!=BASE_RAW_SHA256:raise ValueError('base_expanded_integrity')
 original=json.loads(raw);inventory=json.loads((config/'source-inventory.v1.json').read_bytes());inventory['entries']=[e for e in inventory['entries'] if e['path'] in EXPECTED]
 if len(inventory['entries'])!=2 or {e['path'] for e in inventory['entries']}!=set(EXPECTED):raise ValueError('recovery_inventory_paths')
 with tempfile.TemporaryDirectory() as temp:
  work=pathlib.Path(temp);source=work/'sources'
  for e in inventory['entries']:
   blob,size=EXPECTED[e['path']]
   if (e['gitBlob'],e['bytes'])!=(blob,size):raise ValueError('recovery_inventory_identity')
   b=(a.witness_directory/pathlib.Path(e['path']).name).read_bytes()
   if len(b)!=size or hashlib.sha1(f'blob {len(b)}\0'.encode()+b).hexdigest()!=blob:raise ValueError('recovery_witness_identity')
   target=source/e['path'];target.parent.mkdir(parents=True,exist_ok=True);target.write_bytes(b)
  inv=work/'inventory.json';inv.write_bytes(encode(inventory));out=work/'export'
  subprocess.run([sys.executable,str(root/'tools/item-configuration/export.py'),str(inv),str(source),str(out)],check=True,capture_output=True)
  sm=json.loads((out/'all-source-items.v1.parts.json').read_bytes());sr=gzip.decompress(b''.join((out/'chunks'/(part['name']+'.bin')).read_bytes() for part in sm['parts']))
  if sha(sr)!=sm['expandedSha256']:raise ValueError('recovery_export_hash')
  supplement=json.loads(sr)
 if supplement['repository']!=original['repository'] or supplement['commit']!=original['commit']:raise ValueError('source_pin_changed')
 replacements={t['sourcePath']:t for t in supplement['tables']}
 if len(replacements)!=2 or set(replacements)!=set(EXPECTED):raise ValueError('replacement_paths')
 result=json.loads(raw);unchanged=0;replaced=0
 for i,table in enumerate(original['tables']):
  path=table['sourcePath']
  if path not in EXPECTED:unchanged+=1;continue
  blob,size=EXPECTED[path]
  if table['status']!='unsupported-source-bytes-unavailable' or table['gitBlob']!=blob or table['bytes']!=size or table['sha256'] is not None or table['rows']:raise ValueError('base_missing_identity')
  result['tables'][i]=replacements[path];replaced+=1
 if unchanged!=193 or replaced!=2:raise ValueError('table_counts')
 if supplement['coverage']!={'inventoriedFiles':2,'exactByteFiles':2,'decodedFiles':1,'opaqueByteFiles':1,'unavailableFiles':0,'physicalRowsIncludingHeaders':30,'numericDescriptorRows':0,'missingSources':[]}:raise ValueError('recovery_export_coverage')
 coverage=dict(inventoriedFiles=195,exactByteFiles=195,decodedFiles=180,opaqueByteFiles=15,unavailableFiles=0,physicalRowsIncludingHeaders=94425,numericDescriptorRows=38339,missingSources=[]);result['coverage']=coverage
 for before,after in zip(original['tables'],result['tables']):
  if before['sourcePath'] not in EXPECTED and encode(before)!=encode(after):raise ValueError('unaffected_table_changed')
 raw=encode(result);compressed=bytearray(gzip.compress(raw,compresslevel=9,mtime=0));compressed[9]=255
 if len(raw)>128*1024*1024 or len(compressed)>8*1024*1024:raise ValueError('export_budget')
 a.output.mkdir(parents=True);(a.output/'chunks').mkdir();parts=[]
 for i,start in enumerate(range(0,len(compressed),200*1024)):
  b=compressed[start:start+200*1024];name=f'part-{i:03}';(a.output/'chunks'/(name+'.bin')).write_bytes(b);parts.append(dict(index=i,name=name,bytes=len(b),sha256=sha(b)))
 m=dict(schemaVersion=1,compressedBytes=len(compressed),compressedSha256=sha(compressed),expandedBytes=len(raw),expandedSha256=sha(raw),parts=parts);(a.output/'all-source-items.v1.parts.json').write_bytes(encode(m))
 print(json.dumps(dict(status='CONFIGURATION_EXACT_BYTES_COMPLETE_WITH_OPAQUE_SOURCES',coverage=coverage,rawSha256=sha(raw),rawBytes=len(raw),gzipSha256=sha(compressed),gzipBytes=len(compressed),manifestSha256=sha(encode(m)),unchangedTables=unchanged,perTable=[dict(sourcePath=t['sourcePath'],physicalRows=len(t['rows']),numericDescriptorRows=sum(r['sourceKey'] is not None for r in t['rows'])) for t in result['tables'] if t['status']=='raw-configuration-imported-no-capabilities'],runtimeAdmissionChanged=False,issuancePlanChanged=False,functionalRegressionExecuted=False),ensure_ascii=False,indent=2))
if __name__=='__main__':main()
