"""New All31 JSON full-snapshot evidence; map1 quest probe only, not general client authority."""
import hashlib,json
class HealthEvidence:
 def __init__(self,ids,instance,epoch,registry):self.ids=set(ids);self.instance=instance;self.epoch=epoch;self.registry=registry;self.rows=None;self.pending={};self.revision=-1
 def accept(self,p):
  assert p['mapId']==1 and p['runtimeMapId']==1000001 and p['combatInstanceId']==self.instance and p['mapEpoch']==self.epoch and p['registrySha256']==self.registry
  assert p['pages']==7 and p['totalRows']==210 and 0<=p['page']<7 and p['combatRevision']>=self.revision
  key=(p['combatRevision'],p['snapshotSha256']);round=self.pending.setdefault(key,{})
  assert p['page'] not in round;round[p['page']]=p
  if len(round)!=7:return False
  rows=sum([round[i]['rows'] for i in range(7)],[]);assert len(rows)==210 and {r['entityId'] for r in rows}==self.ids
  for r in rows:assert r['lifeId']==f'{self.instance}:{r["entityId"]}:{r["generation"]}' and 0<=r['hp']<=r['maxHp']==100
  whole={k:p[k] for k in ['version','mapId','runtimeMapId','mapEpoch','worldRevision','combatInstanceId','combatRevision','registrySha256','mapSubsetSha256','checkpoint']};whole['rows']=rows
  assert hashlib.sha256(json.dumps(whole,separators=(',',':')).encode()).hexdigest()==p['snapshotSha256']
  self.rows=rows;self.revision=p['combatRevision'];self.pending.clear();return True
