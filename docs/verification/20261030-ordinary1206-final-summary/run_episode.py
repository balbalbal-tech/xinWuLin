"""QA only: one bounded real-UI episode; never edit or synthesize saved authority."""
import argparse,hashlib,json,os,pathlib,subprocess
ROOT=pathlib.Path(__file__).resolve().parent
p=argparse.ArgumentParser(description=__doc__)
p.add_argument('--episode',type=int,choices=range(1,10),required=True)
p.add_argument('--repo',type=pathlib.Path,required=True)
p.add_argument('--config-repo',type=pathlib.Path,required=True)
p.add_argument('--work-root',type=pathlib.Path,required=True)
p.add_argument('--expected-client-sha',required=True)
p.add_argument('--expected-host-sha',required=True)
p.add_argument('--port',type=int,required=True)
p.add_argument('--probe',type=pathlib.Path);p.add_argument('--attempt',default='');p.add_argument('--previous-run',type=pathlib.Path);
a=p.parse_args();recovery=ROOT.parents[1];repo=a.repo.resolve();host=repo/'server-business/Online/bin/Debug/net8.0';client=repo/'client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll'
for f,h in [(client,a.expected_client_sha),(host/'Jianxia2.BusinessHost.dll',a.expected_host_sha)]:
 if hashlib.sha256(f.read_bytes()).hexdigest()!=h:raise ValueError('frozen actual DLL mismatch: '+str(f))
names=['01-create','02-travel','03-talk1204','04-kill1205-first','05-kill1205-remaining','06-kill1205-submit','07-guide1206-accept','08-guide1206-arrive-submit','09-guide1206-reconnect'];name=names[a.episode-1];workroot=a.work_root.resolve();workroot.mkdir(exist_ok=True,parents=True);runname=name+('-'+a.attempt if a.attempt else '');work=workroot/runname
if work.exists():raise ValueError('prior run exists; preserve result and use a distinct work root or manual inspected continuation')
cmd=['python',str((a.probe.resolve() if a.probe else ROOT/name)/'replay.py'),'--repo',str(repo),'--config-repo',str(a.config_repo.resolve()),'--client-resources',str(recovery/'client/main-npc-resources'),'--map-resources',str(recovery/'assets-restore/client'),'--quest-resources',str(recovery/'ui-lobby-name/resources'),'--lobby-resources',str(recovery/'ui-lobby-wire/native'),'--host-dll-directory',str(host),'--work',str(work),'--port',str(a.port),'--episode','create2' if a.episode==1 else 'resume2']
if a.episode>1:
 previous=a.previous_run.resolve() if a.previous_run else workroot/names[a.episode-2]
 if not (previous/'save/host.stop').is_file() or not json.loads((previous/'main-result.json').read_text())['passed']:raise ValueError('previous legitimate UI episode must be successful and terminal')
 cmd+=['--worldmap-resources',str(recovery/'client/main-world-map-resources'),'--resume-save',str(previous/'save')]
(workroot/(runname+'-command.json')).write_text(json.dumps(cmd,indent=2)+'\n')
bounded=['flock',str(recovery/'runtime.lock'),'python',str(recovery/'run_bounded.py'),'--timeout','300','--total-mib','6144','--process-mib','4096','--log',str(workroot/(runname+'-budget.log')),'--']+cmd
raise SystemExit(subprocess.run(bounded).returncode)
