from pathlib import Path
import sys,json,hashlib
h=Path(__file__).resolve().parent;donor=h.parents[2]/'map-current-ui-direct-stage-20261108'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
pins=json.loads((h/'source-pins.json').read_text())
for f,v in pins.items():assert sha(Path(f))==v,f
assets=json.loads((donor/'receipt.json').read_text())['assetChecksums']
for f,v in assets.items():assert sha(donor/'assets'/f)==v,f
if sys.argv[1]=='prepare':
 assert not(h/'receipt.json').exists();(h/'assets').symlink_to(donor/'assets',target_is_directory=True)
 (h/'receipt.json').write_text(json.dumps({'sourcePins':pins,'assets':assets,'scope':'frozen74+300 dependency reader, new selected cyan/explicit scroll UI; not fullMain'},indent=2)+'\n')
print('49_SOURCE_AND_ASSET_PINS_UNCHANGED')
