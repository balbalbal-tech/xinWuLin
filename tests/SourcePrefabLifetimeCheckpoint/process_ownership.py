"""Owned subprocess cleanup only. Linux child-subreaper plus ECHILD closure."""
from pathlib import Path
import ctypes, os, signal, time
owned_sessions=set()
subreaper_enabled=False
_owned_children={}
_reaped=[]

def proc(pid):
    try:
        text=Path('/proc',str(pid),'stat').read_text();a=text[text.rfind(')')+2:].split()
        return dict(pid=int(pid),state=a[0],ppid=int(a[1]),pgrp=int(a[2]),session=int(a[3]),start=int(a[19]),rss=int(a[21])*os.sysconf('SC_PAGE_SIZE'))
    except (OSError,ValueError,IndexError):return None

def same(row):
    current=proc(row['pid']);return current is not None and current['start']==row['start']

def enable_local_subreaper():
    global subreaper_enabled
    libc=ctypes.CDLL(None,use_errno=True)
    if libc.prctl(36,1,0,0,0)!=0:raise OSError(ctypes.get_errno(),'guard_child_subreaper_required')
    value=ctypes.c_int()
    if libc.prctl(37,ctypes.byref(value),0,0,0)!=0 or value.value!=1:
        raise RuntimeError('guard_child_subreaper_not_confirmed')
    subreaper_enabled=True

def register_child(child):
    if not subreaper_enabled:raise RuntimeError('guard_subreaper_before_spawn_required')
    _owned_children[child.pid]=child
    owned_sessions.add(child.pid)

def members(session,known):
    allrows=[p for item in Path('/proc').iterdir() if item.name.isdigit() and (p:=proc(item.name)) is not None]
    sessions=owned_sessions|({session} if session is not None else set())
    rows={p['pid']:p for p in allrows if p['session'] in sessions or (p['pid'],p['start']) in known
          or (subreaper_enabled and p['ppid']==os.getpid())}
    for _ in range(64):
        extra={p['pid']:p for p in allrows if p['ppid'] in rows and p['pid'] not in rows}
        if not extra:break
        rows.update(extra)
    return list(rows.values())

def refresh_owned(known):
    rows=members(None,known)
    for row in rows:known[(row['pid'],row['start'])]=row
    return rows

def live_owned(known):
    refresh_owned(known)
    return [row for row in known.values() if same(row) and (proc(row['pid']) or {}).get('state')!='Z']

def reap_owned_children():
    """False includes living children. True requires kernel ECHILD, not a scan."""
    if not subreaper_enabled:return not _owned_children and not owned_sessions
    while True:
        try:pid,status=os.waitpid(-1,os.WNOHANG)
        except ChildProcessError:
            owned_sessions.clear()
            return True
        if pid==0:return False
        code=os.waitstatus_to_exitcode(status)
        _reaped.append({'pid':pid,'exitCode':code})
        child=_owned_children.get(pid)
        if child is not None:
            # No other thread calls poll/wait in this coordinator. Keep Popen's
            # true exit status if the subreaper collected its direct child.
            child.returncode=code

def release_state(known):
    no_children=reap_owned_children()
    live=live_owned(known)
    return {'released':no_children and not live,'kernelNoChildren':no_children,
            'matchingLiveIdentities':live,'reapedChildren':list(_reaped)}

def stop_owned(known):
    for sig in (signal.SIGTERM,signal.SIGKILL):
        deadline=time.monotonic()+5
        while True:
            state=release_state(known)
            if state['released']:return state
            for row in state['matchingLiveIdentities']:
                if not same(row) or (proc(row['pid']) or {}).get('state')=='Z':continue
                try:os.kill(row['pid'],sig)
                except ProcessLookupError:pass
            if time.monotonic()>=deadline:break
            time.sleep(.05)
    return release_state(known)
