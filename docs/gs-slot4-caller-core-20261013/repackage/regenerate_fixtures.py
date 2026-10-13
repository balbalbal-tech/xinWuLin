#!/usr/bin/env python3
"""Run the byte-identical historical generators, routing output to streaming hashes.
No expanded fixture is written. Mathematical source model and input generators
are unmodified; only the existing dump function is replaced for transport.
"""
from pathlib import Path
import gzip,hashlib,json,sys
from source_io import D,BY_NAME,verify_frozen
sys.dont_write_bytecode=True
sys.path.insert(0,str(D/'source/oracle'))
import build_fixtures
class HashSink:
 def __init__(self):self.hash=hashlib.sha256();self.size=0
 def write(self,data):self.hash.update(data);self.size+=len(data);return len(data)
 def flush(self):pass
rows=[]
manifest={x['path']:x for x in json.loads((D/'source/oracle/ORACLE_MANIFEST.json').read_text())['files']}
def dump(name,data):
 sink=HashSink();packed=HashSink();z=None
 if name in BY_NAME:z=gzip.GzipFile(filename='',mode='wb',fileobj=packed,mtime=0,compresslevel=9)
 for s in json.JSONEncoder(ensure_ascii=False,indent=2).iterencode(data):
  chunk=s.encode();sink.write(chunk)
  if z:z.write(chunk)
 sink.write(b'\n')
 if z:z.write(b'\n');z.close()
 expected=manifest[name]
 assert sink.size==expected['bytes'] and sink.hash.hexdigest()==expected['sha256'],('regenerated decoded drift',name)
 row=dict(path=name,decoded_bytes=sink.size,decoded_sha256=sink.hash.hexdigest())
 if name in BY_NAME:
  wire=BY_NAME[name]
  assert packed.size==wire['stored_bytes'] and packed.hash.hexdigest()==wire['stored_sha256'],('regenerated gzip drift',name)
  row.update(stored_bytes=packed.size,stored_sha256=packed.hash.hexdigest())
 rows.append(row)
verify_frozen()
build_fixtures.dump=dump
build_fixtures.main()
import build_reset_fixtures
build_reset_fixtures.main()
assert len(rows)==6
print(json.dumps(dict(result='PASS',scope='Unchanged source generators, all six generated fixtures byte-identical; output hashed and gzip-compressed as streams without expanded disk files',files=rows),indent=2))
