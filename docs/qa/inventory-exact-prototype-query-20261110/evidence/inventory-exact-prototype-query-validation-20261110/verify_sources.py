from pathlib import Path
import json,hashlib
p=Path(__file__).resolve().parent
for f,h in json.loads((p/'prepared-inputs.json').read_text()).items():assert hashlib.sha256(Path(f).read_bytes()).hexdigest()==h,f
print('EXACT_QUERY_PINS_OK_NO_NATIVE_OR_SERVER_TARGET')
