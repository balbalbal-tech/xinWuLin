#!/usr/bin/env python3
"""Relocatable recorded-evidence verification; never starts game/server."""
import argparse,gzip,hashlib,json
from pathlib import Path
from evidence_io import read_bytes, verify_item, mutate_json
from replay_combat_wire import replay as combat_replay
from replay_guide_wire import replay, compare_reopen
from capability_redaction import assert_redacted
NAME='new-world-source-motion-runtime-qa-20261026'
def read(path):
 data=read_bytes(path)
 return json.loads(data)
def frames(path):return [json.loads(x) for x in read_bytes(path).decode().splitlines()]
def verify(root):
 root=Path(root);docs=root/'docs'/NAME;inventory=read(docs/'evidence-inventory.json')
 for item in inventory['files']:
  p=verify_item(root,item)
  if p.name.endswith('.json.gz') or p.suffix=='.json':assert_redacted(read(p))
  elif p.name.endswith('.jsonl.gz'):
   for row in frames(p):assert_redacted(row)
 run=docs/'passed-run';process=read(run/'process-result.json');assert process['status']=='PASS_NEW_SOURCE_MOTION_AND_GUIDE1203_TOTAL920_ONCE' and process['allOwnedProcessesStopped'] and process['frozenInputsUnchanged'];assert len(process['hostRestarts'])==1
 restart=process['hostRestarts'][0];assert restart['previousPid']!=restart['newPid'] and restart['samePrivateSaveDirectory'] and restart['previousProcessExitedBeforeRestart']
 for phase in ('fresh','reopened'):
  audit=read(docs/'independent/new-world-source-motion-native-independent-review-20261026'/(phase+'.json'));assert audit['status']=='PASS' and audit['errorCount']==0
 reports={}
 for phase in ('fresh','reopened'):
  pointer=read(run/phase/'pointer-result.json.gz');assert pointer['status']=='PASS_PENDING_GUIDE_AUDIT' and all(x['passed'] for x in pointer['checks']);assert pointer['productLogicOrStateModifiedByProbe'] is False and pointer['gpuPixelsVerified'] is False
  engine=(run/phase/'engine.log').read_text();assert not any(x.startswith(('ERROR:','SCRIPT ERROR:')) for x in engine.splitlines())
  reports[phase]=replay(frames(run/phase/'wire.jsonl.gz'),reopened=phase=='reopened')
 compare_reopen(reports['fresh'],reports['reopened'])
 from replay_motion_poses_r2 import verify as verify_poses
 from verify_motion_lifecycle_v2 import verify as verify_lifecycle
 motion_report=read(run/'fresh/pointer-result.json.gz')
 pose_result=verify_poses(motion_report,frames(run/'fresh/wire.jsonl.gz'))
 life_result=verify_lifecycle(motion_report)
 prerequisite=combat_replay(frames(run/'fresh/wire.jsonl.gz'))
 pointer=read(run/'fresh/pointer-result.json.gz')
 notices=pointer['guideReplacementNoticeObservations'];assert len(notices)>=2 and all(n['visible'] and n['globalRect'][3]>=48 and n['text']=='NEW测试替代：暂不执行原陪同/战斗剧情，仅确认Guide2地点' for n in notices)
 captions=pointer['guideExploreCaptionObservations'];assert captions and all(n['visible'] and n['fullyEnclosed'] and n['actualLabelText']==n['expectedText']==n['buttonDeclaredText']=='NEW测试替代\n暂不执行原陪同/战斗剧情\n仅确认Guide2地点' for n in captions)
 assert reports['fresh']['totalExperience']==reports['reopened']['totalExperience']==920 and reports['fresh']['newCommits']==3 and reports['reopened']['newCommits']==0
 return {'status':'PASS_PORTABLE_ACTUAL_INPUT_AND_WIRE_EVIDENCE','files':len(inventory['files']),'actualRun':inventory['run'],'freshChecks':len(read(run/'fresh/pointer-result.json.gz')['checks']),'reopenedChecks':len(read(run/'reopened/pointer-result.json.gz')['checks']),'replay':reports,'motionPoses':pose_result,'lifecycle':life_result,'windowsOrGpuPixelsClaimed':False,'gameOrServerStarted':False}
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('root',type=Path);a=p.parse_args();print(json.dumps(verify(a.root),indent=2))
