from pathlib import Path
import json,hashlib
s=Path(__file__).resolve().parent;m=json.loads((s/'manifest.json').read_text())
for group in ('sources','inputs','references','packages'):
 for path,sha in m[group].items():assert hashlib.sha256(Path(path).read_bytes()).hexdigest()==sha,path
for path,item in m['resources'].items():
 p=s/path[6:];assert p.is_symlink() and p.resolve()==Path(item['original']).resolve();assert hashlib.sha256(p.read_bytes()).hexdigest()==item['sha256'],path
print('ALL_GUIDE_DISPLAY_NATIVE_SOURCES_SHARED_PACKAGES_RESOURCES_MATCH')
