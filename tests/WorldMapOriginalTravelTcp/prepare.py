from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2];here=Path(__file__).parent
files=sorted(p for p in (root/'server-business/Online').rglob('*.cs') if 'namespace Jianxia2.BusinessHost.ConfiguredWorld;' in p.read_text())
assert len(files)==113
files+=[root/'server-business/Online/CombatBridge/ConfiguredWorldHitGeometry.cs',root/'shared/New_ConfiguredMapSourceContracts.cs',root/'shared/New_ConfiguredWorldIdentityGate.cs']
out=here/'obj';out.mkdir(exist_ok=True)
(out/'SourceClosure.props').write_text('<Project><ItemGroup>'+''.join('<Compile Include="'+str(p)+'" />\n' for p in files)+'</ItemGroup></Project>')
(out/'source-pins.json').write_text(json.dumps([{'path':str(p.relative_to(root)),'sha256':hashlib.sha256(p.read_bytes()).hexdigest()} for p in files],indent=2)+'\n')
print(json.dumps({'currentSourceFiles':len(files),'sourceBytes':sum(p.stat().st_size for p in files),'completeHostBuild':False}))
