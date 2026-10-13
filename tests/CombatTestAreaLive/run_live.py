"""Run the prebuilt production Host launcher and AreaCombatLiveProbe. Never builds."""
import argparse,json,os,subprocess,time
from pathlib import Path
p=argparse.ArgumentParser(description=__doc__)
for name in ('source-root','maps','dotnet','host-dll','godot','output'):
    p.add_argument('--'+name,required=True,type=Path)
p.add_argument('--headless',action='store_true')
p.add_argument('--lease-granted',action='store_true')
a=p.parse_args()
if not a.lease_granted:p.error('exclusive SDK/project execution lease must be held by caller')
for key in ('source_root','maps','dotnet','host_dll','godot','output'):
    if not getattr(a,key).is_absolute():p.error(key+' must be absolute')
a.output.mkdir(parents=False,exist_ok=False,mode=0o700)
env=os.environ.copy();env['JIANXIA_AREA_LIVE_OUTPUT']=str(a.output/'client');env.setdefault('DOTNET_PROCESSOR_COUNT','2')
host=client=None
result={'status':'FAIL','realHostTcp':True,'productionBusinessMain':True,'manualClock':False,'physicalMouseEvidence':False}
try:
    with (a.output/'host.log').open('w') as hl,(a.output/'client.log').open('w') as cl:
        # Compatible with existing RanmuLiveHost/TumoLiveHost readiness launcher.
        # Its historical GS27 counters are informational only; its full-world
        # cold validation applies to the current real2439 journal as well.
        host=subprocess.Popen([str(a.dotnet),str(a.host_dll),'--source-root',str(a.source_root),'--maps',str(a.maps),'--output',str(a.output/'host')],cwd=a.source_root,env=env,stdout=hl,stderr=subprocess.STDOUT)
        ready=a.output/'host'/'ready.json';deadline=time.monotonic()+600
        while not ready.exists():
            if host.poll() is not None:raise RuntimeError('host_exited_before_ready')
            if time.monotonic()>deadline:raise TimeoutError('host_ready')
            time.sleep(.1)
        port=json.loads(ready.read_text())['port']
        cmd=[str(a.godot),'--path',str(a.source_root/'client'),'--audio-driver','Dummy']
        if a.headless:cmd+=['--headless']
        cmd+=['res://QA/AreaCombatLiveProbe.tscn','--','--business-port',str(port)]
        client=subprocess.Popen(cmd,cwd=a.source_root,env=env,stdout=cl,stderr=subprocess.STDOUT)
        while client.poll() is None:
            if host.poll() is not None:raise RuntimeError('host_exited_during_client')
            if time.monotonic()>deadline:raise TimeoutError('area_live_timeout600')
            time.sleep(.1)
        report=json.loads((a.output/'client'/'RESULT.json').read_text())
        result['clientExit']=client.returncode;result['clientReport']=report
        if client.returncode or report['status']!='PASS':raise RuntimeError('area_live_failed')
        (a.output/'host'/'stop.request').write_text('area_live_complete\n')
        host.wait(timeout=30)
        completed=json.loads((a.output/'host'/'completed.json').read_text())
        if host.returncode or not completed['coldConstructorValidated'] or not completed['coldBytesUnchanged']:raise RuntimeError('actual_live_save_cold_validation_failed')
        result['hostColdValidated']=True
        result['status']='PASS'
except Exception as e:result['error']=str(e)
finally:
    for proc in (client,host):
        if proc and proc.poll() is None:
            proc.terminate()
            try:proc.wait(timeout=10)
            except subprocess.TimeoutExpired:proc.kill();proc.wait(timeout=5)
    (a.output/'RESULT.json').write_text(json.dumps(result,indent=2))
raise SystemExit(0 if result['status']=='PASS' else 1)
