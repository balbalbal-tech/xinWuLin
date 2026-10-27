import json,copy
from pathlib import Path
from health_evidence_all31 import HealthEvidence,load_inputs
ROOT=Path(__file__).resolve().parent.parent;inputs=load_inputs(ROOT);F=ROOT/'new-world-all31-combat-host-20261026/results/client-fixtures';checks=[]
def check(name,pages,mutate=None):
 p=copy.deepcopy(pages)
 if mutate:mutate(p)
 row=pages[0];scope,ids=inputs[row['mapId']];a=HealthEvidence(scope,ids,row['mapEpoch'],row['combatInstanceId'])
 try:
  complete=[]
  for x in p:complete.append(a.accept(x))
  assert complete==[False]*(len(p)-1)+[True] and a.rows is not None
  passed=mutate is None
 except (ValueError,KeyError,AssertionError,TypeError):passed=mutate is not None
 checks.append(dict(name=name,passed=passed));assert passed,name
for name in ('health-map1-epoch2-rev1.json','health-map36-epoch19-rev0.json','health-map2-epoch3-rev0.json','health-map67-epoch24-rev0.json'):check(name,json.loads((F/name).read_text()))
p=json.loads((F/'health-map36-epoch19-rev0.json').read_text())
for name,mutate in [('missing_final',lambda p:p.pop()),('out_of_order',lambda p:p.reverse()),('wrong_map',lambda p:p[0].update(mapId=1)),('old_epoch',lambda p:p[0].update(mapEpoch=18)),('wrong_subset',lambda p:p[0].update(mapSubsetSha256='0'*64)),('wrong_total',lambda p:p[0].update(totalRows=929)),('mixed_page',lambda p:p[1].update(combatRevision=1)),('duplicate_entity',lambda p:p[-1]['rows'][-1].update(entityId=p[-1]['rows'][0]['entityId'])),('wrong_life',lambda p:p[0]['rows'][0].update(lifeId='stale')),('invented_hp',lambda p:p[0]['rows'][0].update(hp=75)),('hidden_extra_field',lambda p:p[0].update(localHp=999))]:check(name,p,mutate)
print(json.dumps(dict(status='PASS',checks=checks,count=len(checks),actualEngineProof=False),indent=2))
