#!/usr/bin/env python3
"""Read-only independent receipt/source pin review. Does not run SDK or native code."""
from pathlib import Path
import hashlib,importlib.util,json
R=Path('/tmp/jianxia-current-runtime-20261014')
A=Path('/tmp/jianxia-final-host-all-codecs-reproduction-20261014')
O=Path(__file__).resolve().parent

def require(x,m):
 if not x:raise ValueError(m)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def pin(p):return {'path':str(p),'sha256':sha(p),'bytes':p.stat().st_size}
# Exact expected identities frozen by the production test guard; reviewer has
# read each source assertion, including the five malformed-envelope cases.
f=R/'tests/MobileBootstrapHost/expected-tests.json'
require(sha(f)=='5ee7784ae350828bff5220cbe6d7625fe0532720d95296364145c8bf9a259646','Expected collection identity')
names=json.loads(f.read_text());require(len(names['host'])==37 and len(names['client'])==21,'Fixed coverage')
for z in names.values():require(len(z)==len(set(z)),'Duplicate test IDs')
rows=[]
for cfg in ['debug','release']:
 h=A/f'host-{cfg}/RESULT.json';c=A/f'client-only-{cfg}.log'
 host=json.loads(h.read_text());client=json.loads(c.read_text())
 for kind,result in [('host',host),('client',client)]:
  require(result['status']=='PASS' and type(result['tests']) is int and result['tests']==len(names[kind]) and result['passed']==names[kind],f'{cfg}/{kind} precise coverage')
 require(host['projectionSha256']=='f9542071fedb02c83500ae44eb44795d0849601dd3c0c9510185eb55103ba8b2','Actual fixture identity')
 require(host['profile']=='gs-business-lua55-mobile-decompressed-bootstrap-v1','Profile')
 require(host['diagnostics']['LegacyTickerActive'] is False,'Legacy ticker active')
 require(client['productionHostRun'] is False and client['nativeLuaLoaded'] is False,'Synthetic vs actual boundary')
 b=A/f'build-{cfg}.log';text=b.read_text();require('0 Warning(s)' in text and '0 Error(s)' in text,f'{cfg} build warnings/errors')
 rows.append({'configuration':cfg,'host':pin(h),'client':pin(c),'build':pin(b),'hostTests':37,'clientTests':21})
require(not list(A.glob('**/private-save*')),'Private store not cleaned')
# Freeze final bytes independently of the earlier stale integration manifest.
m=json.loads((R/'HOST_INTEGRATION_CANDIDATE_MANIFEST.json').read_text());source=[]
for x in m['files']:
 p=R/x['path'];y={'path':x['path'],'sha256':sha(p),'bytes':p.stat().st_size,'matches_earlier_manifest':sha(p)==x['sha256']}
 if x['baseline']:
  q=R/'inspection-baseline'/x['path'];raw=q.read_bytes();v=x['baseline']
  require(sha(q)==v['sha256'] and hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()==v['blobSha'],'Baseline identity')
  y['baseline']=v
 source.append(y)
for rel in ['tests/MobileBootstrapHost/verify_results.py','tests/MobileBootstrapHost/expected-tests.json']:
 p=R/rel;source.append({'path':rel,'sha256':sha(p),'bytes':p.stat().st_size,'new_guard_file':True})
pe=[]
for cfg in ['Debug','Release']:
 for name in ['Jianxia2.BusinessHost.Tests.dll','Jianxia2.BusinessHost.dll','Jianxia2.Shared.dll','MobileWorldProtocol.dll','GsFoundation.MobileRegionSampling.dll','GsFoundation.Lifecycle.dll']:
  p=R/f'tests/MobileBootstrapHost/bin/{cfg}/net8.0'/name
  if p.exists():pe.append(pin(p))
assets=[]
for p in R.glob('**/obj/project.assets.json'):
 if any(part in ['validation','inspection-baseline'] for part in p.parts):continue
 d=json.loads(p.read_text());require(not any(v.get('type')=='package' for v in d.get('libraries',{}).values()),'Unexpected package '+str(p));assets.append(pin(p))
report={'status':'PASS_INDEPENDENT_FINAL_SOURCE_AND_ACTUAL_RECEIPT_REVIEW','actual':rows,'final_source_files':source,'pe':pe,'zero_package_asset_graphs':assets,'private_test_stores_cleaned':True,'earlier_integration_manifest_stale':any(not x.get('matches_earlier_manifest',True) for x in source),'sdk_run_by_reviewer':False,'original_gs_run':False,'scope':'Final bounded headless NEW profile, actual managed Host/TCP/native bridge. No Unity/Godot rendering or full original mobile/GS interoperability.'}
(O/'FINAL_REVIEW_RESULT.json').write_text(json.dumps(report,indent=2)+'\n')
print(json.dumps({'status':report['status'],'sourceFiles':len(source),'actualEach':'37realHost+21syntheticClient','packages':0,'staleEarlierManifest':report['earlier_integration_manifest_stale']},indent=2))
