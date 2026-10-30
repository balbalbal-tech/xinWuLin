import pathlib,json,hashlib
B=pathlib.Path('recovery-2350');p=B/'client/main-monster-lag-attack-run3';r=p/'save/aggregate';H=lambda b:hashlib.sha256(b).hexdigest();x=json.loads((p/'main-result.json').read_text());assert x['passed'] and len(x['checks'])==61 and len(x['requests'])==2;m=json.loads((r/'combat-quest.profile.json').read_text());ss=[];previous='0'*64;life=[];damage=[]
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
assert len(ss)==26 and damage==[14,23] and life==[[24,100,75,1]]
proofs=[]
for at,req in zip(damage,x['requests']):
 a=ss[at-1];b=ss[at];mu=json.loads((r/('map-'+b['mapHashes']['1']+'.json')).read_text());hit=mu['runtimeHit'];target=next(t for t in mu['after']['targets'] if t['identity']['entityId']==100013186);pose=next((v for v in a['ordinaryPoses']['entries'] if v['entityId']==100013186),target['identity'])
 assert hit['ownerWorldRevision']==a['position']['revision']==req['WorldRevision'] and hit['ownerX']==a['position']['x'] and hit['ownerZ']==a['position']['z']
 assert hit['target']['poseRevision']==a['ordinaryPoses']['poseRevision']==req['RuntimePoseRevision'] and hit['target']['targetRevision']==req['TargetRevision'] and hit['target']['x']==pose['x'] and hit['target']['z']==pose['z']
 proofs.append({'root':at,'poseRevision':hit['target']['poseRevision'],'targetHP':target['hp'],'ownerXZ':[hit['ownerX'],hit['ownerZ']],'targetXZ':[hit['target']['x'],hit['target']['z']]})
assert [v['targetHP'] for v in proofs]==[75,50]
click=next(e['value'] for e in x['events'] if e['kind']=='lag-target-real-click');issued=next(e['value'] for e in x['events'] if e['kind']=='lag-attack-issued-authority')
assert click['gap']>.1 and click['distance']>1.5 and issued['distance']<=1.5 and issued['request']==x['requests'][1]
assert (issued['position']['X'],issued['position']['Z'])==tuple(proofs[1]['ownerXZ']) and (issued['pose']['X'],issued['pose']['Z'])==tuple(proofs[1]['targetXZ'])
out={'passed':True,'checks':61,'roots':26,'hits':proofs,'lifeTransitions':life,'clickRenderGap':click['gap'],'clickAuthorityDistance':click['distance'],'issuedAuthorityDistance':issued['distance'],'finalPlayerHP':75,'finalTargetHP':50,'xp':0,'scope':'Actual Main lagged rendered-monster second click triggers actual approach then authority-pose5 hit. Two accepted RuntimeHit mutations independently match pre-root owner position and target pose revision/coordinates. Click/render metrics are Main observations; no use of rendered coordinates as hit authority. No original nonce/token/lease reads or inner canonical digest reimplementation.'}
O=B/'store/monster-lag-hit-audit';(O/'AUDIT.json').write_text(json.dumps(out,indent=2)+'\n');print(json.dumps(out))
