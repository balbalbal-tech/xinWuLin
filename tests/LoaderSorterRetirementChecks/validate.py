from pathlib import Path
import json,hashlib
from validate_contract import validate
P=Path(__file__).resolve().parent
for x in json.loads((P/'FILES.json').read_text()):
 b=(P/x['path']).read_bytes();assert len(b)==x['bytes'] and hashlib.sha256(b).hexdigest()==x['sha256']
r=json.loads((P/'ACTUAL-RECEIPT-PROJECTION.json').read_text())['results'];assert all(x['outer_exit']==0 and all(s['exit_code']==0 for s in x['stages']) for x in r.values())
validate(json.loads((P/'ACTUAL-REPORT.json').read_text()),(P/'ACTUAL-WORK.log').read_bytes(),(P/'ACTUAL-ENGINE.log').read_bytes(),r['native']['stages'][0]['exit_code'])
print('PASS published-byte and actual six-event evidence validation; no engine or compilation')
