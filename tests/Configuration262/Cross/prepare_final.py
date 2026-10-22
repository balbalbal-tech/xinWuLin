#!/usr/bin/env python3
"""Copy the finalized root build outputs into an immutable evidence base. No production writes."""
import hashlib,json,pathlib,shutil,sys
out=pathlib.Path(__file__).resolve().parent
(out/'evidence').mkdir(exist_ok=True)
host,client=map(lambda s:pathlib.Path(s).resolve(),sys.argv[1:3])
name=sys.argv[3] if len(sys.argv)>3 else 'final-base'
if not name.startswith('final-base') or not name.replace('-','').replace('_','').isalnum():raise ValueError('private_final_base_name')
base=out/name
if base.exists():raise RuntimeError('fresh_final_base_required')
shutil.copytree(host,base)
# Shared must have the same final bytes on both sides. Other common references may also be compared.
for n in ['Jianxia2.Shared.dll','Jianxia2.Shared.pdb']:
 if hashlib.sha256((host/n).read_bytes()).digest()!=hashlib.sha256((client/n).read_bytes()).digest():raise RuntimeError('host_client_shared_mismatch_'+n)
for f in client.iterdir():
 if f.is_file() and f.suffix in ['.dll','.pdb']:
  target=base/f.name
  if target.exists() and f.name!='Jianxia2.Client.dll' and target.read_bytes()!=f.read_bytes():
   raise RuntimeError('shared_dependency_mismatch_'+f.name)
  shutil.copy2(f,target)
manifest={f.name:hashlib.sha256(f.read_bytes()).hexdigest() for f in base.iterdir() if f.suffix in ['.dll','.pdb']}
(base/'FINAL_BINARIES.json').write_text(json.dumps(manifest,indent=2)+'\n')
(out/'evidence'/(name+'-inputs.json')).write_text(json.dumps({'host':str(host),'client':str(client),'hashes':manifest},indent=2)+'\n')
print(base)
