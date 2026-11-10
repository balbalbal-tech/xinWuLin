from pathlib import Path
import hashlib,json,sys
here=Path(__file__).resolve().parent
base=here.parents[2]/'map-current-ui-direct-stage-20261108'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
pins=json.loads((here/'source-pins.json').read_text())
for p,h in pins.items():assert sha(Path(p))==h,p
for p,h in json.loads((here/'data-pins.json').read_text()).items():assert sha(Path(p))==h,p
asset=json.loads((base/'receipt.json').read_text())['assetChecksums']
for p,h in asset.items():assert sha(base/'assets'/p)==h,p
if sys.argv[1]=='prepare':
 assert not (here/'receipt.json').exists()
 (here/'assets').symlink_to(base/'assets',target_is_directory=True)
 (here/'receipt.json').write_text(json.dumps({'currentSources':pins,'fixture':str(base),'fixtureAssets':asset,'sourceBasis':'current production closure plus current-view-context candidate; state setup injected, return button actual engine mouse input, no OS/Main','mainInvoked':False,'clientDllReferenced':False},indent=2)+'\n')
else:print('SOURCE_AND_ORIGINAL_ASSET_PINS_UNCHANGED')
