"""Relocatable offline All31 evidence verification; no engine/server or private save."""
import argparse,gzip,hashlib,json,sys,tempfile
from pathlib import Path
from evidence_io import read_bytes, verify_item, mutate_json
from replay_all31_wire import replay,compare_reopen
from capability_redaction import assert_redacted
NAME='new-world-all31-normal-input-qa-20261026'
def read(p):
 return json.loads(read_bytes(p))
def frames(p):return [json.loads(x) for x in read_bytes(p).decode().splitlines()]
def verify(root):
 root=Path(root);d=root/'docs'/NAME;t=root/'tools'/NAME;inventory=read(d/'evidence-inventory.json')
 for item in inventory['files']:
  p=verify_item(root,item)
  if p.name.endswith('.json.gz') or p.suffix=='.json':assert_redacted(read(p))
  elif p.name.endswith('.jsonl.gz'):
   for row in frames(p):assert_redacted(row)
 sys.path.insert(0,str(t/'coverage-fixture/scripts'));from verify import load_fixture,verify_all,verify_map
 fixture=load_fixture(t/'coverage-fixture/expected-coverage.json');results={}
 for name in ('smoke-fresh','smoke-reopened','full-fresh','full-reopened'):
  audit=read(d/'independent/new-world-all31-native-independent-review-20261026'/(name+'.json'));assert audit['status']=='PASS' and audit['errorCount']==0

 with tempfile.TemporaryDirectory(prefix='all31-portable-input-') as temporary:
  workspace=Path(temporary);plan=read(d/'coverage-plan.json');(workspace/NAME).mkdir();(workspace/NAME/'coverage-plan.json').write_text(json.dumps(plan))
  reg=workspace/plan['registryPath'];reg.parent.mkdir(parents=True);reg.write_bytes(read_bytes(d/'public-inputs/registry.json.gz'))
  cfg=workspace/'experimental-road170-profile-integration-20261026/overlay/config/configured-world/maps.NEW168-170.v1.json';cfg.parent.mkdir(parents=True);cfg.write_bytes((d/'public-inputs/maps.json').read_bytes())
  for stage in ('smoke','full'):
   run=d/(stage+'-run');process=read(run/'process-result.json');expected='PASS_NEW_ALL31_SMOKE_ONLY_NOT_FULL31' if stage=='smoke' else 'PASS_NEW_ALL31_NORMAL_INPUT_AND_ACTUAL_HOST_RESTART_HP75_TOTAL920'
   assert process['status']==expected and process['acceptanceStage']==stage and process['allOwnedProcessesStopped'] and process['frozenInputsUnchanged'];assert len(process['hostRestarts'])==1
   restart=process['hostRestarts'][0];assert restart['previousPid']!=restart['newPid'] and restart['previousProcessExitedBeforeRestart'] and restart['samePrivateSaveDirectory']
   phases={}
   for phase in ('fresh','reopened'):
    pointer=read(run/phase/'pointer-result.json.gz');assert all(c['passed'] for c in pointer['checks']) and pointer['productLogicOrStateModifiedByProbe'] is False and pointer['gpuPixelsVerified'] is False
    assert pointer['status']==('PASS_PENDING_ALL31_SMOKE_AUDIT' if stage=='smoke' else 'PASS_PENDING_GUIDE_AUDIT')
    assert not any(x.startswith(('ERROR:','SCRIPT ERROR:')) for x in (run/phase/'engine.log').read_text().splitlines())
    phases[phase]=replay(frames(run/phase/'wire.jsonl.gz'),reopened=phase=='reopened',workspace=workspace,stage=stage)
   compare_reopen(phases['fresh'],phases['reopened']);pointer=read(run/'fresh/pointer-result.json.gz');observations=pointer['all31MapObservations']
   if stage=='full':
    verify_all(observations,fixture);assert len(pointer['all31TransitionGroundInput'])==31 and all(x['status']=='PASS' and x['moveDelta']==x['attackDelta']==0 for x in pointer['all31TransitionGroundInput'])
    readonly=[x for o in observations for x in o['readonlyObservations']];assert len(readonly)==9
    expected_readonly={e for m in fixture['maps'] for e in m['readonlyEntityIds']};assert {x['entityId'] for x in readonly}==expected_readonly
    assert all(type(x['entityId']) is int and x['sourceNumericId']==x['entityId'] and x['actualName'] and x['readonlyReason'] and x['identityVisibleInTree'] and x['hasHealthNode'] is False for x in readonly)
    assert len([o for o in observations if not o['healthEntityIds']])==12 and len(next(o for o in observations if o['mapId']==36)['healthEntityIds'])==930
    assert sum(len(o['healthEntityIds']) for o in observations)==6088
    captions=pointer['guideExploreCaptionObservations'];assert captions and all(c['visible'] and c['fullyEnclosed'] and c['actualLabelText']==c['expectedText']==c['buttonDeclaredText']=='NEW测试替代\n暂不执行原陪同/战斗剧情\n仅确认Guide2地点' for c in captions)
   else:
    assert {o['mapId'] for o in observations}=={1,2,36,67,168,170}
    for observation in observations:verify_map(observation,fixture)
   results[stage]=phases
 return {'status':'PASS_PORTABLE_ALL31_FULL_AND_SEPARATE_SMOKE','files':len(inventory['files']),'results':results,'gameOrServerStarted':False,'windowsOrGpuPixelsClaimed':False,'sourcePortal78IndividuallyTested':False}
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('root',type=Path);a=p.parse_args();print(json.dumps(verify(a.root),indent=2))
