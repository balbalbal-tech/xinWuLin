"""Strict transport adapter. Frozen logical source bytes remain unchanged."""
import gzip,hashlib,json
from pathlib import Path
D=Path(__file__).resolve().parent.parent
O=D.parents[1]
TRANSPORT=json.loads((D/'repackage/TRANSPORT_IDENTITY.json').read_text())
BY_NAME={Path(x['logical_path']).name:x for x in TRANSPORT['files']}
def sha(path):
 with Path(path).open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
def decoded_bytes(path):
 path=Path(path)
 if path.name not in BY_NAME:
  if path.name.endswith('.gz'):
   with gzip.open(path,'rb') as z:return z.read()
  return path.read_bytes()
 row=BY_NAME[path.name];stored=path.with_name(path.name+'.gz')
 assert not path.exists(),('unexpected plain oracle alongside canonical gzip',path)
 assert stored.stat().st_size==row['stored_bytes'] and sha(stored)==row['stored_sha256'],('gzip stored identity',stored)
 with gzip.open(stored,'rb') as z:data=z.read(row['decoded_bytes']+1)
 assert len(data)==row['decoded_bytes'] and hashlib.sha256(data).hexdigest()==row['decoded_sha256'],('gzip decoded identity',stored)
 return data
def load_json(path):return json.loads(decoded_bytes(path))
def verify_frozen():
 oracle=D/'source/oracle';manifest=oracle/'ORACLE_MANIFEST.json'
 assert sha(manifest)==TRANSPORT['historical_oracle_manifest_sha256']
 for row in json.loads(manifest.read_text())['files']:
  data=decoded_bytes(oracle/row['path'])
  assert len(data)==row['bytes'] and hashlib.sha256(data).hexdigest()==row['sha256'],('frozen oracle drift',row['path'])
 return len(json.loads(manifest.read_text())['files'])
