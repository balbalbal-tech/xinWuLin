"""All frozen auditors execute unchanged from an isolated reconstructed public workspace."""
from pathlib import Path
from evidence_io import read_bytes, verify_item, mutate_json
import gzip,json,sys
from replay_all31_wire import replay,compare_reopen
from replay_all31_motion_poses import verify as poses
from verify_all31_motion_facing import verify as facing
from verify_all31_motion_lifecycle import verify as lifecycle
from capability_redaction import assert_redacted
D=Path(sys.argv[1]);Q=Path(__file__).resolve().parent;ROOT=Q.parent
sys.path.insert(0,str(Q/'coverage-fixture/scripts'))
from verify import load_fixture,verify_all

def read(p):
 return json.loads(read_bytes(p))
def rows(p):return [json.loads(line) for line in read_bytes(p).decode().splitlines()]
run=D/'full-run';process=read(run/'process-result.json')
assert process['status']=='PASS_NEW_ALL31_SOURCE_MOTION_FULL31_HP75_TOTAL920_ACTUAL_RESTART'
assert process['acceptanceStage']=='full' and process['allOwnedProcessesStopped'] and process['frozenInputsUnchanged']
assert len(process['hostRestarts'])==1
restart=process['hostRestarts'][0]
assert restart['previousPid']!=restart['newPid'] and restart['previousProcessExitedBeforeRestart'] and restart['samePrivateSaveDirectory']
results={};traces={};wires={}
for phase in ('fresh','reopened'):
 p=read(run/phase/'pointer-result.json.gz');w=rows(run/phase/'wire.jsonl.gz');assert_redacted(p);assert_redacted(w)
 assert p['status']=='PASS_PENDING_GUIDE_AUDIT' and all(c['passed'] for c in p['checks'])
 assert p['productLogicOrStateModifiedByProbe'] is False and p['gpuPixelsVerified'] is False
 assert not any(x.startswith(('ERROR:','SCRIPT ERROR:')) for x in (run/phase/'engine.log').read_text().splitlines())
 results[phase]=replay(w,reopened=phase=='reopened',workspace=ROOT,stage='full');traces[phase]=p;wires[phase]=w
compare_reopen(results['fresh'],results['reopened'])
p=traces['fresh'];w=wires['fresh'];fixture=load_fixture(Q/'coverage-fixture/expected-coverage.json');obs=p['all31MapObservations']
coverage=verify_all(obs,fixture)
assert len(p['all31TransitionGroundInput'])==31 and all(x['status']=='PASS' and x['moveDelta']==x['attackDelta']==0 for x in p['all31TransitionGroundInput'])
readonly=[x for o in obs for x in o['readonlyObservations']]
assert len(readonly)==9 and {x['entityId'] for x in readonly}=={e for m in fixture['maps'] for e in m['readonlyEntityIds']}
assert all(type(x['entityId']) is int and x['sourceNumericId']==x['entityId'] and x['actualName'] and x['readonlyReason'] and x['identityVisibleInTree'] and not x['hasHealthNode'] for x in readonly)
assert sum(len(o['healthEntityIds']) for o in obs)==6088
assert len([o for o in obs if not o['healthEntityIds']])==12
assert len(next(o for o in obs if o['mapId']==36)['healthEntityIds'])==930
assert all(c['visible'] and c['fullyEnclosed'] and c['actualLabelText']==c['expectedText']==c['buttonDeclaredText']=='NEW测试替代\n暂不执行原陪同/战斗剧情\n仅确认Guide2地点' for c in p['guideExploreCaptionObservations'])
negative=p['motionCooldownNegativeTiming'];assert len(negative)==1;n=negative[0]
a,b=n['acceptedRequest'],n['negativeRequest'];request=b['payload'];result=n['result']
assert result['code']=='Rejected:cooldown' and result['requestSequence']==request['requestSequence'] and request['entityId']==100046423
interval=(b['seconds']-a['seconds'])*1000;assert 0<interval<750 and abs(interval-n['actualWireIntervalMilliseconds'])<1e-6
byseq={r['seq']:r for r in w};assert byseq[a['seq']]==a and byseq[b['seq']]==b
assert any(r['direction']=='s2c' and r['opcode']==63030 and r['payload']==result for r in w)
assert len(p['motionQuiescentBaselines'])==13
for baseline in p['motionQuiescentBaselines']:
 assert baseline['renderServerError']<1e-5 and baseline['stableFrames']>=3 and baseline['stableMilliseconds']>=200 and baseline['productStateModified'] is False
out={'status':'PASS_PORTABLE_ALL31_SOURCE_MOTION_FULL31_RESTART','authority':results,'motionPoses':poses(p,w,workspace=ROOT),'motionFacing':facing(p,w),'motionLifecycle':lifecycle(p,w),'cooldownIntervalMilliseconds':interval,'coverage':coverage,'windowsOrGpuPixelsClaimed':False,'originalEscortRestored':False}
print(json.dumps(out))
