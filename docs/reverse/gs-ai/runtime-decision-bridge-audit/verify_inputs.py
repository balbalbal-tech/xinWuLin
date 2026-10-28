from pathlib import Path
import json,hashlib
P=Path(__file__).resolve().parent
rows=json.loads((P/'source-inputs.json').read_text())['sources'];sources={}
for row in rows:
 p=Path(row['path']);b=p.read_bytes();assert len(b)==row['bytes']and hashlib.sha256(b).hexdigest()==row['sha256'];sources[row['id']]=b.decode()
assert 'result.Code=="Committed"'in sources['currentController'] and 'slot.LastHit=now;SetMode(slot,NewFieldAiMode.Chasing)'in sources['currentController']
assert 'NewFieldAiMode.DisabledNoNavigation or NewFieldAiMode.Idle)continue'in sources['currentController']
assert 'slot.Mode==NewFieldAiMode.Chasing'in sources['currentController'] and 'slot.LastHit>=0'in sources['currentController']
assert 'int found=ProactiveIndexE0A656(a)'in sources['gsCore']
assert 'if(distance<vision && distance<bestDistance)'in sources['gsSearch']
assert '5=>3'in sources['gsCategories'] and 'actor1840>=0'in sources['gsCategories']
assert 'GS template identity to Unity prototype identity'in sources['identityCandidates']
print(json.dumps(dict(status='PASS',sourceFiles=len(rows),semanticSourceChecks=7,productionReplaced=False,originalExecuted=False),indent=2))
