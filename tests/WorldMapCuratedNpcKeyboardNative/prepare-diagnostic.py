from pathlib import Path
import hashlib,json,sys
here=Path(__file__).resolve().parent
base=here.parents[2]/'map-current-ui-direct-stage-20261108'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
pins=json.loads((here/'diagnostic-source-pins.json').read_text())
for p,h in pins.items():assert sha(Path(p))==h,p
for p,h in json.loads((here/'data-pins.json').read_text()).items():assert sha(Path(p))==h,p
asset=json.loads((base/'receipt.json').read_text())['assetChecksums']
for p,h in asset.items():assert sha(base/'assets'/p)==h,p
if sys.argv[1]=='prepare':
 assert not (here/'diagnostic-receipt.json').exists()
 assert (here/'assets').resolve()==(base/'assets').resolve()
 (here/'diagnostic-receipt.json').write_text(json.dumps({'currentSources':pins,'fixture':str(base),'fixtureAssets':asset,'sourceBasis':'frozen curated204 candidate closure; actual popup keyboard supplement, not OS input delivery','mainInvoked':False,'clientDllReferenced':False},indent=2)+'\n')
else:print('SOURCE_AND_ORIGINAL_ASSET_PINS_UNCHANGED')
