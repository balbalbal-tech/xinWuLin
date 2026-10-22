"""Prepare, test, or inspect one inert fixed-NPC body in an isolated workspace."""
import argparse, gzip, hashlib, json, math, os, re, shutil, struct, subprocess, sys, time, zipfile
from pathlib import Path, PurePosixPath

def digest(p):
 h=hashlib.sha256()
 with p.open('rb')as f:
  for block in iter(lambda:f.read(1048576),b''):h.update(block)
 return h.hexdigest()
def no_links(value):
 p=Path(value).absolute();cursor=Path(p.anchor)
 for part in p.parts[1:]:
  cursor=cursor/part
  if cursor.is_symlink():raise ValueError('lexical symlink: '+str(cursor))
 return p.resolve()
def safe(base,relative):
 q=PurePosixPath(relative)
 if q.is_absolute()or'..'in q.parts:raise ValueError('unsafe relative path')
 return no_links(base/relative)
def readpin(base,row):
 p=safe(base,row['path']);b=p.read_bytes()
 if len(b)!=row['bytes']or hashlib.sha256(b).hexdigest()!=row['sha256']:raise ValueError('input pin: '+row['path'])
 if 'gitBlob'in row and hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()!=row['gitBlob']:raise ValueError('Git input pin')
 return b

def write(p,data):
 p=no_links(p);p.parent.mkdir(parents=True,exist_ok=True)
 with p.open('xb')as f:f.write(data)
def save(p,obj):write(p,(json.dumps(obj,ensure_ascii=False,indent=2)+'\n').encode())
def info(p):return {'path':str(p),'bytes':p.stat().st_size,'sha256':digest(p)}
def snapshot(rows):
 for r in rows:
  p=no_links(r['path'])
  if not p.is_file()or p.stat().st_size!=r['bytes']or digest(p)!=r['sha256']:raise ValueError('frozen input changed: '+str(p))

