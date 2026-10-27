import copy,json
from pathlib import Path
from health_evidence import HealthEvidence,snapshot_hash
Q=Path(__file__).resolve().parent
registry=json.loads((Q.parent/'new-world-authoritative-combat-core-20261026/config/monster1087-registry.v1.json').read_text());ids=sorted(r['entityId'] for r in registry['monsters']);pin='9cce02369e903265a499a791a8ca6454b3f4058590aa92fea0a758788c1c8073';instance='a'*32
rows=[dict(entityId=i,generation=1,lifeId=1,targetRevision=1,hp=100,maxHp=100) for i in ids];digest=snapshot_hash(rows)
pages=[dict(version=1,combatInstanceId=instance,mapEpoch=2,combatRevision=0,registrySha256=pin,snapshotSha256=digest,page=p,pages=7,rows=rows[p*32:(p+1)*32]) for p in range(7)]
def receiver():return HealthEvidence(ids,instance,2,pin)
r=receiver()
for p in pages[:-1]:assert r.accept(p) is False and r.rows is None
assert r.accept(pages[-1]) and r.rows==rows and r.revision==0
checks=[{'name':'only_complete7pages210identities_publish','passed':True}]
def rejected(name,edit):
 p=copy.deepcopy(pages);edit(p);r=receiver()
 try:
  for page in p:r.accept(page)
 except (AssertionError,KeyError):checks.append({'name':name,'passed':True});return
 raise AssertionError('mutation_accepted:'+name)
rejected('foreign_instance',lambda p:p[0].__setitem__('combatInstanceId','b'*32))
rejected('wrong_epoch',lambda p:p[0].__setitem__('mapEpoch',3))
rejected('wrong_registry',lambda p:p[0].__setitem__('registrySha256','0'*64))
rejected('wrong_hp',lambda p:p[0]['rows'][0].__setitem__('hp',101))
rejected('unregistered_identity',lambda p:p[0]['rows'][0].__setitem__('entityId',1))
rejected('duplicate_identity',lambda p:p[0]['rows'][1].__setitem__('entityId',ids[0]))
rejected('out_of_order_pages',lambda p:p.reverse())
rejected('missing_page',lambda p:p.pop(3))
rejected('corrupt_snapshot_hash',lambda p:p[0].__setitem__('snapshotSha256','0'*64))
rejected('mixed_revision',lambda p:p[1].__setitem__('combatRevision',1))
# A malformed successor cannot overwrite the previous complete view.
old=copy.deepcopy(r.rows)
try:r.accept({**pages[0],'combatRevision':1,'rows':[]})
except AssertionError:pass
assert r.rows==old and r.revision==0;checks.append({'name':'bad_successor_keeps_complete_view','passed':True})
(Q/'synthetic-health-pages.json').write_text(json.dumps(pages,indent=2)+'\n')
print(json.dumps({'status':'PASS_PURE_HEALTH_EVIDENCE_NOT_COMBAT_AUTHORITY','checks':checks,'snapshotSha256':digest,'engineStarted':False},indent=2))
