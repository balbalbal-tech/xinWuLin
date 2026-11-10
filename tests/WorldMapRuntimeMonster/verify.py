from pathlib import Path
import sys,json,hashlib
h=Path(__file__).resolve().parent;p=h/sys.argv[1]
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
pins=json.loads((p/'source-pins.json').read_text())
for f,v in pins.items():assert sha(Path(f))==v,f
if sys.argv[1]=='native':
 donor=h.parents[1].parent/'map-current-ui-direct-stage-20261108'
 asset=json.loads((donor/'receipt.json').read_text())['assetChecksums']
 for f,v in asset.items():assert sha(donor/'assets'/f)==v,f
 if sys.argv[2]=='prepare':
  assert not (p/'receipt.json').exists();(p/'assets').symlink_to(donor/'assets',target_is_directory=True)
  (p/'receipt.json').write_text(json.dumps({'sourcePins':pins,'assets':asset,'scope':'real pose state and Main provider/owner extracted into dependency shell; not fullMain'},indent=2)+'\n')
print('SOURCE_AND_ASSET_PINS_VERIFIED')
