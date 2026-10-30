import pathlib,json,hashlib
B=pathlib.Path('recovery-2350');P=B/'client/main-world-map-npc-union-run1';R=P/'save';O=B/'store/world-map-npc-union-audit';H=lambda b:hashlib.sha256(b).hexdigest();out={};allroots={}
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

new=a[12:];assert len(new)==3
assert [v['genericRoot']['transaction']['kind'] for v in new]==['RootResume','RootResume','RootResume']
assert all(v['genericRoot']['transaction']['after']['quests']==[] for v in a if v.get('genericRoot'))
assert a[13]['genericRoot']==a[14]['genericRoot'] and a[12]['genericRoot']!=a[13]['genericRoot']
assert a[12]['position']==a[13]['position'] and a[14]['position']['revision']==a[13]['position']['revision']+1
assert a[14]['position']['mapEpoch']==a[13]['position']['mapEpoch']
x=json.loads((P/'main-result.json').read_text());assert x['passed'] and not x['requests']
before=next(e for e in x['events'] if e['kind']=='world-map-npc-before-click')
menu=next(e for e in x['events'] if e['kind']=='world-map-npc-arrived-menu')
p=menu['value']['Position'];m=menu['value']['Menu'];assert not m['ExecutionEnabled'] and m['SourceSpawnId']==13154 and menu['value']['character']==a[-1]['characterId']
assert before['value']['Position']['Revision']==a[13]['position']['revision']
assert all(a[-1]['position'][k]==p[v] for k,v in [('mapId','ClientMapId'),('mapEpoch','MapEpoch'),('revision','Revision'),('x','X'),('z','Z')])
motion=[e for e in x['events'] if e['kind']=='actual-admitted-motion'];commands={e['value']['frame']['CommandSequence'] for e in motion};assert commands=={1}
assert all(e['value']['frame']['WorldRevision']==p['Revision'] and e['value']['frame']['Owner']=={'ConnectionGeneration':4,'MapId':1,'MapEpoch':6} for e in motion)
assert motion[-1]['value']['Terminal'] and motion[-1]['at']<=menu['at']
assert motion[-1]['value']['frame']['X']==p['X'] and motion[-1]['value']['frame']['Z']==p['Z']
result={'auditPassed':True,'run':P.name,'directories':out,'unchangedSourceJsonFiles':count,'newRoots':len(new),'newRootKinds':['MapEntry','RootResume','Move'],'moveCommands':sorted(commands),'mainChecks':len(x['checks']),'mainUniqueChecks':len(set(x['checks'])),'mainResultSha256':H((P/'main-result.json').read_bytes()),'endpoint':p,'scope':'Read-only immutable chain audit: selected Career2 QingHeEr only one Move after map entry and RootResume, source46JSON byte-exact, other Career1 four roots unchanged, HP100 XP0, no quest accept/ACK/submit/reward/death. Main admitted motion only command1, exact owner epoch/revision/endpoint before readonly source NPC13154 menu. No menu token copied; no screenshot or Windows acceptance.'}
(O/'AUDIT.json').write_text(json.dumps(result,indent=2,ensure_ascii=False)+'\n');print(json.dumps({'auditPassed':True,'roots':[len(a),len(other)],'newRoots':len(new),'moveCommands':sorted(commands)}))
