#!/usr/bin/env python3
"""Capture concrete source paths/hashes for the selected pure-suite compile inputs.
This is a read-only static binding audit, not proof that an SDK compiled these files.
Run against the exact parent-designated validation root before the authorized build.
"""
import argparse,hashlib,json,pathlib
p=argparse.ArgumentParser();p.add_argument('--source-root',required=True);p.add_argument('--idle-root',required=True);p.add_argument('--maintenance-root',required=True);p.add_argument('--output',required=True);a=p.parse_args()
root=pathlib.Path(a.source_root).resolve();idle=pathlib.Path(a.idle_root).resolve();maintenance=pathlib.Path(a.maintenance_root).resolve()
files=[]
for role,base,module in [('shared',root,'WalkDispatch'),('shared',root,'ActorCommands'),('shared',root,'MobileRegionSampling'),('shared',root,'Lifecycle'),('direct_compile_idle',idle,'IdleContinuation'),('direct_compile_maintenance',maintenance,'HeartbeatMaintenance')]:
 d=base/'server'/'GS'/module
 assert d.is_dir(),d
 for f in sorted(d.glob('*')):
  if f.suffix not in {'.cs','.csproj'}:continue
  files.append({'role':role,'path':str(f),'sha256':hashlib.sha256(f.read_bytes()).hexdigest()})
for d in [pathlib.Path(__file__).resolve().parent.parent/'GsIdleContinuation',pathlib.Path(__file__).resolve().parent.parent/'GsHeartbeatMaintenance']:
 for f in sorted(d.glob('*')):
  if f.suffix in {'.cs','.csproj'}:files.append({'role':'tests','path':str(f),'sha256':hashlib.sha256(f.read_bytes()).hexdigest()})
pathlib.Path(a.output).write_text(json.dumps({'status':'Static concrete input binding; SDK has not been run by this worker','properties':{'SourceRoot':str(root),'IdleSourceRoot':str(idle),'MaintenanceSourceRoot':str(maintenance)},'production_project_wiring_proven':False,'files':files},indent=2)+'\n')
print(f'Captured {len(files)} concrete input source/project hashes; no SDK invoked')
