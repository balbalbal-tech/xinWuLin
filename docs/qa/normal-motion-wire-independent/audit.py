import pathlib,json,hashlib
B=pathlib.Path('recovery-2350');r=B/'server/motion-wire/live3/aggregate';H=lambda b:hashlib.sha256(b).hexdigest();m=json.loads((r/'combat-quest.profile.json').read_text());ss=[];prev='0'*64;life=[];damage=[]
for i,c in enumerate(sorted(r.glob('commit-*.json'))):
 cb=c.read_bytes();cr=json.loads(cb);assert cr['sequence']==i and cr['previousCommitSha256']==prev
 if i==0:assert H(cb)==m['genesisCommitSha256']
 raw=(r/cr['aggregateFile']).read_bytes();assert H(raw)==cr['aggregateSha256'];s=json.loads(raw);assert s['storeRevision']==i and s['schemaVersion']==12 and s['characterId']==m['characterId']
 assert s['questSnapshot']['experience']==0 and s['questSnapshot']['revision']==0 and s['inventory']=={} and s['levelProgress']=={'derivedLevel':1,'receipts':[]}
 if s.get('genericRoot'):assert s['genericRoot']['transaction']['after']['totalEarned']==0 and s['genericRoot']['transaction']['after']['rewards']==[]
 maps={}
 for mid,h in s['mapHashes'].items():
  raw=(r/('map-'+h+'.json')).read_bytes();assert H(raw)==h;maps[mid]=json.loads(raw)
 if ss:
  a=ss[-1]
  if a['playerLife']!=s['playerLife']:life.append([i,a['playerLife']['hp'],s['playerLife']['hp'],s['playerLife']['lifeSequence']])
  if a['mapHashes']!=s['mapHashes']:
   mu=maps[str(s['position']['mapId'])]
   if mu['kind']=='Damage':assert mu['entityId']==100013186 and mu['damage']==25 and mu['deathId'] is None and mu['runtimeHit'];damage.append(i)
 ss.append(s);prev=H(cb)
assert len(ss)==31 and damage==[18] and life==[[19,100,75,1],[20,75,50,1],[21,50,25,1],[23,25,0,1],[25,0,100,2]]
frames=[json.loads(line[7:]) for line in (B/'server/motion-wire/wire-run3.log').read_text().splitlines() if line.startswith('MOTION ')]
arrivals=[]
for f in frames:
 if f['Phase']==2:
  roots=[s['storeRevision'] for s in ss if (s['connectionGeneration'],s['position']['mapId'],s['position']['mapEpoch'],s['position']['revision'],s['position']['x'],s['position']['z'])==(f['Owner']['ConnectionGeneration'],f['Owner']['MapId'],f['Owner']['MapEpoch'],f['WorldRevision'],f['X'],f['Z'])];assert roots;arrivals.append({'sequence':f['MotionSequence'],'command':f['CommandSequence'],'matchingRoots':roots})
died=[f for f in frames if f['Phase']==5];assert len(died)==1;d=died[0];assert (d['X'],d['Z'],d['WorldRevision'])==(ss[23]['position']['x'],ss[23]['position']['z'],ss[23]['position']['revision'])
assert ss[22]['position']==ss[23]['position'] and ss[22]['playerLife']['hp']==25 and ss[23]['playerLife']['hp']==0
assert ss[24]['playerLife']['hp']==0 and ss[24]['position']['mapEpoch']==ss[25]['position']['mapEpoch']==6 and ss[25]['playerLife']['lifeSequence']==2
assert all(f['Owner']['MapId']!=168 for f in frames) and ss[-1]['position']['mapId']==168 and ss[-1]['position']!=ss[-2]['position']
out={'passed':True,'scope':'Actual TCP motion run3. Every Arrived frame exact committed owner/map/epoch/revision/coordinate matched; Died matches committed lethal root. Ordering life-before-Died is separate wire assertion, not inferred from persisted roots. No token/lease access, no XP edits.','roots':31,'playerDamageAndRevive':life,'onlyPlayerAttackRoot':18,'motionFrames':len(frames),'arrivals':arrivals,'diedSequence':d['MotionSequence'],'deathRoot':23,'reviveRoot':25,'road168NewMotionFrames':0,'xp':0}
p=B/'store/motion-wire-audit/AUDIT.json';p.write_text(json.dumps(out,indent=2)+'\n');print('PASS31 roots all Arrived match, death23 actualposition, revive25 life2, road168 no frames')
