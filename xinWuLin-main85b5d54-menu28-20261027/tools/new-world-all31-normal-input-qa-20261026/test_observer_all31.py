import json,tempfile,types
from pathlib import Path
from wire_observer import Observer
ROOT=Path(__file__).resolve().parent.parent
checks=[]
with tempfile.TemporaryDirectory(prefix='all31-observer-pure-') as temp:
 o=Observer(types.SimpleNamespace(out=temp));session=1
 for mid,epoch in [(1,2),(36,19),(2,3),(67,24)]:
  paths=list((ROOT/'new-world-all31-combat-host-20261026/results/client-fixtures').glob(f'health-map{mid}-epoch{epoch}-*.json'));pages=json.loads(paths[0].read_text())
  for i,page in enumerate(pages):
   prior=o.snapshot['all31Health'].copy();o.record('s2c',63029,page,session)
   if i<len(pages)-1:assert o.snapshot['all31Health']==prior
  assert o.snapshot['all31Health']['verifiedComplete'] and o.snapshot['all31Health']['mapId']==mid
  assert len(o.snapshot['all31Health']['rows'])==pages[0]['totalRows'];checks.append({'mapId':mid,'partialNeverPublished':True,'passed':True})
 o.log.close()
print(json.dumps({'status':'PASS','engineStarted':False,'listenersStarted':False,'checks':checks},indent=2))
