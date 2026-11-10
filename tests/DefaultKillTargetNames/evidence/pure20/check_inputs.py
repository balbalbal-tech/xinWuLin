from pathlib import Path
import json,hashlib
p=Path(__file__).resolve().parent;m=json.loads((p/'manifest.json').read_text())
for group in ('sources','inputs'):
 for name,h in m[group].items():assert hashlib.sha256(Path(name).read_bytes()).hexdigest()==h,name
print('ALL_SOURCE_AND_PREPARATION_PINS_MATCH')
