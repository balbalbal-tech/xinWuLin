#!/usr/bin/env python3
"""Independent renderer checkpoint; frozen inputs and bounded local process/resource guards."""
from pathlib import Path
import datetime, fcntl, hashlib, json, os, subprocess, sys, time
from process_ownership import (proc, same, members, stop_owned, release_state,
                               enable_local_subreaper, register_child)
R=Path(__file__).resolve().parent
T=R/'tree'
M=1024*1024

def sha(p):
    h=hashlib.sha256()
    with p.open('rb') as f:
        for b in iter(lambda:f.read(1024*1024),b''):h.update(b)
    return h.hexdigest()
def write(p,x):p.write_text(json.dumps(x,indent=2)+'\n')
def resources():
    memory={x.split(':')[0]:int(x.split()[1])*1024 for x in Path('/proc/meminfo').read_text().splitlines() if ':' in x}
    d=os.statvfs(R)
    return {'memAvailable':memory['MemAvailable'],'diskAvailable':d.f_bavail*d.f_frsize}
if sys.flags.optimize:raise SystemExit('optimized_python_disables_required_assertions')
if len(sys.argv)!=4:raise SystemExit('UNIQUE_RUN DOTNET_PATH GODOT_PATH')
name,dotnet,godot=sys.argv[1:]
assert '/' not in name and name not in ['', '.', '..']
local_lock=(R/'.runner.lock').open('a')
try:fcntl.flock(local_lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
except BlockingIOError:raise SystemExit('another_runner_owns_this_work_directory')
source=R/'SOURCE_BINDINGS.json';source_sha=sha(source);binding=json.loads(source.read_text())
enable_local_subreaper()
owned={};last_release_at=None;out=R/'logs'/name;out.mkdir(parents=True,exist_ok=False)

def permit():
    assert sha(source)==source_sha

def unchanged():
    permit()
    for f in binding['files']:
        p=R/f['path'];assert p.is_file() and not p.is_symlink() and p.stat().st_size==f['bytes'] and sha(p)==f['sha256'],f['path']
    actual={str(p.relative_to(R)) for p in T.rglob('*.cs') if not set(p.relative_to(T).parts)&{'obj','bin'}}
    expected={f['path'] for f in binding['files'] if f['path'].startswith('tree/') and f['path'].endswith('.cs')}
    assert actual==expected,'unexpected compile source'
    assert sha(Path(dotnet))==binding['dotnetExecutableSha256']
    assert sha(Path(godot))==binding['godotExecutableSha256']
    for item in binding['tools']:
        assert sha(Path(item['path']))==item['sha256'],item['path']
    for item in json.loads((R/'BUILD_ANCESTOR_CHECK.json').read_text())['paths']:
        assert not Path(item).exists(),'unexpected inherited build input'

def run(label,command):
    global last_release_at
    if last_release_at is not None:
        assert release_state(owned)['released'],'previous_step_children_not_fully_reaped'
        while time.monotonic()-last_release_at<30:
            permit();time.sleep(min(.5,30-(time.monotonic()-last_release_at)))
    unchanged();admission=resources();write(out/(label+'-admission.json'),admission)
    if admission['memAvailable']<4096*M or admission['diskAvailable']<1064*M:
        return {'step':label,'status':'HELD_BEFORE_START','launched':False,'exitCode':None,'checks':0,'reason':'startup_resource_floor'}
    log=out/(label+'.log');sample=out/(label+'-samples.jsonl');start=time.monotonic();peak=0;reason=None;child=None;code=None
    env=os.environ.copy();env.update(DOTNET_ROOT=str(Path(dotnet).parent),DOTNET_PROCESSOR_COUNT='1',DOTNET_gcServer='0',DOTNET_GCHeapHardLimit='0x40000000',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_NOLOGO='1',DOTNET_CLI_HOME=str(R/'.dotnet-home'),NUGET_PACKAGES=str(R/'.nuget'))
    for directory in ['home','xdg-data','xdg-config','xdg-cache']:(R/'.environment'/directory).mkdir(parents=True,exist_ok=True)
    capture=out/label;capture.mkdir(exist_ok=False)
    env.update(HOME=str(R/'.environment/home'),XDG_DATA_HOME=str(R/'.environment/xdg-data'),XDG_CONFIG_HOME=str(R/'.environment/xdg-config'),XDG_CACHE_HOME=str(R/'.environment/xdg-cache'),COMBAT_TEST_INTERACTION_OUTPUT=str(capture),RENDERER_CHECKPOINT_OUTPUT=str(capture))
    write(out/(label+'-command.json'),{'command':command,'cwd':str(T),'timeoutSeconds':180,'environment':{k:env[k] for k in ['DOTNET_ROOT','DOTNET_PROCESSOR_COUNT','DOTNET_gcServer','DOTNET_GCHeapHardLimit']}})
    try:
        with log.open('wb') as stream,sample.open('w') as samples:
            child=subprocess.Popen(command,cwd=T,env=env,stdout=stream,stderr=subprocess.STDOUT,start_new_session=True)
            register_child(child)
            while True:
                rows=members(child.pid,owned)
                for x in rows:owned[(x['pid'],x['start'])]=x
                rss=sum(x['rss'] for x in rows if x['state']!='Z');peak=max(peak,rss);res=resources()
                samples.write(json.dumps({'seconds':time.monotonic()-start,**res,'ownedRss':rss,'members':rows})+'\n');samples.flush()
                unchanged()
                if res['memAvailable']<2048*M:reason='system_available_floor'
                elif res['diskAvailable']<1024*M:reason='disk_floor'
                elif rss>3072*M:reason='owned_rss_limit'
                elif time.monotonic()-start>180:reason='timeout'
                code=child.poll()
                if reason or code is not None:break
                time.sleep(.25)
            if reason:stop_owned(owned)
            code=child.wait(timeout=10)
    finally:
        stop_owned(owned)
    released=release_state(owned)
    last_release_at=time.monotonic()
    write(out/(label+'-release.json'),{**released,'releasedUtc':datetime.datetime.now(datetime.timezone.utc).isoformat(),'ownedIdentities':list(owned.values())})
    assert released['released'],'step_processes_not_released_to_kernel_echild'
    unchanged();text=log.read_text(errors='replace');checks=sum(x.startswith('PASS ') for x in text.splitlines())
    return {'step':label,'status':'PASS' if code==0 and reason is None else 'FAIL','launched':True,'exitCode':code,'checks':checks,'reason':reason,'peakOwnedRssBytes':peak,'seconds':time.monotonic()-start,'stdoutSha256':sha(log)}

steps=[];error=None;success=False
try:
    unchanged()
    command=[dotnet,'build','client/Jianxia2.Client.csproj','-t:Rebuild','--disable-build-servers','-m:1','-p:BuildInParallel=false','-p:UseSharedCompilation=false','-nodeReuse:false','-p:CscEnvironment=DOTNET_GCHeapHardLimit=0x60000000','-p:NuGetAudit=false','--configfile',str(T/'client/NuGet.Config'),'--verbosity','minimal']
    result=run('build',command);steps.append(result)
    if result['status']!='PASS':raise RuntimeError('build_not_pass')
    dll=T/'client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll';assert dll.is_file()
    dll_sha=sha(dll)
    for label,scene,result_file,marker in [
        ('style-headless','CombatTestStyleLifetimeProbe','result.json','COMBAT_TEST_STYLE_LIFETIME_PASS '),
        ('exclusive-headless','SourcePrefabExclusiveLifetimeProbe','exclusive-result.json','NEW_SOURCE_PREFAB_EXCLUSIVE_PASS ')]:
        result=run(label,[godot,'--headless','--path',str(T/'client'),'res://QA/'+scene+'.tscn']);steps.append(result)
        if result['status']!='PASS':raise RuntimeError(label+'_not_pass')
        log=(out/(label+'.log')).read_text(errors='replace')
        problems=[line for line in log.splitlines() if line.startswith(('ERROR:','SCRIPT ERROR:','Unhandled exception')) or 'out of memory' in line.lower() or 'objectdb instances leaked' in line.lower()]
        assert not problems,problems
        capture=json.loads((out/label/result_file).read_text())
        assert result['checks']==(29 if label=='style-headless' else 141)
        assert capture['passed'] is True and capture['checks']==result['checks'] and marker+str(result['checks']) in log
        assert capture['runtimeAssemblySha256']==dll_sha==sha(dll)
        assert capture['runtimeAssemblyMvid']==capture['diskAssemblyMvid'] and capture['forcedGC'] is False
        if label=='style-headless':assert capture['actualPixels'] is False and capture['liveHost'] is False
        else:
            assert capture['sourceSha256']==sha(T/'client/UI/SourcePrefabView.cs')
            assert capture['portablePdb']['ExactSourceIconsBytes'] is True
            assert capture['portablePdb']['SourceIconsSha256']==sha(T/'client/UI/SourceIcons.cs')
            assert capture['measuredCycles']==8 and capture['warmups']==2 and capture['originalTextureCount']==10
            assert capture['nativeGrowthLimit']==16*1024*1024 and capture['retainedGrowth']<=capture['nativeGrowthLimit']
            assert capture['closedNativeObjects'][-1]<=capture['closedNativeObjects'][0]
            assert capture['originalResourceBytesVerified'] is True and capture['historicalPassInherited'] is False
    unchanged();success=True
except BaseException as exc:
    error=type(exc).__name__+': '+str(exc)
finally:
    stop_owned(owned)
    released=release_state(owned)
    success=success and released['released']
    result={'success':success,'error':error,'steps':steps,'sourceBindingsSha256':source_sha,**released,'releasedUtc':datetime.datetime.now(datetime.timezone.utc).isoformat(),'ownedIdentities':list(owned.values()),'newExecution':True,'historicalPassReused':False,'oldGSStarted':False,'godotStarted':any(x['step']!='build' and x['launched'] for x in steps),'renderedPixelsTested':False,'liveHost':False,'forcedGC':False}
    write(out/'RESULT.json',result);write(out/'PROCESS_RELEASE.json',result);print(json.dumps(result))
raise SystemExit(0 if success else 1)
