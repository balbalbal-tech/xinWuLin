#!/usr/bin/env python3
"""NEW SourceIcons guarded build and headless checks; immutable source bindings and local process/resource guards."""
from pathlib import Path
import datetime, fcntl, hashlib, json, os, signal, subprocess, sys, time
R=Path(__file__).resolve().parent
T=R/'tree'
M=1024*1024

def sha(p):
    h=hashlib.sha256()
    with p.open('rb') as f:
        for b in iter(lambda:f.read(1024*1024),b''):h.update(b)
    return h.hexdigest()
def write(p,x):p.write_text(json.dumps(x,indent=2)+'\n')
def proc(pid):
    try:
        t=Path('/proc',str(pid),'stat').read_text();a=t[t.rfind(')')+2:].split()
        return dict(pid=int(pid),state=a[0],ppid=int(a[1]),pgrp=int(a[2]),session=int(a[3]),start=int(a[19]),rss=int(a[21])*os.sysconf('SC_PAGE_SIZE'))
    except (OSError,ValueError,IndexError):return None
def same(x):
    p=proc(x['pid']);return p is not None and p['start']==x['start']
def resources():
    memory={x.split(':')[0]:int(x.split()[1])*1024 for x in Path('/proc/meminfo').read_text().splitlines() if ':' in x}
    d=os.statvfs(R)
    return {'memAvailable':memory['MemAvailable'],'diskAvailable':d.f_bavail*d.f_frsize}
def members(session,known):
    allrows=[p for item in Path('/proc').iterdir() if item.name.isdigit() and (p:=proc(item.name)) is not None]
    owned={p['pid']:p for p in allrows if p['session']==session or (p['pid'],p['start']) in known}
    for _ in range(20):
        extra={p['pid']:p for p in allrows if p['ppid'] in owned and p['pid'] not in owned}
        if not extra:break
        owned.update(extra)
    return list(owned.values())
def stop_owned(owned):
    for sig in [signal.SIGTERM,signal.SIGKILL]:
        for x in owned.values():
            if same(x) and (proc(x['pid']) or {}).get('state')!='Z':
                try:os.kill(x['pid'],sig)
                except ProcessLookupError:pass
        deadline=time.monotonic()+5
        while time.monotonic()<deadline and any(same(x) and (proc(x['pid']) or {}).get('state')!='Z' for x in owned.values()):time.sleep(.1)

