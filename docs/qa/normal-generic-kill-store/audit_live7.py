import pathlib,json,hashlib
B=pathlib.Path('recovery-2350');H=lambda b:hashlib.sha256(b).hexdigest();out={}
registry=json.loads((B/'combined-client/config/new-configured-world/all31-monster-registry.v1.json').read_text());source={(x['mapId'],x['entityId']):x for x in registry['monsters']}
for career in (1,2):
 r=B/f'server/normal-kill-integration/live7/career{career}/aggregate';m=json.loads((r/'combat-quest.profile.json').read_text());assert m['schemaVersion']==12 and m['ordinaryCreatedCareer']==career
 ss=[];hs=[];previous='0'*64;events=[];hits=[];life=[]
 for i,c in enumerate(sorted(r.glob('commit-*.json'))):
  cb=c.read_bytes();cr=json.loads(cb);assert cr['sequence']==i and cr['previousCommitSha256']==previous
  if i==0:assert H(cb)==m['genesisCommitSha256']
  raw=(r/cr['aggregateFile']).read_bytes();assert H(raw)==cr['aggregateSha256'];s=json.loads(raw);assert s['storeRevision']==i and s['schemaVersion']==12 and s['characterId']==m['characterId']
  assert s['questSnapshot']['genesis']['careerEnum']==career and s['questSnapshot']['experience']==0 and s['inventory']=={} and s['levelProgress']=={'derivedLevel':1,'receipts':[]}
  maps={}
  for mid,h in s['mapHashes'].items():
   raw=(r/('map-'+h+'.json')).read_bytes();assert H(raw)==h;maps[mid]=json.loads(raw)
  g=s.get('genericRoot');old=ss[-1].get('genericRoot') if ss else None
  if g!=old:
   assert g['rootRevision']==i and g['beforeRootSha256']==hs[-1]
   tx=g['transaction'];a=tx['after'];assert a['characterId']==m['characterId'] and a['deploymentSha256']==m['genericDeploymentSha256']
   assert a['world']['alive'] and s['playerLife']['hp']>0
   keep=lambda z:{k:v for k,v in z.items() if k not in ('storeRevision','genericRoot')};assert keep(s)==keep(ss[-1])
   if old:assert tx['beforeSha256']==old['transaction']['afterSha256'] and tx['beforeRevision']==old['transaction']['after']['revision']
   events.append([i,tx['kind'],a['totalEarned']])
  if ss:
   prev=ss[-1]
   if s['playerLife']!=prev['playerLife']:life.append([i,prev['playerLife']['hp'],s['playerLife']['hp'],s['playerLife']['lifeSequence']])
   if s['mapHashes']!=prev['mapHashes']:
    mutation=maps[str(s['position']['mapId'])]
    if mutation['kind']=='Damage':
     t=next(t for t in mutation['after']['targets'] if t['identity']['entityId']==mutation['entityId']);ident=t['identity'];assert source[(ident['mapId'],ident['entityId'])]==ident
     assert ident['prototypeId']==1087 and mutation['damage']==25
     h=mutation['runtimeHit'];assert h['ownerWorldRevision']==prev['position']['revision'] and h['ownerX']==prev['position']['x'] and h['ownerZ']==prev['position']['z']
     pose=next((v for v in prev['ordinaryPoses']['entries'] if v['entityId']==ident['entityId']),ident)
     assert h['target']['x']==pose['x'] and h['target']['z']==pose['z'] and h['target']['poseRevision']==prev['ordinaryPoses']['poseRevision']
     assert (h['ownerX']-h['target']['x'])**2+(h['ownerZ']-h['target']['z'])**2<=2.25
     hits.append([i,ident['entityId'],t['hp'],mutation['deathId']])
  ss.append(s);hs.append(H((r/cr['aggregateFile']).read_bytes()));previous=H(cb)
 if career==2:
  assert len(ss)==41 and len(hits)==12 and [v[2] for v in hits]==[75,50,25,0]*3
  assert events==[[2,'Genesis',0],[4,'Accept',0],[9,'Talk',0],[10,'Submit',70],[11,'Accept',70],[19,'RootDeath',70],[30,'RootDeath',70],[38,'RootDeath',70],[40,'Submit',270]]
  g=ss[-1]['genericRoot']['transaction']['after'];q=next(q for q in g['quests'] if q['questId']==1205);assert q['acceptedDeathFloor']==10 and q['progress']==3
  assert len(g['deaths'])==3 and len({d['deathId'] for d in g['deaths']})==3
  for d in g['deaths']:
   e=d['evidence'];at=e['serverSequence'];assert at>10 and e['killerCharacterId']==m['characterId'] and d['instanceId']==q['instanceId']
   receipt=next(v for v in ss[at]['killQuest']['deaths'] if v['deathId']==d['deathId']);assert receipt['recordedAtStoreRevision']==at
   lethal=next(v for v in hits if v[0]==at);assert lethal[2]==0 and lethal[3]==d['deathId']
  assert [d['evidence']['serverSequence'] for d in g['deaths']]==[18,29,37]
  assert [(v['questId'],v['experience']) for v in g['rewards']]==[(1204,70),(1205,200)]
  assert life==[[15,100,75,1],[17,75,50,1],[23,50,25,1],[25,25,0,1],[27,0,100,2],[34,100,75,2],[36,75,50,2]]
  assert ss[26]['playerLife']['hp']==0 and ss[27]['position']['mapEpoch']>ss[25]['position']['mapEpoch']
 else:assert len(ss)==5 and events==[[4,'Genesis',0]] and not hits and not life
 out[f'career{career}']={'roots':len(ss),'genericEvents':events,'hits':hits,'lifeTransitions':life,'finalRoot':hs[-1]}
out['scope']='Actual normal Host TCP45. Outer durable root/map/source identity and actual RuntimeHit pose checked; internal C# canonical hashes not independently recomputed. Not GodotMain proof; no token/lease accessed. Distinct source deaths, not reuse of old schema11 prefix.'
p=B/'store/normal-generic-kill/LIVE7_ROOT_AUDIT.json';p.write_text(json.dumps(out,indent=2)+'\n');print('PASS41roots/12hits/3RootDeath/floor10/death25-revive27/single70+200')
