"""Read published Git objects only. No merge, cherry-pick, build or deployment."""
from pathlib import Path
import hashlib
import json
import subprocess
import sys

spec=json.loads(Path(__file__).with_name('manifest.json').read_text())
refs=spec['refs'];checks={}
def git(*args):
    return subprocess.check_output(['git','-C',sys.argv[1],*args]).decode()
for item in spec['inputs']:
    data=subprocess.check_output(['git','-C',sys.argv[1],'show',refs[item['ref']]+':'+item['path']])
    checks['identity:'+item['ref']+':'+item['path']]=hashlib.sha256(data).hexdigest()==item['sha256']
    for term in item['terms']:
        checks['contains:'+term]=term in data.decode('utf-8-sig')
def ancestor(a,b):
    p=subprocess.run(['git','-C',sys.argv[1],'merge-base','--is-ancestor',refs[a],refs[b]])
    if p.returncode not in (0,1):raise RuntimeError('ancestry inspection failed')
    return p.returncode==0
checks['equipment_ancestor_of_task']=ancestor('equipment','task')
checks['bag_ancestor_of_task']=ancestor('bag','task')
checks['map_not_ancestor_of_task']=not ancestor('map','task')
entry=['client.bat','server.bat','scripts/Start-ConfiguredWorld.ps1','client/Business/BusinessMain.cs','client/Business/New_ConfiguredWorldMain.cs']
checks['task_default_entry_files_unchanged']=not git('diff','--name-only',refs['main'],refs['task'],'--',*entry).strip()
def production_diff(a,b):
    return set(git('diff','--name-only',refs[a],refs[b],'--','client','server-business','shared','scripts').splitlines())
task=production_diff('main','task');map_=production_diff('main','map')
overlap=sorted(task & map_)
checks['task_map_exact_production_paths_disjoint']=not overlap
equipment_delta=sorted(p for p in production_diff('equipment','task') if 'Combined' in p and (p.startswith('shared/') or p.startswith('client/') or p.startswith('server-business/Online/SourceItems/')))
print(json.dumps(dict(kind='static_published_dependency_and_entry_audit_not_integrated_runtime',refs=refs,passed=all(checks.values()),checks=checks,unchanged_entry_paths=entry,task_map_overlap=overlap,equipment_related_paths_changed_after_candidate=equipment_delta),indent=2))
sys.exit(0 if all(checks.values()) else 1)
