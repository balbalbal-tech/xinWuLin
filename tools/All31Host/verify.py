from pathlib import Path
import hashlib,json
p=Path(__file__).resolve().parent;w=p.parent;m=json.loads((p/'manifest.json').read_text());n=0
for r in m['files']+m['runtime']:
 f=w/r['sourcePath'];b=f.read_bytes();assert len(b)==r['bytes'] and hashlib.sha256(b).hexdigest()==r['sha256'],str(f);n+=1
for r in m['supportFiles']:
 f=p/r['path'];b=f.read_bytes();assert len(b)==r['bytes'] and hashlib.sha256(b).hexdigest()==r['sha256'],str(f);n+=1
for r in m['dependencies']:assert hashlib.sha256((w/r['package']/'manifest.json').read_bytes()).hexdigest()==r['manifestSha256']
print(json.dumps({'status':'PASS','files':n,'hostSha256':m['summary']['compiled']['hostSha256']}))
