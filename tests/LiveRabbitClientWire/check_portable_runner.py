#!/usr/bin/env python3
"""Exercise portable CLI preflight with synthetic local files; launch no game/tool executable."""
from pathlib import Path
import hashlib,json,os,shlex,subprocess,sys,tempfile
HERE=Path(__file__).resolve().parent;checks=[]
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
with tempfile.TemporaryDirectory(prefix='rabbit-options-') as folder:
 root=Path(folder);exe=root/'bin';exe.mkdir();marker=root/'launched'
 for name in ['godot','dotnet','ffmpeg','ffprobe']:
  p=exe/name;p.write_text('#!/bin/sh\nprintf launched > '+shlex.quote(str(marker))+'\nexit 99\n');p.chmod(0o755)
 native=root/'libbusiness_lua.so';native.write_bytes(b'synthetic preflight-only native fixture')
 maps=root/'maps';maps.touch()
 with maps.open('r+b') as f:f.truncate(27162910)
 proof=root/'import.json';proof.write_text('{}')
 env=os.environ.copy();env['PATH']=str(exe)+os.pathsep+env.get('PATH','')
 output=root/'output';config=HERE/'render-tools.json'
 fixed=[sys.executable,str(HERE/'run_native.py'),str(output),str(root/'unused-fixture'),'--config',str(config),'--check-config']
 options=['--native-library',str(native),'--native-sha256',digest(native),'--maps',str(maps),'--maps-sha256',digest(maps),'--import-proof',str(proof)]
 def run(label,args,passed,needle=None):
  r=subprocess.run(args,env=env,capture_output=True,text=True)
  assert (r.returncode==0)==passed,label
  assert not output.exists() and not marker.exists(),label+' wrote output or launched a tool'
  if needle:assert needle in r.stdout+r.stderr,label
  if passed:assert json.loads(r.stdout)=={'valid':True,'programsLaunched':False,'outputCreated':False}
  checks.append(label)
 run('generic template refuses unresolved required files',fixed,False,'native file is required')
 run('explicit file/hash overrides with PATH commands',fixed+options,True)
 run('explicit executable overrides',fixed+options+['--godot',str(exe/'godot'),'--dotnet',str(exe/'dotnet'),'--ffmpeg',str(exe/'ffmpeg'),'--ffprobe',str(exe/'ffprobe')],True)
 renamed=root/'renamed.so';renamed.write_bytes(native.read_bytes())
 run('renamed native library rejected',fixed+options+['--native-library',str(renamed)],False,'native library must be named libbusiness_lua.so')
 run('wrong native hash rejected',fixed+options+['--native-sha256','0'*64],False,'native identity changed')
 run('wrong maps hash rejected',fixed+options+['--maps-sha256','0'*64],False,'maps identity changed')
 run('malformed hash rejected',fixed+options+['--native-sha256','invalid'],False,'caller-supplied expected SHA256')
 run('missing executable rejected',fixed+options+['--godot','missing-portable-test-executable'],False,'godot executable was not found')
 run('missing import proof rejected',fixed+options+['--import-proof',str(root/'missing')],False,'importProof file was not found')
 small=root/'smallmaps';small.write_bytes(b'x')
 run('wrong maps size rejected',fixed+options+['--maps',str(small),'--maps-sha256',digest(small)],False,'original maps byte size changed')
 local=json.loads(config.read_text());local.update(native='libbusiness_lua.so',nativeSha256=digest(native),maps='maps',mapsSha256=digest(maps),importProof='import.json')
 localfile=root/'local.json';localfile.write_text(json.dumps(local))
 run('private config paths relative to its directory',fixed+['--config',str(localfile)],True)
 local['environment']={};localfile.write_text(json.dumps(local))
 run('arbitrary environment config rejected',fixed+options+['--config',str(localfile)],False,'unknown tool-config fields')
 run('old positional invocation rejected before execution',[sys.executable,str(HERE/'run_native.py'),'out','tools','fixture','--check-config'],False,'unrecognized arguments')
 report={'passed':True,'checks':len(checks),'cases':checks,'scope':'Synthetic tool-configuration preflight only; no gameplay, native import or executable launch.','programsLaunched':False,'fixtureOrOutputCreatedByRunner':False}
 print(json.dumps(report,indent=2))
