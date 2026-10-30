import pathlib,json,hashlib
B=pathlib.Path('recovery-2350');H=lambda b:hashlib.sha256(b).hexdigest();out={}
for name,checks,on in [('main-motion-default-run1',22,True)]:
 p=B/'client'/name;r=p/'save/aggregate';x=json.loads((p/'main-result.json').read_text());assert x['passed'] and len(x['checks'])==checks and not x['requests'];m=json.loads((r/'combat-quest.profile.json').read_text());ss=[];previous='0'*64
 for i,c in enumerate(sorted(r.glob('commit-*.json'))):
  cb=c.read_bytes();cr=json.loads(cb);assert cr['sequence']==i and cr['previousCommitSha256']==previous
  if i==0:assert H(cb)==m['genesisCommitSha256']
  raw=(r/cr['aggregateFile']).read_bytes();assert H(raw)==cr['aggregateSha256'];s=json.loads(raw);assert s['storeRevision']==i and s['schemaVersion']==12 and s['characterId']==m['characterId']
  assert s['playerLife']['hp']==100 and s['questSnapshot']['experience']==0 and s['questSnapshot']['revision']==0 and s['questSnapshot']['genesis']['careerEnum']==1 and s['inventory']=={} and s['levelProgress']=={'derivedLevel':1,'receipts':[]}
  for h in s['mapHashes'].values():assert H((r/('map-'+h+'.json')).read_bytes())==h
  if s.get('genericRoot'):assert s['genericRoot']['transaction']['after']['totalEarned']==0 and s['genericRoot']['transaction']['after']['quests']==[]
  if i>=3:
   keep=lambda z:{k:v for k,v in z.items() if k not in ('storeRevision','position')};assert keep(s)==keep(ss[-1])
  ss.append(s);previous=H(cb)
 assert len(ss)==6 and [s['position']['revision'] for s in ss]==[1,2,2,3,5,6]
 summary=next(e['value'] for e in x['events'] if e['kind']=='motion-summary');assert summary['requestMotion']==on and summary['heroClip']=='idle'
 assert (summary['position']['X'],summary['position']['Z'],summary['position']['Revision'])==(ss[-1]['position']['x'],ss[-1]['position']['z'],ss[-1]['position']['revision'])
 frames=[e['value']['frame'] for e in x['events'] if e['kind']=='actual-admitted-motion'];arrivals=[]
 if on:
  assert summary['commands']==[1,2,3,4] and summary['activeMotionFrames']==43 and summary['activeIdleFrames']==0 and summary['startupIdleFrames']==3
  for f in frames:
   assert f['Owner']=={'ConnectionGeneration':1,'MapId':1,'MapEpoch':2}
   if f['Phase']==2:
    found=[s['storeRevision'] for s in ss if (s['position']['revision'],s['position']['x'],s['position']['z'])==(f['WorldRevision'],f['X'],f['Z'])];assert found;arrivals.append([f['CommandSequence'],f['MotionSequence'],found])
  assert [a[0] for a in arrivals]==[1,3,4]
  assert [f['MotionSequence'] for f in frames]==sorted(set(f['MotionSequence'] for f in frames))
 else:assert not frames and summary['commands']==[] and summary['activeMotionFrames']==0
 out[name]={'checks':checks,'roots':6,'committedMoveWorldRevisions':[3,5,6],'interruptedWorldRevision4NotClaimedDurable':True,'arrivals':arrivals,'summary':summary,'observedActorLifecycleSamples':len(frames),'hp':100,'xp':0}
out['scope']='Actual original Business.tscn default Main e8e884 Client/557c Host, no product Export assigned by probe. Actor admitted lifecycle samples (not exhaustive raw socket frames) mapped to exact durable terminal coordinates. On case reports43 active observed process frames,0 mid-active idle,3 startup idle frames; do not claim zero idle from very first Active. Raw transient revision4 movement need not create durable root. No token/lease access.'
p=B/'store/motion-main-audit/DEFAULT_AUDIT.json';p.write_text(json.dumps(out,indent=2)+'\n');print('PASS default BusinessMain22 sixroots terminals1/3/4 exact HP100XP0')
