"""Independent per-map complete-page assembly, never sends game frames."""
import hashlib,json,math,re
from pathlib import Path
REGISTRY_SHA='a679db3057e01b1f7927ac59f4712f12bf97bcaab2a77d73c2a124ed528fb990'
FIELDS=('version','mapId','runtimeMapId','mapEpoch','worldRevision','combatInstanceId','combatRevision','registrySha256','mapSubsetSha256','checkpoint')
ROW_FIELDS=('entityId','generation','lifeId','targetRevision','hp','maxHp')
def need(value,message):
 if not value:raise ValueError(message)
def exactint(x):return type(x) is int
class HealthEvidence:
 def __init__(self,scope,ids,epoch,instance):
  need(len(ids)==scope['candidates'] and len(set(ids))==len(ids),'registry_candidate_count');need(epoch>0 and re.fullmatch('[a-f0-9]{32}',instance),'authenticated_scope')
  self.scope=scope;self.ids=sorted(ids);self.epoch=epoch;self.instance=instance;self.pending=None;self.rows=None;self.snapshot=None;self.last_revision=-1
 def accept(self,page):
  need(set(page)==set(FIELDS)|{'snapshotSha256','page','pages','totalRows','rows'},'health_page_exact_schema')
  need(page['version']==1 and page['mapId']==self.scope['mapId'] and page['runtimeMapId']==self.scope['runtimeMapId'] and page['mapEpoch']==self.epoch and page['combatInstanceId']==self.instance,'health_authenticated_map_scope')
  need(page['registrySha256']==REGISTRY_SHA and page['mapSubsetSha256']==self.scope['subsetSha256'],'health_exact_registry_subset')
  need(all(exactint(page[k]) for k in ('version','mapId','runtimeMapId','mapEpoch','worldRevision','combatRevision','page','pages','totalRows')) and page['worldRevision']>0 and page['combatRevision']>=0,'health_integer_scope')
  need(re.fullmatch('[a-f0-9]{64}',page['checkpoint']) and re.fullmatch('[a-f0-9]{64}',page['snapshotSha256']),'health_hash_format')
  count=len(self.ids);pages=max(1,math.ceil(count/32));index=page['page'];need(page['pages']==pages and page['totalRows']==count and 0<=index<pages,'health_page_budget')
  need(len(page['rows'])==min(32,max(0,count-index*32)),'health_exact_page_row_count')
  for r in page['rows']:
   need(set(r)==set(ROW_FIELDS),'health_row_exact_schema');need(all(exactint(r[k]) for k in ROW_FIELDS if k!='lifeId'),'health_row_integer')
   need(r['entityId'] in self.ids and r['generation']>=1 and r['targetRevision']>=1 and r['maxHp']==100 and 0<=r['hp']<=100,'health_row_source_or_range')
   need(r['lifeId']==f"{self.instance}:{r['entityId']}:{r['generation']}",'health_life_identity')
  signature=tuple(page[k] for k in FIELDS)+(page['snapshotSha256'],pages,count)
  if index==0:
   need(self.pending is None,'interleaved_snapshot');need(page['combatRevision']>=self.last_revision,'combat_revision_regression');self.pending=[signature,[],0]
  need(self.pending is not None and self.pending[0]==signature and self.pending[2]==index,'health_order_scope_or_duplicate')
  self.pending[1].extend(page['rows']);self.pending[2]+=1
  if index!=pages-1:return False
  rows=self.pending[1];need([r['entityId'] for r in rows]==self.ids,'health_exact_ordered_source_population')
  snap={k:page[k] for k in FIELDS};snap['rows']=[{k:r[k] for k in ROW_FIELDS} for r in rows]
  digest=hashlib.sha256(json.dumps(snap,separators=(',',':'),ensure_ascii=True).encode()).hexdigest();need(digest==page['snapshotSha256'],'health_complete_hash')
  self.rows=rows;self.snapshot=snap;self.last_revision=page['combatRevision'];self.pending=None;return True

def load_inputs(root):
 root=Path(root);plan=json.loads((root/'new-world-all31-normal-input-qa-20261026/coverage-plan.json').read_text());path=root/plan['registryPath'];need(hashlib.sha256(path.read_bytes()).hexdigest()==REGISTRY_SHA,'registry_bytes');registry=json.loads(path.read_text())
 return {s['mapId']:(s,[r['entityId'] for r in registry['monsters'] if r['mapId']==s['mapId'] and r['sourceJoinCombat'] and not r['sourceUndead']]) for s in plan['maps']}
