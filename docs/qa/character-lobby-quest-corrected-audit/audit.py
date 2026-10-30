import pathlib,json,hashlib
B=pathlib.Path('recovery-2350');P=B/'client/main-lobby-quest-corrected-run2';R=P/'save';O=B/'store/character-lobby-quest-corrected-audit';H=lambda b:hashlib.sha256(b).hexdigest();out={};allroots={}
for root in sorted(R.iterdir()):
 if not root.is_dir() or not list(root.glob('directory-*.json')):continue
 states=[];prev=''
 for i,f in enumerate(sorted(root.glob('directory-*.json'))):
  raw=f.read_bytes();s=json.loads(raw);assert f.name==f'directory-{i:016d}.json' and s['revision']==i and s['previousHash']==prev
  if not states:assert not s['entries']
  else:
   a=states[-1];assert all(a[k]==s[k] for k in ('directory','factory','credentialHash','durability','profile'))
   if len(s['entries'])==len(a['entries'])+1:assert s['entries'][:-1]==a['entries'] and s['entries'][-1]['stage']=='Pending'
   else:
    assert len(s['entries'])==len(a['entries']);changed=[(x,y) for x,y in zip(a['entries'],s['entries']) if x!=y];assert len(changed)==1
    x,y=changed[0];assert x['stage']=='Pending' and y['stage']=='Committed' and y['receiptRevision']==i and all(x[k]==y[k] for k in ('operation','slot','name','career','namePolicy'))
  states.append(s);prev=H(raw)
 entries=states[-1]['entries'];assert len({e['slot'] for e in entries})==len(entries)==len(list((root/'characters').iterdir()));rows=[]
 for e in entries:
  assert e['stage']=='Committed';r=root/'characters'/e['slot']/'aggregate';marker=json.loads((r/'combat-quest.profile.json').read_text());assert marker['characterId']==e['character'] and marker['ordinaryCreatedName']==e['name'] and marker['ordinaryCreatedCareer']==e['career'] and marker['ordinaryNamePolicyId']==e['namePolicy']
  wrapper=json.loads((r.parent/'all31manuallevel-world.profile.json').read_text());assert wrapper['version']==3 and wrapper['creation']=={'Career':e['career'],'Name':e['name'],'NamePolicyId':e['namePolicy']}
  ss=[];prevCommit='0'*64;gchanges=[];hashes=[]
  for i,c in enumerate(sorted(r.glob('commit-*.json'))):
   cb=c.read_bytes();v=json.loads(cb);assert v['sequence']==i and v['previousCommitSha256']==prevCommit
   if i==0:assert H(cb)==marker['genesisCommitSha256']
   raw=(r/v['aggregateFile']).read_bytes();assert H(raw)==v['aggregateSha256'];s=json.loads(raw);assert s['storeRevision']==i and s['schemaVersion']==12 and s['characterId']==e['character'] and s['name']==e['name'] and s['questSnapshot']['genesis']['name']==e['name'] and s['questSnapshot']['genesis']['careerEnum']==e['career']
   assert s['playerLife']['hp']==100 and s['playerLife']['lifeSequence']==1 and s['inventory']=={} and s['questSnapshot']['experience']==0 and s['levelProgress']=={'derivedLevel':1,'receipts':[]}
   for h in s['mapHashes'].values():assert H((r/('map-'+h+'.json')).read_bytes())==h
   g=s.get('genericRoot');old=ss[-1].get('genericRoot') if ss else None
   if g:
    a=g['transaction']['after'];assert a['totalEarned']==0 and a['rewards']==[] and a['deaths']==[]
   if g!=old:
    assert g['rootRevision']==i and g['beforeRootSha256']==hashes[-1]
    assert {k:v for k,v in s.items() if k not in ('genericRoot','storeRevision')}=={k:v for k,v in ss[-1].items() if k not in ('genericRoot','storeRevision')}
    gchanges.append([i,g['transaction']['kind']])
   ss.append(s);hashes.append(H(raw));prevCommit=H(cb)
  allroots[e['name']]=ss
  rows.append({'name':e['name'],'career':e['career'],'receiptRevision':e['receiptRevision'],'gameplayRoots':len(ss),'genericEvents':gchanges,'positionRevisions':[s['position']['revision'] for s in ss],'connections':[s['connectionGeneration'] for s in ss],'hp':100,'xp':0,'finalPosition':ss[-1]['position']})
 out[root.name]={'directorySnapshots':len(states),'characters':rows}
