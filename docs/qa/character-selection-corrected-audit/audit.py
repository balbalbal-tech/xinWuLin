import pathlib,json,hashlib
B=pathlib.Path('recovery-2350');P=B/'client/main-lobby-select-corrected-run1';R=P/'save';O=B/'store/character-selection-corrected-audit';H=lambda b:hashlib.sha256(b).hexdigest();out={};allroots={}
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
    a=g['transaction']['after'];assert a['totalEarned']==0 and a['quests']==[] and a['rewards']==[] and a['deaths']==[]
   if g!=old:
    assert g['rootRevision']==i and g['beforeRootSha256']==hashes[-1]
    assert {k:v for k,v in s.items() if k not in ('genericRoot','storeRevision')}=={k:v for k,v in ss[-1].items() if k not in ('genericRoot','storeRevision')}
    gchanges.append([i,g['transaction']['kind']])
   ss.append(s);hashes.append(H(raw));prevCommit=H(cb)
  allroots[e['name']]=ss
  rows.append({'name':e['name'],'career':e['career'],'receiptRevision':e['receiptRevision'],'gameplayRoots':len(ss),'genericEvents':gchanges,'positionRevisions':[s['position']['revision'] for s in ss],'connections':[s['connectionGeneration'] for s in ss],'hp':100,'xp':0,'finalPosition':ss[-1]['position']})
 out[root.name]={'directorySnapshots':len(states),'characters':rows}
a=allroots['QingHeEr'];other=allroots['青禾一'];assert len(a)==13 and len(other)==4
source=B/'client/main-character-lobby-integrated-run2/save';count=0
for f in (source/'directory').rglob('*.json'):
 rel=f.relative_to(source);assert f.read_bytes()==(R/rel).read_bytes();count+=1
assert len(list((R/'directory').glob('directory-*.json')))==5
otherSlot=next(e['slot'] for e in entries if e['name']=='青禾一')
assert sorted(f.name for f in (source/'directory/characters'/otherSlot/'aggregate').glob('*.json'))==sorted(f.name for f in (R/'directory/characters'/otherSlot/'aggregate').glob('*.json'))
assert [s['connectionGeneration'] for s in a[10:]]==[4,4,4]
assert [s['position']['mapEpoch'] for s in a[10:]]==[5,5,5]
assert a[10]['genericRoot']==a[9]['genericRoot']
assert a[11]['genericRoot']['transaction']['kind']=='RootResume'
assert a[12]['genericRoot']==a[11]['genericRoot']
assert all(a[9]['position'][k]==a[10]['position'][k]==a[11]['position'][k] for k in ('x','y','z'))
assert a[12]['position']!=a[11]['position']
x=json.loads((P/'main-result.json').read_text());assert x['passed'] and not x['requests']
initial=next(e['value'] for e in x['events'] if e['kind']=='lobby-initial-list');assert len(initial['Rows'])==2 and initial['DirectoryRevision']==4
entry=next(e['value'] for e in x['events'] if e['kind']=='lobby-world-entered');final=next(e['value'] for e in x['events'] if e['kind']=='lobby-final')
assert entry['characterId']==final['characterId']==a[0]['characterId']
assert entry['selected']['OpaqueId']==final['selected']['OpaqueId']==entries[0]['slot']
assert final['Position']['Revision']==a[-1]['position']['revision'] and final['Position']['X']==a[-1]['position']['x'] and final['Position']['Z']==a[-1]['position']['z']
name=next(e['value'] for e in x['events'] if e['kind']=='lobby-authenticated-name')
assert name['CharacterId']==a[0]['characterId'] and all(name[k]=='QingHeEr' for k in ('admitted','display','hero','hud','tooltip'))
relay=json.loads((P/'fault-relay-receipt.json').read_text());assert relay['dropCount']==1 and relay['connections']==2 and relay['createRequests']==0 and relay['exactRetirementProof']
assert [e['kind'] for e in relay['events']].count('select_request_forwarded')==2
assert [e['kind'] for e in relay['events']].count('select_result_dropped')==1
assert [e['kind'] for e in relay['events']].count('select_result_forwarded')==1
assert not any(e['kind'].endswith('error') for e in relay['events'])
required=['actual sent selection remains unsettled before authoritative retirement proof','recovery retains same actual Main, wire and pending-operation state','exact original selection retired only after reauthentication proof','proof retirement alone does not fabricate world entry','lobby selection and gameplay Join use same real transport']
assert all(c in x['checks'] for c in required)
result={'passed':True,'run':P.name,'checks':len(x['checks']),'unchangedSourceJsonFiles':count,'directories':out,'nameObservation':name,'relayEvidence':relay,'mainResultSha256':H((P/'main-result.json').read_bytes()),'scope':'Actual same Main, wire and pending-operation state on one real server listener. QA relay drops exactly one successful Select reply and closes only that stream. Original reconnect obtains exact old-selection/new-auth retirement proof; proof alone does not enter world. Original selector then admits real Join and preserves name/character before real Move. Source safe JSON prefix exact, no Create, other Career1 four roots untouched. Selected role ten to thirteen roots adds only entry, RootResume and Move; HP100 XP0 empty tasks/inventory, no duplicate reward. No token/lease/ready reads or publication. Headless Main evidence, not Windows or screenshot acceptance.'}
(O/'AUDIT.json').write_text(json.dumps(result,indent=2,ensure_ascii=False)+'\n');print(json.dumps({'passed':True,'roots':[len(a),len(other)],'safePrefixFiles':count}))
