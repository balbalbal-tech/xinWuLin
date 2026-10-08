#!/usr/bin/env python3
"""Targeted real-client diagnostic on a private copy of actual earned QA gameplay.
Only fixture authentication was reinitialized; never fresh/cold-login acceptance.
"""
import json,os,subprocess,time,re
from pathlib import Path
root=Path(__file__).resolve().parents[2]
tools=json.loads((root.parent/'runtime/ordinary-growth-20261007/render-tools.json').read_text())
private=root.parent.parent/'private-novice-earned-checkpoints/diagnostic-copy1'
out=root/os.environ.get('NOVICE_DIAGNOSTIC_RUN','validation/novice-targeted-diagnostic-r5');out.mkdir(exist_ok=False)
env=os.environ.copy();env.update(tools['environment']);env.update({'LD_LIBRARY_PATH':str(Path(tools['native']).parent),'NOVICE_DIAGNOSTIC_AUTH':str(private/'auth.json'),'NOVICE_DIAGNOSTIC_OUTPUT':str(out)})
cmd=[tools['dotnet'],str(root/'server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll'),'--business-data',str(root/'server-business/ModernLua/data/npc-learning'),'--maps',tools['maps'],'--data-dir',str(private),'--adventure-navigation',str(root/'client/assets/maps/10025_quanzhou/navigation.json.gz'),'--starter-story-data',str(root/'server-business/Online/StarterStory/Resources'),'--city-tour-data',str(root/'server-business/Online/CityTour/Resources'),'--starter-training-data',str(root/'server-business/Online/StarterTraining/Resources'),'--starter-town-data',str(root/'server-business/Online/StarterTown/Resources'),'--starter-town-teacher-policy','new-local-teacher-anti-enthrallment0-v1','--novice-hunting-data',str(root/'server-business/Online/NoviceHunting/Resources'),'--ordinary-crafting-data',str(root/'server-business/Online/OrdinaryCrafting/Resources'),'--ordinary-growth-data',str(root/'server-business/ModernLua/data/player-growth'),'--ordinary-growth-experience-data',str(root/'server-business/Online/WantedCombat/ExperienceSources'),'--enable-starter-story','--port','0']
h=c=None
try:
 with (out/'host.log').open('w') as log:h=subprocess.Popen(cmd,cwd=root,env=env,stdout=log,stderr=subprocess.STDOUT)
 for _ in range(600):
  match=re.search(r'listening 127\.0\.0\.1:(\d+)',(out/'host.log').read_text())
  if match:break
  if h.poll() is not None:raise RuntimeError('diagnostic_host_failed')
  time.sleep(.1)
 else:raise RuntimeError('diagnostic_host_timeout')
 with (out/'client.log').open('w') as log:c=subprocess.Popen([tools['godot'],'--audio-driver','Dummy','--path',str(root/'client'),'res://QA/NoviceHuntingDiagnostic.tscn','--','--business-port',match[1]],cwd=root,env=env,stdout=log,stderr=subprocess.STDOUT)
 c.wait(timeout=1200)
 (out/'exit.json').write_text(json.dumps({'exit':c.returncode,'diagnosticOnly':True,'finalFreshAcceptance':False}))
finally:
 for process in [c,h]:
  if process is not None and process.poll() is None:
   process.terminate()
   try:process.wait(timeout=15)
   except subprocess.TimeoutExpired:process.kill();process.wait()
