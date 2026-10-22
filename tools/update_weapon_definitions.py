#!/usr/bin/env python3
"""Project pinned original Lua fields, then compile reconstruction compatibility rows."""
import argparse,subprocess,tempfile,json,hashlib
from pathlib import Path
from generate_weapon_definitions import generate

def verify_provenance(root):
 document=json.loads((root/'config/player-root-weapon-source.provenance.json').read_text())
 for row in document['files']:
  path=(root/row['localPath']).resolve()
  if not path.is_relative_to(root.resolve()):raise ValueError('weapon_source_path')
  raw=path.read_bytes();blob=hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()
  if len(raw)!=row['bytes'] or blob!=row['gitBlob'] or hashlib.sha256(raw).hexdigest()!=row['sha256']:raise ValueError('weapon_upstream_blob_mismatch')
 print('PASS 3 source byte files match recorded upstream GS Git identities')

def main():
 root=Path(__file__).resolve().parents[1];p=argparse.ArgumentParser();p.add_argument('--dotnet',default='dotnet');p.add_argument('--check',action='store_true');a=p.parse_args()
 verify_provenance(root)
 project=root/'tests/ExportWeaponSource/ExportWeaponSource.csproj'
 subprocess.run([a.dotnet,'build',str(project),'-m:1','--disable-build-servers','-p:UseSharedCompilation=false'],check=True)
 with tempfile.TemporaryDirectory(prefix='weapon-original-') as d:
  path=Path(d)/'source.json';subprocess.run([a.dotnet,str(project.parent/'bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll'),str(path)],check=True)
  raw=path.read_bytes();code=generate((root/'config/player-root-weapon-definitions.json').read_bytes(),raw)
  projection=root/'config/player-root-weapon-source.generated.json';generated=root/'shared/MobilePlayerRootWeaponContract.Generated.cs'
  if a.check:
   if projection.read_bytes()!=raw:raise SystemExit('weapon_original_projection_stale')
   if generated.read_text()!=code:raise SystemExit('weapon_definition_generated_stale')
  else:projection.write_bytes(raw);generated.write_text(code)
 print('PASS original Lua → projection → compatibility definition chain'+(' check' if a.check else ''))
if __name__=='__main__':main()
