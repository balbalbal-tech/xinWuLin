import pathlib,json,hashlib
B=pathlib.Path('recovery-2350');p=B/'client/main-motion-portal283-run1';r=p/'save/aggregate';H=lambda b:hashlib.sha256(b).hexdigest();x=json.loads((p/'main-result.json').read_text());assert x['passed'] and len(x['checks'])==88 and not x['requests'];m=json.loads((r/'combat-quest.profile.json').read_text());ss=[];previous='0'*64
for i,c in enumerate(sorted(r.glob('commit-*.json'))):
 cb=c.read_bytes();cr=json.loads(cb);assert cr['sequence']==i and cr['previousCommitSha256']==previous
 if i==0:assert H(cb)==m['genesisCommitSha256']
 raw=(r/cr['aggregateFile']).read_bytes();assert H(raw)==cr['aggregateSha256'];s=json.loads(raw);assert s['storeRevision']==i and s['schemaVersion']==12 and s['characterId']==m['characterId']
 assert s['playerLife']['hp']==100 and s['questSnapshot']['experience']==0 and s['questSnapshot']['revision']==0 and s['inventory']=={} and s['levelProgress']=={'derivedLevel':1,'receipts':[]}
 if s.get('genericRoot'):assert s['genericRoot']['transaction']['after']['totalEarned']==0 and s['genericRoot']['transaction']['after']['quests']==[]
 for h in s['mapHashes'].values():assert H((r/('map-'+h+'.json')).read_bytes())==h
 if i>=3 and i!=20:
  keep=lambda z:{k:v for k,v in z.items() if k not in ('storeRevision','position')};assert keep(s)==keep(ss[-1])
 ss.append(s);previous=H(cb)
assert len(ss)==22 and [(ss[i-1]['position']['mapId'],s['position']['mapId']) for i,s in enumerate(ss[1:],1) if ss[i-1]['position']['mapId']!=s['position']['mapId']]==[(25,8)]
a,z=ss[19],ss[20];assert a['position']['mapEpoch']==2 and z['position']['mapEpoch']==3 and (z['position']['x'],z['position']['z'])==(67.41000366210938,7.599999904632568)
assert a['playerLife']==z['playerLife'] and a['genericRoot']==z['genericRoot'] and z['ordinaryPoses']['poseRevision']==1 and z['ordinaryPoses']['entries']==[]
mu=json.loads((r/('map-'+z['mapHashes']['8']+'.json')).read_text());assert mu['kind']=='Genesis' and z['killQuest']['combatTransactions']==a['killQuest']['combatTransactions']+[mu['transactionId']]
owner=next(e['value'] for e in x['events'] if e['kind']=='motion-crossmap-owner');assert owner=={'old':{'ConnectionGeneration':1,'MapId':25,'MapEpoch':2},'Invalidated':True,'current':{'ConnectionGeneration':1,'MapId':8,'MapEpoch':3}}
arrivals=[]
for e in x['events']:
 if e['kind']=='actual-admitted-motion' and e['value']['frame']['Phase']==2:
  f=e['value']['frame'];roots=[s['storeRevision'] for s in ss if (s['position']['mapId'],s['position']['mapEpoch'],s['position']['revision'],s['position']['x'],s['position']['z'])==(f['Owner']['MapId'],f['Owner']['MapEpoch'],f['WorldRevision'],f['X'],f['Z'])];assert roots;arrivals.append([f['CommandSequence'],roots])
assert any(21 in roots for _,roots in arrivals)
summary=next(e['value'] for e in x['events'] if e['kind']=='motion-summary');assert summary['activeMotionFrames']==904 and summary['activeIdleFrames']==0
out={'passed':True,'scope':'Actual Main original source portal283 route25→8; portal pulse is NEW provisional with original resource binding unresolved. Not NEWguide. Actor lifecycle event samples mapped, not exhaustive raw wire log. No token/lease.','checks':88,'roots':22,'travelRoot':20,'arrival':[z['position']['x'],z['position']['z']],'postTravelMoveRoot':21,'ownerRetirement':owner,'arrivals':arrivals,'summary':summary,'hp':100,'xp':0}
p=B/'store/motion-main-audit/PORTAL_AUDIT.json';p.write_text(json.dumps(out,indent=2)+'\n');print('PASS22 roots source283 Travel20 Move21 owner25 retired owner8 active terminals exact')
