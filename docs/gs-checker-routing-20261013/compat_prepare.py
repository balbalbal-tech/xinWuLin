#!/usr/bin/env python3
"""Current same-repository transport preflight. No SDK, fallback, cleanup or source writes."""
from pathlib import Path
import hashlib,importlib.util,json,os,shutil,tempfile,sys
sys.dont_write_bytecode=True
P=Path(__file__).resolve().parent
SLOT0='docs/gs-slot0-caller-core-20261013/source'
def require(ok,message):
 if not ok:raise ValueError(message)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def dependencies(root):
 root=Path(root).resolve();manifest=json.loads((P/'COMPAT_DEPENDENCIES.json').read_text());paths={}
 require(manifest['schema']=='gs-checker-routing-segmented-prerequisites-v1','dependency schema')
 for row in manifest['files']:
  rel=Path(row['path']);require(not rel.is_absolute() and '..' not in rel.parts,'unsafe prerequisite path')
  path=root/rel
  require(path.is_file() and not any(p.is_symlink() for p in [path,*path.parents]),'missing or symbolic prerequisite: '+row['path'])
  require(path.stat().st_size==row['bytes'] and sha(path)==row['sha256'],'prerequisite identity mismatch: '+row['path'])
  require(row['path'] not in paths,'duplicate prerequisite');paths[row['path']]=path
 # Import the exact, already-published slot0 decoder only after its hash was checked.
 tool=paths['docs/gs-slot0-caller-core-20261013/fixture_transport.py']
 spec=importlib.util.spec_from_file_location('routing_pinned_slot0_transport',tool);transport=importlib.util.module_from_spec(spec);spec.loader.exec_module(transport)
 freezes=[json.loads(paths[SLOT0+'/'+name].read_text()) for name in ['ORACLE_FREEZE.json','CHAIN_FREEZE.json']]
 verified=[transport.verify(root/SLOT0,freeze) for freeze in freezes]
 return paths,transport,freezes,verified

def owned_output(root,output):
 root=Path(root).resolve();raw=Path(output).absolute()
 require(not any(p.is_symlink() for p in [raw,*raw.parents]),'symbolic runtime output path')
 out=raw.resolve();require(out!=root and root not in out.parents and out not in root.parents,'runtime output must be disjoint from repository')
 marker=out/'.routing-compat-output.json';owner={'schema':'gs-routing-owned-runtime-v1','repository':str(root),'dependencies_sha256':sha(P/'COMPAT_DEPENDENCIES.json')}
 if out.exists():
  require(not any(p.is_symlink() for p in out.rglob('*')),'symbolic entry in existing runtime output')
  require(out.is_dir() and marker.is_file() and not marker.is_symlink(),'refuse unowned existing runtime output')
  require(json.loads(marker.read_text())==owner,'runtime output owner or dependency identity mismatch')
 else:
  out.mkdir(parents=True);marker.write_text(json.dumps(owner,sort_keys=True)+'\n')
 return out

def prepare(root,output):
 paths,transport,freezes,verified=dependencies(root)
 out=owned_output(root,output)
 # Every invocation creates a fresh private view. No deletion or warm-cache reuse.
 view=Path(tempfile.mkdtemp(prefix='slot0-fixtures-',dir=out))
 for freeze in freezes:
  target=view/freeze['gzip_file']
  with target.open('xb') as stream:
   for chunk in transport.chunks(Path(root)/SLOT0,transport.layout(Path(root)/SLOT0,freeze)):stream.write(chunk)
  require(target.stat().st_size==freeze['gzip_bytes'] and sha(target)==freeze['gzip_sha256'],'runtime gzip identity mismatch')
  paths[SLOT0+'/'+freeze['gzip_file']]=target
 for name in ['ORACLE_FREEZE.json','CHAIN_FREEZE.json']:shutil.copy2(paths[SLOT0+'/'+name],view/name)
 (view/'TRANSPORT_VERIFICATION.json').write_text(json.dumps({'result':'PASS','files':verified,'decoded_json_written':False},indent=2)+'\n')
 for row in json.loads((P/'DEPENDENCIES.json').read_text())['files']:
  target=paths[row['path']]
  require(target.stat().st_size==row['bytes'] and sha(target)==row['sha256'],'logical original prerequisite identity mismatch: '+row['path'])
 return paths,out,view,verified
