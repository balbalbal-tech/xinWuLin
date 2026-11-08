from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2]
files=sorted(p for p in (root/'server-business/Online').rglob('*.cs') if 'namespace Jianxia2.BusinessHost.ConfiguredWorld;' in p.read_text())
assert len(files)==113
files.append(root/"server-business/Online/CombatBridge/ConfiguredWorldHitGeometry.cs")
out=root/'tests/Map518ConfiguredHostClosure/obj';out.mkdir(exist_ok=True)
items=''.join('<Compile Include="'+str(p)+'" />\n' for p in files)
(out/'SourceClosure.props').write_text('<Project><ItemGroup>'+items+'</ItemGroup></Project>')
manifest=[{'path':str(p.relative_to(root)),'sha256':hashlib.sha256(p.read_bytes()).hexdigest()} for p in files]
(out/'source-pins.json').write_text(json.dumps(manifest,indent=2)+'\n')
host=Path('/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0')
for name,digest in json.loads((root/'tests/Map518StartupContract/host-pins.json').read_text()).items():assert hashlib.sha256((host/name).read_bytes()).hexdigest()==digest,name
print(json.dumps({'sourceFiles':len(files),'configuredWorldSourceFiles':113,'bridgeFiles':1,'sourceBytes':sum(p.stat().st_size for p in files)}))
