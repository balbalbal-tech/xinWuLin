from pathlib import Path
import datetime,json,os,subprocess,sys,tempfile,time,hashlib
import process_ownership as g
if sys.flags.optimize:raise RuntimeError('optimized_python_would_disable_validation')
R=Path(__file__).resolve().parent
out=R/'RESULT.json'
if out.exists():raise RuntimeError('result_already_exists')
checks=[];known={};g.enable_local_subreaper()
def check(value,name):
    if not value:raise AssertionError(name)
    checks.append(name)
def start(code,*args):
    p=subprocess.Popen([sys.executable,'-c',code,*args],start_new_session=True,stdout=subprocess.DEVNULL,stderr=subprocess.DEVNULL)
    g.register_child(p)
    for row in g.members(p.pid,known):known[(row['pid'],row['start'])]=row
    return p
def await_file(p):
    limit=time.monotonic()+3
    while not p.exists() and time.monotonic()<limit:time.sleep(.005)
    check(p.exists(),'child_fixture_ready')
def stop(name):
    state=g.stop_owned(known)
    check(state['released'] and state['kernelNoChildren'],name+'_kernel_echild')
    check(not state['matchingLiveIdentities'],name+'_no_live_owned')
    return state
success=False;error=None
try:
    p=start('import sys;sys.exit(42)')
    time.sleep(.1)
    check(g.reap_owned_children(),'normal_exit_reaped')
    check(p.wait()==42,'reaped_popen_preserves_real_exit_code')
    stop('normal_exit')
    with tempfile.TemporaryDirectory(prefix='owned-process-regression-') as directory:
        d=Path(directory)
        # The first scan sees only the parent. It then forks an unobserved child
        # and exits. Cleanup must discover the orphan through its subreaper.
        ready=d/'ready';go=d/'go';pidfile=d/'orphan'
        p=start('''import os,pathlib,time,sys
r,g,p=map(pathlib.Path,sys.argv[1:]);r.write_text('ready')
while not g.exists():time.sleep(.001)
x=os.fork()
if x==0:
 p.write_text(str(os.getpid()));time.sleep(30);os._exit(0)
os._exit(7)
''',str(ready),str(go),str(pidfile))
        await_file(ready);g.refresh_owned(known);go.write_text('go');await_file(pidfile)
        orphan=int(pidfile.read_text());time.sleep(.03)
        check(not g.reap_owned_children(),'unobserved_orphan_blocks_release')
        state=stop('late_fork')
        check(any(row['pid']==orphan for row in state['reapedChildren']),'late_fork_child_reaped')
        check(p.wait()==7,'late_fork_parent_exit_preserved')
        # A TERM handler itself forks before exiting; the new child also leaves
        # the original session. Only our subreaper may own/reap this descendant.
        ready=d/'term-ready';pidfile=d/'term-orphan'
        p=start('''import os,pathlib,time,signal,sys
r,p=map(pathlib.Path,sys.argv[1:])
def term(*a):
 x=os.fork()
 if x==0:
  signal.signal(signal.SIGTERM,signal.SIG_IGN);os.setsid();p.write_text(str(os.getpid()));time.sleep(30);os._exit(0)
 os._exit(9)
signal.signal(signal.SIGTERM,term);r.write_text('ready')
while True:time.sleep(.01)
''',str(ready),str(pidfile))
        await_file(ready);state=stop('term_late_new_session')
        check(pidfile.exists(),'term_handler_really_forked')
        orphan=int(pidfile.read_text())
        check(any(row['pid']==orphan for row in state['reapedChildren']),'new_session_orphan_reaped')
        check(p.wait()==9,'term_parent_exit_preserved')
        check(not g.owned_sessions,'empty_session_identifiers_retired')
    success=True
except BaseException as exc:error=type(exc).__name__+': '+str(exc)
finally:
    state=g.stop_owned(known)
    success=success and state['released']
    report={'success':success,'checks':len(checks),'assertions':checks,'error':error,**state,
            'ownedIdentities':list(known.values()),'moduleSha256':hashlib.sha256((R/'process_ownership.py').read_bytes()).hexdigest(),
            'sdkStarted':False,'onlyOwnPythonChildren':True,'releasedUtc':datetime.datetime.now(datetime.timezone.utc).isoformat()}
    out.write_text(json.dumps(report,indent=2)+'\n');print(json.dumps(report))
raise SystemExit(0 if success else 1)
