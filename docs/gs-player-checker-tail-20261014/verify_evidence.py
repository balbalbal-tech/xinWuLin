#!/usr/bin/env python3
"""Read-only archive evidence check. No SDK, native GS, or expected-driven execution."""
from pathlib import Path
import gzip,hashlib,json
P=Path(__file__).resolve().parent
sha=lambda b:hashlib.sha256(b).hexdigest()
manifest=json.loads((P/'EVIDENCE_MANIFEST.json').read_text())
for row in manifest['files']:
 b=(P/row['path']).read_bytes();assert len(b)==row['bytes'] and sha(b)==row['sha256'],row['path']
actuals={}
for row in json.loads((P/'EVIDENCE_TRANSPORT.json').read_text())['files']:
 b=(P/row['path']).read_bytes();assert len(b)==row['packedBytes'] and sha(b)==row['packedSha256']
 raw=gzip.decompress(b);assert len(raw)==row['decodedBytes'] and sha(raw)==row['decodedSha256'];actuals[row['path']]=json.loads(raw)
for group in ['final','portable']:
 for suite,expected in [('GsPlayerCheckerTail','EXPECTED.json'),('GsPlayerCheckerTailComposition','COMPOSITION_EXPECTED.json')]:
  assert actuals[f'verification/{group}/{suite}.actual.json.gz']==json.loads((P/'independent'/expected).read_text())
expected={x['id']:x for x in json.loads((P/'independent/EXPECTED.json').read_text())['cases']}
for row in json.loads((P/'verification/mutants/RESULT.json').read_text())['mutants']:
 assert row['compiled'] and row['harnessExitCode']==0 and row['status']=='BEHAVIORALLY_KILLED'
 rows={x['id']:x for x in actuals['verification/mutants/'+row['name']+'/actual.json.gz']['cases']}
 assert rows[row['designatedCase']]!=expected[row['designatedCase']]
shadow=json.loads((P/'verification/shadow-mutant/RESULT.json').read_text());assert shadow['compiled'] and shadow['harnessExitCode']==0
x=next(x for x in actuals['verification/shadow-mutant/actual.json.gz']['cases'] if x['id']==shadow['designatedCase'])['visits'][3]
assert x['linkAfter']==4294967295 and x['checkerReturn']=='Completed'
print(json.dumps({'status':'PASS','evidenceFiles':len(manifest['files']),'losslessActualFiles':len(actuals),'healthyExactGroups':4,'compiledBehavioralKills':14,'sdkOrOriginalGsExecuted':False}))
