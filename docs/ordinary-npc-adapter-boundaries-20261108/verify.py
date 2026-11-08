"""Check fixed Host boundary evidence only; no component or gameplay execution."""
from pathlib import Path
import collections
import hashlib
import json
import subprocess
import sys

folder = Path(__file__).resolve().parent
spec = json.loads((folder/'manifest.json').read_text())
repo = sys.argv[1]
checks = {}
sources = {}
for filename, item in spec['inputs'].items():
    data = subprocess.check_output(['git','-C',repo,'show',spec['commit']+':'+filename])
    sources[filename] = data.decode('utf-8-sig')
    checks['hash:'+filename] = hashlib.sha256(data).hexdigest() == item['sha256']
    for expression in item['expressions']:
        checks['text:'+expression] = expression in sources[filename]
host = sources['server-business/Online/New_ConfiguredWorldHost.cs']
checks['host_chase_before_retaliation_same_tick'] = host.index('poses=ordinaryCounter.TickOrdinaryChase(tick)') < host.index('damage=ordinaryCounter.TryOrdinaryRetaliation(ordinaryLife,tick)')
restore = sources['server-business/All31Combat/core/WorldCombatCore.Restore.cs']
checks['restore_clock_floor_before_resume'] = restore.index('logicalTimeFloor=committed.ObservedAtMilliseconds') < restore.index('Proposal("Resume"')
# Negative textual controls validate evidence matching, not original scheduling behavior.
checks['negative_clock_swap_detected'] = 'logicalTimeFloor=committed.ObservedAtMilliseconds' not in restore.replace('logicalTimeFloor=committed.ObservedAtMilliseconds','logicalTimeFloor=Environment.TickCount64')
core = sources['server-business/All31Combat/core/WorldCombatCore.cs']
checks['negative_generation_reuse_detected'] = 'Generation=t.Generation+1' not in core.replace('Generation=t.Generation+1','Generation=t.Generation')
snapshot = json.loads((folder.parent/'ordinary-skill-entry-audit-20261108/published-heads.json').read_text())
paths = ['server-business/Online/New_ConfiguredManualLevelCombatSession.cs','server-business/All31Combat/core/WorldCombatCore.Restore.cs','server-business/Online/New_ConfiguredOrdinaryChasePolicy.cs']
groups = collections.defaultdict(int)
for row in snapshot['heads']:
    text = subprocess.check_output(['git','-C',repo,'ls-tree',row['commit'],'--',*paths]).decode()
    groups[text] += 1
baseline = subprocess.check_output(['git','-C',repo,'ls-tree',spec['commit'],'--',*paths]).decode()
print(json.dumps(dict(kind='static_host_mapping_requirements_not_native_integration',commit=spec['commit'],passed=all(checks.values()),checks=checks,archived_published_path_comparison=dict(paths=paths,heads=len(snapshot['heads']),same_as_main=groups[baseline],absent=groups[''],other=sum(v for k,v in groups.items() if k not in ('',baseline)),limitation='Prior dated snapshot; exact paths only, not a full repository or later work claim.')),indent=2))
sys.exit(0 if all(checks.values()) else 1)
