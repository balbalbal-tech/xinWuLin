"""Actual production Program CLI entry; fresh lawful bootstrap and explicit on/off argv; no HostOnly or authority edits."""
import argparse,pathlib,hashlib,json,subprocess
h=pathlib.Path(__file__).resolve().parent;r=h.parents[1]
p=argparse.ArgumentParser();p.add_argument('--episode',choices=['01-return'],required=True);p.add_argument('--work',type=pathlib.Path,required=True);p.add_argument('--previous',type=pathlib.Path);p.add_argument('--port',type=int,required=True);p.add_argument('--preflight-only',action='store_true');p.add_argument("--host-stage",type=pathlib.Path,required=True);p.add_argument("--host-sha256",required=True);a=p.parse_args()
repo=r/'client/ordinary-death-display/stage';config=a.host_stage.resolve();host=config/'server-business/Online/bin/Debug/net8.0'
for f,sha in [(repo/'client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll','74f5b13ae87b32eff1050e807f7383a8d051a24100d5b05708c1a2d5cac25e95'),(host/'Jianxia2.BusinessHost.dll',a.host_sha256)]:assert hashlib.sha256(f.read_bytes()).hexdigest()==sha
work=a.work.resolve();work.parent.mkdir(exist_ok=True,parents=True)
cmd=['python',str(h/a.episode/'replay.py'),'--repo',str(repo),'--config-repo',str(config),'--host-dll-directory',str(host),'--client-resources',str(r/'client/main-npc-resources'),'--map-resources',str(r/'assets-restore/client'),'--quest-resources',str(r/'ui-lobby-name/resources'),'--lobby-resources',str(r/'ui-lobby-wire/native'),'--work',str(work),'--port',str(a.port),'--episode','create2' if a.episode=='01-create' else 'resume2']
if a.episode!='01-create':
 assert a.previous and (a.previous/'host-terminal.json').exists() and json.loads((a.previous/'host-terminal.json').read_text())['exit']==0 and json.loads((a.previous/'main-result.json').read_text())['passed'];cmd+=['--resume-save',str(a.previous.resolve()/'save'),'--worldmap-resources',str(r/'client/main-world-map-resources')]
cmd+=['--production-assets',str(r/'assets-restore/client'),'--proximity','off' if a.episode=='03-default-off' else 'on']
if a.preflight_only:raise SystemExit(subprocess.run(cmd+['--preflight-only']).returncode)
(work.parent/(work.name+'-command.json')).write_text(json.dumps(cmd,indent=2)+'\n')
raise SystemExit(subprocess.run(['flock',str(r/'runtime.lock'),'python',str(r/'run_bounded.py'),'--timeout','300','--total-mib','6144','--process-mib','4096','--log',str(work.parent/(work.name+'-budget.log')),'--']+cmd).returncode)
