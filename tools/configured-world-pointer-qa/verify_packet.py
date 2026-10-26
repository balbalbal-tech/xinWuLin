#!/usr/bin/env python3
"""Read-only frozen acceptance verification. No engine, listener, build or network."""
from pathlib import Path
import json,gzip,hashlib,collections,ast
ROOT=Path(__file__).resolve().parents[2]
DOC=ROOT/'docs/configured-world-pointer-acceptance-20261026'
SHA=lambda b:hashlib.sha256(b).hexdigest()
def load(rel):
 p=DOC/rel;b=p.read_bytes();return json.loads(gzip.decompress(b) if p.suffix=='.gz' else b)
def lines(rel):return gzip.decompress((DOC/rel).read_bytes()).decode().splitlines()
def tokens(value):
 if isinstance(value,dict):
  for k,v in value.items():
   if k.lower()=='accesstoken':assert v=='[REDACTED]','unredacted access token'
   tokens(v)
 elif isinstance(value,list):
  for v in value:tokens(v)
def main():
 manifest=load('packet-manifest.json');count=0
 for row in manifest['files']:
  rel=Path(row['path']);assert not rel.is_absolute() and '..' not in rel.parts
  assert not any(x in {'bin','obj','isolated-save','.godot'} for x in rel.parts)
  assert rel.suffix.lower() not in {'.dll','.pdb','.exe','.so','.zip','.token'}
  p=ROOT/rel;assert p.is_file() and not p.is_symlink(),str(p);b=p.read_bytes();assert len(b)==row['bytes'] and SHA(b)==row['sha256'],str(rel)
  if 'uncompressedSha256' in row:
   raw=gzip.decompress(b) if p.suffix=='.gz' else b
   assert SHA(raw)==row['uncompressedSha256'] and len(raw)==row['uncompressedBytes']
  if p.suffix=='.py':ast.parse(b.decode(),filename=str(rel))
  count+=1
 summary=load('summary.json');provenance=load('tested-provenance.json');warning=load('warning-audit.json')
 assert summary['status']=='PASS' and summary['maps']==[25,8,35] and summary['probeElapsedMilliseconds']==31015
 assert provenance['testedWorldCodeCommit']=='703a35ef583f58390e02f07d037593750535a3ee'
 assert provenance['testedClientDllSha256']=='8a55654f58e0206ee67b50dedc84614ca1e2719603a2de6646287246f7322991'
 assert provenance['testedHostDllSha256']=='48fb0587498fc7599609869113463356ee17bc03c97875a008318224918a12ef'
 assert not provenance['laterCandidateAssemblyTested'] and all(not x for x in summary['scopeLimits'].values())
 checked=[]
 for rid,expected in [('20261026T114539Z','pointer_arrival_timeout'),('20261026T115410Z','wire_move_target_matches_projected_pointer'),('20261026T120834Z',None)]:
  base='evidence/'+rid+'/';r=load(base+'pointer-result.json.gz');p=load(base+'process-result.json');wire=[json.loads(x) for x in lines(base+'wire.jsonl.gz')];tokens(r);tokens(wire)
  assert all(x['payload']['accessToken']=='[REDACTED]' for x in wire if x['opcode']==63000)
  assert p['allOwnedProcessesStopped']
  if expected:
   assert r['status']=='FAIL' and r['failedCheck']==expected and p['engineExit']==1
  else:
   a=load(base+'navigation-audit.json');assert a['status']=='PASS' and not a['errors'] and a['errorCount']==0
   assert (a['authoritativeSamples'],a['acceptedRoutes'],a['renderedSamples'],a['renderSegments'])==(280,45,954,950)
   assert r['status']=='PASS_PENDING_OFFLINE_NAVIGATION_AUDIT' and p['status']=='PASS' and p['engineExit']==p['navigationAuditExit']==0
   assert len(r['checks'])==3051 and len(set(x['name'] for x in r['checks']))==27 and all(x['passed'] for x in r['checks'])
   assert len(r['clicks'])==51 and len(r['mouseCoordinateObservations'])==58 and len(r['samples'])==954
   assert sum(x['direction']=='c2s' and x['opcode']==63002 for x in wire)==49
   text=(DOC/base/'engine.log').read_text();ws=[x for x in text.splitlines() if x.startswith('WARNING:')]
   assert len(ws)==1 and ws[0]==warning['warning'] and not any(x.startswith(('ERROR:','SCRIPT ERROR:')) for x in text.splitlines())
   assert text.index('POINTER_PHASE disconnect_pending_pointer_then_normal_reconnect')<text.index('WARNING:')<text.rindex('MAP_LOADED id=10035')<text.index('POINTER_RESULT')
   assert warning['disconnectControlNonce']==warning['observerArmedNonce']==warning['observerAcknowledgedNonce']==27249
   assert wire[408]['opcode']==63002 and wire[409]['opcode']==63000 and wire[409]['session']==2 and wire[410]['payload']['position']['mapEpoch']==5
   assert wire[464]['opcode']==63002 and wire[467]['opcode']==63003
  checked.append({'runId':rid,'classification':'PASS' if expected is None else 'RETAINED_QA_ONLY_FAILURE','allOwnedProcessesStopped':True})
 result={'status':'PASS','manifestFilesVerified':count,'runs':checked,'warning':'EXPECTED_INJECTED_DISCONNECT_ONLY','tokenFields':'ALL_REDACTED','scope':'frozen evidence verification, not a new product runtime test','engineStarted':False,'listenersStarted':False,'gitOrProductModified':False}
 print(json.dumps(result,indent=2))
if __name__=='__main__':main()
