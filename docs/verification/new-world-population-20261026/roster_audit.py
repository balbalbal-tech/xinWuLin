"""Pure exact roster/ACK checker. Consumes frames; never creates game traffic."""
import hashlib,json,math
IDENTITY_FIELDS=('entityId','sourceId','sourceTable','clientMapId','prototypeId','modelId','name','role','sourceRecordSha256')
def canonical(x):return json.dumps(x,sort_keys=True,separators=(',',':'),ensure_ascii=False,allow_nan=False).encode()
def identity_digest(rows):return hashlib.sha256(canonical([{k:r[k] for k in IDENTITY_FIELDS} for r in sorted(rows,key=lambda r:r['entityId'])])).hexdigest()
class AuditError(ValueError):pass
def require(ok,reason):
 if not ok:raise AuditError(reason)
def unique_json(raw):
 def obj(pairs):
  d={}
  for k,v in pairs:
   require(k not in d,'duplicate_json_property');d[k]=v
  return d
 return json.loads(raw,object_pairs_hook=obj,parse_constant=lambda s:(_ for _ in ()).throw(AuditError('nonfinite_json')))
class RosterAudit:
 def __init__(self,plan,route):self.plan=plan;self.route=route;self.position=None;self.pending=None;self.completed=[];self.epochs=set();self.frame_count=0
 def feed(self,direction,opcode,p):
  self.frame_count+=1
  if direction=='s2c' and opcode in (63001,63003):
   if opcode==63001:require(p['accepted'] and p['catalogSha256']==self.plan['configSha256'],'join_identity_or_denied')
   pos=p.get('position');require(isinstance(pos,dict),'position_missing');require(pos['clientMapId'] in self.plan['mapIds'],'state_map_scope')
   if self.position is not None:
    require(pos['mapEpoch']>=self.position['mapEpoch'],'state_epoch_regression');require(pos['mapEpoch']!=self.position['mapEpoch'] or pos['clientMapId']==self.position['clientMapId'],'same_epoch_wrong_map')
   self.position=pos
  elif direction=='s2c' and opcode==63006:self.roster(p)
  elif direction=='c2s' and opcode==63007:self.ack(p)
  elif direction=='s2c' and opcode==63005:raise AuditError('server_rejected:'+p['code'])
 def roster(self,p):
  require(self.position is not None,'roster_without_position');mid=self.position['clientMapId'];epoch=self.position['mapEpoch'];require(p['mapEpoch']==epoch,'roster_epoch')
  require(len(self.completed)<len(self.route) and mid==self.route[len(self.completed)],'roster_route_order');expected=self.plan['maps'][str(mid)]
  count=max(1,math.ceil(max(len(expected['sourceEntities']),len(expected['expectedPortalOptions']))/24));require(type(p['page']) is int and type(p['pages']) is int and p['pages']==count and 0<=p['page']<count,'page_budget_or_count')
  require(isinstance(p['entities'],list) and len(p['entities'])<=24 and isinstance(p['portals'],list) and len(p['portals'])<=24,'page_entity_budget')
  if p['page']==0:
   require(self.pending is None and epoch not in self.epochs,'duplicate_or_overlapping_roster');require(p['populationSha256']==self.plan['populationDecodedSha256'],'population_identity')
   require(sorted(p['playableMapIds'])==self.plan['mapIds'] and len(set(p['playableMapIds']))==31,'playable_exact31')
   self.pending={'clientMapId':mid,'epoch':epoch,'pages':count,'receivedPages':0,'acknowledgedPages':0,'entities':[],'portals':[],'awaitingAck':None};self.epochs.add(epoch)
  else:require(self.pending is not None and p['populationSha256']=='' and p['playableMapIds']==[],'nonfirst_page_identity')
  q=self.pending;require(q['epoch']==epoch and p['page']==q['receivedPages'] and q['awaitingAck'] is None,'page_order_or_missing_ack')
  for state in p['entities']:
   require(state['generation']==1 and state['alive'] is True,'initial_generation_or_alive');e=state['entity'];require(e['clientMapId']==mid,'entity_wrong_map');q['entities'].append(e)
  q['portals']+=p['portals'];q['receivedPages']+=1;q['awaitingAck']=p['page']
  if q['receivedPages']==count:
   observed=q['entities'];require(len(observed)==len(expected['sourceEntities']),'source_entity_total');byid={e['entityId']:e for e in observed};require(len(byid)==len(observed),'duplicate_entity_id')
   require(set(byid)=={e['entityId'] for e in expected['sourceEntities']},'source_entity_identity_set')
   for e in expected['sourceEntities']:
    actual=byid[e['entityId']];require(all(k in actual and actual[k]==v for k,v in e.items()),'source_entity_fields:'+str(e['entityId']))
    for role in ['Npc','Monster','Portal']:require(actual.get('is'+role)==(e['role']==role),'derived_role_flag')
   digest=identity_digest(observed);require(digest==expected['expectedIdentityDigest'],'exact_identity_digest')
   options=q['portals'];op={v['portal']['key']:v for v in options};require(len(op)==len(options)==len(expected['expectedPortalOptions']),'portal_option_count_or_duplicate');require(set(op)=={p['key'] for p in expected['expectedPortalOptions']},'portal_option_identity_set')
   for target in expected['expectedPortalOptions']:
    status=op[target['key']];require(status['portal']==target,'portal_contract:'+target['key']);require(type(status['available']) is bool and isinstance(status['code'],str) and status['available']==(status['code']==''),'portal_status_shape')
    if target['key'].startswith('NEW-guide:'):require(status['available'],'guide_unavailable')
   q['identityDigest']=digest;q['roleCounts']={role:sum(e['role']==role for e in observed) for role in ['Npc','Monster','Portal']}
 def ack(self,p):
  q=self.pending;require(q is not None and p['mapEpoch']==q['epoch'] and p['page']==q['awaitingAck'],'ack_scope_or_duplicate');q['acknowledgedPages']+=1;q['awaitingAck']=None
  if q['acknowledgedPages']==q['pages']:
   self.completed.append({'status':'PASS','clientMapId':q['clientMapId'],'mapEpoch':q['epoch'],'pages':q['pages'],'receivedPages':q['receivedPages'],'acknowledgedPages':q['acknowledgedPages'],'sourceEntityTotal':len(q['entities']),'portalOptionTotal':len(q['portals']),'identityDigest':q['identityDigest'],'roleCounts':q['roleCounts'],'observedEntityIds':sorted(e['entityId'] for e in q['entities']),'sourcePortalSpawnIds':sorted(v['portal']['spawnId'] for v in q['portals'] if v['portal']['key'].startswith('NEW-source-portal:'))});self.pending=None
 def snapshot(self):return {'position':self.position,'completedMaps':self.completed,'frameCount':self.frame_count,'allPlannedMapsComplete':[x['clientMapId'] for x in self.completed]==self.route,'pending':None if self.pending is None else {k:self.pending[k] for k in ['clientMapId','epoch','pages','receivedPages','acknowledgedPages','awaitingAck']}}
