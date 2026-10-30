import pathlib,json,hashlib,sys
B=pathlib.Path('recovery-2350');H=lambda b:hashlib.sha256(b).hexdigest();out={}
for label,source in [('ready','main-normal-kill1205-remaining-run3')]:
 name='main-task-tracker-motion-ready-run1';p=B/'client'/name;r=p/'save/aggregate';src=B/'client'/source/'save/aggregate';x=json.loads((p/'main-result.json').read_text());n=len(list(src.glob('commit-*.json')))
 copied=0
 for f in src.iterdir():
  if f.name=='combat-quest.profile.json' or f.name.startswith(('commit-','state-','map-')):assert f.read_bytes()==(r/f.name).read_bytes();copied+=1
 m=json.loads((r/'combat-quest.profile.json').read_text());ss=[];prev='0'*64;events=[]
 for i,c in enumerate(sorted(r.glob('commit-*.json'))):
  cb=c.read_bytes();v=json.loads(cb);assert v['sequence']==i and v['previousCommitSha256']==prev
  if i==0:assert H(cb)==m['genesisCommitSha256']
  raw=(r/v['aggregateFile']).read_bytes();assert H(raw)==v['aggregateSha256'];s=json.loads(raw);assert s['storeRevision']==i and s['schemaVersion']==12
  for h in s['mapHashes'].values():assert H((r/('map-'+h+'.json')).read_bytes())==h
  if i>=n:
   old=ss[-1];g=s['genericRoot'];go=old['genericRoot']
   for k in ('playerLife','inventory','questSnapshot','guideQuest','levelProgress'):assert s[k]==old[k],(i,k)
   assert {k:v for k,v in s['killQuest'].items() if k!='combatTransactions'}=={k:v for k,v in old['killQuest'].items() if k!='combatTransactions'}
   if s['mapHashes']!=old['mapHashes']:
    for mid,h in s['mapHashes'].items():
     if old['mapHashes'].get(mid)!=h:
      mu=json.loads((r/('map-'+h+'.json')).read_text());assert mu['kind'] in ('Resume','Respawn'),mu['kind']
   if g!=go:
    assert {k:v for k,v in s.items() if k not in ('genericRoot','storeRevision')}=={k:v for k,v in old.items() if k not in ('genericRoot','storeRevision')}
    assert g['rootRevision']==i and g['transaction']['beforeSha256']==go['transaction']['afterSha256']
    tx=g['transaction'];assert tx['kind'] in ('RootResume','Submit');a=tx['after'];b=go['transaction']['after']
    if tx['kind']=='RootResume':
     for k in ('quests','deaths','rewards','totalEarned','characterId','deploymentSha256'):assert a[k]==b[k]
    else:
     assert label=='ready' and b['totalEarned']==70 and a['totalEarned']==270 and a['deaths']==b['deaths'] and len(a['rewards'])==2 and a['rewards'][-1]['questId']==1205 and a['rewards'][-1]['experience']==200
     assert a['rewards'][:-1]==b['rewards']
    events.append([i,tx['kind']])
  ss.append(s);prev=H(cb)
 g=ss[-1]['genericRoot']['transaction']['after'];q=next(q for q in g['quests'] if q['questId']==1205)
 assert x['passed']
 assert [e[1] for e in events]==(['RootResume'] if label=='active' else ['RootResume','Submit'])
 assert g['totalEarned']==(70 if label=='active' else 270) and q['progress']==(1 if label=='active' else 3) and len(g['rewards'])==(1 if label=='active' else 2) and ss[-1]['playerLife']['hp']==50 and not x['requests']
 out[label]={'mainPassed':x['passed'],'checks':len(x['checks']),'sourceRoots':n,'roots':len(ss),'identicalSourceFiles':copied,'newGenericEvents':events,'progress':q['progress'],'xp':g['totalEarned'],'hp':50,'lastPosition':ss[-1]['position'],'error':x.get('error'),'taskMutationScopeVerified':True}
frames=[e['value']['frame'] for e in x['events'] if e['kind']=='actual-admitted-motion'];terminals=[]
for f in frames:
 if f['Phase']==2:
  found=[q['storeRevision'] for q in ss[n:] if (q['position']['mapEpoch'],q['position']['revision'],q['position']['x'],q['position']['z'])==(f['Owner']['MapEpoch'],f['WorldRevision'],f['X'],f['Z'])];assert found
  terminals.append([f['CommandSequence'],found])
summary=next(e['value'] for e in x['events'] if e['kind']=='integrated-motion-summary');assert summary['commands']==list(range(1,61)) and summary['activeIdleFrames']==0 and summary['startupIdleFrames']==60 and summary['heroClip']=='idle'
assert len(terminals)==60
out['motion']={'summary':summary,'arrivedRootMappings':terminals,'sampledActorFramesNotRawPackets':len(frames)}
out['scope']='Actual integrated same-tree Client3ec5/Hostaa6a Ready tracker plus default motion run1:60 Actor-observed Arrived terminal coordinates match durable roots. Not exhaustive socket frames. 60 startup idle retained/0 mid-active idle. HUD reads do not award; final explicit Submit200 does. Exact source prefix and outer root/map chain checked. New roots retain task/HP/reward partitions except legitimate Generic RootResume and Ready final Submit200. No token/lease reads; no inner canonical hash reimplementation.'
D=B/'store/tracker-main-audit';(D/'MOTION_READY_AUDIT.json').write_text(json.dumps(out,indent=2)+'\n');print(json.dumps(out))
