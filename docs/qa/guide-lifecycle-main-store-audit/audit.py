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

B=Path('recovery-2350/client');O=Path('recovery-2350/store/guide-lifecycle-main-audit');results=[]
for name in sys.argv[1:]:
 P=B/name;source=B/('ordinary1206-final-chain-run1/07-guide1206-accept' if 'travel' in name else 'main-guide1206-transition-travel-run2');R=P/'save';S=source/'save';main=json.loads((P/'main-result.json').read_text());assert main['passed'];budget=json.loads((B/(name+'-budget.log.result.json')).read_text());assert budget['exit']==0
 files=list((S/'directory').rglob('*.json'))
 for p in files:assert p.read_bytes()==(R/p.relative_to(S)).read_bytes()
 directories=sorted((R/'directory').glob('directory-*.json'));assert len(directories)==3;entries=json.loads(directories[-1].read_text())['entries'];assert len(entries)==1;e=entries[0];assert e['name']=='QingHeEr' and e['career']==2
 slot=e['slot'];initial,_,_=history(S/'directory/characters'/slot/'aggregate');ss,hashes,events=history(R/'directory/characters'/slot/'aggregate');start=len(initial);before=initial[-1]['genericRoot']['transaction']['after'];final=ss[-1];after=final['genericRoot']['transaction']['after'];assert e['character']==final['characterId']
 for s in ss[start:]:
  g=s['genericRoot']['transaction']['after'];assert g['totalEarned']==270 and all(g[k]==before[k] for k in ('quests','deaths','rewards','guideVisits'))
 assert all(e['kind']=='RootResume' for e in events if e['root']>=start)
 q=next(q for q in after['quests'] if q['questId']==1206);assert q['phase']==0 and q['progress']==0 and after['guideVisits']==[]
 maps=[{'root':i,'mapId':s['position']['mapId'],'epoch':s['position']['mapEpoch'],'connection':s['connectionGeneration']} for i,s in enumerate(ss) if i>=start and s['position']['mapEpoch']!=ss[i-1]['position']['mapEpoch']]
 life=[{'root':i,'oldHp':ss[i-1]['playerLife']['hp'],'hp':s['playerLife']['hp'],'lifeSequence':s['playerLife']['lifeSequence']} for i,s in enumerate(ss) if i>=start and s['playerLife']!=ss[i-1]['playerLife']]
 damage=[];r=R/'directory/characters'/slot/'aggregate'
 for i,state in enumerate(ss):
  if i<start:continue
  for mid,h in state['mapHashes'].items():
   if ss[i-1]['mapHashes'].get(mid)==h:continue
   mutation=json.loads((r/f'map-{h}.json').read_text())
   if mutation['kind']!='Damage':continue
   proof=mutation['runtimeHit'];assert proof is not None and proof['ownerWorldRevision']==ss[i-1]['position']['revision'] and proof['ownerX']==ss[i-1]['position']['x'] and proof['ownerZ']==ss[i-1]['position']['z']
   target=next(t for t in mutation['after']['targets'] if t['identity']['entityId']==mutation['entityId']);damage.append({'root':i,'entityId':mutation['entityId'],'generation':target['generation'],'hpAfter':target['hp'],'damage':mutation['damage'],'worldRevision':proof['ownerWorldRevision']})
 if 'travel' in name:
  assert len(maps)==3 and [m['mapId'] for m in maps]==[1,25,1] and len({m['connection'] for m in maps})==1 and not life and final['playerLife']['hp']==50
  terminal=next(e['value'] for e in main['events'] if e['kind']=='active-guide-roundtrip-terminal');assert terminal['questMutationInputs']==0 and terminal['CharacterId']==final['characterId'] and terminal['Hp']==50
  assert terminal['Position']['Revision']==final['position']['revision'] and terminal['Position']['MapEpoch']==final['position']['mapEpoch'] and main['requests']==[]
 else:
  assert any(v['hp']==0 for v in life) and any(v['oldHp']==0 and v['hp']==100 for v in life) and final['playerLife']['hp']==100
  assert len(damage)==1 and damage[0]['entityId']==100013186 and damage[0]['generation']==2 and damage[0]['hpAfter']==75 and damage[0]['damage']==25 and len(main['requests'])==1
  terminal=next(e['value'] for e in main['events'] if e['kind']=='active-guide-original-revive-terminal');assert terminal['questMutationInputs']==0 and terminal['CharacterId']==final['characterId'] and terminal['Hp']==100 and terminal['LifeSequence']==final['playerLife']['lifeSequence']==3 and terminal['Position']['MapEpoch']==final['position']['mapEpoch']
  assert len(maps)==2 and len({m['connection'] for m in maps})==1
 results.append({'run':name,'auditPassed':True,'mainPassed':True,'mainChecks':len(main['checks']),'mainResultSha256':H((P/'main-result.json').read_bytes()),'source':str(source),'prefixExactJsonFiles':len(files),'productionBinaryInputs':json.loads((P/'replay-inputs.json').read_text()),'newDamage':damage,'sourceRoots':start,'finalRoots':len(ss),'newGenericEvents':[e for e in events if e['root']>=start],'mapTransitions':maps,'lifeChanges':life,'finalPosition':final['position'],'finalHp':final['playerLife']['hp'],'xp':270,'guidePhase':'Active','guideProgress':0,'guideVisits':0,'newRewardCount':0})
(O/'AUDIT.json').write_text(json.dumps({'passed':True,'runs':results,'scope':'Actual Main directory-created same character. Read-only full safeJSON prefix and commit/state/map hash audit; no access-token/lease/ready read. Active Guide stays unchanged across actual travel and/or natural death/original revive; no synthetic reward or Guide visit. Separate from future Guidegoal UI.'},indent=2)+'\n');print(json.dumps([{k:v[k] for k in ('run','prefixExactJsonFiles','sourceRoots','finalRoots','finalHp','xp')} for v in results]))
