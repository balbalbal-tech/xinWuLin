#!/usr/bin/env python3
"""Local QA bridge. No socket protocol additions; no auth-state injection."""
import json, os, pathlib, queue, subprocess, threading, time
base=pathlib.Path(__file__).resolve().parent
if os.environ.get('COMBINED_SLOT_AUTHORIZED')!='yes':raise SystemExit('Root SDK/runtime slot authorization required')
root=base.parent/'canonical-creature-repeated-candidate/source'
dotnet='/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet'
godot='/tmp/jianxia-godot-toolchain-20261014/godot-4.6.3-mono/Godot_v4.6.3-stable_mono_linux_x86_64/Godot_v4.6.3-stable_mono_linux.x86_64'
run=base/'results-host-engine'
if run.exists():raise SystemExit('fresh run required')
run.mkdir(); events=queue.Queue(); handled=set(); engine=None; host=None; terminal={}
def reader(proc,log):
 with open(log,'w') as f:
  for line in proc.stdout:
   f.write(line);f.flush();events.put(line.rstrip())
def send(command):
 host.stdin.write(json.dumps(command,separators=(',',':'))+'\n');host.stdin.flush()
try:
 host=subprocess.Popen([dotnet,str(root.parent/'engine-host-stable/bin/Jianxia2.BusinessHost.Tests.dll'),str(root),'/tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak',str(run/'host'),'--ordinary-repeated'],stdin=subprocess.PIPE,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,text=True,env=os.environ)
 thread=threading.Thread(target=reader,args=(host,run/'host.log'),daemon=True);thread.start()
 deadline=time.monotonic()+40
 while True:
  if host.poll() is not None:raise RuntimeError('Host exited before readiness')
  if time.monotonic()>deadline:raise TimeoutError('Host readiness')
  try:line=events.get(timeout=.2)
  except queue.Empty:continue
  if line.startswith('ENGINE_HOST_READY '):ready=json.loads(line.split(' ',1)[1]);break
 (run/'ready.json').write_text(json.dumps(ready,indent=2))
 with open(run/'engine.log','w') as log:
  engine=subprocess.Popen([godot,'--headless','--path',str(base/'source/client'),'res://QA/CanonicalCreatureRepeatedHostAcceptance.tscn','--','--business-world-profile','mobile-decompressed-bootstrap-v1','--mobile-ordinary-creature-v1','--mobile-repeated-v1','--business-port',str(ready['port']),'--ordinary-repeated-host-output',str(run/'client')],stdout=log,stderr=subprocess.STDOUT,env=os.environ)
  deadline=time.monotonic()+210
  while engine.poll() is None:
   if host.poll() is not None:raise RuntimeError('Host prematurely exited')
   if time.monotonic()>deadline:raise TimeoutError('engine deadline')
   for request in (run/'client').glob('*.request.json'):
    if request.name in handled:continue
    command=json.loads(request.read_text());handled.add(request.name);send(command)
   while not events.empty():
    line=events.get_nowait()
    if line.startswith('CONTROL_RESULT '):
     result=json.loads(line.split(' ',1)[1]);dest=run/'client'/(result['id']+'.response.json');tmp=dest.with_suffix('.tmp');tmp.write_text(json.dumps(result));tmp.replace(dest)
   time.sleep(.02)
  terminal['engineExit']=engine.wait()
 send({'id':'driver-stop','op':'stop'});terminal['hostExit']=host.wait(timeout=15);thread.join(timeout=2)
 if terminal['engineExit'] or terminal['hostExit']:raise RuntimeError(str(terminal))
 report=json.loads((run/'client/report.json').read_text())
 if report['status']!='PASS':raise RuntimeError('engine result not PASS')
 terminal['status']='PASS'
finally:
 for name,proc in [('engine',engine),('host',host)]:
  if proc is None:continue
  if proc.poll() is None:
   proc.terminate()
   try:proc.wait(timeout=5)
   except subprocess.TimeoutExpired:proc.kill();proc.wait()
  terminal.setdefault(name+'Exit',proc.returncode)
 (run/'TERMINAL.json').write_text(json.dumps(terminal,indent=2))
print(json.dumps(terminal))