a=allroots['QingHeEr'];other=allroots['青禾一'];assert len(other)==4
source=B/'client/main-lobby-quest-travel-run2/save';count=0
for f in (source/'directory').rglob('*.json'):
 rel=f.relative_to(source);assert f.read_bytes()==(R/rel).read_bytes();count+=1
assert count==46 and len(list((R/'directory').glob('directory-*.json')))==5
otherSlot=next(e['slot'] for e in entries if e['name']=='青禾一')
assert sorted(f.name for f in (source/'directory/characters'/otherSlot/'aggregate').glob('*.json'))==sorted(f.name for f in (R/'directory/characters'/otherSlot/'aggregate').glob('*.json'))
changes=[]
for i,v in enumerate(a):
 g=v.get('genericRoot');before=a[i-1].get('genericRoot') if i else None
 if g!=before and i>=12:changes.append([i,g['transaction']['kind']])
assert [kind for _,kind in changes]==['RootResume','Accept']
acceptIndex=changes[-1][0]
for i,v in enumerate(a):
 g=v.get('genericRoot')
 if not g:continue
 q=g['transaction']['after']['quests']
 if i<acceptIndex:assert q==[]
 else:assert len(q)==1 and q[0]['questId']==1204 and q[0]['progress']==0 and q[0]['phase']==0 and q[0]['acceptedDeathFloor']==acceptIndex-1
assert a[acceptIndex]['genericRoot']['transaction']['after']['world']['career']==2
x=json.loads((P/'main-result.json').read_text());assert x['passed'] and not x['requests']
events=x['events']
success=next(e for e in events if e['kind']=='tracker-goto-arrived-inspected')
position=success['value']['position'];revision=position['Revision']
consumed=[e for e in events if e['kind']=='tracker-owner-observation' and e['value']['worldRevision']==revision and e['value']['pendingTalkRequestId'] is not None]
assert len(consumed)==1
opened=consumed[0];v=opened['value']
assert not v['motionActive'] and v['motionTerminal'] and v['trackerIntent'] is None and not v['npcPending']
assert v['position']==v['talkOpenedPosition']==v['coordinatorOpenedPosition']==v['talkContextPosition']==position
arrivals=[e for e in events if e['kind']=='actual-admitted-motion' and e['value']['frame']['WorldRevision']==revision and e['value']['frame']['Phase']==2 and e['at']<=opened['at']]
assert len(arrivals)==1
arrival=arrivals[0];f=arrival['value']['frame']
assert f['X']==position['X'] and f['Z']==position['Z'] and f['Owner']=={'ConnectionGeneration':4,'MapId':1,'MapEpoch':6}
active=[e for e in events if e['kind']=='tracker-owner-observation' and e['value']['worldRevision']==revision and e['value']['motionActive']]
assert active and all(e['value']['npcPending'] and e['value']['trackerIntent'] is not None and e['value']['talkOpenedPosition'] is None for e in active)
assert all(a[-1]['position'][k]==position[v] for k,v in [('mapId','ClientMapId'),('mapEpoch','MapEpoch'),('revision','Revision'),('x','X'),('z','Z')])
assert v['manualScope']['CharacterId']==a[-1]['characterId'] and v['manualScope']['WorldRevision']==revision
motionEvidence={'activeObservationsBeforeConsumption':len(active),'lastActiveAt':active[-1]['at'],'arrivalAt':arrival['at'],'consumptionAt':opened['at'],'successfulInspectAt':success['at'],'commandSequence':f['CommandSequence'],'worldRevision':revision,'owner':f['Owner'],'exactPosition':position,'mainResultSha256':H((P/'main-result.json').read_bytes())}
result={'auditPassed':True,'mainPassed':True,'checks':len(x['checks']),'run':P.name,'directories':out,'unchangedSourceJsonFiles':count,'newGenericEvents':changes,'motionEvidence':motionEvidence,'scope':'Actual directory-created named Career2 quest1204 Accept and task-tracker GoTo readonly Inspect. Exactly one Accept, no Talk ACK/Submit/reward; XP0 and HP100 throughout. Existing46 safe JSON prefix exact and other Career1 four roots unchanged. No Create occurred and directory remains unchanged. Independent actual Main observations additionally verify pending intent while Active, exact matching Arrived owner/revision/endpoint before Talk consumption, identical opened/current/coordinator positions, and successful readonly Inspect. This is not screenshot or Windows acceptance. No token/lease/ready reads or publication.'}
(O/'AUDIT.json').write_text(json.dumps(result,indent=2,ensure_ascii=False)+'\n');print(json.dumps({'auditPassed':True,'mainPassed':True,'roots':[len(a),len(other)],'newGenericEvents':changes}))
