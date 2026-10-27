#!/usr/bin/env python3
import pathlib,json,hashlib,subprocess,sys
p=pathlib.Path(__file__).resolve().parent;m=json.loads((p/'manifest.json').read_text());total=0
for r in m['files']:
 f=p/r['path'];assert f.is_file()and not f.is_symlink(),r['path'];b=f.read_bytes();assert len(b)==r['bytes']and hashlib.sha256(b).hexdigest()==r['sha256'],r['path'];total+=len(b)
assert len(m['files'])==m['fileCount']and total==m['totalBytes']
subprocess.run([sys.executable,str(p/'tools/validate_source.py')],check=True)
subprocess.run([sys.executable,'-m','unittest','discover','-s',str(p/'tests'),'-p','test_source.py'],check=True)
print(f'PASS {len(m["files"])} frozen files;6097 source identities;31maps; no Host or combat policy binding')
