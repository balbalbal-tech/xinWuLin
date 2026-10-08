#!/usr/bin/env python3
"""Portable, source-only acceptance. Does not run Godot or change the checkout."""
from pathlib import Path
import argparse,hashlib,json,shutil,sys,tempfile
sys.dont_write_bytecode=True
HERE=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(HERE/'tools'))
from prepare_runtime import prepare

def main(repo):
 checks=[]
 for manifest in ['source-manifest.json','consumer-manifest.json']:
  for f in json.loads((HERE/'source-contract'/manifest).read_text())['files']:
   raw=(HERE/'source'/f['path']).read_bytes()
   assert len(raw)==f['bytes'] and hashlib.sha256(raw).hexdigest()==f['sha256'],f['path']
   assert hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()==f['gitBlob'],f['path']
  checks.append('exact original bytes and Git identities: '+manifest)
 with tempfile.TemporaryDirectory(prefix='headgear-repro-') as temp:
  temp=Path(temp);runtime=temp/'runtime';report=prepare(repo,runtime)
  assert report['matchesAcceptedRuntime'] and report['files']==28
  checks.append('all 28 assembled runtime files match accepted engine bytes')
  try:prepare(repo,runtime)
  except ValueError:checks.append('existing runtime refused without overwrite')
  else:raise AssertionError('existing runtime accepted')
  mock=temp/'repository';deps=json.loads((HERE/'DEPENDENCIES.json').read_text())['files']
  for f in deps:
   p=mock/f['path'];p.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(repo/f['path'],p)
  damaged=mock/deps[0]['path'];raw=damaged.read_bytes();damaged.write_bytes(b'!'+raw[1:])
  try:prepare(mock,temp/'rejected')
  except ValueError:checks.append('changed repository dependency rejected before assembly')
  else:raise AssertionError('damaged canonical dependency accepted')
  assert not (temp/'rejected').exists()
 r=json.loads((HERE/'acceptance/rendered.json').read_text())
 assert r['passed'] and r['engineExitCode']==0 and r['engineErrors']==0 and len(r['checks'])==409
 assert r['beforeAfterRuntimeHashesEqual'] and r['fullRoleLifecyclesCompleted']==[1011,10212]
 assert not r['sourceRgbaParity'] and not r['transparentUiActivationAllowed'] and not r['productionActivated']
 for marker in ['both role coroutines completed every lifetime check','source ZWrite blocks later farther geometry','clipped fragment does not write depth','source LEqual accepts later equal-depth geometry','explicit draw order preserves alpha color accumulation','source Cull Off retains back faces','actual original texel clip and RGB blend 1151','actual original texel clip and RGB blend 1287']:
  assert marker in r['checks']
 assert r['checks'].count('dying host fully released')==2
 checks.append('retained rendered evidence has complete roles and explicit scope limits')
 for sample in r['shader']:
  if 'godotTransparentAlpha' in sample:
   assert abs(sample['godotTransparentAlpha']-.5)<.018 and sample['sourceTransparentAlpha']==.25 and not sample['parity']
 checks.append('transparent alpha mismatch remains explicit')
 screenshot_manifest=json.loads((HERE/'acceptance/screenshots.json').read_text())
 for f in screenshot_manifest['files']:
  p=HERE/f['path'];assert hashlib.sha256(p.read_bytes()).hexdigest()==f['sha256']
 checks.append('reviewed screenshot bytes unchanged')
 return {'passed':True,'checks':checks,'engineExecuted':False,'networkUsed':False,'productionChanged':False}

if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--repo-root',type=Path,required=True);a=p.parse_args()
 print(json.dumps(main(a.repo_root.resolve()),indent=2))