HERE=no_links(Path(__file__).parent)
def prepare(a):
 repo=no_links(a.repo_root);client=no_links(a.client_source_root);witness=no_links(a.witness_root);work=no_links(a.work_dir)
 dotnet=no_links(a.dotnet);godot=no_links(a.godot);packages=no_links(a.godot_nupkgs)
 if work.exists()or any(work==p or p in work.parents for p in [HERE,repo,client,witness,packages,dotnet.parent,godot.parent]):raise ValueError('use a fresh work directory outside input roots')
 req=json.loads((HERE/'SOURCE_REQUIREMENTS.json').read_text())
 if a.trusted_launch_sha256!=req['launcher']['sha256']:raise ValueError('independently supplied checkpoint launcher pin')
 readpin(HERE,req['launcher'])
 public=sorted(p for p in HERE.rglob('*')if p.is_file())
 if len(public)!=18 or any(p.is_symlink()or p.suffix in ['.dll','.pdb','.gltf','.bin','.png']for p in public):raise ValueError('exact 18-file tool package required')
 originals={p:info(p)for p in public};material=[]
 for root,rows in [(repo,req['parentFiles']),(client,req['clientSourceFiles'])]:
  for row in rows:
   b=readpin(root,row);p=safe(root,row['path']);originals[p]=info(p)
   if row.get('destination'):material.append(('body/'+row['destination'],b,row['role']))
 for row in req['sourceWitnesses']:
  family='unity-source'if row['repo'].endswith('/jianxia2')else'xin-source';b=readpin(witness/family,row);p=safe(witness/family,row['path']);originals[p]=info(p);material.append(('evidence-source/witnesses/'+family+'/'+row['path'],b,'non-compiled-input'))
 optional=witness/'xin-source/client/assets/characters/female-characters-manifest.json'
 if optional.exists()or optional.is_symlink():raise ValueError('unexpected optional loader manifest')
 for p in [dotnet,godot,dotnet.parent/'sdk/8.0.426/MSBuild.dll']:
  if not p.is_file():raise ValueError('explicit tool/version input missing')
  originals[p]=info(p)
 for name in ['Godot.NET.Sdk','Godot.SourceGenerators','GodotSharp','GodotSharpEditor']:
  p=no_links(packages/(name+'.4.6.3.nupkg'))
  if not p.is_file():raise ValueError('official Godot 4.6.3 package missing')
  originals[p]=info(p)
 work.mkdir(parents=True);body=work/'body';body.mkdir();frozen=[]
 def materialize(path,b,role):
  dest=safe(work,path);write(dest,b);frozen.append({'path':os.path.relpath(dest,body),'role':role,'bytes':len(b),'sha256':hashlib.sha256(b).hexdigest()})
 for p in public:materialize('body/'+str(p.relative_to(HERE)),p.read_bytes(),'compile-source'if p.suffix=='.cs'else'non-compiled-input')
 for args in material:materialize(*args)
 seedpath='tests/SourceFixedNpcSeeds/fixtures/';pins_bytes=(repo/seedpath/'source-inputs.json').read_bytes();pins=json.loads(pins_bytes)['pins'];expected={r['file']for r in pins}
 if len(pins)!=42 or len(expected)!=41:raise ValueError('42 pins /41 physical files including identical-byte alias required')
 with zipfile.ZipFile(repo/seedpath/'source-fixtures.zip')as z:
  if len(z.namelist())!=len(set(z.namelist()))or set(z.namelist())!=expected or sum(x.file_size for x in z.infolist())>1048576 or z.testzip()is not None:raise ValueError('fixture archive membership/integrity')
  for name in sorted(expected):
   if PurePosixPath(name).parts[0]!='fixtures':raise ValueError('fixture prefix')
   materialize('evidence-source/seed/'+name,z.read(name),'non-compiled-input')
 materialize('evidence-source/seed/fixtures/source-inputs.json',pins_bytes,'non-compiled-input')
 for row in pins:
  b=safe(work/'evidence-source/seed',row['file']).read_bytes()
  if row.get('gzip'):b=gzip.decompress(b)
  if len(b)!=row['bytes']or hashlib.sha256(b).hexdigest()!=row['sha256']or hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()!=row['gitBlob']:raise ValueError('fixture witness or alias pin')
 import xml.etree.ElementTree as ET
 config=ET.Element('configuration');sources=ET.SubElement(config,'packageSources');ET.SubElement(sources,'clear');ET.SubElement(sources,'add',{'key':'official-local-godot','value':str(packages)})
 materialize('body/NuGet.Config',ET.tostring(config,encoding='utf-8')+b'\n','non-compiled-input')
 for p,r in originals.items():
  if p in [dotnet,godot,dotnet.parent/'sdk/8.0.426/MSBuild.dll']or p.parent==packages:frozen.append({'path':os.path.relpath(p,body),'role':'non-compiled-input','bytes':r['bytes'],'sha256':r['sha256']})
 projects=['FixedNpcBodyProbe.csproj','Managed/FixedNpcBody.Managed.csproj','Tests/FixedNpcBody.Tests.csproj','build-projects/Files/Recovered.GsFiles.csproj','build-projects/Pak/Recovered.GsPak.csproj','build-projects/SourceSpawnCatalog/New.GsSourceSpawnCatalog.csproj']
 outputs=['logs','.godot','bin','obj','Managed/bin','Managed/obj','Tests/bin','Tests/obj','build-projects/Pak/bin','build-projects/Pak/obj','build-projects/Files/bin','build-projects/Files/obj','build-projects/SourceSpawnCatalog/bin','build-projects/SourceSpawnCatalog/obj']
 save(body/'FROZEN_INPUTS.json',{'scope':'EXPLICIT_ISOLATED_BODY_INPUTS_NOT_RUNTIME_ADMISSION','inputs':frozen,'activeProjects':projects,'outputDirectories':outputs})
 snapshot(list(originals.values()))
 private=[info(body/r['path'])for r in frozen]+[info(body/'FROZEN_INPUTS.json')]
 prepared={'schema':1,'originalInputs':list(originals.values()),'preparedInputs':private,'launcherSha256':a.trusted_launch_sha256,'dotnet':str(dotnet),'godot':str(godot),'packageSource':str(packages),'publicPackageFiles':18,'sourceWitnesses':31,'fixturePins':42,'physicalFixtureFiles':41,'runtimeReady':0}
 save(work/'PREPARED.json',prepared);print(json.dumps({'status':'PREPARED_ONLY_NO_SDK_OR_ENGINE_EXECUTION','preparedSha256':digest(work/'PREPARED.json'),'frozenInputFiles':len(frozen),'authoredSources':sum(r['role']=='compile-source'for r in frozen),'projects':len(projects),'launcherSha256':a.trusted_launch_sha256}))

