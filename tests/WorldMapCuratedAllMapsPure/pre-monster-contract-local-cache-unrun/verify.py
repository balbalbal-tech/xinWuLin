from pathlib import Path
import hashlib,json,sys
here=Path(__file__).resolve().parent
assert Path.cwd()==here and (here/'first-01.started').is_file()
for name in ['source-pins.json','fixture-pins.json','input-pins.json']:
 for p,h in json.loads((here/name).read_text()).items():assert hashlib.sha256(Path(p).read_bytes()).hexdigest()==h,p
print('PRODUCTION_FIXTURE_INPUT_PINS_MATCH')
