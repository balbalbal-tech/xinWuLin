from pathlib import Path
import argparse,hashlib,json
a=argparse.ArgumentParser();a.add_argument("--source-root",required=True,type=Path);a.add_argument("--baseline-root",required=True,type=Path);a.add_argument("--output-root",required=True,type=Path);args=a.parse_args()
baseline=args.baseline_root.resolve();candidate=args.source_root.resolve()
pins={'client/Business/BusinessMain.MobileBootstrap.cs': 'fce9d5878cec89c1443b464b91a6c69926bdd5ba70ab62387b6f2a28dd24c661', 'client/Networking/MobileBootstrap/MobileBootstrapClient.cs': '1ba659e65df2080fc3ef78c8b1de0efe451fed45d4429520c3fc23abc50dff14', 'client/Business/AdventureView.OrdinaryObjects.cs': '85cf0695595590da9d0c75ea8c124c0e4457971038015086ba07d7c027085627', 'shared/New_MobileMapDefinition.cs': '6ec0b4ee34bc0779709d10f3d8f2358b8873e6af0e80acf9bfe99619de225660'}
for name,sha in pins.items():
 assert hashlib.sha256((baseline/name).read_bytes()).hexdigest()==sha,"baseline SHA mismatch: "+name
r=args.output_root.resolve()
source=(baseline/'client/Networking/MobileBootstrap/MobileBootstrapClient.cs').read_text()
a=source.index('    public bool CompleteMapLoad(');b=source.index('    private bool CanUseLocalPath(',a);method=source[a:b]
(r/'tests/ActualCompleteMapLoad.cs').write_text('namespace Jianxia2.Client.Networking.MobileBootstrap;\npublic sealed partial class MobileBootstrapClient\n{\n'+method+'}\n')
source=(baseline/'client/Business/BusinessMain.MobileBootstrap.cs').read_text();a=source.index('    private void MobileGeometryLoaded(');b=source.index('    private void MobilePresentationChanged(',a);legacy=source[a:b]
(r/'tests/LegacyGeometry.cs').write_text('using Jianxia2.Client.Networking.MobileBootstrap;\nnamespace Jianxia2.Client.Business;\npublic partial class BusinessMain\n{\n'+legacy.replace('MobileGeometryLoaded(', 'LegacyMobileGeometryLoaded(',1)+'}\n')
changed=(candidate/'client/Business/BusinessMain.MobileBootstrap.cs').read_text();needle='!TryAttachMobileMapScopes(sourceBinding)'
assert changed.count(needle)==1
assert changed.index(needle)<changed.index('_adventure.ReconcileOrdinaryObjects(ordinary)')<changed.index('_adventure.ReconcileRemotePlayers(remote)')
assert 'owner.EnableSourceWorld && _adventure.GeometryReady' in changed
assert 'private void MobileGeometryLoaded(' not in changed
assert hashlib.sha256(method.encode()).hexdigest()=='a8794053219b0bb70a6b152301319ab14a8ddd9edd29eecfc2829eeafa2ac99c'
assert hashlib.sha256(legacy.encode()).hexdigest()=='42e0c8d5c4dfdfa1e1e488e7cdc155e9639f48ba6572920545e59d3d7771462b'
(r/'EXTRACTED-METHODS.json').write_text(json.dumps({'originalReadyMethodSha256':hashlib.sha256(method.encode()).hexdigest(),'originalGeometryMethodSha256':hashlib.sha256(legacy.encode()).hexdigest(),'scope':'Exact original method bodies with only legacy method renamed; thin boundary doubles, no Godot/TCP evidence','productionLateAttachmentCallBeforeBothReconciles':True},indent=2)+'\n')
print('PASS exact-method extraction and actual ProcessCore callsite ordering')
