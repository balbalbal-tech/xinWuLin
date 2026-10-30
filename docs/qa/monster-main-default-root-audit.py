import pathlib,json,hashlib
B=pathlib.Path('recovery-2350');p=B/'client/main-monster-motion-default-run1';r=p/'save/aggregate';H=lambda b:hashlib.sha256(b).hexdigest();x=json.loads((p/'main-result.json').read_text());assert x['passed'] and len(x['checks'])==70 and len(x['requests'])==1;m=json.loads((r/'combat-quest.profile.json').read_text());ss=[];previous='0'*64;life=[];damage=[]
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
assert len(ss)==40 and len(damage)==1 and life==[[31,100,75,1],[34,75,50,1],[35,50,25,1],[36,25,0,1],[38,0,100,2]]
assert ss[37]['playerLife']['hp']==0 and ss[38]['position']['mapEpoch']==3 and ss[39]['position']!=ss[38]['position']
finalMap=json.loads((r/('map-'+ss[-1]['mapHashes']['1']+'.json')).read_text());target=next(t for t in finalMap['after']['targets'] if t['identity']['entityId']==100013186);assert target['hp']==75 and target['generation']==1
frames=[e['value']['frame'] for e in x['events'] if e['kind']=='actual-admitted-motion'];arrivals=[]
for f in frames:
 if f['Phase']==2:
  roots=[s['storeRevision'] for s in ss if (s['position']['mapEpoch'],s['position']['revision'],s['position']['x'],s['position']['z'])==(f['Owner']['MapEpoch'],f['WorldRevision'],f['X'],f['Z'])];assert roots;arrivals.append([f['CommandSequence'],roots])
assert any(39 in roots for _,roots in arrivals)
summary=next(e['value'] for e in x['events'] if e['kind']=='monster-frame-summary')
out={'passed':True,'checks':70,'roots':40,'lifeTransitions':life,'playerAttackRoots':damage,'finalHP':100,'targetHP':75,'targetGeneration':1,'xp':0,'arrivals':arrivals,'renderSummary':summary,'scope':'Actual Main monster-segment default original Business Main f2085b/aa6a (no Request Export override); one real attack, natural four counterattacks, death/actual Revive, postrevive Move. Root audit does not prove smoothing. Render frames are observational corpus only; rendering metrics independently owned by client lane. Outer root/map digests checked, no token/lease/original nonce read; no inner canonical digest recalculation.'}
O=B/'store/monster-main-default-audit';(O/'AUDIT.json').write_text(json.dumps(out,indent=2)+'\n');print(json.dumps(out))
