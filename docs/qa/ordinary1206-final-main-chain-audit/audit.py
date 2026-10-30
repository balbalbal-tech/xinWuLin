from pathlib import Path
import json,hashlib,sys
B=Path('recovery-2350/client/ordinary1206-final-chain-run1');BASELINE=Path('recovery-2350/client/ordinary1206-chain-run1');O=Path('recovery-2350/store/ordinary1206-final-main-chain-audit');H=lambda b:hashlib.sha256(b).hexdigest();timeline=[];identity=None;previous=None
args=sys.argv[1:];outputName=args.pop(0).split('=',1)[1] if args and args[0].startswith('--output=') else 'AUDIT.json';names=args or ['01-create','02-travel'];failures=set()
for name in names:
 P=(B/name) if (B/name).is_dir() else (BASELINE/name);R=P/'save';cmd=json.loads((P.parent/(name+'-command.json')).read_text());main=json.loads((P/'main-result.json').read_text());assert main['passed']==(name not in failures);budget=json.loads((P.parent/(name+'-budget.log.result.json')).read_text());assert budget['exit']==(1 if name in failures else 0)
 if previous is None:assert '--resume-save' not in cmd
 else:
  assert Path(cmd[cmd.index('--resume-save')+1]).resolve()==(previous/'save').resolve()
  for p in (previous/'save/directory').rglob('*.json'):assert p.read_bytes()==(R/p.relative_to(previous/'save')).read_bytes()
 ds=[];prev=''
 for i,p in enumerate(sorted((R/'directory').glob('directory-*.json'))):
  raw=p.read_bytes();d=json.loads(raw);assert d['revision']==i and d['previousHash']==prev;ds.append(d);prev=H(raw)
 assert len(ds)==3 and ds[0]['entries']==[] and ds[1]['entries'][0]['stage']=='Pending' and ds[2]['entries'][0]['stage']=='Committed' and len(ds[2]['entries'])==1
 e=ds[-1]['entries'][0];assert e['name']=='QingHeEr' and e['career']==2
 if identity is None:identity=e['character']
 assert e['character']==identity;r=R/'directory/characters'/e['slot']/'aggregate';marker=json.loads((r/'combat-quest.profile.json').read_text());assert marker['characterId']==identity and marker['ordinaryCreatedCareer']==2 and marker['ordinaryCreatedName']=='QingHeEr' and marker['genericPolicyVersion']=='NEW-generic-root-guide1206-fresh-v2-20261030'
 states=[];hashes=[];prev='0'*64;events=[]
 for i,p in enumerate(sorted(r.glob('commit-*.json'))):
  raw=p.read_bytes();c=json.loads(raw);assert c['sequence']==i and c['previousCommitSha256']==prev
  if i==0:assert H(raw)==marker['genesisCommitSha256']
  rawstate=(r/c['aggregateFile']).read_bytes();assert H(rawstate)==c['aggregateSha256'];s=json.loads(rawstate);assert s['storeRevision']==i and s['characterId']==identity and s['name']=='QingHeEr' and s['schemaVersion']==12 and s['questSnapshot']['genesis']['careerEnum']==2
  for h in s['mapHashes'].values():assert H((r/f'map-{h}.json').read_bytes())==h
  g=s.get('genericRoot');old=states[-1].get('genericRoot') if states else None
  if g:
   a=g['transaction']['after'];assert a['deploymentSha256']==marker['genericDeploymentSha256'] and a['characterId']==identity
   assert len({v['questId'] for v in a['rewards']})==len(a['rewards']) and len({v['questId'] for v in a['guideVisits']})==len(a['guideVisits'])
   assert a['totalEarned']==sum(v['experience'] for v in a['rewards'])
  if g!=old:
   assert g['rootRevision']==i and g['beforeRootSha256']==hashes[-1]
   events.append({'root':i,'kind':g['transaction']['kind'],'xp':g['transaction']['after']['totalEarned']})
  states.append(s);hashes.append(H(rawstate));prev=H(raw)
 last=states[-1];generic=last['genericRoot']['transaction']['after'];assert states[0]['connectionGeneration']==0 and states[0]['storeRevision']==0 and states[0]['questSnapshot']['experience']==0
 if name in ('01-create','02-travel'):assert generic['quests']==[] and generic['totalEarned']==0 and generic['guideVisits']==[] and all(s['playerLife']['hp']==100 for s in states)
 if name=='01-create':assert len(states)==4 and last['position']['mapId']==25 and last['connectionGeneration']==1 and events==[{'root':2,'kind':'Genesis','xp':0}]
 if name=='02-travel':assert last['position']['mapId']==1
 if name=='03-talk1204':assert last['playerLife']['hp']==100 and generic['totalEarned']==70 and len(generic['rewards'])==1 and generic['rewards'][0]['questId']==1204 and generic['rewards'][0]['experience']==70 and generic['quests'][0]['phase']==2 and generic['guideVisits']==[] and [v['kind'] for v in events[-4:]]==['RootResume','Accept','Talk','Submit']
 deaths=[]
 for credit in generic['deaths']:
  ev=credit['evidence'];receipt=next(v for v in last['killQuest']['deaths'] if v['deathId']==ev['deathId']);assert ev['killerCharacterId']==identity and ev['serverSequence']==receipt['recordedAtStoreRevision']
  q=next(v for v in generic['quests'] if v['questId']==credit['questId']);assert ev['serverSequence']>q['acceptedDeathFloor'] and credit['instanceId']==q['instanceId']
  lethal=states[receipt['recordedAtStoreRevision']];m=json.loads((r/('map-'+lethal['mapHashes'][str(ev['mapId'])]+'.json')).read_text());assert m['deathId']==ev['deathId'] and m['mutationSha256']==receipt['mutationSha256'] and m['killerCharacterId']==identity and m['runtimeHit'] is not None
  target=next(v for v in m['after']['targets'] if v['identity']['entityId']==receipt['entityId']);assert target['hp']==0 and target['generation']==receipt['generation']
  deaths.append({'root':receipt['recordedAtStoreRevision'],'deathId':ev['deathId'],'entityId':receipt['entityId'],'generation':receipt['generation'],'combatRevision':receipt['combatRevision']})
 if name=='04-kill1205-first':assert len(deaths)==1 and deaths[0]['entityId']==100013186 and generic['totalEarned']==70 and last['playerLife']['hp']==50 and next(q for q in generic['quests'] if q['questId']==1205)['progress']==1 and generic['guideVisits']==[]
 lifeChanges=[{'root':i,'fromHp':states[i-1]['playerLife']['hp'],'hp':v['playerLife']['hp'],'lifeSequence':v['playerLife']['lifeSequence']} for i,v in enumerate(states) if i and (states[i-1]['playerLife']['hp']!=v['playerLife']['hp'] or states[i-1]['playerLife']['lifeSequence']!=v['playerLife']['lifeSequence'])]
 if name=='05-kill1205-remaining':
  q=next(q for q in generic['quests'] if q['questId']==1205);assert len(deaths)==3 and q['progress']==3 and q['phase']==1 and generic['totalEarned']==70 and last['playerLife']['hp']==50 and states[163]['playerLife']['hp']==0 and states[165]['playerLife']['hp']==100 and states[165]['playerLife']['lifeSequence']==2
 if name=='06-kill1205-submit':assert generic['totalEarned']==270 and [(v['questId'],v['experience']) for v in generic['rewards']]==[(1204,70),(1205,200)] and all(q['phase']==2 for q in generic['quests']) and generic['guideVisits']==[]
 pages=[];slowReading=[]
 if name=='07-guide1206-accept':
  q=next(q for q in generic['quests'] if q['questId']==1206);assert q['phase']==0 and q['progress']==0 and generic['totalEarned']==270 and generic['guideVisits']==[]
  assert len([v for v in events if v['kind']=='Accept'])==3
  pages=[e['value'] for e in main['events'] if e['kind']=='guide1206-source-page'];assert len(pages)==7
  for index,page in enumerate(pages):assert page['Index']==index and page['Count']==7 and page['GroupId']==1206100 and page['DialogueId']==1206100+index and page['Snapshot']['Phase']=='NotAccepted' and page['Snapshot']['RootExperience']==270 and page['Snapshot']['RewardReceiptId']==''
  assert 'early source page close gives no XP' in main['checks'] and 'closing displayed first page leaves no unresolved ACK' in main['checks']
  slowReading=[e['value'] for e in main['events'] if e['kind']=='guide1206-real-slow-reader'];assert [v['page'] for v in slowReading]==[0,6] and all(v['seconds']>=12 and v['Snapshot']['Phase']=='NotAccepted' and v['Snapshot']['RootExperience']==270 and v['Snapshot']['RewardReceiptId']=='' for v in slowReading)
 for visit in generic['guideVisits']:
  observation=visit['observation'];i=observation['storeRevision'];before=states[i];after=states[i+1];target=visit['target'];q=next(q for q in before['genericRoot']['transaction']['after']['quests'] if q['questId']==1206)
  assert observation['aggregateSha256']==hashes[i] and all(observation[k]==before['position'][k] for k in ('x','y','z')) and observation['world']['characterId']==identity and observation['world']['connection']==before['connectionGeneration'] and observation['world']['epoch']==before['position']['mapEpoch'] and observation['world']['poseRevision']==before['position']['revision']
  assert q['phase']==0 and q['progress']==0 and q['instanceId']==visit['instanceId'] and visit['questSourceIdentity']==q['sourceSha256'] and before['playerLife']['hp']>0
  assert target['landmarkId']==2 and target['mapId']==1 and target['mapType']==1 and target['sourceIdentity']=='c52250e0d77e64e74697ffdba4dd3cf8b9cb7d013f15931875027d0d5c158199' and sum((observation[k]-target[k])**2 for k in ('x','y','z'))<=2.25
  assert after['genericRoot']['transaction']['kind']=='GuideVisit' and after['genericRoot']['rootRevision']==i+1 and after['genericRoot']['transaction']['after']['totalEarned']==before['genericRoot']['transaction']['after']['totalEarned']==270
 if name.startswith('08-'):assert len(generic['guideVisits'])==1 and generic['totalEarned']==920 and [(v['questId'],v['experience']) for v in generic['rewards']]==[(1204,70),(1205,200),(1206,650)] and all(q['phase']==2 for q in generic['quests'])
 if name=='07-guide1206-accept-slowrepro':assert generic['totalEarned']==270 and not any(q['questId']==1206 for q in generic['quests']) and generic['guideVisits']==[]
 if name.startswith('09-'):assert generic['totalEarned']==920 and len(generic['guideVisits'])==1 and len(generic['rewards'])==3 and last['playerLife']['hp']==50
 admissionSeconds=None
 if name=='09-guide1206-reconnect':
  prior=timeline[-1];assert len(states)==prior['immutableRoots']+2 and generic['rewards']==prior['rewards'] and generic['guideVisits']==prior['guideVisits'] and all(last['position'][k]==prior['position'][k] for k in ('mapId','x','y','z'))
  assert last['position']['revision']==prior['position']['revision']+1 and last['position']['mapEpoch']==prior['position']['mapEpoch']+1 and events[-1]['kind']=='RootResume'
  completed=next(e['value'] for e in main['events'] if e['kind']=='guide1206-reconnected-completed920');assert completed['RootExperience']==920 and completed['RewardReceiptId']==next(v['receiptId'] for v in generic['rewards'] if v['questId']==1206)
  start=next(e['at'] for e in main['events'] if e['kind']=='input' and e['value']['label']=='SourceRoleEnter');end=next(e['at'] for e in main['events'] if e['kind']=='fresh-chain-selected');admissionSeconds=end-start;assert admissionSeconds<30 and main['requests']==[] and not any(e['kind']=='actual-admitted-motion' for e in main['events'])
 preserved=0 if previous is None else len(list((previous/'save/directory').rglob('*.json')))
 timeline.append({'episode':name,'binaryInputs':{k:v for k,v in json.loads((P/'replay-inputs.json').read_text()).items() if k in ('client','host')},'mainPassed':main['passed'],'mainChecks':len(main['checks']),'mainResultSha256':H((P/'main-result.json').read_bytes()),'sourcePrefixExactJsonFiles':preserved,'immutableRoots':len(states),'characterId':identity,'deploymentSha256':marker['genericDeploymentSha256'],'hp':last['playerLife']['hp'],'legacyQuestXp':last['questSnapshot']['experience'],'genericXp':generic['totalEarned'],'position':last['position'],'genericEvents':events,'quests':generic['quests'],'rewards':generic['rewards'],'guideVisits':generic['guideVisits'],'actualDeaths':deaths,'lifeChanges':lifeChanges,'sourcePages':pages,'slowReading':slowReading,'fullAdmissionSeconds':admissionSeconds})
 previous=P
out={'passed':True,'episodes':timeline,'scope':'Incremental read-only actual fresh paired Main directory chain. Creation command has no resume-save; empty directory genesis then Pending/Committed named Career2 entry, explicit five-task fresh root marker. Every episode source safeJSON prefix exact; immutable commit/state/map hash chains verified. No credential/token/lease/ready reads. Controlled pure Store tests not counted here.'};(O/outputName).write_text(json.dumps(out,indent=2,ensure_ascii=False)+'\n');print(json.dumps({'passed':True,'timeline':[(x['episode'],x['immutableRoots'],x['genericXp'],x['sourcePrefixExactJsonFiles']) for x in timeline]}))
