from pathlib import Path
import json,hashlib,shutil
p=Path(__file__).resolve().parent
for f,h in json.loads((p/'asset-pins.json').read_text()).items():
 s=Path(f);assert hashlib.sha256(s.read_bytes()).hexdigest()==h,f
 relative=s.relative_to(Path("/workspace/scratch/82170c2f696a/inventory-fragment-native-validation-20261110"));t=p/relative;t.parent.mkdir(parents=True,exist_ok=True)
 if t.exists():assert hashlib.sha256(t.read_bytes()).hexdigest()==h,str(t)
 else:shutil.copy2(s,t)
 assert hashlib.sha256(t.read_bytes()).hexdigest()==h,str(t)
print('15_RESOURCE_IDENTITIES_COPIED_WITHIN_GUARD')
