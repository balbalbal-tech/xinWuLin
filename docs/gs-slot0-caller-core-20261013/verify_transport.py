#!/usr/bin/env python3
"""Validate lossless transport and packaging fail-closed behavior; never uses SDK/GS."""
import copy,hashlib,json,pathlib,shutil,tempfile
from fixture_transport import materialize,verify
D=pathlib.Path(__file__).resolve().parent;S=D/'source'
freeze=json.loads((S/'ORACLE_FREEZE.json').read_text());name=freeze['gzip_file'];descriptor=name+'.parts.json'
packed=json.loads((S/descriptor).read_text());parts=[r['file'] for r in packed['parts']]
rows=[]
with tempfile.TemporaryDirectory(prefix='slot0-transport-') as temp:
 root=pathlib.Path(temp);src=root/'source';src.mkdir()
 originals={p.name:p.read_bytes() for p in S.iterdir() if p.is_file() and (p.name in parts+[descriptor,'ORACLE_FREEZE.json','CHAIN_FREEZE.json','spec_oracle.py','oracle-chains.json.gz'])}
 def reset():
  for p in src.iterdir():p.unlink()
  for n,b in originals.items():(src/n).write_bytes(b)
 def manifest(change):
  m=copy.deepcopy(packed);change(m);(src/descriptor).write_text(json.dumps(m))
 def reject(label,change):
  reset();change()
  try:materialize(src,root/label)
  except (ValueError,OSError,EOFError) as error:
   assert not (root/label).exists(), 'rejected input created output';rows.append({'case':label,'result':'REJECTED','reason':str(error)})
  else:raise AssertionError('invalid transport accepted: '+label)
 for i,p in enumerate(parts):
  reject('missing-part-'+str(i),lambda p=p:(src/p).unlink())
  reject('empty-part-'+str(i),lambda p=p:(src/p).write_bytes(b''))
  reject('truncated-part-'+str(i),lambda p=p:(src/p).write_bytes(originals[p][:-1]))
  reject('corrupt-part-'+str(i),lambda p=p:(src/p).write_bytes(bytes([originals[p][0]^1])+originals[p][1:]))
 reject('reversed-part-order',lambda:manifest(lambda m:m['parts'].reverse()))
 reject('duplicate-part-entry',lambda:manifest(lambda m:m['parts'].__setitem__(1,copy.deepcopy(m['parts'][0]))))
 reject('extra-part',lambda:(src/(name+'.part999')).write_bytes(b'extra'))
 reject('missing-descriptor',lambda:(src/descriptor).unlink())
 reject('changed-packed-sha',lambda:manifest(lambda m:m.__setitem__('packed_sha256','0'*64)))
 reject('changed-decoded-sha',lambda:manifest(lambda m:m.__setitem__('decoded_sha256','0'*64)))
 reject('unsafe-part-name',lambda:manifest(lambda m:m['parts'][0].__setitem__('file','../part')))
 reject('ambiguous-monolith',lambda:(src/name).write_bytes(b'extra'))
 reset();valid=materialize(src,root/'valid')
 for m in [freeze,json.loads((src/'CHAIN_FREEZE.json').read_text())]:
  b=(root/'valid'/m['gzip_file']).read_bytes();assert len(b)==m['gzip_bytes'] and hashlib.sha256(b).hexdigest()==m['gzip_sha256']
 assert not list(root.rglob('oracle-fixtures.json')), 'decoded fixture unexpectedly persisted'
print(json.dumps({'result':'PASS','lossless_files':valid,'fail_closed_cases':len(rows),'cases':rows,'original_gs_executed_or_emulated':False,'sdk_used':False},indent=2))
