"""Private runtime variants made once after new build; frozen source never mutated."""
from pathlib import Path
import hashlib,json,shutil
EX={'bin','obj','.godot','.git','__pycache__'}
ASSET='assets/audio/wscyt.ogg';BAD=b'not-an-ogg\n'
def need(v,c):
 if not v:raise RuntimeError(c)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def selected(client):
 client=Path(client);out={}
 for p in client.rglob('*'):
  if not p.is_file():continue
  rel=p.relative_to(client).as_posix();parts=set(Path(rel).parts)
  if not parts&EX or rel.startswith('.godot/mono/temp/bin/Debug/'):
   need(not p.is_symlink(),'runtime_source_symlink');out[rel]=p
 return out
def describe(client):return {r:{'bytes':p.stat().st_size,'sha256':sha(p)} for r,p in selected(client).items()}
def expected(base,mode):
 out=dict(base)
 if mode=='sound-missing':need(ASSET in out,'missing_original_sound');out.pop(ASSET)
 elif mode=='sound-invalid':need(ASSET in out,'missing_original_sound');out[ASSET]={'bytes':len(BAD),'sha256':hashlib.sha256(BAD).hexdigest()}
 else:need(mode=='main','runtime_mode')
 return out
def prepare(client,destination,mode):
 client=Path(client);destination=Path(destination);need(mode in ['sound-missing','sound-invalid'],'only_explicit_negative_copy');need(not destination.exists(),'fresh_variant_required')
 source=selected(client);need('.godot/mono/temp/bin/Debug/Jianxia2.Client.dll' in source,'new_client_not_built')
 destination.mkdir(parents=True)
 for rel,p in source.items():
  if rel==ASSET and mode=='sound-missing':continue
  q=destination/rel;q.parent.mkdir(parents=True,exist_ok=True)
  if rel==ASSET and mode=='sound-invalid':q.write_bytes(BAD)
  else:shutil.copy2(p,q)
 rows=describe(destination);need(rows==expected(describe(client),mode),'exact_variant_copy');return rows
def verify(client,rows):
 actual=describe(Path(client));need(actual==rows,'runtime_source_binary_changed')
 # No unregistered executable copies may hide in an excluded cache directory.
 actual_binary={p.relative_to(client).as_posix() for p in Path(client).rglob('*') if p.is_file() and p.suffix.lower() in ['.dll','.pdb']}
 wanted={r for r in rows if Path(r).suffix.lower() in ['.dll','.pdb']};need(actual_binary==wanted,'extra_runtime_binary')
 return True
