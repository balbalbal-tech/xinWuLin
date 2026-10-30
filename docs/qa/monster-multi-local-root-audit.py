import pathlib,json,hashlib
B=pathlib.Path('recovery-2350');p=B/'client/main-monster-multi-local-run1';r=p/'save/aggregate';H=lambda b:hashlib.sha256(b).hexdigest();x=json.loads((p/'main-result.json').read_text());assert x['passed'] and len(x['checks'])==77 and len(x['requests'])==3;m=json.loads((r/'combat-quest.profile.json').read_text());ss=[];previous='0'*64;life=[];damage=[]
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
  for mid,h in s['mapHashes'].items():
   if a['mapHashes'].get(mid)==h:continue
   mu=maps[mid]
   if mu['kind']=='Damage':
    hit=mu['runtimeHit'];assert mu['damage']==25 and mu['deathId'] is None
    assert hit['ownerWorldRevision']==a['position']['revision'] and hit['ownerX']==a['position']['x'] and hit['ownerZ']==a['position']['z']
    assert hit['target']['poseRevision']==a['ordinaryPoses']['poseRevision']
    damage.append([i,mu['entityId'],25,hit['target']['poseRevision']])
 ss.append(s);previous=H(cb)
assert len(ss)==46 and [d[:3] for d in damage]==[[14,100013186,25],[23,100013187,25],[38,100013186,25]]
assert life==[[33,100,75,1],[36,75,50,1],[41,50,25,1],[42,25,0,1],[44,0,100,2]]
assert ss[43]['playerLife']['hp']==0 and ss[44]['position']['mapEpoch']==3 and ss[45]['position']!=ss[44]['position']
f=maps['1'];targets={t['identity']['entityId']:t for t in f['after']['targets']};assert targets[100013186]['hp']==50 and targets[100013187]['hp']==75
assert all(targets[n]['generation']==1 for n in (100013186,100013187))
obs=next(e['value'] for e in x['events'] if e['kind']=='A-second-hit-sibling-observation')
out={'passed':True,'checks':77,'roots':46,'lifeTransitions':life,'playerAttackRoots':damage,'finalHP':100,'targetHP':{'100013186':50,'100013187':75},'xp':0,'siblingObservation':obs,'scope':'Gameplay-only true Main local-reaction candidate 18589b/aa6a audit. Three real RuntimeHit commits with pre-root owner coordinate/world/pose identity, four natural counterattacks, normal revive and final Move. Sibling display first-delta speed-bound assertions are client lane observations; this audit proves unchanged gameplay authority, not visual smoothness. Outer commit/aggregate/map hashes checked, no credential/lease or original death nonce reads. No inner canonical digest recalculation.'}
O=B/'store/monster-multi-local-audit';(O/'AUDIT.json').write_text(json.dumps(out,indent=2)+'\n');print(json.dumps({k:v for k,v in out.items() if k!='siblingObservation'}))
