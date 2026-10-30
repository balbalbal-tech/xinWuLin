import pathlib,json,hashlib
B=pathlib.Path('recovery-2350');P=B/'server/character-directory';R=P/'live4';O=B/'store/character-directory-audit';H=lambda b:hashlib.sha256(b).hexdigest();out={}
for d in sorted(R.iterdir()):
 if not d.is_dir() or not list(d.glob('directory-*.json')):continue
 prev='';states=[]
 for i,f in enumerate(sorted(d.glob('directory-*.json'))):
  raw=f.read_bytes();s=json.loads(raw);assert f.name==f'directory-{i:016d}.json' and s['revision']==i and s['previousHash']==prev and s['profile']=='NEW-ordinary-named-character-directory-v1'
  if i==0:assert not s['entries']
  else:
   a=states[-1];assert all(s[k]==a[k] for k in ('version','profile','durability','directory','factory','credentialHash'))
   if i==1:assert len(s['entries'])==1 and s['entries'][0]['stage']=='Pending' and s['entries'][0]['character'] is None and s['entries'][0]['receiptRevision']==0
   else:
    assert i==2 and len(s['entries'])==1;old=a['entries'][0];new=s['entries'][0];assert all(old[k]==new[k] for k in ('operation','slot','name','career','namePolicy')) and new['stage']=='Committed' and new['receiptRevision']==2
  states.append(s);prev=H(raw)
 final=states[-1];e=final['entries'][0];children=list((d/'characters').iterdir());assert len(children)==1 and children[0].name==e['slot'] and not children[0].is_symlink()
 if d.name=='partial':
  assert len(states)==2 and e['stage']=='Pending' and not (children[0]/'all31manuallevel-world.profile.json').exists()
  out[d.name]={'snapshots':2,'pendingOnly':True,'committedReceipt':False,'partialSentinelPreserved':(children[0]/'incomplete-evidence.txt').is_file()};continue
 assert len(states)==3
 child=children[0];m=json.loads((child/'aggregate/combat-quest.profile.json').read_text());assert m['ordinaryCreatedName']==e['name'] and m['ordinaryCreatedCareer']==e['career'] and m['ordinaryNamePolicyId']==e['namePolicy'] and m['characterId']==e['character'] and m['schemaVersion']==12 and m['durabilityContract']==final['durability']
 wrapper=json.loads((child/'all31manuallevel-world.profile.json').read_text());assert wrapper['version']==3 and wrapper['creation']=={'Career':e['career'],'Name':e['name'],'NamePolicyId':e['namePolicy']}
 commits=sorted((child/'aggregate').glob('commit-*.json'));assert len(commits)==1;raw=commits[0].read_bytes();c=json.loads(raw);assert H(raw)==m['genesisCommitSha256'] and c['sequence']==0 and c['previousCommitSha256']=='0'*64
 data=(child/'aggregate'/c['aggregateFile']).read_bytes();assert H(data)==c['aggregateSha256'];a=json.loads(data);assert a['characterId']==e['character'] and a['name']==e['name'] and a['questSnapshot']['genesis']['name']==e['name'] and a['questSnapshot']['genesis']['careerEnum']==e['career']
 assert a['playerLife']['hp']==100 and a['playerLife']['lifeSequence']==1 and a['inventory']=={} and a['levelProgress']=={'derivedLevel':1,'receipts':[]} and a['questSnapshot']['experience']==0 and not a.get('genericRoot')
 out[d.name]={'snapshots':3,'receiptRevision':2,'oneGameplayRoot':True,'gameplayCommits':1,'name':e['name'],'career':e['career'],'namedPolicy':e['namePolicy'],'genesisSha256':c['aggregateSha256'],'hp':100,'level':1,'xp':0,'emptyInventory':True}
for career in (1,2):
 m=json.loads((R/f'unnamed{career}/all31manuallevel-world.profile.json').read_text());assert m['version']==2 and m['creation']=={'Career':career}
log=(P/'run4.log').read_text();assert 'CHARACTER_DIRECTORY_COMPONENT 93 PASS' in log
for point in ('AfterRootBeforeReceipt','AfterReceipt','ReceiptRenameBeforeSync'):assert 'existing complete root byte exact across recovery '+point in log
result={'passed':True,'run':'live4','checks':93,'directories':out,'scope':'Independent readonly directory history hashes, exact Pending->Committed binding, named wrapper/schema12 Genesis and one actual commit per child. No credential/token/lease file read or credential-hash publication. Same existing root byte preservation during fault recovery is fixture assertion backed by actual factory Inspect; initial pre-recovery bytes are not separately preserved by this audit. Exceptions inject process-crash boundaries, not real OS kill or Windows power-loss testing. Partial sentinel is controlled incomplete input, not interrupted WorldSave execution. No RPC/default startup/multiplayer claim.'}
(O/'AUDIT.json').write_text(json.dumps(result,indent=2,ensure_ascii=False)+'\n');print(json.dumps({'passed':True,'directories':len(out),'completeRoots':sum(not x.get('pendingOnly',False) for x in out.values()),'checks':93}))
