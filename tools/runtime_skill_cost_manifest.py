"""Schema-2 transport checks. Runtime C# remains the complete source/capability authority."""
from pathlib import Path, PurePosixPath
import hashlib, json
TOP = {'schemaVersion','repository','originalGsCommit','sourceProfile','description','table','helper','effectiveGasTable','rows'}
ROW = {'sourceSkillId','displaySkillId','level','mechanism','tableLine','tableLineSha256','source','cost'}
PIN = {'localPath','upstreamPath','gitBlob','sha256','bytes'}
def fail(message): raise ValueError(message)
def pairs(items):
 result={}
 for k,v in items:
  if k in result: fail('manifest-duplicate-property')
  result[k]=v
 return result
def require(condition,message):
 if not condition: fail(message)
def digest(data): return hashlib.sha256(data).hexdigest()
def validate(doc):
 require(type(doc) is dict and set(doc)==TOP and doc['schemaVersion']==2,'manifest-schema2-required')
 require(doc['repository']=='balbalbal-tech/gs' and doc['originalGsCommit']=='5988037fa7f800370581c30c23d3b12a37655a9c','manifest-original-source-pin')
 require(doc['sourceProfile'] in {'original-gs','NEW-test-variant'},'manifest-profile')
 def pin(p):
  require(type(p) is dict and set(p)==PIN,'manifest-pin-fields')
  path=p['localPath'];require(type(path) is str and '\\' not in path and not PurePosixPath(path).is_absolute() and all(x not in {'','.','..'} for x in path.split('/')),'manifest-source-path')
  require(type(p['bytes']) is int and p['bytes']>0 and len(p['sha256'])==64 and len(p['gitBlob'])==40,'manifest-source-pin')
 for key in ['table','helper','effectiveGasTable']:pin(doc[key])
 rows=doc['rows'];require(type(rows) is list and len(rows)==26,'manifest-26-rows-required');seen=set()
 for r in rows:
  require(type(r) is dict and set(r)==ROW,'manifest-row-fields');pin(r['source'])
  require(type(r['sourceSkillId']) is int and r['sourceSkillId']>0 and r['sourceSkillId'] not in seen and r['level']==1,'manifest-row-identity');seen.add(r['sourceSkillId'])
  c=r['cost'];require(type(c) is dict and set(c)=={'sourceKind','sourceField','consumerKind','amount'},'manifest-cost-fields')
  shape=(c['sourceKind'],c['sourceField'],c['consumerKind']);require(shape in {('lua-level-cost','cost_mana_point','mp'),('server-table-default','cost_gas_point','gas'),('server-table-default','cost_gas_point','aggregated_qi')},'manifest-cost-owner')
  require(type(c['amount']) is int and 1<=c['amount']<={'mp':1000000,'gas':10,'aggregated_qi':3}[c['consumerKind']],'manifest-cost-range')
 return doc
def read(path):
 path=Path(path);require(path.is_file() and not path.is_symlink(),'manifest-missing-or-link');raw=path.read_bytes();require(len(raw)<=65536,'manifest-size');return raw,validate(json.loads(raw,object_pairs_hook=pairs))
def read_pin(root,pin):
 root=Path(root);p=root/pin['localPath'];require(all(not q.is_symlink() for q in [root,p,*list(p.parents)[:len(p.relative_to(root).parts)-1]]),'source-link')
 require(p.is_file(),'source-missing');raw=p.read_bytes();require(len(raw)==pin['bytes'] and digest(raw)==pin['sha256'] and hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()==pin['gitBlob'],'source-pin-mismatch');return raw
