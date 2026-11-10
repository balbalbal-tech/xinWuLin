from pathlib import Path
import json,hashlib
p=Path(__file__).resolve().parent;r=p.parents[1]
for n,h in json.loads((p/'input-pins.json').read_text()).items():assert hashlib.sha256((r/n).read_bytes()).hexdigest()==h,n
print("VERIFIED four existing production partials + isolated candidate, fixture and scene inputs")