def validate_trace(j,attempt):
 if j['status']!='PASS_ENGINE_BODY_DIAGNOSTIC_NOT_WORLD_NPC'or j['checks']!=18 or j['runtimeReady']!=0 or j['runtimeUid']is not None or j['selectedClientEntry']is not None:raise ValueError('engine acceptance boundary')
 for key in ['worldRosterAllocated','originalWorldDbReverified','fullPrefabAnimationCollectionComplete','historicalAttachmentCompletenessKnown','fullSourceHistoricalRestored','sourceProjectionApplied','scriptExecuted']:
  if j[key]is not False:raise ValueError('unintended world/completeness claim')
 if not all(v is False for v in j['sourceCapabilities'].values()):raise ValueError('gameplay capability changed')
 samples=j['naturalPlayback'];wraps=0;changed=set();previous=None
 if not 8<=len(samples)<=512:raise ValueError('natural sample budget')
 f32=lambda x:struct.unpack('<f',struct.pack('<f',x))[0]
 for s in samples:
  pose=s['LocalBoneTransforms']
  if len(pose)!=j['bones']*12 or not all(math.isfinite(v)for v in pose+[s['ElapsedSeconds'],s['AnimationPositionSeconds'],s['MaximumPoseDelta']]):raise ValueError('nonfinite or wrong-shape pose')
  if previous:
   if s['ElapsedSeconds']<=previous['ElapsedSeconds']or s['EngineFrame']<=previous['EngineFrame']:raise ValueError('nonmonotonic natural playback')
   if s['AnimationPositionSeconds']+.0001<previous['AnimationPositionSeconds']:wraps+=1
   delta=max(abs(f32(f32(a)-f32(b)))for a,b in zip(previous['LocalBoneTransforms'],pose))
   if f32(s['MaximumPoseDelta'])!=delta:raise ValueError('recorded pose delta does not match actual transforms')
   if previous['CompletedWraps']==s['CompletedWraps']and s['AnimationPositionSeconds']>previous['AnimationPositionSeconds']+.0001 and delta>1e-6:changed.add(s['CompletedWraps'])
  elif s['MaximumPoseDelta']!=0:raise ValueError('initial pose delta')
  if s['CompletedWraps']!=wraps:raise ValueError('recorded natural wrap count')
  previous=s
 if wraps<2 or j['observedLoopWraps']!=wraps or not{0,1}.issubset(changed):raise ValueError('two naturally changing cycles not proved')
 if len(j['captures'])!=3:raise ValueError('three natural/final captures required')
 for cap in j['captures']:
  p=safe(attempt,cap['FileName']);b=p.read_bytes()
  if len(b)!=cap['Bytes']or hashlib.sha256(b).hexdigest()!=cap['Sha256']or b[:8]!=b'\x89PNG\r\n\x1a\n'or struct.unpack('>II',b[16:24])!=(960,720):raise ValueError('capture bytes/dimensions')
 return {'samples':len(samples),'wraps':wraps,'changingCycles':sorted(changed),'poseDeltaRecomputedAsFloat32':True,'captures':j['captures'],'visualReviewRequired':True}

def log_health(path):
 raw=path.read_bytes();plain=re.sub(r'\x1b\[[0-?]*[ -/]*[@-~]','',raw.decode('utf-8',errors='strict'))
 error_lines=[];script_error_lines=[]
 for number,line in enumerate(plain.splitlines(),1):
  match=re.match(r'^\s*(SCRIPT ERROR|ERROR)\s*:',line,re.IGNORECASE)
  if match:(script_error_lines if match.group(1).upper()=='SCRIPT ERROR'else error_lines).append(number)
 return {'sha256':hashlib.sha256(raw).hexdigest(),'bytes':len(raw),'errorCount':len(error_lines),'scriptErrorCount':len(script_error_lines),'errorLineNumbers':error_lines,'scriptErrorLineNumbers':script_error_lines,'healthy':not(error_lines or script_error_lines)}

