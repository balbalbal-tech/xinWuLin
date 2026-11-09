from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2]
s=(root/'server-business/Online/New_ConfiguredWorldEntry.cs').read_text()
record=s[s.index('public sealed record NewConfiguredWorldLaunch'):s.index('public static class NewConfiguredWorldEntry')]
body=s[s.index('    public const string FieldSaveOption'):s.index('    public static async Task<int> RunAsync')]
out=root/'tests/Map518StartupContract/obj/ServerParse.cs';out.parent.mkdir(exist_ok=True)
out.write_text('using System.Globalization;\nusing Jianxia2.Shared.ConfiguredWorld;\nnamespace Jianxia2.BusinessHost.ConfiguredWorld;\n'+record+'public static class NewConfiguredWorldEntry\n{\n'+body+'}\n')
assert 'options.SourceContracts is{} sourceContracts?NewConfiguredWorldCatalog.LoadWithSourceContracts(' in s
print(json.dumps({'serverParserSourceSha256':hashlib.sha256(s.encode()).hexdigest(),'productionRunSelectsExplicitLoader':True}))

assert "(options.All31CombatEnabled||options.SourceContracts is not null)&&!navigationIdentities.TryGetValue" in (root/"client/Business/New_ConfiguredWorldMain.cs").read_text()

host=Path('/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0')
for name,digest in json.loads((root/'tests/Map518StartupContract/host-pins.json').read_text()).items():
 assert hashlib.sha256((host/name).read_bytes()).hexdigest()==digest,name

host_source=(root/'server-business/Online/New_ConfiguredWorldHost.cs').read_text()
main_source=(root/'client/Business/New_ConfiguredWorldMain.cs').read_text()
assert '!NewConfiguredWorldIdentityGate.MatchesRequest(join,catalog.IdentitySha256)||!(selection is null?join.DirectorySelectionId is null&&save.Authorize(join.AccessToken)' in host_source
assert '!NewConfiguredWorldIdentityGate.MatchesResult(join,catalogHash)||join.Position is null||' in main_source

print(json.dumps({'nativeSourceClosure':{name:hashlib.sha256((root/name).read_bytes()).hexdigest() for name in ['server-business/Online/New_ConfiguredWorldCatalog.cs','server-business/Online/New_ConfiguredWorldSave.cs','server-business/Online/New_ConfiguredWorldTravel.cs']}}))
