#!/usr/bin/env python3
"""Run already-built production client against a fresh real QA profile, headless.
No build is hidden in this runner: shared executor heavy-slot owner launches it.
"""
import json, os, pathlib, re, subprocess, sys, tempfile, time, shutil
root=pathlib.Path(__file__).resolve().parents[2]
output=pathlib.Path(sys.argv[1]).resolve();output.mkdir(parents=True,exist_ok=False)
maps=os.environ['MAPS_S_PAK'];godot=os.environ['GODOT']
profile_temp=None;host=None
try:
 with tempfile.TemporaryDirectory(prefix='skill-state-headless-') as temporary:
  private=pathlib.Path(temporary)
  env=os.environ.copy();env.update(ACTIVE_SKILL_OUTPUT=str(output),ACTIVE_SKILL_RENDER='0',ACTIVE_SKILL_FAULT_MODE='0',ACTIVE_SKILL_DEMO_ONLY='0')
  prep=subprocess.run(['dotnet',str(root/'tests/ActiveSkillHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll'),str(root),maps,str(private/'profile'),'prepare-visual'],env=env,capture_output=True,text=True,timeout=60)
  if prep.returncode:raise RuntimeError('profile preparation failed: '+prep.stderr[-2000:])
  profile=private/'profile/visual-profile.json';data=json.loads(profile.read_text());profile_temp=pathlib.Path(data['saveDirectory']).parent
  env['ACTIVE_SKILL_PROFILE']=str(profile)
  with (output/'host.log').open('w') as log:
   host=subprocess.Popen(['dotnet',str(root/'server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll'),'--business-data',str(root/'server-business/ModernLua/data/npc-learning'),'--maps',maps,'--data-dir',data['saveDirectory'],'--adventure-navigation',str(root/'server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz'),'--enable-active-skill-qa','--active-skill-qa-seed','1','--port','0'],env=env,stdout=log,stderr=subprocess.STDOUT)
   until=time.monotonic()+45;port=None
   while time.monotonic()<until:
    if host.poll() is not None:raise RuntimeError('host exited')
    match=re.search(r'business-ui listening 127\.0\.0\.1:(\d+)',(output/'host.log').read_text())
    if match:port=match[1];break
    time.sleep(.1)
   if port is None:raise RuntimeError('host listen timeout')
   with (output/'client.log').open('w') as client_log:
    result=subprocess.run([godot,'--headless','--audio-driver','Dummy','--path',str(root/'client'),'res://QA/ActiveSkillLiveAcceptance.tscn','--','--business-port',port],env=env,stdout=client_log,stderr=subprocess.STDOUT,timeout=180)
   if result.returncode:raise RuntimeError('headless client failed; see client.log')
   detail=json.loads((output/'live-report.json').read_text())
   if not detail['success']:raise RuntimeError('headless report not successful')
   (output/'runner-report.json').write_text(json.dumps({'passed':True,'rendered':False,'actualTcp':True,'clientExit':result.returncode,'checks':len(detail['checks'])},indent=2)+'\n')
finally:
 if host is not None and host.poll() is None:
  host.terminate()
  try:host.wait(timeout=15)
  except subprocess.TimeoutExpired:host.kill();host.wait(timeout=5)
 if profile_temp is not None and profile_temp.name.startswith('jianxia2-active35-'):shutil.rmtree(profile_temp)
