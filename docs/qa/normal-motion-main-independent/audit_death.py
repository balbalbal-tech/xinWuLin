import pathlib,json,hashlib
B=pathlib.Path('recovery-2350');p=B/'client/main-motion-death-run2';r=p/'save/aggregate';H=lambda b:hashlib.sha256(b).hexdigest();x=json.loads((p/'main-result.json').read_text());assert x['passed'] and len(x['checks'])==62 and len(x['requests'])==1;m=json.loads((r/'combat-quest.profile.json').read_text());ss=[];previous='0'*64;life=[];damage=[]
for i,c in enumerate(sorted(r.glob('commit-*.json'))):
 cb=c.read_bytes();cr=json.loads(cb);assert cr['sequence']==i and cr['previousCommitSha256']==previous
 if i==0:assert H(cb)==m['genesisCommitSha256']
 raw=(r/cr['aggregateFile']).read_bytes();assert H(raw)==cr['aggregateSha256'];s=json.loads(raw);assert s['schemaVersion']==12 and s['storeRevision']==i and s['characterId']==m['characterId']
 assert s['questSnapshot']['experience']==0 and s['questSnapshot']['revision']==0 and s['inventory']=={} and s['levelProgress']=={'derivedLevel':1,'receipts':[]}
 if s.get('genericRoot'):assert s['genericRoot']['transaction']['after']['totalEarned']==0 and s['genericRoot']['transaction']['after']['quests']==[]
 maps={}
 for mid,h in s['mapHashes'].items():
  raw=(r/('map-'+h+'.json')).read_bytes();assert H(raw)==h;maps[mid]=json.loads(raw)
 if ss:
  a=ss[-1]
  if a['playerLife']!=s['playerLife']:life.append([i,a['playerLife']['hp'],s['playerLife']['hp'],s['playerLife']['lifeSequence']])
  if a['mapHashes']!=s['mapHashes']:
   mu=maps[str(s['position']['mapId'])]
   if mu['kind']=='Damage':
    assert mu['entityId']==100013186 and mu['damage']==25 and mu['deathId'] is None and mu['runtimeHit'];damage.append(i)
 ss.append(s);previous=H(cb)
assert len(ss)==26 and len(damage)==1 and life==[[16,100,75,1],[17,75,50,1],[18,50,25,1],[22,25,0,1],[24,0,100,2]]
assert ss[21]['position']==ss[22]['position'] and ss[21]['playerLife']['hp']==25 and ss[23]['playerLife']['hp']==0
assert ss[24]['position']['mapEpoch']==3 and ss[25]['position']!=ss[24]['position']
finalMap=json.loads((r/('map-'+ss[-1]['mapHashes']['1']+'.json')).read_text());target=next(t for t in finalMap['after']['targets'] if t['identity']['entityId']==100013186);assert target['hp']==75 and target['generation']==1
DE=next(e['value'] for e in x['events'] if e['kind']=='motion-natural-death');RE=next(e['value'] for e in x['events'] if e['kind']=='motion-natural-revive')
assert DE['hp']==0 and DE['lifeSequence']==1 and DE['Invalidated'] and DE['pending']==0 and DE['clip']=='death' and DE['CommandSequence']==12 and DE['previousCommand']==11 and DE['lastAliveRouteActive']
assert RE['hp']==100 and RE['lifeSequence']==2 and RE['oldInvalid'] and RE['Owner']['MapEpoch']==3
frames=[e['value']['frame'] for e in x['events'] if e['kind']=='actual-admitted-motion'];arrivals=[]
for f in frames:
 if f['Phase']==2:
  roots=[s['storeRevision'] for s in ss if (s['position']['mapEpoch'],s['position']['revision'],s['position']['x'],s['position']['z'])==(f['Owner']['MapEpoch'],f['WorldRevision'],f['X'],f['Z'])];assert roots;arrivals.append([f['CommandSequence'],roots])
assert any(25 in roots for _,roots in arrivals)
out={'passed':True,'scope':'Actual Main natural retaliation/death/original Revive. Actor life retirement may precede/drop Died frame; no claim that Died necessarily enters Actor. Only admitted samples, not exhaustive raw socket log. Outer roots/maps verified, no secret/token/lease access.','checks':62,'roots':26,'onePlayerAttackRoot':damage[0],'lifeTransitions':life,'deathRoot':22,'deathPosition':[ss[22]['position']['x'],ss[22]['position']['z']],'deadEntryRoot':23,'reviveRoot':24,'postReviveMoveRoot':25,'actorDeath':DE,'actorRevive':RE,'observedDiedFrames':sum(f['Phase']==5 for f in frames),'arrivals':arrivals,'finalMonsterHP':75,'finalPlayerHP':100,'xp':0}
p=B/'store/motion-main-audit/DEATH_AUDIT.json';p.write_text(json.dumps(out,indent=2)+'\n');print('PASS26 roots four naturalhits/dead22/revive24/newowner terminal25, actualdeathclip pending0')
