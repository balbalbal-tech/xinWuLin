import pathlib,json,hashlib,sys
B=pathlib.Path('recovery-2350');H=lambda b:hashlib.sha256(b).hexdigest();out={}
for label,source in [('active','main-normal-kill1205-first-run1'),('ready','main-normal-kill1205-remaining-run3')]:
 name='main-task-tracker-'+label+'-run2';p=B/'client'/name;r=p/'save/aggregate';src=B/'client'/source/'save/aggregate';x=json.loads((p/'main-result.json').read_text());n=len(list(src.glob('commit-*.json')))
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
out['scope']='Actual Main tracker stable-life-owner run2 episodes. Active read-only task scope; Ready explicitly includes one final authorized Submit200, not all-readonly. Exact source prefix and outer root/map chain checked. New roots retain task/HP/reward partitions except legitimate Generic RootResume and Ready final Submit200. No token/lease reads; no inner canonical hash reimplementation.'
D=B/'store/tracker-main-audit';(D/'AUDIT.json').write_text(json.dumps(out,indent=2)+'\n');print(json.dumps(out))
