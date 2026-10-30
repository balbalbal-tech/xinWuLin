from pathlib import Path
import json,hashlib
B=Path('recovery-2350/server/guide-goal-host');O=Path('recovery-2350/store/guide-goal-arrival-audit');H=lambda b:hashlib.sha256(b).hexdigest();input=json.loads((B/'run1-inputs.json').read_text());source=Path(input['source']);target=Path(input['target']);assert len(input['safeJson'])==548
for row in input['safeJson']:assert H((source/row['path']).read_bytes())==row['sha256']==H((target/row['path']).read_bytes())
r=target/'aggregate';marker=json.loads((r/'combat-quest.profile.json').read_text());assert marker['ordinaryCreatedName']=='QingHeEr' and marker['ordinaryCreatedCareer']==2 and marker['genericPolicyVersion']=='NEW-generic-root-guide1206-fresh-v2-20261030'
ss=[];hs=[];prev='0'*64;events=[]
for i,p in enumerate(sorted(r.glob('commit-*.json'))):
 raw=p.read_bytes();c=json.loads(raw);assert c['sequence']==i and c['previousCommitSha256']==prev
 if i==0:assert H(raw)==marker['genesisCommitSha256']
 rawstate=(r/c['aggregateFile']).read_bytes();assert H(rawstate)==c['aggregateSha256'];s=json.loads(rawstate);assert s['storeRevision']==i and s['characterId']==marker['characterId']
 for h in s['mapHashes'].values():assert H((r/f'map-{h}.json').read_bytes())==h
 g=s.get('genericRoot');old=ss[-1].get('genericRoot') if ss else None
 if g!=old:assert g['rootRevision']==i and g['beforeRootSha256']==hs[-1];events.append({'root':i,'kind':g['transaction']['kind'],'xp':g['transaction']['after']['totalEarned']})
 if i>=260:
  a=g['transaction']['after'];q=next(q for q in a['quests'] if q['questId']==1206);assert q['phase']==0 and q['progress']==0 and a['guideVisits']==[] and a['totalEarned']==270 and [(v['questId'],v['experience']) for v in a['rewards']]==[(1204,70),(1205,200)]
 ss.append(s);hs.append(H(rawstate));prev=H(raw)
a=ss[-1]['genericRoot']['transaction']['after'];assert ss[-1]['playerLife']['hp']==50 and ss[-1]['position']['mapId']==25
assert [(e['root'],e['kind']) for e in events if e['root']>=261]==[(262,'RootResume')]
result={'auditPassed':True,'hostTestPassed':False,'failure':'default_generic_store_actual_store_map_owner_retired on actual map1->25 travel','safeSourcePrefixExactJsonFiles':548,'sourceCharacter':marker['characterId'],'roots':len(ss),'newGenericEvents':[e for e in events if e['root']>=261],'finalPosition':ss[-1]['position'],'finalConnection':ss[-1]['connectionGeneration'],'finalHp':50,'xp':270,'guidePhase':'Active','guideProgress':0,'guideVisits':0,'newRewards':0,'testLogSha256':H((B/'test2.log').read_bytes()),'scope':'Independent read-only immutable prefix/hash audit of legitimate finalMain07 named character root clone. ActualHost direct-token fixture, not directory/native UI acceptance. First ordinary goal command/replacement/cancel/travel route did not credit; travel session failure retained. No successfulGuidearrival/death/staleowner coverage claimed. No token/lease/ready reads.'};(O/'HOST_RUN1_AUDIT.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps({k:result[k] for k in ('auditPassed','hostTestPassed','roots','newGenericEvents','xp','guideVisits','finalHp')}))
