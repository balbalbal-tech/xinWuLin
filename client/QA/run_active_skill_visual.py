#!/usr/bin/env python3
"""Run on the existing authorized cloud desktop; no display setup or installation."""
from pathlib import Path
import json,hashlib,subprocess,os,time,re,shutil,tempfile,sys
ROOT=Path(__file__).resolve().parents[2]
TOOLS=json.loads((ROOT.parent/'analysis-inputs/player-onboarding-20261006/ADVENTURE_TOOLS.json').read_text())
mode=sys.argv[1] if len(sys.argv)>1 else 'live'
tag=sys.argv[2] if len(sys.argv)>2 else 'render-r1'
if mode not in ['component','live','fault'] or not re.fullmatch('[a-z0-9-]+',tag):raise SystemExit('component|live result-tag required')
OUT=ROOT/'client/QA/active-skill-results-20261007'/tag
OUT.mkdir(parents=True,exist_ok=False)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def stop(p):
    if p is not None and p.poll() is None:
        p.terminate()
        try:p.wait(timeout=10)
        except subprocess.TimeoutExpired:p.kill();p.wait(timeout=5)
report={'success':False,'mode':mode,'originalCompleteActiveSkills':0};host=client=None;fault_stop=None;temporary=None
try:
    env=os.environ.copy();env.update(TOOLS['environment'])
    timing_only=env.get('ACTIVE_SKILL_PERF_ONLY')=='1'
    if timing_only and (mode!='live' or env.get('ACTIVE_SKILL_DEMO_ONLY')!='1'):raise RuntimeError('performance_timing_requires_explicit_live_clean_demo_mode')
    report.update({'timingOnly':timing_only,'imageCaptureRequested':not timing_only,'imagesCaptured':False,'captureTimingMode':'wall-clock'})
    if not env.get('DISPLAY') and not env.get('WAYLAND_DISPLAY'):raise RuntimeError('existing_cloud_desktop_required')
    cdll=ROOT/'client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll';hdll=ROOT/'server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll'
    report['clientDllSha256']=sha(cdll)
    sources=[p for p in (ROOT/'client').rglob('*.cs') if not {'.godot','obj','bin'}&set(p.parts)]
    if any(p.stat().st_mtime_ns>cdll.stat().st_mtime_ns for p in sources):raise RuntimeError('client_source_newer_than_binary')
    report['clientSourceSha256']={str(p.relative_to(ROOT)):sha(p) for p in sources}
    report['originalVisualProfileSha256']=sha(ROOT/'client/SkillVisual/Source/luohan-unity.json')
    temporary=tempfile.TemporaryDirectory(prefix='active-skill-render-')
    if True:
        private=Path(temporary.name)
        for n in ['xdg-data','xdg-config','xdg-cache']:(private/n).mkdir()
        env.update({'XDG_DATA_HOME':str(private/'xdg-data'),'XDG_CONFIG_HOME':str(private/'xdg-config'),'XDG_CACHE_HOME':str(private/'xdg-cache'),'DOTNET_CLI_TELEMETRY_OPTOUT':'1'})
        if mode=='component':
            env.update({'LUOHAN_VISUAL_QA_OUTPUT':str(OUT),'LUOHAN_VISUAL_RENDER':'1'})
            command=[TOOLS['godot'],'--audio-driver','Dummy','--path',str(ROOT/'client'),'res://SkillVisual/QA/LuohanUnityVisualAcceptance.tscn']
        else:
            profile_path=Path(os.environ.get('ACTIVE_SKILL_PROFILE_SOURCE',str(Path('/workspace/scratch/82170c2f696a/active35-private-20261007')/('fault' if mode=='fault' else 'normal')/'profile.json')))
            profile=json.loads(profile_path.read_text());shutil.copytree(profile['saveDirectory'],private/'save')
            # Reuse the verified private fixture credentials; never copy secrets into evidence.
            local_profile=private/'profile.json';local_profile.write_text(json.dumps(profile|{'saveDirectory':str(private/'save')}));local_profile.chmod(0o600)
            report['hostDllSha256']=sha(hdll);report['profilePolicy']=profile['policy']
            host_sources=[p for directory in ['server-business/Online','server-business/ModernLua','shared'] for p in (ROOT/directory).rglob('*.cs') if not {'obj','bin','.godot'}&set(p.parts)]
            if any(p.stat().st_mtime_ns>hdll.stat().st_mtime_ns for p in host_sources):raise RuntimeError('host_source_newer_than_binary')
            report['hostSourceSha256']={str(p.relative_to(ROOT)):sha(p) for p in host_sources}
            env.update({'ACTIVE_SKILL_PROFILE':str(local_profile),'ACTIVE_SKILL_OUTPUT':str(OUT),'ACTIVE_SKILL_RENDER':'1','ACTIVE_SKILL_FAULT_MODE':'1' if mode=='fault' else '0'})
            host_cmd=[TOOLS['dotnet'],str(hdll),'--business-data',str(ROOT/'server-business/ModernLua/data/npc-learning'),'--maps',TOOLS['maps'],'--data-dir',str(private/'save'),'--adventure-navigation',str(ROOT/'server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz'),'--enable-active-skill-qa','--active-skill-qa-seed','1','--port','0']
            if mode=='fault':
                fault_file=private/'fail-active-checkpoints';fault_file.write_text('1');fault_stop=private/'stop-host'
                config=private/'fault-host.json';config.write_text(json.dumps({'saveDirectory':str(private/'save'),'port':0,'faultFile':str(fault_file),'stopFile':str(fault_stop),'reportFile':str(OUT/'test-host-fault-report.json')}))
                test_dll=ROOT/'tests/ActiveSkillHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll'
                report['faultHarnessDllSha256']=sha(test_dll)
                host_cmd=[TOOLS['dotnet'],str(test_dll),str(ROOT),TOOLS['maps'],str(config),'serve-visual-fault']
            hlog=(OUT/'production-host.log').open('w');host=subprocess.Popen(host_cmd,cwd=ROOT,env=env,stdout=hlog,stderr=subprocess.STDOUT)
            until=time.monotonic()+45;port=None
            while time.monotonic()<until:
                if host.poll() is not None:raise RuntimeError('host_failed_to_start')
                match=re.search(r'business-ui listening 127\.0\.0\.1:(\d+)',(OUT/'production-host.log').read_text())
                if match:port=int(match[1]);break
                if mode=='fault':
                    for line in (OUT/'production-host.log').read_text().splitlines():
                        try:ready=json.loads(line)
                        except json.JSONDecodeError:continue
                        if isinstance(ready,dict) and ready.get('ready') is True:port=int(ready['port']);break
                    if port is not None:break
                time.sleep(.1)
            if port is None:raise RuntimeError('host_listen_timeout')
            command=[TOOLS['godot'],'--audio-driver','Dummy','--path',str(ROOT/'client'),'res://QA/ActiveSkillLiveAcceptance.tscn','--','--business-port',str(port)]
        with (OUT/'client-engine.log').open('w') as log:
            client=subprocess.Popen(command,cwd=ROOT,env=env,stdout=log,stderr=subprocess.STDOUT)
            report['clientExitCode']=client.wait(timeout=180)
        expected=OUT/('luohan-unity-visual-report.json' if mode=='component' else 'live-report.json')
        if not expected.is_file():raise RuntimeError('engine_report_missing')
        detail=json.loads(expected.read_text());report['engineReport']=detail
        if client.returncode!=0 or not detail.get('success'):raise RuntimeError('engine_acceptance_failed')
        if mode in ['live','fault']:
            data=json.loads((private/'save/business-world.json').read_text());owner=next(iter(data['ActiveSkills'].values()));target=owner['Target'];player=data['AdventurePlayers'][str(owner['CharacterId'])]
            report['durableAuthority']={'characterId':owner['CharacterId'],'targetHp':target['Hp'],'targetLifecycle':target['Lifecycle'],'gas':player['CombatResources']['Gas'],'lastEventId':owner['LastEventId'],'saveSha256':sha(private/'save/business-world.json')}
            expected_gas=10-sum(c['GasBefore']-c['GasAfter'] for c in owner['Whole']['Casts']) if report['profilePolicy']=='new-gs35-seven-whole-cast-v1' else 7
            if target['Hp']!=0 or target['Lifecycle']!='dead' or player['CombatResources']['Gas']!=expected_gas:raise RuntimeError('durable_terminal_authority_mismatch')
        if mode in ['live','fault'] and (sha(hdll)!=report['hostDllSha256'] or any(sha(ROOT/p)!=hash_ for p,hash_ in report['hostSourceSha256'].items())):raise RuntimeError('host_changed_during_render')
        if sha(cdll)!=report['clientDllSha256'] or any(sha(ROOT/p)!=hash_ for p,hash_ in report['clientSourceSha256'].items()):raise RuntimeError('client_changed_during_render')
        if mode=='fault':
            fault_file.unlink(missing_ok=True);fault_stop.write_text('stop');host.wait(timeout=15)
            fault_result=json.loads((OUT/'test-host-fault-report.json').read_text());report['faultHostReport']=fault_result
        if timing_only:
            frames=json.loads((OUT/'frame-times.json').read_text())
            if not frames or detail.get('timingOnly') is not True or detail.get('imagesCaptured') is not False or detail.get('frameCount')!=len(frames):raise RuntimeError('performance_report_mode_or_count_mismatch')
            if any(f.get('frameIndex')!=n or f.get('file') is not None or f.get('pixelSha256') is not None or f.get('timingOnly') is not True or f.get('imagesCaptured') is not False or not f.get('wallUtc') for n,f in enumerate(frames)):raise RuntimeError('performance_run_claimed_or_generated_image_capture')
            if any((OUT/'frames').glob('*.png')):raise RuntimeError('performance_run_unexpected_png')
            if any(b['seconds']<a['seconds'] for a,b in zip(frames,frames[1:])):raise RuntimeError('performance_wall_timestamps_regressed')
            wall_span=frames[-1]['seconds']-frames[0]['seconds']
            report['renderTimingOnly']={'observedFrames':len(frames),'wallSpanSeconds':wall_span,'observedFramesPerWallSecond':(len(frames)-1)/wall_span if wall_span>0 else None,'timingOnly':True,'imagesCaptured':False,'scope':'Actual rendered FramePostDraw timing with image readback, PNG saving and pixel hashing skipped; no captured-image or video claim'}
        report['success']=True
except Exception as error:report['error']=str(error)
finally:
    stop(client)
    if fault_stop is not None and host is not None and host.poll() is None:
        fault_stop.parent.mkdir(parents=True,exist_ok=True);fault_stop.write_text('stop')
        try:host.wait(timeout=10)
        except subprocess.TimeoutExpired:pass
    stop(host)
    if temporary is not None:temporary.cleanup()
    report['capturedImageFiles']=sum(1 for _ in OUT.rglob('*.png'))
    report['imagesCaptured']=report['capturedImageFiles']>0
    (OUT/'runner-report.json').write_text(json.dumps(report,indent=2)+'\n')
print('ACTIVE_SKILL_'+mode.upper()+'_EXIT',0 if report['success'] else 1,flush=True)
raise SystemExit(0 if report['success'] else 1)
