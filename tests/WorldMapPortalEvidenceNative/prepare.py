from pathlib import Path
import hashlib,json,xml.etree.ElementTree as ET,shutil,sys
here=Path(__file__).resolve().parent;root=here.parents[1]
base=root.parent/'map-current-ui-direct-stage-20261108'
def sha(p):
 with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
assert shutil.disk_usage(here).free>=2415919104
expected=json.loads((root/'docs/world-map-ui/map-integration-review-20261109/composition.json').read_text())['final_production_sha256']
expected['client/UI/ConfiguredWorldMapView.cs']=json.loads((root/'docs/world-map-ui/hidden-portal-locate-guard-20261109/source-pins.json').read_text())['guarded_view']
for rel,h in expected.items():
 p=here/'combined-overrides'/Path(rel).name if Path(rel).name in ('ConfiguredWorldMapView.cs','WorldMapCatalog.cs') else here.parent/'WorldMapPortalEvidenceRecovery/overrides/NewConfiguredPortalFeedback.cs' if Path(rel).name=='NewConfiguredPortalFeedback.cs' else root/rel
 assert sha(p)==h,rel
if sys.argv[1]=='prepare':
 assert not (here/'hidden-locate-guard-receipt.json').exists(),'first run only'
 passed=json.loads((base/'PASS.json').read_text());assert passed['checks']==42 and passed['actualCurrentView'] and not passed['mainInvoked']
 old=json.loads((base/'receipt.json').read_text())
 for rel,h in old['assetChecksums'].items():assert sha(base/'assets'/rel)==h,rel
 current={}
 for c in ET.parse(here/'WorldMapPortalEvidenceNative.csproj').getroot().iter('Compile'):
  for p in here.glob(c.attrib['Include']):
   if 'Exclude' in c.attrib and p.resolve() in {x.resolve() for x in here.glob(c.attrib['Exclude'])}:continue
   p=p.resolve();assert 'Main' not in p.name;current[str(p)]=sha(p)
 assert all(str(p.resolve()) in current for p in (root/'client/UI').glob('ConfiguredWorldMapView*.cs') if p.name!='ConfiguredWorldMapView.cs')
 assert str((root/'client/UI/ConfiguredWorldMapView.cs').resolve()) not in current
 assert str((here/'combined-overrides/ConfiguredWorldMapView.cs').resolve()) in current
 assert all(str(p.resolve()) in current for p in (root/'client/UI').glob('WorldMap*.cs') if p.name!='WorldMapCatalog.cs')
 assert (here/'assets').resolve()==(base/'assets').resolve()
 assert str((here/'combined-overrides/WorldMapCatalog.cs').resolve()) in current
 record={'currentSources':current,'fixture':str(base),'fixtureAssets':old['assetChecksums'],'mainInvoked':False,'clientDllReferenced':False}
 (here/'hidden-locate-guard-receipt.json').write_text(json.dumps(record,indent=2)+'\n')
else:
 rec=json.loads((here/'hidden-locate-guard-receipt.json').read_text())
 for p,h in rec['currentSources'].items():assert sha(Path(p))==h,p
 for rel,h in rec['fixtureAssets'].items():assert sha(base/'assets'/rel)==h,rel
 print('CURRENT_SOURCE_AND_ORIGINAL_ASSET_HASHES_UNCHANGED')
