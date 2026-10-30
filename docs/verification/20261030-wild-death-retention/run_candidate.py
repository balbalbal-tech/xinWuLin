"""Actual production Program CLI entry; fresh lawful bootstrap and explicit on/off argv; no HostOnly or authority edits."""
import argparse,pathlib,hashlib,json,subprocess
h=pathlib.Path(__file__).resolve().parent;r=h.parents[1]
p=argparse.ArgumentParser();p.add_argument('--episode',choices=['candidate'],required=True);p.add_argument('--work',type=pathlib.Path,required=True);p.add_argument('--previous',type=pathlib.Path);p.add_argument('--port',type=int,required=True);p.add_argument('--preflight-only',action='store_true');p.add_argument('--death-mode',choices=['idle','escape','ground'],required=True);p.add_argument("--candidate-repo",type=pathlib.Path,required=True);p.add_argument("--candidate-client-sha256",required=True);a=p.parse_args()
repo=a.candidate_repo.resolve();host=r/'server/wild-proximity-entry/stage/server-business/Online/bin/Debug/net8.0';config=r/'server/wild-proximity-entry/stage'
for f,sha in [(repo/'client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll',a.candidate_client_sha256),(host/'Jianxia2.BusinessHost.dll','4c98d4b74f79db0617c62eac5ff3f9c115a08a638a407da39288d2dd0a7195cb')]:assert hashlib.sha256(f.read_bytes()).hexdigest()==sha
work=a.work.resolve();work.parent.mkdir(exist_ok=True,parents=True)
cmd=['python',str(h/a.episode/'replay.py'),'--repo',str(repo),'--config-repo',str(config),'--host-dll-directory',str(host),'--client-resources',str(r/'client/main-npc-resources'),'--map-resources',str(r/'assets-restore/client'),'--quest-resources',str(r/'ui-lobby-name/resources'),'--lobby-resources',str(r/'ui-lobby-wire/native'),'--work',str(work),'--port',str(a.port),'--episode','create2' if a.episode=='01-create' else 'resume2']
if a.episode!='01-create':
 assert a.previous and (a.previous/'host-terminal.json').exists() and json.loads((a.previous/'host-terminal.json').read_text())['exit']==0 and json.loads((a.previous/'main-result.json').read_text())['passed'];cmd+=['--resume-save',str(a.previous.resolve()/'save'),'--worldmap-resources',str(r/'client/main-world-map-resources')]
cmd+=['--death-mode',a.death_mode]
cmd+=['--production-assets',str(r/'assets-restore/client'),'--proximity','off']
if a.preflight_only:raise SystemExit(subprocess.run(cmd+['--preflight-only']).returncode)
(work.parent/(work.name+'-command.json')).write_text(json.dumps(cmd,indent=2)+'\n')
raise SystemExit(subprocess.run(['flock',str(r/'runtime.lock'),'python',str(r/'run_bounded.py'),'--timeout','300','--total-mib','6144','--process-mib','4096','--log',str(work.parent/(work.name+'-budget.log')),'--']+cmd).returncode)
