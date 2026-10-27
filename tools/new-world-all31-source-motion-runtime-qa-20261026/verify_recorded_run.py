"""Portable proof replay. Does not start any game/server or consume private saves."""
import argparse,gzip,hashlib,json,shutil,subprocess,sys,tempfile
from pathlib import Path
from evidence_io import read_bytes, verify_item, mutate_json
from capability_redaction import assert_redacted
NAME='new-world-all31-source-motion-runtime-qa-20261026'
BASE='new-world-all31-normal-input-qa-20261026'
def read(p):
 return json.loads(read_bytes(p))
def verify(root):
 root=Path(root).resolve();d=root/'docs'/NAME;t=root/'tools'/NAME;inventory=read(d/'evidence-inventory.json')
 for item in inventory['files']:
  p=verify_item(root,item)
  if p.name.endswith('.json.gz') or p.suffix=='.json':assert_redacted(read(p))
  elif p.name.endswith('.jsonl.gz'):
   for line in read_bytes(p).decode().splitlines():assert_redacted(json.loads(line))
 for phase in ('fresh','reopened'):
  native=read(d/'independent/new-world-all31-source-motion-independent-review-20261026'/('native-'+phase+'.json'))
  assert native['status']=='PASS' and native['errorCount']==0 and native['navigationRulesRelaxed'] is False
 with tempfile.TemporaryDirectory(prefix='all31-motion-portable-') as temp:
  workspace=Path(temp);q=workspace/NAME;shutil.copytree(t,q)
  plan=read(d/'coverage-plan.json');(workspace/BASE).mkdir();(workspace/BASE/'coverage-plan.json').write_text(json.dumps(plan))
  reg=workspace/plan['registryPath'];reg.parent.mkdir(parents=True,exist_ok=True);reg.write_bytes(read_bytes(d/'public-inputs/registry.json.gz'))
  cfg=workspace/'experimental-road170-profile-integration-20261026/overlay/config/configured-world/maps.NEW168-170.v1.json';cfg.parent.mkdir(parents=True);cfg.write_bytes((d/'public-inputs/maps.json').read_bytes())
  child=subprocess.run([sys.executable,str(q/'replay_child.py'),str(d)],cwd=workspace,capture_output=True,text=True,timeout=180)
  assert child.returncode==0,child.stderr
  result=json.loads(child.stdout);assert result['status']=='PASS_PORTABLE_ALL31_SOURCE_MOTION_FULL31_RESTART'
  return {'status':result['status'],'files':len(inventory['files']),'results':result,'engineOrListenerStarted':False,'privateSavesNeeded':False}
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('root',type=Path);a=p.parse_args();print(json.dumps(verify(a.root),indent=2))
