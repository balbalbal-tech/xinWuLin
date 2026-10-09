import datetime,hashlib,json,os,resource,shutil,signal,subprocess,time
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
PAGE=os.sysconf('SC_PAGE_SIZE')
MIB=1024**2
STOP=None
def stopped(sig,_frame):
    global STOP
    STOP=sig
signal.signal(signal.SIGTERM,stopped)
signal.signal(signal.SIGINT,stopped)
def digest(p):
    h=hashlib.sha256()
    with p.open('rb') as f:
        for data in iter(lambda:f.read(MIB),b''):h.update(data)
    return h.hexdigest()
def write(p,obj):p.write_text(json.dumps(obj,indent=2)+'\n')
def matches(rows):return all((ROOT/r['path']).is_file() and digest(ROOT/r['path'])==r['sha256'] for r in rows)
def bind(files):return [{'path':str(p.relative_to(ROOT)),'bytes':p.stat().st_size,'sha256':digest(p)} for p in sorted(set(files))]
def observation():
    values={k:int(v.strip().split()[0])*1024 for k,v in (line.split(':',1) for line in Path('/proc/meminfo').read_text().splitlines())}
    if 'MemAvailable' not in values:raise RuntimeError('System MemAvailable unavailable')
    return {'utc':datetime.datetime.now(datetime.timezone.utc).isoformat(),'mode':'SYSTEM_OBSERVATION_NOT_PROVEN_CGROUP_LIMIT',
            'systemMemAvailableBytes':values['MemAvailable'],'systemMemTotalBytes':values['MemTotal'],
            'cgroupMemoryLimit':'NOT_AVAILABLE','cgroupMemoryCurrent':'NOT_AVAILABLE','globalOomCounters':'NOT_AVAILABLE',
            'diskFreeBytes':shutil.disk_usage(ROOT).free}
def process(pid):
    try:
        raw=(Path('/proc')/str(pid)/'stat').read_text();f=raw[raw.rindex(')')+2:].split()
        return {'pid':int(pid),'ppid':int(f[1]),'pgrp':int(f[2]),'session':int(f[3]),'start':int(f[19]),'rss':int(f[21])*PAGE,'state':f[0]}
    except (OSError,ValueError,IndexError):return None
def same(row):
    now=process(row['pid'])
    return now and all(now[k]==row[k] for k in ['start','pgrp','session'])
def group(pgid):
    rows=[]
    for p in Path('/proc').iterdir():
        if p.name.isdigit():
            row=process(p.name)
            if row and row['session']==pgid:rows.append(row)
    return rows
def cleanup(child,known):
    start=time.monotonic()
    while time.monotonic()-start<5:
        rows=[r for r in group(child.pid) if r['state']!='Z']
        if not rows:
            try:child.wait(timeout=1)
            except subprocess.TimeoutExpired:return False
            return True
        if not any(same(r) for r in known.values()):return False
        known.update({r['pid']:r for r in rows})
        sig=signal.SIGTERM if time.monotonic()-start<2 else signal.SIGKILL
        for r in rows:
            if same(r):
                try:os.kill(r['pid'],sig)
                except ProcessLookupError:pass
        time.sleep(.1)
    return not [r for r in group(child.pid) if r['state']!='Z']
