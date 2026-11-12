"""Unexecuted portable functional-reproduction recipe. Linux/Python stdlib only.
Requires the exact pinned SDK/references, a fresh output directory and an existing
shared advisory lock. Not the original historical supervisor or metadata audit.
"""
import argparse,fcntl,hashlib,json,os,pathlib,runpy,selectors,shutil,signal,subprocess,sys,time
P=pathlib.Path

def need(v,m):
    if not v:raise RuntimeError(m)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def pin(p,r):need(p.is_file() and not p.is_symlink() and p.stat().st_size==r['bytes'] and sha(p)==r['sha256'],'changed input '+str(p))
def processes():
    out={}
    for d in P('/proc').iterdir():
        if not d.name.isdigit():continue
        try:
            v=(d/'stat').read_text().rsplit(')',1)[1].split();out[int(d.name)]={'start':v[19],'ppid':int(v[1]),'state':v[0],'rss':int(v[21])*os.sysconf('SC_PAGE_SIZE')}
        except (FileNotFoundError,ProcessLookupError,PermissionError):pass
    return out

def main():
    start=time.monotonic();deadline=start+150
    a=argparse.ArgumentParser(description=__doc__)
    for k in ('dotnet-root','references','output','lock'):a.add_argument('--'+k,type=P,required=True)
    a.add_argument('--source-root',type=P);a.add_argument('--allow-unknown-hard-cgroup',action='store_true');args=a.parse_args()
    need(sys.dont_write_bytecode,'run with python3 -B');T=P(__file__).resolve().parent;Q=T.parents[1]/'docs/qa/mobile-combat-number-consumer-2026-11-12'
    B=json.loads((Q/'BUILD-IDENTITY.json').read_text());sources=json.loads((T/'COMPILED-SOURCES.json').read_text())['source_documents'];cases=json.loads((T/'CASES.json').read_text())['expected_stdout_lines']
    root=args.dotnet_root.resolve();refs=args.references.resolve();out=args.output.absolute();lockpath=args.lock.absolute()
    need(not out.exists() and out.parent.is_dir() and not out.parent.is_symlink(),'fresh output directory')
    need(lockpath.is_file() and not lockpath.is_symlink(),'existing shared lock required')
    saved=sys.argv;sys.argv=[str(T/'check_sources.py')]+(['--source-root',str(args.source_root)] if args.source_root else [])
    try:runpy.run_path(str(T/'check_sources.py'),run_name='__main__')
    finally:sys.argv=saved
    toolpins={str(root/x['path']):x for x in B['future_runner_tool_pins']}
    for path,row in toolpins.items():pin(P(path),row)
    for row in B['production_references']['refs']:
        f=refs/P(row['path']).name;pin(f,row);pin(f.with_suffix('.pdb'),dict(bytes=row['pdb_bytes'],sha256=row['pdb_sha256']))
    for row in sources:pin(T/row['path'],row)
    need(time.monotonic()<deadline,'preflight wall limit')
    avail=int(next(s for s in P('/proc/meminfo').read_text().splitlines() if s.startswith('MemAvailable:')).split()[1])*1024;v=os.statvfs(out.parent)
    need(avail>=2*1024**3 and v.f_bavail*v.f_frsize>=1024**3,'visible2GiB RAM/1GiB disk')
    need(args.allow_unknown_hard_cgroup,'explicit acceptance required: no hard ancestor-cgroup guarantee')
    proc=None;seen=set();cleaning=False;finalizing=False;stop=False;commands=[];logbytes=0;peak=0;result={'status':'FAILED','historical_result_recreated':False,'PDB_metadata_independently_decoded':False}
    def family():
        rows=processes();owned={pid for pid,r in rows.items() if (pid,r['start']) in seen};changed=True
        while changed:
            changed=False
            for pid,r in rows.items():
                if pid not in owned and r['ppid'] in owned:owned.add(pid);seen.add((pid,r['start']));changed=True
        return {pid:rows[pid] for pid in owned if rows[pid]['state']!='Z'}
    def kill_owned():
        for pid,r in family().items():
            current=processes().get(pid)
            if current and (pid,current['start'])==(pid,r['start']) and (pid,current['start']) in seen:
                try:os.kill(pid,signal.SIGKILL)
                except ProcessLookupError:pass
        if proc is not None and not any(pid==proc.pid for pid,_ in seen) and proc.poll() is None:proc.kill()
    def cleanup(row):
        nonlocal cleaning
        cleaning=True;empty=0;begun=time.monotonic()
        try:
            while empty<3:
                if family():kill_owned();empty=0
                else:empty+=1
                if proc is not None:
                    try:proc.wait(timeout=.1)
                    except subprocess.TimeoutExpired:kill_owned();empty=0
                row['survivors']=[dict(pid=pid,start=r['start']) for pid,r in family().items()]
                if row['survivors']:empty=0
                if time.monotonic()-begun>5:row['cleanup_target_exceeded']=True
                time.sleep(.05)
            row['empty_scans']=empty;row['direct_reaped']=proc is None or proc.returncode is not None
        finally:cleaning=False
    def interrupted(sig,frame):
        nonlocal stop
        stop=True
        if not cleaning and not finalizing:raise RuntimeError('signal '+str(sig))
    def output_bytes():return sum(p.stat().st_size for p in out.rglob('*') if p.is_file())
    old={s:signal.signal(s,interrupted) for s in (signal.SIGINT,signal.SIGTERM)}
    lock=lockpath.open('r+b');held=False
    try:
        fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB);held=True;need(not out.exists(),'fresh under lock');out.mkdir()
        for _ in range(3):
            active=[]
            for pid,r in processes().items():
                if pid==os.getpid() or r['state']=='Z':continue
                try:exe=(P('/proc')/str(pid)/'exe').readlink().name
                except OSError:continue
                if exe=='dotnet' or exe.startswith('Godot'):active.append(pid)
            need(not active,'other SDK/native active');time.sleep(.05)
        env={'PATH':str(root)+':/usr/bin:/bin','LANG':'C.UTF-8','DOTNET_ROOT':str(root),'DOTNET_EnableDiagnostics':'0','DOTNET_MULTILEVEL_LOOKUP':'0','DOTNET_GCHeapHardLimit':'20000000','DOTNET_CLI_TELEMETRY_OPTOUT':'1','DOTNET_SKIP_FIRST_TIME_EXPERIENCE':'1','PYTHONDONTWRITEBYTECODE':'1'}
        for key in ['HOME','TMPDIR','XDG_RUNTIME_DIR','XDG_DATA_HOME','XDG_CACHE_HOME','XDG_CONFIG_HOME']:
            p=out/key.lower();p.mkdir(mode=0o700);env[key]=str(p)
        env['TMP']=env['TEMP']=env['TMPDIR'];env['DOTNET_CLI_HOME']=env['HOME'];folder=out/'bin';folder.mkdir()
        for row in B['production_references']['refs']:
            p=refs/P(row['path']).name;shutil.copyfile(p,folder/p.name);shutil.copyfile(p.with_suffix('.pdb'),folder/p.with_suffix('.pdb').name)
        name='MobileCombatNumberConsumer.consumer.Checks';dll=folder/(name+'.dll');pdb=dll.with_suffix('.pdb');rc=folder/(name+'.runtimeconfig.json');rc.write_text(json.dumps(B['runtimeconfig'])+'\n')
        opts=['/nostdlib+','/target:exe','/langversion:12','/nullable:enable','/debug:portable','/deterministic+','/checksumalgorithm:SHA256','/embed','/out:"'+str(dll)+'"','/pdb:"'+str(pdb)+'"']
        opts+=['/reference:"'+str(root/r['path'])+'"' for r in B['future_runner_tool_pins'] if r['path'].startswith('packs/')]
        opts+=['/reference:'+('ProductionClient=' if P(r['path']).name=='Jianxia2.Client.dll' else '')+'"'+str(folder/P(r['path']).name)+'"' for r in B['production_references']['refs']]
        opts+=['"'+str(T/r['path'])+'"' for r in sources];rsp=out/'compile.rsp';rsp.write_text('\n'.join(opts)+'\n')
        loaded=out/'loaded.json'
        for name,argv in [('compile',[str(root/'dotnet'),str(root/'sdk/8.0.428/Roslyn/bincore/csc.dll'),'/noconfig','@'+str(rsp)]),('run',[str(root/'dotnet'),str(dll),str(loaded)])]:
            need(not stop and time.monotonic()<deadline,'wall/interruption');seen=set();proc=None;row={'name':name,'argv':argv};commands.append(row);sel=None;begun=time.monotonic()
            try:
                proc=subprocess.Popen(argv,cwd=out,env=env,stdin=subprocess.DEVNULL,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,start_new_session=True)
                initial=processes().get(proc.pid);need(initial is not None and initial['ppid']==os.getpid(),'initial Popen identity');seen.add((proc.pid,initial['start']));row['initial_pid_start']=[proc.pid,initial['start']]
                sel=selectors.DefaultSelector();sel.register(proc.stdout,selectors.EVENT_READ)
                with (out/(name+'.log')).open('xb',buffering=0) as log:
                    while True:
                        for key,_ in sel.select(.02):
                            data=os.read(key.fileobj.fileno(),65536)
                            if not data:sel.unregister(key.fileobj);continue
                            left=1024**2-logbytes;log.write(data[:left]);logbytes+=min(len(data),left);need(len(data)<=left,'log cap')
                        rss=sum(x['rss'] for x in family().values())+processes()[os.getpid()]['rss'];peak=max(peak,rss)
                        need(rss<=1024**3 and output_bytes()<=64*1024**2,'RSS/output cap');need(time.monotonic()<deadline and not stop,'whole wall/interruption')
                        if proc.poll() is not None and not sel.get_map():break
                row['exit_code']=proc.wait();need(row['exit_code']==0,'stage failed '+name)
            finally:
                cleanup(row)
                if sel:sel.close()
                if proc is not None:
                    row['exit_code']=proc.returncode
                    if proc.stdout:proc.stdout.close()
                row['seconds']=time.monotonic()-begun
            need(not row.get('cleanup_target_exceeded') and not stop,'cleanup failure prohibits next stage')
        need((out/'run.log').read_text().splitlines()==cases,'exact22CHECK/PASS22')
        observed=json.loads(loaded.read_text());prod={P(r['path']).name:r for r in B['production_references']['refs']};found=set();entry=0
        for x in observed:
            p=P(x['path']);pin(p,x);need(not x['dynamicAssembly'],'dynamic assembly not allowed')
            if p==dll:entry+=1
            elif p.parent==folder and p.name in prod:
                expected=prod[p.name];pin(p,expected);need(x['mvid']==expected['mvid'] and x['fullName'].split(',')[0]==p.stem,'production MVID/simple name');found.add(p.name)
            else:need(str(p) in toolpins and str(p).startswith(str(root/'shared/Microsoft.NETCore.App/8.0.34')+'/'),'unexpected module');pin(p,toolpins[str(p)])
        need(entry==1 and found==set(prod),'all4 production plus fixture actually loaded')
        for row in sources:pin(T/row['path'],row)
        for path,row in toolpins.items():pin(P(path),row)
        for row in B['production_references']['refs']:pin(refs/P(row['path']).name,row)
        need(time.monotonic()<deadline and output_bytes()<=64*1024**2,'terminal limits')
        result.update(status='PORTABLE_FUNCTIONAL22_PASS',scenarios=22,managed_modules=len(observed),production_modules=4,new_PE_sha256=sha(dll),new_PDB_sha256=sha(pdb))
    except BaseException as e:result['error']=type(e).__name__+': '+str(e)
    finally:
        finalizing=True
        cleanup(result)
        if held:fcntl.flock(lock,fcntl.LOCK_UN)
        lock.close()
        for sig,h in old.items():signal.signal(sig,h)
        result.update(commands=commands,whole_seconds=time.monotonic()-start,peak_sampled_owned_plus_supervisor_RSS=peak,log_bytes=logbytes,lock_released=held,lock_closed=lock.closed)
        if result['whole_seconds']>150 or stop or result.get('cleanup_target_exceeded'):result['status']='FAILED'
        if out.exists():(out/'RESULT.json').open('x').write(json.dumps(result,indent=2)+'\n')
    print(json.dumps(result,indent=2));return 0 if result['status']=='PORTABLE_FUNCTIONAL22_PASS' else 1
if __name__=='__main__':sys.exit(main())
