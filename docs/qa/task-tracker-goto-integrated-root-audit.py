import pathlib,json,hashlib,sys
B=pathlib.Path('recovery-2350');H=lambda b:hashlib.sha256(b).hexdigest();out={}
for label,source in [('active','main-normal-kill1205-first-run1')]:
 name='main-task-tracker-goto-integrated-run1';p=B/'client'/name;r=p/'save/aggregate';src=B/'client'/source/'save/aggregate';x=json.loads((p/'main-result.json').read_text());n=len(list(src.glob('commit-*.json')))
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
 assert x['passed'] and len(x['checks'])==283
 assert [e[1] for e in events]==(['RootResume'] if label=='active' else ['RootResume','Submit'])
 assert g['totalEarned']==(70 if label=='active' else 270) and q['progress']==(1 if label=='active' else 3) and len(g['rewards'])==(1 if label=='active' else 2) and ss[-1]['playerLife']['hp']==50 and not x['requests']
 out[label]={'mainPassed':x['passed'],'checks':len(x['checks']),'sourceRoots':n,'roots':len(ss),'identicalSourceFiles':copied,'newGenericEvents':events,'progress':q['progress'],'xp':g['totalEarned'],'hp':50,'lastPosition':ss[-1]['position'],'error':x.get('error'),'taskMutationScopeVerified':True}
out['scope']='Actual Main GoTo final integrated Client14ffc/Host1bcfb. Legacy direct-root source under current DLLs, not a directory-created role quest run. Exact source145 roots/297 safe files. Only legitimate Generic RootResume; no quest Execute/Submit/progress/XP changes. Actual Escape cancels first intent, second approach waits refreshed manual identity before readonly Inspect. Move and natural monster respawn roots allowed. No token/lease reads.'
D=B/'store/tracker-goto-integrated-audit';(D/'AUDIT.json').write_text(json.dumps(out,indent=2)+'\n');print(json.dumps(out))
