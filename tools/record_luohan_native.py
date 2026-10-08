#!/usr/bin/env python3
"""Continuous wall-clock X11 capture after real authenticated QA scene readiness.
Uses the existing display only; no display server, input injection or frame interpolation.
"""
import datetime, hashlib, json, os, pathlib, re, shutil, subprocess, sys, tempfile, threading, time
ROOT=pathlib.Path(__file__).resolve().parents[1]
TAG=sys.argv[1] if len(sys.argv)>1 else 'native-r1'
if not re.fullmatch('[a-z0-9-]+',TAG):raise SystemExit('safe fresh tag required')
TOOLS=json.loads((ROOT.parent/'analysis-inputs/player-onboarding-20261006/ADVENTURE_TOOLS.json').read_text())
if not os.environ.get('DISPLAY'):raise SystemExit('existing X11 desktop required')
env=os.environ.copy();env.update(TOOLS['environment']);env.update(ACTIVE_SKILL_DEMO_ONLY='1',ACTIVE_SKILL_PERF_ONLY='1')
sha=lambda p:hashlib.sha256(pathlib.Path(p).read_bytes()).hexdigest()
private=tempfile.TemporaryDirectory(prefix='luohan-native-private-');clean=[]
try:
 for branch in [177,178]:
  profile_dir=pathlib.Path(private.name)/str(branch)
  prepare=subprocess.run([TOOLS['dotnet'],str(ROOT/'tests/LuohanWholeHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll'),str(ROOT),TOOLS['maps'],str(profile_dir),f'prepare-visual-{branch}'],env=env,capture_output=True,text=True,timeout=60)
  if prepare.returncode:raise RuntimeError('fresh isolated QA preparation failed')
  pointer=profile_dir/'visual-profile.json';profile=json.loads(pointer.read_text());clean.append(pathlib.Path(profile['saveDirectory']).parent)
  out=ROOT/f'client/QA/active-skill-results-20261007/whole-{branch}-{TAG}'
  finished=threading.Event();capture=[];failures=[];metadata={}
  def capture_scene():
   try:
    marker=out/'frame-times.json';deadline=time.monotonic()+60
    while not marker.exists() and not finished.is_set() and time.monotonic()<deadline:time.sleep(.025)
    if not marker.exists():raise RuntimeError('authenticated scene capture marker missing')
    raw=out/'native-full-desktop.mp4';metadata.update(captureSpawnUtc=datetime.datetime.now(datetime.timezone.utc).isoformat(),captureStartCondition='First actual post-login FramePostDraw timing record exists',displaySize=[1364,1024])
    command=['ffmpeg','-y','-hide_banner','-f','x11grab','-framerate','30','-video_size','1364x1024','-i',os.environ['DISPLAY'],'-t','20','-c:v','libx264','-preset','ultrafast','-crf','18','-fps_mode','passthrough',str(raw)]
    with (out/'native-capture.log').open('w') as log:
     proc=subprocess.Popen(command,stdout=log,stderr=subprocess.STDOUT);capture.append(proc)
     while proc.poll() is None and not finished.wait(.025):pass
     if proc.poll() is None:proc.terminate()
     proc.wait(timeout=15)
    metadata['rawCaptureExitCode']=proc.returncode
   except Exception as error:failures.append(str(error))
  watcher=threading.Thread(target=capture_scene);watcher.start()
  try:
   result=subprocess.run(['python3',str(ROOT/'client/QA/run_active_skill_visual.py'),'live',f'whole-{branch}-{TAG}'],env=env|{'ACTIVE_SKILL_PROFILE_SOURCE':str(pointer)},cwd=ROOT,timeout=180)
  finally:finished.set();watcher.join(timeout=20)
  if result.returncode or failures:raise RuntimeError('native/live run failed: '+str(failures))
  from finalize_luohan_native import finalize
  proof=finalize(out,branch,metadata);count=proof['selectedOriginalFrameCount']
  print(f'LUOHAN_NATIVE_{branch}_EXIT_0 frames={count}',flush=True)
finally:
 for directory in clean:
  if directory.name.startswith('jianxia2-whole35-'):shutil.rmtree(directory)
 private.cleanup()
