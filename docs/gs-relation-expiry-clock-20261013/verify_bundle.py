#!/usr/bin/env python3
"""Verify this evidence package; optionally recheck exact source ELF/index. Never run GS."""
import argparse,hashlib,json,re,sqlite3,struct
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--source-elf',type=Path);p.add_argument('--source-index',type=Path);a=p.parse_args()
r=Path(__file__).resolve().parent
sha=lambda b:hashlib.sha256(b).hexdigest()
m=json.loads((r/'MANIFEST.json').read_text())
expected={f['path'] for f in m['files']}
actual={str(x.relative_to(r)) for x in r.rglob('*') if x.is_file() and x!=r/'MANIFEST.json'}
assert actual==expected,('file set mismatch',actual^expected)
for f in m['files']:
 assert not Path(f['path']).is_absolute() and '..' not in Path(f['path']).parts
 b=(r/f['path']).read_bytes();assert len(b)==f['bytes'] and sha(b)==f['sha256'],f['path']
e=json.loads((r/'EVIDENCE.json').read_text());source=None;segs=[]
if a.source_elf:
 source=a.source_elf.read_bytes();assert sha(source)==e['source_elf_sha256']
 off=struct.unpack_from('<Q',source,32)[0];stride,count=struct.unpack_from('<HH',source,54)
 segs=[struct.unpack_from('<IIQQQQQQ',source,off+i*stride) for i in range(count)]
def read_source(va,n):
 for kind,flags,off,base,phys,fs,ms,align in segs:
  if kind==1 and base<=va and va+n<=base+fs:return source[off+va-base:off+va-base+n]
 raise AssertionError(hex(va))
pat=re.compile(r'^\s*([0-9a-f]+):\s*\t([0-9a-f ]+)\t(.*)')
for x in e['ranges']:
 raw=bytes.fromhex(x['machine_bytes']);assert sha(raw)==x['source_sha256']
 start=int(x['start'],16);end=int(x['end_exclusive'],16);assert end-start==len(raw)==x['source_bytes']
 asm=(r/x['path']).read_bytes();assert sha(asm)==x['asm_sha256']
 cursor=start;count=0
 for line in asm.decode().splitlines():
  match=pat.match(line)
  if not match:continue
  va=int(match[1],16);b=bytes.fromhex(match[2]);assert va==cursor
  assert raw[va-start:va-start+len(b)]==b
  assert '(bad)' not in match[3] and '.byte' not in match[3]
  count+=1;cursor+=len(b)
 assert cursor==end and count==x['instructions']
 if source is not None:assert read_source(start,len(raw))==raw
assert not e['streamed_scan']['setter_range_operand_references']
assert len(e['streamed_scan']['clock_offset_or_static_va_references'])==11
assert not e['setter_or_clock_relocation_hits']
assert all(not x for x in e['absolute_pattern_hits'].values())
assert all(not x for x in e['index_xrefs']['clock_setter'].values())
q=json.loads((r/'SOURCE_QUERIES.json').read_text())
if a.source_index:
 assert sha(a.source_index.read_bytes())==e['index_sha256']==q['source_index_sha256']
 c=sqlite3.connect('file:'+str(a.source_index.resolve())+'?mode=ro',uri=True)
 for query in q['queries']:
  result=[[hex(v) if isinstance(v,int) else v for v in row] for row in c.execute(query['sql'],query['parameters'])]
  assert result==query['result'],query['group']
 c.close()
for name in ['expiry_zero_config_a','expiry_zero_config_b','expiry_zero_script']:
 text=(r/'asm'/f'{name}.asm').read_text();assert '41 b8 00 00 00 00' in text and 'mov    r8d,0x0' in text
print(json.dumps({'status':'PASS','files_verified':len(expected),'source_ranges':len(e['ranges']),'source_bytes':sum(x['source_bytes'] for x in e['ranges']),'original_elf_rechecked':source is not None,'original_index_requeried':a.source_index is not None,'checks_are_static_only':True,'runtime_clock_source_unit_cadence_closed':False},indent=2))
