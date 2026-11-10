from pathlib import Path
import json,hashlib
p=Path(__file__).resolve().parent;m=json.loads((p/'manifest.json').read_text())
for group in ('sources','inputs','packages','references','composition'):
 for name,h in m[group].items():assert hashlib.sha256(Path(name).read_bytes()).hexdigest()==h,name
for name,item in m['resources'].items():
 link=p/name[6:];assert link.is_symlink() and link.resolve()==Path(item['original']).resolve();assert hashlib.sha256(link.read_bytes()).hexdigest()==item['sha256']
print('ALL_COMBINATION_SOURCE_SHARED_COMPOSITION_VENDOR_RESOURCE_PINS_MATCH')
