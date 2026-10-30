import pathlib,json,hashlib
B=pathlib.Path('recovery-2350');P=B/'client/main-character-lobby-create2-run2';R=P/'save';O=B/'store/character-lobby-main-create2-audit';H=lambda b:hashlib.sha256(b).hexdigest();out={};allroots={}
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
a=allroots['QingHeEr'];assert len(a)==4
assert [s['connectionGeneration'] for s in a]==[0,1,1,1] and [s['position']['mapEpoch'] for s in a]==[1,2,2,2]
assert all(s['position']['mapId']==25 for s in a) and a[3]['position']!=a[2]['position']
x=json.loads((P/'main-result.json').read_text());assert x['passed'] and len(x['checks'])==31
initial=next(e['value'] for e in x['events'] if e['kind']=='lobby-initial-list');assert initial['Rows']==[] and initial['DirectoryRevision']==0
entry=next(e['value'] for e in x['events'] if e['kind']=='lobby-world-entered');final=next(e['value'] for e in x['events'] if e['kind']=='lobby-final')
assert entry['characterId']==entry['manualCharacter']==final['characterId']==a[0]['characterId']
assert entry['selected']['OpaqueId']==final['selected']['OpaqueId']==entries[0]['slot']
assert final['Position']['Revision']==a[-1]['position']['revision'] and final['Position']['X']==a[-1]['position']['x'] and final['Position']['Z']==a[-1]['position']['z']
result={'passed':True,'run':'main-character-lobby-create2-run2','checks':31,'directories':out,'scope':'Actual original role UI keyboard QingHeEr/Career2, initially empty directory, sole durable creation, opaque slot selection and same-stream authoritative map25 Join, actual Move. Four roots genesis/entry/GenericGenesis/move, HP100 XP0, actual manual/life character identity matches named Genesis. No credential/ready/lease reads, no precreated character fixture. Root audit does not replace input/render observation evidence.'}
(O/'AUDIT.json').write_text(json.dumps(result,indent=2,ensure_ascii=False)+'\n');print(json.dumps({'passed':True,'roots':len(a)}))
