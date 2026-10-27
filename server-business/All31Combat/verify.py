#!/usr/bin/env python3
"""Verify this frozen source package and its exact pre-existing dependencies; no Host mutation."""
import hashlib,json,pathlib
p=pathlib.Path(__file__).resolve().parent
for folder,expected in [(p,None),(p.parent/'new-world-all31-combat-registry-20261026','3a18f9e39b91ae3348e1fc7e163daf8a0cf3053b10c524d8b2ebeb1aa6ee7224'),(p.parent/'new-world-combat-restore-20261026','e98af99a46b6feb0192fd15aab92a06944fed996d31c0634cfca0387b481f925')]:
 manifest=(folder/'manifest.json').read_bytes()
 if expected:assert hashlib.sha256(manifest).hexdigest()==expected,(folder,'manifest')
 doc=json.loads(manifest)
 for row in doc['files']:
  f=folder/row['path'];data=f.read_bytes()
  assert len(data)==row['bytes'] and hashlib.sha256(data).hexdigest()==row['sha256'],str(f)
 print(json.dumps({'folder':folder.name,'status':'PASS','files':len(doc['files'])}))
