from pathlib import Path
import json,hashlib
s=Path(__file__).resolve().parent;m=json.loads((s/'manifest.json').read_text())
for group in ('sources','inputs','references'):
 for path,sha in m[group].items():assert hashlib.sha256(Path(path).read_bytes()).hexdigest()==sha,path
print('ALL_GUIDE_DISPLAY_CANDIDATE_SOURCE_SHARED303_INPUT_PINS_MATCH')