def run(command,out,check,timeout=600):
    out.mkdir(exist_ok=False);check();before=observation();write(out/'before.json',before)
    if STOP or before['systemMemAvailableBytes']<4096*MIB or before['diskFreeBytes']<1024*MIB+40*MIB:
        write(out/'result.json',{'status':'held-before-launch','launched':False,'globalOomCounters':'NOT_AVAILABLE'});return False
    if os.environ.get('DOTNET_GCHeapHardLimit')!='0x10000000' or os.environ.get('DOTNET_PROCESSOR_COUNT')!='1':raise RuntimeError('GC256/CPU1 missing')
    if resource.getrlimit(resource.RLIMIT_CORE)[0]!=0:raise RuntimeError('Owned core dumps enabled')
    write(out/'command.json',{'command':command,'msbuildGCHeapBytes':128*MIB,'cscGCHeapBytes':2048*MIB,'ownedRssStopBytes':3072*MIB,'systemAvailableStopBytes':2048*MIB,'defaultAnalyzers':True})
    peak=0;reason=None;error=None;known={};leader=None;environments={}
    with (out/'process.log').open('w') as log,(out/'samples.jsonl').open('w') as samples:
        fresh=observation();write(out/'launch.json',fresh)
        if STOP or fresh['systemMemAvailableBytes']<4096*MIB or fresh['diskFreeBytes']<1024*MIB+40*MIB:
            write(out/'result.json',{'status':'held-before-launch','launched':False,'globalOomCounters':'NOT_AVAILABLE'});return False
        started=time.monotonic();child=subprocess.Popen(command,cwd=ROOT,stdout=log,stderr=subprocess.STDOUT,start_new_session=True)
        try:
            leader=process(child.pid)
            if not leader or leader['pgrp']!=child.pid or leader['session']!=child.pid:raise RuntimeError('Owned session missing')
            known[leader['pid']]=leader;write(out/'leader.json',leader)
            while child.poll() is None:
                rows=group(child.pid);known.update({r['pid']:r for r in rows});
                for row in rows:
                    key=str(row['pid'])+":"+str(row['start'])
                    if key not in environments:
                        try:
                            env=dict(v.split(b"=",1) for v in (Path('/proc')/str(row['pid'])/'environ').read_bytes().split(b"\0") if b"=" in v)
                            selected={k.decode():v.decode() for k,v in env.items() if k in [b"DOTNET_GCHeapHardLimit",b"COMPlus_GCHeapHardLimit",b"DOTNET_GCHeapHardLimitPercent",b"COMPlus_GCHeapHardLimitPercent",b"DOTNET_PROCESSOR_COUNT",b"DOTNET_gcServer"]}
                            cmd=(Path('/proc')/str(row['pid'])/'cmdline').read_bytes().split(b"\0")[0].decode()
                            environments[key]={'pid':row['pid'],'start':row['start'],'executableArgument':cmd,'budgetEnvironment':selected}
                            write(out/'actual-process-budget-environments.json',list(environments.values()))
                        except (OSError,ValueError):pass
                obs=observation();rss=sum(r['rss'] for r in rows);peak=max(peak,rss)
                samples.write(json.dumps({'elapsed':time.monotonic()-started,'rss':rss,'members':rows,'observation':obs})+'\n');samples.flush()
                if STOP:reason='signal-'+str(STOP)
                elif rss>=3072*MIB:reason='owned-rss-limit'
                elif obs['systemMemAvailableBytes']<2048*MIB:reason='system-available-stop'
                elif obs['diskFreeBytes']<1024*MIB:reason='disk-floor'
                elif time.monotonic()-started>timeout:reason='timeout'
                if reason:break
                time.sleep(.25)
        except BaseException as exc:reason='guard-exception';error=type(exc).__name__+': '+str(exc)
        finally:
            running=child.poll() is None
            if running or [r for r in group(child.pid) if r['state']!='Z']:
                reason=reason or 'unexpected-owned-descendants'
                if not leader and running:
                    child.terminate()
                    try:child.wait(timeout=2)
                    except subprocess.TimeoutExpired:child.kill();child.wait(timeout=2)
                if not cleanup(child,known):reason+=';cleanup-incomplete'
            child.wait(timeout=2)
    after=observation();write(out/'after.json',after)
    import re
    bad_text=bool(re.search(r'(^|[ :])warning |警告\s+[A-Z]+\d+|[1-9]\d*\s*个警告|[1-9]\d*\s+Warning\(s\)|out of memory|OutOfMemoryException|内存不足|\bAD0001\b|\bCS8032\b',(out/'process.log').read_text(),re.I|re.M))
    check()
    if STOP:reason=reason or 'signal-'+str(STOP)
    success=child.returncode==0 and not reason and not bad_text
    write(out/'result.json',{'status':'phase-clean' if success else 'stopped' if reason else 'failed','launched':True,'exitCode':child.returncode,
                            'reason':reason,'exception':error,'warningOrOomText':bad_text,'peakObservedOwnedRss':peak,
                            'elapsedSeconds':time.monotonic()-started,'sourceBindingsUnchanged':True,'globalOomCounters':'NOT_AVAILABLE'})
    return success
