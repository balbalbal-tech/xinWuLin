#!/usr/bin/env python3
from pathlib import Path
import hashlib,json,sys
root=Path(sys.argv[1]).resolve();m=json.loads((root/'PUBLIC_ALLOWLIST.json').read_text());payload=root/'overlay'
for row in m['files']:
 p=payload/row['path'];assert p.is_file() and p.stat().st_size==row['bytes'] and hashlib.sha256(p.read_bytes()).hexdigest()==row['sha256'],row['path']
base=payload/'verification/jiaye-storage-merged';index=json.loads((base/'EXECUTION_INDEX.json').read_text());statuses={}
for row in index['stages']:
 statuses[row['label']]=row['status']
 if 'execution.json' in row['files']:
  ex=json.loads((payload/row['files']['execution.json']['path']).read_text());assert ex['logSha256']==row['log']['originalSha256'];assert hashlib.sha256((payload/row['log']['path']).read_bytes()).hexdigest()==row['log']['normalizedSha256']
  if row['status']=='passed' and ex['commandKind']=='execution' and row['label']!='client-import-r1':assert ex['sourceUnchanged'] and ex['binariesUnchanged']
 assert row['status'] in ('passed','failed_preserved','incomplete_interrupted')
assert statuses['focused-build-r1']=='failed_preserved' and statuses['female-native-r1']=='failed_preserved' and statuses['gs36-tcp-r1']=='incomplete_interrupted'
for a,b in [('native-r1/inputs-before.json','native-r1/inputs-after-failed-batch.json'),('native-r2/inputs-before.json','native-r2/inputs-after.json')]:
 x=json.loads((base/'evidence'/a).read_text());y=json.loads((base/'evidence'/b).read_text());assert x['inputs']==y['inputs'] and x['count']==4980
p=json.loads((base/'IMPORT_PREPARATION.json').read_text());assert p['count']==13 and not p['includedInAuthoredOverlay']
for rel in m['productionFiles']:assert len([x for x in m['files'] if x['path']==rel])==1
print(json.dumps({'passed':True,'files':len(m['files']),'stages':len(index['stages']),'productionFiles':len(m['productionFiles']),'published':False,'scope':'Portable payload/index/hash consistency. Not a new execution of tests or reconstruction of private fixtures.'}))