if sys.flags.optimize:raise SystemExit('optimized_python_disables_required_assertions')
if len(sys.argv)!=4:raise SystemExit('UNIQUE_RUN DOTNET_PATH GODOT_PATH')
name,dotnet,godot=sys.argv[1:]
assert '/' not in name and name not in ['', '.', '..']
# Prevent concurrent invocation in the same prepared work directory.
# Any wider shared-machine scheduling remains the caller's responsibility.
local_lock=(R/'.runner.lock').open('a')
try:fcntl.flock(local_lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
except BlockingIOError:raise SystemExit('another_runner_owns_this_work_directory')
source=R/'SOURCE_BINDINGS.json';source_sha=sha(source);binding=json.loads(source.read_text())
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
        assert not [x for x in owned.values() if same(x) and (proc(x['pid']) or {}).get('state')!='Z']
        while time.monotonic()-last_release_at<30:
            permit();time.sleep(min(.5,30-(time.monotonic()-last_release_at)))
    unchanged();admission=resources();write(out/(label+'-admission.json'),admission)
    if admission['memAvailable']<4096*M or admission['diskAvailable']<1064*M:
        return {'step':label,'status':'HELD_BEFORE_START','launched':False,'exitCode':None,'checks':0,'reason':'startup_resource_floor'}
    log=out/(label+'.log');sample=out/(label+'-samples.jsonl');start=time.monotonic();peak=0;reason=None;child=None;code=None
    env=os.environ.copy();env.update(DOTNET_ROOT=str(Path(dotnet).parent),DOTNET_PROCESSOR_COUNT='1',DOTNET_gcServer='0',DOTNET_GCHeapHardLimit='0x30000000' if label=='headless' else '0x40000000',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_NOLOGO='1',DOTNET_CLI_HOME=str(R/'.dotnet-home'),NUGET_PACKAGES=str(R/'.nuget'))
    for key,directory in {'HOME':'home','XDG_DATA_HOME':'data','XDG_CONFIG_HOME':'config','XDG_CACHE_HOME':'cache'}.items():
        path=out/'runtime-environment'/directory;path.mkdir(parents=True,exist_ok=True);env[key]=str(path)
    (Path(env['XDG_CACHE_HOME'])/'fontconfig').mkdir(parents=True,exist_ok=True)
    env.update(SOURCE_ICONS_CHECKPOINT_OUTPUT=str(out/'captures'),SOURCE_ICONS_CHECKPOINT_ASSEMBLY=str(T/'client/.godot/mono/temp/bin/Debug/SourceIconsCheckpoint.dll'))
    write(out/(label+'-command.json'),{'command':command,'cwd':str(T),'timeoutSeconds':180,'environment':{k:env[k] for k in ['DOTNET_ROOT','DOTNET_PROCESSOR_COUNT','DOTNET_gcServer','DOTNET_GCHeapHardLimit','HOME','XDG_DATA_HOME','XDG_CONFIG_HOME','XDG_CACHE_HOME']}})
    try:
        with log.open('wb') as stream,sample.open('w') as samples:
            child=subprocess.Popen(command,cwd=T,env=env,stdout=stream,stderr=subprocess.STDOUT,start_new_session=True)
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
    remaining=[x for x in owned.values() if same(x) and (proc(x['pid']) or {}).get('state')!='Z']
    last_release_at=time.monotonic()
    write(out/(label+'-release.json'),{'released':not remaining,'releasedUtc':datetime.datetime.now(datetime.timezone.utc).isoformat(),'ownedIdentities':list(owned.values()),'matchingLiveIdentities':remaining})
    assert not remaining,'step_processes_not_released'
    unchanged();text=log.read_text(errors='replace');checks=sum(x.startswith('PASS ') for x in text.splitlines())
    return {'step':label,'status':'PASS' if code==0 and reason is None else 'FAIL','launched':True,'exitCode':code,'checks':checks,'reason':reason,'peakOwnedRssBytes':peak,'seconds':time.monotonic()-start,'stdoutSha256':sha(log)}

steps=[];error=None;success=False
try:
    unchanged()
    (out/'captures').mkdir()
    command=[dotnet,'build','client/SourceIconsCheckpoint.csproj','-t:Rebuild','--disable-build-servers','-m:1','-p:BuildInParallel=false','-p:UseSharedCompilation=false','-nodeReuse:false','-p:CscEnvironment=DOTNET_GCHeapHardLimit=0x60000000','-p:NuGetAudit=false','--configfile',str(T/'client/NuGet.Config'),'--verbosity','minimal']
    result=run('build',command);steps.append(result)
    if result['status']!='PASS':raise RuntimeError('build_not_pass')
    dll=T/'client/.godot/mono/temp/bin/Debug/SourceIconsCheckpoint.dll'
    assert dll.is_file(),'actual_compiled_dll_missing'
    dll_sha=sha(dll)
    pdb=dll.with_suffix('.pdb');assert pdb.is_file(),'actual_portable_pdb_missing';pdb_sha=sha(pdb)
    command=[godot,'--headless','--path',str(T/'client'),'res://QA/SourceIconsCheckpointProbe.tscn']
    result=run('headless',command);steps.append(result)
    assert result['status']=='PASS','headless_not_pass'
    log=(out/'headless.log').read_text(errors='replace')
    problems=[line for line in log.splitlines() if line.startswith(('ERROR:','SCRIPT ERROR:','Unhandled exception')) or 'out of memory' in line.lower() or 'objectdb instances leaked' in line.lower()]
    assert not problems,problems
    capture=json.loads((out/'captures/result.json').read_text())
    assert capture['passed'] is True and capture['status']=='NEW-checkpoint-only' and capture['checks']==result['checks']
    assert 'NEW_SOURCE_ICONS_CHECKPOINT_PASS '+str(result['checks']) in log
    assert capture['assemblySha']==dll_sha==sha(dll)
    assert capture['pdbSha']==pdb_sha==sha(pdb)
    assert capture['sourceDocuments']['UI/SourceIcons.cs']==sha(T/'client/UI/SourceIcons.cs')
    assert capture['sourceDocuments']['QA/SourceIconsCheckpointProbe.cs']==sha(T/'client/QA/SourceIconsCheckpointProbe.cs')
    assert capture['runtimeMvid']==capture['diskMvid']
    assert capture['sourceSha']==sha(T/'client/UI/SourceIcons.cs')
    assert capture['uniqueNativeBases']==6 and capture['uniqueDecodedBytes']==100663296 and capture['paddedIcons']==44
    assert capture['inheritedPass'] is False and capture['forcedGC'] is False and capture['screenRenderedPixels'] is False
    unchanged();success=True
except BaseException as exc:
    error=type(exc).__name__+': '+str(exc)
finally:
    stop_owned(owned)
    live=[x for x in owned.values() if same(x) and (proc(x['pid']) or {}).get('state')!='Z']
    result={'success':success,'error':error,'steps':steps,'sourceBindingsSha256':source_sha,'released':not live,'releasedUtc':datetime.datetime.now(datetime.timezone.utc).isoformat(),'ownedIdentities':list(owned.values()),'matchingLiveIdentities':live,'newExecution':True,'historicalPassReused':False,'oldGSStarted':False,'godotStarted':any(x['step']=='headless' and x['launched'] for x in steps),'liveHost':False,'forcedGC':False}
    write(out/'RESULT.json',result);write(out/'PROCESS_RELEASE.json',result);print(json.dumps(result))
raise SystemExit(0 if success else 1)
