from pathlib import Path
import json,hashlib,sys
B=Path('recovery-2350/server/guide-goal-host');O=Path('recovery-2350/store/guide-goal-arrival-audit');H=lambda b:hashlib.sha256(b).hexdigest();results=[]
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
for branch in sys.argv[1:]:
 inp=json.loads((B/f'inputs-{branch}.json').read_text());source=Path(inp['source']);target=Path(inp['target']);assert not inp['leaseCopied'] and not inp['sourceModified']
 for row in inp['safeJson']:assert H((source/row['path']).read_bytes())==row['sha256']==H((target/row['path']).read_bytes())
 initial,_,_=history(source/'aggregate');states,hashes,events=history(target/'aggregate');start=len(initial);before=initial[-1]['genericRoot']['transaction']['after'];last=states[-1];after=last['genericRoot']['transaction']['after'];xp=920 if branch=='completed' else 270
 assert all(s['genericRoot']['transaction']['after']['totalEarned']==xp and s['genericRoot']['transaction']['after']['rewards']==before['rewards'] for s in states[start:])
 changed=[e for e in events if e['root']>=start];assert all(e['kind'] in ('RootResume','GuideVisit') for e in changed)
 visits=[e for e in changed if e['kind']=='GuideVisit'];assert len(visits)==(0 if branch=='completed' else 1)
 if visits:
  vr=visits[0]['root'];v=states[vr]['genericRoot']['transaction']['after']['guideVisits'][-1];o=v['observation'];prior=states[vr-1];q=next(q for q in prior['genericRoot']['transaction']['after']['quests'] if q['questId']==1206)
  assert o['storeRevision']==vr-1 and o['aggregateSha256']==hashes[vr-1] and all(o[k]==prior['position'][k] for k in ('x','y','z')) and q['phase']==0 and q['progress']==0 and q['instanceId']==v['instanceId'] and prior['playerLife']['hp']>0
  w=o['world'];assert w['characterId']==last['characterId'] and w['connection']==prior['connectionGeneration'] and w['mapId']==prior['position']['mapId']==1 and w['epoch']==prior['position']['mapEpoch'] and w['poseRevision']==prior['position']['revision']
  assert v['target']['landmarkId']==2 and v['target']['sourceIdentity']=='c52250e0d77e64e74697ffdba4dd3cf8b9cb7d013f15931875027d0d5c158199' and sum((o[k]-v['target'][k])**2 for k in ('x','y','z'))<=2.25
  assert states[vr]['genericRoot']['transaction']['after']['rewards']==prior['genericRoot']['transaction']['after']['rewards']
 assert len(after['guideVisits'])==1 and next(q for q in after['quests'] if q['questId']==1206)['phase']==(2 if branch=='completed' else 1)
 mapChanges=[{'root':i,'map':s['position']['mapId'],'epoch':s['position']['mapEpoch']} for i,s in enumerate(states) if i>=start and s['position']['mapEpoch']!=states[i-1]['position']['mapEpoch']]
 lifeChanges=[{'root':i,'oldHp':states[i-1]['playerLife']['hp'],'hp':s['playerLife']['hp'],'lifeSequence':s['playerLife']['lifeSequence']} for i,s in enumerate(states) if i>=start and s['playerLife']!=states[i-1]['playerLife']]
 if branch in ('travel','completed'):assert any(v['map']==25 for v in mapChanges) and mapChanges[-1]['map']==1
 if branch=='death':assert any(v['hp']==0 for v in lifeChanges) and any(v['oldHp']==0 and v['hp']==100 for v in lifeChanges)
 assert last['playerLife']['hp']>0
 results.append({'branch':branch,'auditPassed':True,'source':str(source),'run':str(target),'prefixExactJsonFiles':len(inp['safeJson']),'sourceRoots':start,'finalRoots':len(states),'newGenericEvents':changed,'mapChanges':mapChanges,'lifeChanges':lifeChanges,'hp':last['playerLife']['hp'],'xp':xp,'visitCount':1,'newVisitCount':len(visits),'newRewards':0,'guideVisit':after['guideVisits'][0],'scope':'Actual Host direct-token test from legitimate named Main role root clone, not directory/nativeUI goal-button acceptance. Immutable source/targetprefix exact and each state/map content hash checked; no runtime credential reads or copied capabilities.'})
(O/'BRANCH_AUDIT.json').write_text(json.dumps({'passed':True,'branches':results},indent=2)+'\n');print(json.dumps([{k:x[k] for k in ('branch','prefixExactJsonFiles','sourceRoots','finalRoots','newVisitCount','newRewards','xp','hp')} for x in results]))
