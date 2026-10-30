"""Real UI fresh wild baseline, exact published pair, no authority edits."""
import argparse,pathlib,hashlib,json,subprocess
h=pathlib.Path(__file__).resolve().parent;r=h.parents[1]
p=argparse.ArgumentParser();p.add_argument('--episode',choices=['01-create','02-field-travel','03-passive-retaliation'],required=True);p.add_argument('--work',type=pathlib.Path,required=True);p.add_argument('--previous',type=pathlib.Path);p.add_argument('--port',type=int,required=True);p.add_argument('--preflight-only',action='store_true');a=p.parse_args()
repo=r/'integration-guide-destination/stage';host=r/'server/guide-goal-host/stage/server-business/Online/bin/Debug/net8.0';config=r/'server/ordinary-guide1206-paired/stage'
for f,sha in [(repo/'client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll','3e55a75911e4e853bf1dd4a22079bef8177935c31909e387cc8ca801351b5fff'),(host/'Jianxia2.BusinessHost.dll','6d996d90fa31bb87c58ae308131243270c4aeb817c075d2b294d702954930b02')]:assert hashlib.sha256(f.read_bytes()).hexdigest()==sha
work=a.work.resolve();work.parent.mkdir(exist_ok=True,parents=True)
cmd=['python',str(h/a.episode/'replay.py'),'--repo',str(repo),'--config-repo',str(config),'--host-dll-directory',str(host),'--client-resources',str(r/'client/main-npc-resources'),'--map-resources',str(r/'assets-restore/client'),'--quest-resources',str(r/'ui-lobby-name/resources'),'--lobby-resources',str(r/'ui-lobby-wire/native'),'--work',str(work),'--port',str(a.port),'--episode','create2' if a.episode=='01-create' else 'resume2']
if a.episode!='01-create':
 assert a.previous and (a.previous/'save/host.stop').exists() and json.loads((a.previous/'main-result.json').read_text())['passed'];cmd+=['--resume-save',str(a.previous.resolve()/'save'),'--worldmap-resources',str(r/'client/main-world-map-resources')]
if a.preflight_only:raise SystemExit(subprocess.run(cmd+['--preflight-only']).returncode)
(work.parent/(work.name+'-command.json')).write_text(json.dumps(cmd,indent=2)+'\n')
raise SystemExit(subprocess.run(['flock',str(r/'runtime.lock'),'python',str(r/'run_bounded.py'),'--timeout','300','--total-mib','6144','--process-mib','4096','--log',str(work.parent/(work.name+'-budget.log')),'--']+cmd).returncode)
