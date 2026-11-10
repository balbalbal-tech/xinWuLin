from pathlib import Path
import json,hashlib,sys
s=Path(__file__).resolve().parent;donor=s.parents[2]/'map-current-ui-direct-stage-20261108'
for a,h in json.loads((s/'source-pins.json').read_text()).items():assert hashlib.sha256(Path(a).read_bytes()).hexdigest()==h,a
assets=json.loads((donor/'receipt.json').read_text())['assetChecksums']
for p,h in assets.items():assert hashlib.sha256((donor/'assets'/p).read_bytes()).hexdigest()==h,p
if sys.argv[1]=='prepare':
 assert not(s/'fixed03.receipt.json').exists();assert (s/'assets').resolve()==(donor/'assets').resolve()
 (s/'fixed03.receipt.json').write_text(json.dumps({'inputs':40,'scope':'candidate explicit Refresh; identical Probe and original baseline preserved','assets':assets},indent=2)+'\n')
print('40_SOURCE_AND_ASSET_PINS_UNCHANGED')
