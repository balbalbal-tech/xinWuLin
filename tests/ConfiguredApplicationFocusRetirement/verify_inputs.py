from pathlib import Path
import json,hashlib
p=Path(__file__).resolve().parent;r=p.parents[1]
for n,h in json.loads((p/'input-pins.json').read_text()).items():
 f=Path(n) if Path(n).is_absolute() else r/n
 assert hashlib.sha256(f.read_bytes()).hexdigest()==h,n
print("VERIFIED actual SourceMotion partial, explicit adapters, scenario and Godot4.6.3 API inputs")
