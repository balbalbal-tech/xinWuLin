#!/usr/bin/env python3
"""Actual production host + rendered client. CUA operates visible learning buttons.
Uses a private server-only isolated fixture; no protocol reply/HP/video fabrication.
"""
import json,os,sys,subprocess,time,re,signal,hashlib
from pathlib import Path
root=Path(__file__).resolve().parents[2]
out=Path(sys.argv[1]).resolve();out.mkdir(parents=True,exist_ok=False)
tools=json.loads((root.parent/'analysis-inputs/player-onboarding-20261006/ADVENTURE_TOOLS.json').read_text())
env=os.environ.copy();env.update(tools['environment'])
if not env.get('DISPLAY'):raise RuntimeError('existing_cloud_desktop_required')
profile_path=Path(sys.argv[2]).resolve() if len(sys.argv)>2 else root/'runtime/private-combat-visual-r3/profile.json'
env.update(COMBAT_VISUAL_PROFILE=str(profile_path),COMBAT_VISUAL_OUTPUT=str(out))
profile=json.loads(Path(env['COMBAT_VISUAL_PROFILE']).read_text())
private=Path(profile['saveDirectory']).parent
for key,name in [('XDG_DATA_HOME','visual-data'),('XDG_CONFIG_HOME','visual-config'),('XDG_CACHE_HOME','visual-cache')]:
 (private/name).mkdir(exist_ok=True);env[key]=str(private/name)
command=[tools['dotnet'],str(root/'server-business/Online/bin/Release/net8.0/Jianxia2.BusinessHost.dll'),'--business-data',str(root/'server-business/ModernLua/data/npc-learning'),'--maps',tools['maps'],'--data-dir',profile['saveDirectory'],'--port','0','--adventure-navigation',str(root/'server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz'),'--starter-story-data',str(root/'server-business/Online/StarterStory/Resources'),'--enable-starter-story','--combat-skills-data',str(root/'server-business/Online/CombatSkills/Resources'),'--enable-isolated-combat-qa']
backend_manifest=json.loads((root/'verification/final-manifest.json').read_text())
for section in ('source','binaries'):
 for name,identity in backend_manifest[section].items():
  if hashlib.sha256((root/name).read_bytes()).hexdigest()!=identity['sha256']:raise RuntimeError('backend_manifest_mismatch:'+name)
tracked=[*(root/f for f in backend_manifest['source']),*(root/f for f in backend_manifest['binaries']),*root.joinpath('client/.godot/mono/temp/bin/Debug').glob('*.dll'),*root.joinpath('client').rglob('*.cs'),root/'verification/final-manifest.json']
def hashes():return {(str(p.relative_to(root)) if p.is_relative_to(root) else str(p)):hashlib.sha256(p.read_bytes()).hexdigest() for p in tracked if '.godot' not in p.parts or p.suffix=='.dll'}
before_hashes=hashes()
host=client=None;report={'success':False,'stage':'startup','scope':'Actual CUA-operated isolated skill1228 QA entry; no original teacher world deployment','originalGsExecuted':False,'syntheticReplies':False,'clientHpTimer':False,'inventedVfx':False,'completedSkills':0}
def stop(p):
 if p and p.poll() is None:
  p.send_signal(signal.SIGINT)
  try:p.wait(timeout=20)
  except subprocess.TimeoutExpired:p.terminate();p.wait(timeout=10)
def listen(count=1):
 deadline=time.monotonic()+40
 while time.monotonic()<deadline:
  if host.poll() is not None:raise RuntimeError('host_exit')
  ports=re.findall(r'business-ui listening 127\.0\.0\.1:(\d+)',(out/'host.log').read_text())
  if len(ports)>=count:return int(ports[-1])
  time.sleep(.1)
 raise RuntimeError('host_listen_timeout')
try:
 with (out/'host.log').open('w') as hl,(out/'client.log').open('w') as cl:
  host=subprocess.Popen(command,cwd=root,env=env,stdout=hl,stderr=subprocess.STDOUT);port=listen();report['port']=port
  client=subprocess.Popen([tools['godot'],'--audio-driver','Dummy','--path',str(root/'client'),'res://QA/CombatSkillLiveAcceptance.tscn','--','--business-port',str(port)],cwd=root,env=env,stdout=cl,stderr=subprocess.STDOUT)
  report['stage']='awaiting_cua_buttons';(out/'runner-state.json').write_text(json.dumps(report));restarted=False;deadline=time.monotonic()+900
  while client.poll() is None:
   if time.monotonic()>deadline:raise RuntimeError('visual_timeout')
   if not restarted and (out/'restart-request.json').exists():
    stop(host);first=host.pid;command[command.index('--port')+1]=str(port)
    host=subprocess.Popen(command,cwd=root,env=env,stdout=hl,stderr=subprocess.STDOUT);listen(2)
    report['coldRestart']={'firstPid':first,'secondPid':host.pid,'samePrivateSave':True};(out/'restart-ready.json').write_text(json.dumps(report['coldRestart']));restarted=True
   time.sleep(.1)
  report['clientExitCode']=client.returncode;stop(host);report['hostExitCode']=host.returncode
 if report['clientExitCode']!=0:raise RuntimeError('client_failed')
 report['sourceAndBinaryBefore']=before_hashes;report['sourceAndBinaryAfter']=hashes()
 if report['sourceAndBinaryBefore']!=report['sourceAndBinaryAfter']:raise RuntimeError('source_or_binary_changed_during_recording')
 frames=json.loads((out/'frame-times.json').read_text());report['renderedFrames']=len(frames)
 # Encode actual sampled engine frames with their real capture timestamps.
 # concat demuxer duplicates only display duration, never generates game states.
 concat=out/'frames.ffconcat'
 with concat.open('w') as f:
  f.write('ffconcat version 1.0\n')
  for i,item in enumerate(frames):
   f.write("file 'frames/"+item['file']+"'\n")
   duration=frames[i+1]['seconds']-item['seconds'] if i+1<len(frames) else .1
   f.write(f'duration {duration:.6f}\n')
  f.write("file 'frames/"+frames[-1]['file']+"'\n")
 subprocess.run(['ffmpeg','-hide_banner','-loglevel','error','-y','-safe','0','-i',str(concat),'-vsync','vfr','-vf','pad=ceil(iw/2)*2:ceil(ih/2)*2','-c:v','libx264','-threads','1','-pix_fmt','yuv420p','-crf','20','-movflags','+faststart',str(out/'skill1228-real-host.mp4')],check=True)
 report.update(success=True,stage='recording_complete',videoSha256=hashlib.sha256((out/'skill1228-real-host.mp4').read_bytes()).hexdigest(),durationSeconds=frames[-1]['seconds']-frames[0]['seconds'])
except Exception as e:report['error']=type(e).__name__+': '+str(e)
finally:
 stop(client);stop(host);(out/'runner-report.json').write_text(json.dumps(report,indent=2));print('COMBAT_VISUAL_EXIT',0 if report['success'] else 1,flush=True)
