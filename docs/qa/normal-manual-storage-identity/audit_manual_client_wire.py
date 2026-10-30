#!/usr/bin/env python3
"""Independent read-only bounded schema12 wire-root audit. No Store/lease/token access."""
import hashlib,json,pathlib
B=pathlib.Path('recovery-2350/server/normal-manual-ledger/live-client1')
H=lambda b:hashlib.sha256(b).hexdigest()
def read(p):
 assert not p.is_symlink(); b=p.read_bytes(); assert 0<len(b)<24*1024*1024
 return b,json.loads(b)
out={}
for career in (1,2):
 p=B/f'career{career}'/'aggregate'; _,m=read(p/'combat-quest.profile.json')
 assert m['schemaVersion']==12 and m['ordinaryCreatedCareer']==career
 prev='0'*64;states=[]; hashes=[];events=[]; maps={}
 files=sorted(p.glob('commit-*.json'));assert [x.name for x in files]==[f'commit-{i:016d}.json' for i in range(len(files))]
 for i,f in enumerate(files):
  cb,c=read(f);assert c['sequence']==i and c['previousCommitSha256']==prev
  if i==0:assert H(cb)==m['genesisCommitSha256']
  assert c['aggregateFile']=='state-'+c['aggregateSha256']+'.json'
  sb,s=read(p/c['aggregateFile']);assert H(sb)==c['aggregateSha256'];assert s['storeRevision']==i
  for k in ('schemaVersion','profile','characterId','policySha256','durabilityContract'):assert s[k]==m[k]
  assert s['schemaVersion']==12 and s['questSnapshot']['genesis']['careerEnum']==career
  assert s['playerLife']=={'lifeSequence':1,'healthRevision':1,'hp':100,'maxHp':100,'deathNonce':None}
  assert s['inventory']=={} and s['questSnapshot']['revision']==0 and s['questSnapshot']['experience']==0
  assert s['levelProgress']['derivedLevel'] in (1,2)
  for h in s['mapHashes'].values():
   if h not in maps:
    b,v=read(p/('map-'+h+'.json'));assert H(b)==h;maps[h]=v
  g=s.get('genericRoot');old=states[-1].get('genericRoot') if states else None
  if g!=old:
   assert g['rootRevision']==i and g['beforeRootSha256']==hashes[-1]
   t=g['transaction'];a=t['after'];assert a['characterId']==m['characterId'] and a['deploymentSha256']==m['genericDeploymentSha256']
   assert a['world']['alive'] and a['world']['career']==career
   assert a['world']['connection']==s['connectionGeneration'] and a['world']['epoch']==s['position']['mapEpoch']
   if old:assert t['beforeSha256']==old['transaction']['afterSha256'] and t['beforeRevision']==old['transaction']['after']['revision']
   keep=lambda r:{k:v for k,v in r.items() if k not in ('storeRevision','genericRoot')}
   assert keep(s)==keep(states[-1]),'Generic changed ordinary partition'
   events.append({'root':i,'kind':t['kind'],'earned':a['totalEarned']})
  states.append(s);hashes.append(H(sb));prev=H(cb)
 if career==1:
  assert [e['kind'] for e in events]==['Genesis'];assert states[-1]['genericRoot']['transaction']['after']['quests']==[]
  assert len(states)==5 and all(states[i].get('genericRoot') is None for i in range(4))
  assert states[1]['connectionGeneration']==states[2]['connectionGeneration']==1 and states[1]['position']!=states[2]['position']
  assert states[3]['connectionGeneration']==2 and events[0]['root']==4
 else:
  assert [e['kind'] for e in events]==['Genesis','Accept','Talk','Submit','RootResume']
  assert [e['earned'] for e in events]==[0,0,0,70,70]
  before=states[10]['genericRoot']['transaction']['after'];after=states[13]['genericRoot']['transaction']['after']
  assert before['rewards']==after['rewards'] and len(after['rewards'])==1
  assert after['rewards'][0]['questId']==1204 and after['rewards'][0]['experience']==70
  assert states[12]['connectionGeneration']==2 and states[12]['position']['mapEpoch']==5
  assert len(states)==14
  a,z=states[10],states[11]
  keep=lambda r:{k:v for k,v in r.items() if k not in ('storeRevision','levelProgress')}
  assert keep(a)==keep(z)
  assert a['levelProgress']=={'derivedLevel':1,'receipts':[]}
  lp=z['levelProgress'];assert lp['derivedLevel']==2 and len(lp['receipts'])==1
  receipt=lp['receipts'][0]
  assert (receipt['fromLevel'],receipt['toLevel'],receipt['cost'],receipt['earnedBefore'],receipt['spentBefore'])==(1,2,10,70,0)
  assert receipt['committedAtStoreRevision']==11 and receipt['beforeAggregateSha256']==hashes[10]
  assert receipt['world']['position']==z['position'] and receipt['world']['connectionGeneration']==1 and receipt['world']['alive']
  assert states[12]['levelProgress']==states[13]['levelProgress']==lp
  assert states[6]['position']['mapId']==25 and states[7]['position']['mapId']==1
  assert all(states[i]['genericRoot']==states[4]['genericRoot'] for i in (5,6,7,8))
  assert all(states[i]['connectionGeneration']==1 for i in range(1,11))
 out[f'career{career}']={'roots':len(states),'events':events,'finalRoot':hashes[-1],'hp':100,'legacyXP':0,'inventory':{},'genericEarned':states[-1]['genericRoot']['transaction']['after']['totalEarned'],'level':states[-1]['levelProgress']['derivedLevel'],'spent':sum(r['cost'] for r in states[-1]['levelProgress']['receipts'])}
out['scope']='Actual Host TCP persisted content-addressed root chains; no Store APIs or secret files. Generic inner canonical hash not independently recalculated; linked before/after identities checked. Not UI proof or all quest support.'
print(json.dumps(out,indent=2))
