from pathlib import Path
import hashlib,json
for f,h in json.loads(Path("input-pins.json").read_text()).items():assert hashlib.sha256(Path(f).read_bytes()).hexdigest()==h,f
print("INPUT_PINS_UNCHANGED")
