from pathlib import Path
import json,hashlib,sys
H=lambda b:hashlib.sha256(b).hexdigest()
def history(r):
 marker=json.loads((r/'combat-quest.profile.json').read_text());ss=[];hashes=[];prev='0'*64;events=[]
 for i,p in enumerate(sorted(r.glob('commit-*.json'))):
  raw=p.read_bytes();c=json.loads(raw);assert c['sequence']==i and c['previousCommitSha256']==prev
  if i==0:assert H(raw)==marker['genesisCommitSha256']
  rawstate=(r/c['aggregateFile']).read_bytes();assert H(rawstate)==c['aggregateSha256'];s=json.loads(rawstate);assert s['storeRevision']==i and s['characterId']==marker['characterId'] and s['name']=='QingHeEr' and s['questSnapshot']['genesis']['careerEnum']==2
  for h in s['mapHashes'].values():assert H((r/f'map-{h}.json').read_bytes())==h
  g=s.get('genericRoot');old=ss[-1].get('genericRoot') if ss else None
  if g!=old:assert g['rootRevision']==i and g['beforeRootSha256']==hashes[-1];events.append({'root':i,'kind':g['transaction']['kind'],'xp':g['transaction']['after']['totalEarned']})
  ss.append(s);hashes.append(H(rawstate));prev=H(raw)
 return ss,hashes,events

B=Path('recovery-2350/client');O=Path('recovery-2350/store/guide-destination-owner-audit')
plan=json.loads(Path('recovery-2350/store/guide-goal-arrival-audit/PLAN.json').read_text());source=Path(plan['sourceSave'])
for name in sys.argv[1:]:
 run=B/name;save=run/'save';main=json.loads((run/'main-result.json').read_text())
 for rel,digest in plan['sourcePrefix'].items():assert H((source/rel).read_bytes())==digest==H((save/rel).read_bytes())
 slot='8b9747c69ea54b6289ecf72196f51d2a';sroot=source/'directory/characters'/slot/'aggregate';root=save/'directory/characters'/slot/'aggregate';initial,_,_=history(sroot);ss,hs,events=history(root);n=len(initial);before=initial[-1]['genericRoot']['transaction']['after'];after=ss[-1]['genericRoot']['transaction']['after'];changed=[e for e in events if e['root']>=n]
 assert all(e['kind'] in ('RootResume','GuideVisit','Submit') for e in changed)
 visits=[e for e in changed if e['kind']=='GuideVisit'];submits=[e for e in changed if e['kind']=='Submit'];assert len(visits)<=1 and len(submits)<=1
 for event in visits:
  i=event['root'];g=ss[i]['genericRoot']['transaction']['after'];v=g['guideVisits'][-1];o=v['observation'];prior=ss[i-1];q=next(q for q in prior['genericRoot']['transaction']['after']['quests'] if q['questId']==1206)
  assert q['phase']==0 and q['progress']==0 and q['instanceId']==v['instanceId'] and prior['playerLife']['hp']>0
  assert o['storeRevision']==i-1 and o['aggregateSha256']==hs[i-1] and all(o[k]==prior['position'][k] for k in ('x','y','z'))
  w=o['world'];assert w['characterId']==prior['characterId'] and w['connection']==prior['connectionGeneration'] and w['mapId']==prior['position']['mapId']==1 and w['epoch']==prior['position']['mapEpoch'] and w['poseRevision']==prior['position']['revision']
  assert v['target']['landmarkId']==2 and v['target']['sourceIdentity']=='c52250e0d77e64e74697ffdba4dd3cf8b9cb7d013f15931875027d0d5c158199' and sum((o[k]-v['target'][k])**2 for k in ('x','y','z'))<=2.25
  assert g['totalEarned']==270 and g['rewards']==before['rewards']
 for i,state in enumerate(ss[n:],n):
  g=state['genericRoot']['transaction']['after'];submitted=bool(submits and i>=submits[0]['root']);assert g['totalEarned']==(920 if submitted else 270)
  assert g['rewards'][:len(before['rewards'])]==before['rewards'] and len(g['rewards'])==len(before['rewards'])+int(submitted)
  if submitted:
   reward=g['rewards'][-1];assert reward['questId']==1206 and reward['experience']==650 and reward['sourceSha256']=='7188589c3923643a31c4b1eedae0aca9ee1d7b95a29c613fda63dd17b8568df2' and reward['instanceId']==g['guideVisits'][0]['instanceId']
 assert after['totalEarned']==270+650*len(submits) and len(after['guideVisits'])==len(visits) and len(after['rewards'])==len(before['rewards'])+len(submits)
 result={'rootAuditPassed':True,'mainPassed':main['passed'],'run':str(run),'source':str(source),'prefixExactSafeJsonCount':len(plan['sourcePrefix']),'initialRoots':n,'finalRoots':len(ss),'newGenericEvents':changed,'newVisitCount':len(visits),'newSubmitCount':len(submits),'xp':after['totalEarned'],'hp':ss[-1]['playerLife']['hp'],'character':ss[-1]['characterId'],'guideVisits':after['guideVisits'],'requests':main.get('requests',[]),'boundary':'Root integrity and source visit audited independently; Main failures remain failures, no fabricated cancellation/no-credit assumption.'}
 (O/(name+'-ROOT_AUDIT.json')).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps({k:v for k,v in result.items() if k not in ('guideVisits','requests')}))