def execute(a):
 work=no_links(a.work_dir);body=work/'body';prepared=json.loads((work/'PREPARED.json').read_text());prepared_sha=digest(work/'PREPARED.json')
 if prepared['launcherSha256']!=a.trusted_launch_sha256:raise ValueError('independent launcher pin')
 if not re.fullmatch(r'attempt-[0-9]{3}',a.attempt):raise ValueError('explicit attempt-NNN required')
 if a.mode=='engine':
  if not a.managed_result:raise ValueError('explicit successful managed RESULT required before engine')
  mpath=no_links(a.managed_result);m=json.loads(mpath.read_text())
  if body/'logs'not in mpath.parents or m['status']!='PASS'or m['mode']!='managed'or m['preparedSha256']!=prepared_sha:raise ValueError('managed result must belong to this exact prepared source tree')
  if not os.environ.get('DISPLAY')or not os.environ.get('XDG_RUNTIME_DIR'):raise ValueError('existing graphical session required; no display server is started')
 snapshot(prepared['originalInputs']+prepared['preparedInputs'])
 attempt=no_links(body/'logs'/('gui-'+a.mode+'-'+a.attempt))
 if attempt.exists():raise ValueError('attempt already exists; preserve earlier evidence')
 attempt.mkdir(parents=True);dotnet=Path(prepared['dotnet']);godot=Path(prepared['godot'])
 env={'PATH':str(dotnet.parent)+os.pathsep+os.defpath,'DOTNET_ROOT':str(dotnet.parent),'DOTNET_MULTILEVEL_LOOKUP':'0','DOTNET_CLI_TELEMETRY_OPTOUT':'1','DOTNET_NOLOGO':'1','DOTNET_CLI_UI_LANGUAGE':'en-US','DOTNET_SKIP_FIRST_TIME_EXPERIENCE':'1','DOTNET_GENERATE_ASPNET_CERTIFICATE':'false','DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE':'true','MSBUILDDISABLENODEREUSE':'1','PYTHONDONTWRITEBYTECODE':'1'}
 for key,name in {'HOME':'home','DOTNET_CLI_HOME':'cli','TMPDIR':'tmp','XDG_DATA_HOME':'data','XDG_CACHE_HOME':'cache','NUGET_PACKAGES':'nuget','NUGET_HTTP_CACHE_PATH':'nuget-http'}.items():
  p=attempt/name;p.mkdir();env[key]=str(p)
 steps=[];commands=[];health={}
 def run(name,args,timeout=240,extra=None):
  start=time.monotonic()
  effective=env|(extra or{});argv=[str(x)for x in args]
  commands.append({'name':name,'argv':argv,'cwd':str(body),'timeoutSeconds':timeout,'environment':{key:effective.get(key)for key in ['DISPLAY','XDG_RUNTIME_DIR','XAUTHORITY','PATH']},'inheritedXauthorityState':'unset'if'XAUTHORITY'not in os.environ else'empty'if not os.environ['XAUTHORITY']else'path'})
  try:
   with(attempt/(name+'.log')).open('xb')as f:r=subprocess.run(argv,cwd=body,env=effective,stdout=f,stderr=subprocess.STDOUT,timeout=timeout)
  finally:
   if(attempt/(name+'.log')).exists():health[name]=log_health(attempt/(name+'.log'))
  steps.append({'name':name,'exit':r.returncode,'seconds':time.monotonic()-start});write(attempt/(name+'.exit'),(str(r.returncode)+'\n').encode())
  if r.returncode:raise RuntimeError('failed '+name)
  if not health[name]['healthy']:raise RuntimeError('ERROR/SCRIPT ERROR hard gate: '+name)
 status='FAIL';error=None;trace=None
 try:
  run('static-before',[sys.executable,body/'verify-static.py']);run('path-cases',[sys.executable,body/'test-static-paths.py',attempt]);run('sdk-version',[dotnet,'--version'])
  if(attempt/'sdk-version.log').read_text().strip()!='8.0.426':raise ValueError('tested SDK version is 8.0.426')
  project=body/('Tests/FixedNpcBody.Tests.csproj'if a.mode=='managed'else'FixedNpcBodyProbe.csproj')
  args=['--configuration','Debug','--configfile',body/'NuGet.Config','--no-incremental','-m:1','-nr:false','-noAutoResponse','-p:UseSharedCompilation=false','-p:EnableDefaultItems=false','-p:EnableDefaultCompileItems=false','-p:ImportDirectoryBuildProps=false','-p:ImportDirectoryBuildTargets=false','-p:ImportDirectoryPackagesProps=false','-p:NuGetAudit=false']
  run('build',[dotnet,'build',project,*args])
  log=(attempt/'build.log').read_text()
  if '0 Warning(s)'not in log or'0 Error(s)'not in log:raise ValueError('build was not 0 warnings /0 errors')
  if a.mode=='managed':
   run('managed',[dotnet,body/'Tests/bin/Debug/net8.0/FixedNpcBody.Tests.dll',body/'diagnostic-launch.v1.json',a.trusted_launch_sha256,attempt/'result.json'],120)
   j=json.loads((attempt/'result.json').read_text())
   if (j['status'],j['checks'],j['rejects'],j['runtimeReady'],j['godotRun'])!=('PASS_MANAGED_DIAGNOSTIC_BOUNDARY_ONLY',41,25,0,False):raise ValueError('managed acceptance boundary')
  else:
   run('godot-version',[godot,'--version'])
   if not(attempt/'godot-version.log').read_text().strip().startswith('4.6.3.stable.mono.'):raise ValueError('tested Godot version is 4.6.3 mono')
   extra={'DISPLAY':os.environ['DISPLAY'],'XDG_RUNTIME_DIR':os.environ['XDG_RUNTIME_DIR'],'XAUTHORITY':os.environ.get('XAUTHORITY','')}
   run('engine',[godot,'--path',body,'--rendering-method','gl_compatibility','--audio-driver','Dummy','--','--diagnostic-input',body/'diagnostic-launch.v1.json',a.trusted_launch_sha256,attempt],120,extra)
   j=json.loads((attempt/'result.json').read_text(),parse_constant=lambda x:(_ for _ in()).throw(ValueError('nonfinite JSON')));trace=validate_trace(j,attempt)
  run('static-after',[sys.executable,body/'verify-static.py']);status='PASS'
 except Exception as exc:error=str(exc)
 finally:
  unchanged=True
  try:snapshot(prepared['originalInputs']+prepared['preparedInputs'])
  except Exception as exc:unchanged=False;status='FAIL';error=str(exc)
  # A complete output trace can coexist with an unhealthy engine log; never upgrade FAIL.
  observed_trace_error=None
  if a.mode=='engine'and trace is None and(attempt/'result.json').exists():
   try:trace=validate_trace(json.loads((attempt/'result.json').read_text(),parse_constant=lambda x:(_ for _ in()).throw(ValueError('nonfinite JSON'))),attempt)
   except Exception as exc:observed_trace_error=str(exc)
  save(attempt/'commands.json',commands);save(attempt/'LOG_HEALTH.json',health)
  if any(not row['healthy']for row in health.values()):status='FAIL';error=error or'ERROR/SCRIPT ERROR hard gate'
  save(attempt/'RESULT.json',{'status':status,'logHealth':health,'observedTraceError':observed_trace_error,'mode':a.mode,'steps':steps,'error':error,'preparedSha256':prepared_sha,'inputsUnchanged':unchanged,'runtimeReady':0,'traceIntegrity':trace,'resultSha256':digest(attempt/'result.json')if(attempt/'result.json').exists()else None,'humanVisualReview':'REQUIRED_SEPARATELY'if a.mode=='engine'else'NOT_AN_ENGINE_RUN'})
 if status!='PASS':raise SystemExit(1)
 print(json.dumps({'status':status,'mode':a.mode,'runtimeReady':0,'inputsUnchanged':unchanged,'result':str(attempt/'RESULT.json')}))

ap=argparse.ArgumentParser(description=__doc__);ap.add_argument('mode',choices=['prepare','managed','engine']);ap.add_argument('--work-dir',type=Path,required=True);ap.add_argument('--trusted-launch-sha256',required=True)
for name in ['repo-root','client-source-root','witness-root','dotnet','godot','godot-nupkgs','managed-result']:ap.add_argument('--'+name,type=Path)
ap.add_argument('--attempt',default='attempt-001');a=ap.parse_args()
if a.mode=='prepare':
 if any(getattr(a,k)is None for k in ['repo_root','client_source_root','witness_root','dotnet','godot','godot_nupkgs']):ap.error('prepare requires all explicit source and tool paths')
 prepare(a)
else:execute(a)
