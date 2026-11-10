from pathlib import Path
import json,hashlib,sys
s=Path(__file__).resolve().parent;donor=s.parents[2]/'map-current-ui-direct-stage-20261108'
for name in ['source-pins.json','dependency-pins.json','data-pins.json','frozen-first-source-pins.json']:
 for p,h in json.loads((s/name).read_text()).items():assert hashlib.sha256(Path(p).read_bytes()).hexdigest()==h,p
assets=json.loads((donor/'receipt.json').read_text())['assetChecksums']
for p,h in assets.items():assert hashlib.sha256((donor/'assets'/p).read_bytes()).hexdigest()==h,p
if sys.argv[1]=='prepare':
 assert not(s/'approved-retry640-01.receipt.json').exists();assert (s/'assets').resolve()==(donor/'assets').resolve()
 (s/'approved-retry640-01.receipt.json').write_text(json.dumps({'inputs':46,'scope':'actual sourceHUD/Main caller/extracted gates/SourcePoint; surrounding containers are fixtures','assets':assets},indent=2)+'\n')
print('46_SOURCE_DATA_DEPENDENCY_AND_FROZEN4_PINS_UNCHANGED')
