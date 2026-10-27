#!/usr/bin/env python3
"""Relocatable recorded-evidence verification; never starts game/server."""
import argparse,gzip,hashlib,json
from pathlib import Path
from evidence_io import read_bytes, verify_item, mutate_json
from replay_combat_wire import replay
from capability_redaction import assert_redacted
NAME='new-world-combat-runtime-qa-20261026'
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
 run=docs/'passed-run';process=read(run/'process-result.json');assert process['status']=='PASS_NEW_COMBAT1202_UI_AND_ACTUAL_HOST_RESTART_TOTAL270_ONCE' and process['allOwnedProcessesStopped'] and process['frozenInputsUnchanged'];assert len(process['hostRestarts'])==1
 restart=process['hostRestarts'][0];assert restart['previousPid']!=restart['newPid'] and restart['samePrivateSaveDirectory'] and restart['previousProcessExitedBeforeRestart']
 reports={}
 for phase in ('fresh','reopened'):
  pointer=read(run/phase/'pointer-result.json.gz');assert pointer['status']=='PASS_PENDING_COMBAT_AUDIT' and all(x['passed'] for x in pointer['checks']);assert pointer['productLogicOrStateModifiedByProbe'] is False and pointer['gpuPixelsVerified'] is False
  audit=read(run/phase/'native-source-audit.json');assert audit['status']=='PASS' and audit['errorCount']==0
  if phase=='fresh':assert audit['acceptedRoutes']==114 and audit['taskTransitions']==3 and audit['questPages']==4
  engine=(run/phase/'engine.log').read_text();assert not any(x.startswith(('ERROR:','SCRIPT ERROR:')) for x in engine.splitlines())
  reports[phase]=replay(frames(run/phase/'wire.jsonl.gz'),reopened=phase=='reopened')
 assert reports['fresh']['rewardReceiptSha256']==reports['reopened']['rewardReceiptSha256'] and reports['fresh']['combatInstanceId']==reports['reopened']['combatInstanceId']
 return {'status':'PASS_PORTABLE_ACTUAL_INPUT_AND_WIRE_EVIDENCE','files':len(inventory['files']),'actualRun':inventory['run'],'freshChecks':len(read(run/'fresh/pointer-result.json.gz')['checks']),'reopenedChecks':len(read(run/'reopened/pointer-result.json.gz')['checks']),'replay':reports,'windowsOrGpuPixelsClaimed':False,'gameOrServerStarted':False}
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('root',type=Path);a=p.parse_args();print(json.dumps(verify(a.root),indent=2))
