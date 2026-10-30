import pathlib,json,hashlib
B=pathlib.Path('recovery-2350');r=B/'server/normal-career1-legacy/live2';H=lambda b:hashlib.sha256(b).hexdigest();m=json.loads((r/'combat-quest.profile.json').read_text());assert m['schemaVersion']==12 and m['ordinaryCreatedCareer']==1
ss=[];hs=[];prev='0'*64;generic=[];level=[]
for i,c in enumerate(sorted(r.glob('commit-*.json'))):
 cb=c.read_bytes();cr=json.loads(cb);assert cr['sequence']==i and cr['previousCommitSha256']==prev
 if i==0:assert H(cb)==m['genesisCommitSha256']
 raw=(r/cr['aggregateFile']).read_bytes();assert H(raw)==cr['aggregateSha256'];s=json.loads(raw);assert s['storeRevision']==i and s['schemaVersion']==12 and s['characterId']==m['characterId']
 assert s['questSnapshot']['genesis']['careerEnum']==1 and s['playerLife']['hp']==100 and s['inventory']=={}
 for h in s['mapHashes'].values():assert H((r/('map-'+h+'.json')).read_bytes())==h
 g=s.get('genericRoot');old=ss[-1].get('genericRoot') if ss else None
 if g:
  a=g['transaction']['after'];assert a['totalEarned']==0 and a['deaths']==[] and a['quests']==[] and a['rewards']==[]
 if g!=old:
  assert g['rootRevision']==i and g['beforeRootSha256']==hs[-1]
  keep=lambda z:{k:v for k,v in z.items() if k not in ('storeRevision','genericRoot')};assert keep(s)==keep(ss[-1]);generic.append([i,g['transaction']['kind']])
 if ss and s['levelProgress']!=ss[-1]['levelProgress']:
  keep=lambda z:{k:v for k,v in z.items() if k not in ('storeRevision','levelProgress')};assert keep(s)==keep(ss[-1]);level.append(i)
 ss.append(s);hs.append(H(raw));prev=H(cb)
assert len(ss)==36 and generic==[[2,'Genesis'],[35,'RootResume']] and level==[33]
z=ss[-1];assert z['questSnapshot']['experience']==70 and z['questSnapshot']['revision']==3
assert z['killQuest']['count']==3 and [d['recordedAtStoreRevision'] for d in z['killQuest']['deaths']]==[14,19,24]
assert z['killQuest']['rewardReceipt']['experienceDelta']==200 and z['killQuest']['rewardReceipt']['committedAtStoreRevision']==26
assert z['guideQuest']['rewardReceipt']['experienceDelta']==650 and z['guideQuest']['rewardReceipt']['committedAtStoreRevision']==32
lp=z['levelProgress'];assert lp['derivedLevel']==2 and len(lp['receipts'])==1
lr=lp['receipts'][0];assert lr['committedAtStoreRevision']==33 and lr['cost']==10 and lr['earnedBefore']==920 and lr['spentBefore']==0 and lr['beforeAggregateSha256']==hs[32]
assert ss[34]['connectionGeneration']==2 and z['genericRoot']['transaction']['after']['world']['level']==2
p=B/'store/normal-career1-legacy/AUDIT.json';p.write_text(json.dumps({'passed':True,'scope':'PURE source-backed legacy1201/1202/NEW1203 with actual normal canonical composite Store/coordinator/ManualSession. Not GUI/TCP. No token/lease. Outer hashes verified, inner C# canonical hashes not recalculated.','roots':36,'career':1,'genericEvents':generic,'genericEarned':0,'legacyRewards':[[8,70],[26,200],[32,650]],'levelReceiptRoot':33,'earned':920,'spent':10,'available':910,'level':2,'hp':100,'finalRoot':hs[-1]},indent=2)+'\n');print('PASS36roots Career1 legacy920 generic0 manual10 coldlevel2')
