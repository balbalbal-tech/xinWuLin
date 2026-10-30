import pathlib,json,hashlib
b=pathlib.Path('recovery-2350');r=b/'server/normal-kill-integration/deferred-live1';H=lambda x:hashlib.sha256(x).hexdigest();m=json.loads((r/'combat-quest.profile.json').read_text());ss=[];hs=[];previous='0'*64;events=[]
for i,c in enumerate(sorted(r.glob('commit-*.json'))):
 raw=c.read_bytes();cr=json.loads(raw);assert cr['sequence']==i and cr['previousCommitSha256']==previous
 if i==0:assert H(raw)==m['genesisCommitSha256']
 state=(r/cr['aggregateFile']).read_bytes();assert H(state)==cr['aggregateSha256'];s=json.loads(state);assert s['storeRevision']==i and s['schemaVersion']==12 and s['characterId']==m['characterId']
 for h in s['mapHashes'].values():assert H((r/('map-'+h+'.json')).read_bytes())==h
 if i>0:assert s['connectionGeneration']==1
 g=s.get('genericRoot');old=ss[-1].get('genericRoot') if ss else None
 if g!=old:
  assert g['rootRevision']==i and g['beforeRootSha256']==hs[-1]
  keep=lambda z:{k:v for k,v in z.items() if k not in ('storeRevision','genericRoot')};assert keep(s)==keep(ss[-1]);events.append([i,g['transaction']['kind']])
 ss.append(s);hs.append(H(state));previous=H(raw)
assert len(ss)==21 and events==[[2,'Genesis'],[4,'Accept'],[6,'Talk'],[8,'Submit'],[10,'Accept'],[20,'RootDeath']]
assert ss[17]['playerLife']['hp']==ss[18]['playerLife']['hp']==0 and ss[19]['playerLife']['lifeSequence']==2 and ss[19]['playerLife']['hp']==100
assert ss[18]['position']['mapEpoch']==3 and ss[17]['position']['mapEpoch']==2
assert all(ss[i]['genericRoot']==ss[10]['genericRoot'] for i in range(11,20))
g=ss[-1]['genericRoot']['transaction']['after'];assert g['totalEarned']==70 and len(g['deaths'])==1
q=next(q for q in g['quests'] if q['questId']==1205);assert q['progress']==1 and q['acceptedDeathFloor']==9
e=g['deaths'][0]['evidence'];assert e['serverSequence']==16 and e['serverSequence']>q['acceptedDeathFloor'] and e['epoch']==2 and g['world']['epoch']==3
assert ss[16]['killQuest']['deaths'][-1]['deathId']==e['deathId']
p=b/'store/normal-generic-kill/DEFERRED_ROOT_AUDIT.json';p.write_text(json.dumps({'passed':True,'scope':'PURE actual Store/coordinator same-connection delayed RootDeath. Direct StoreDamage100/fake clock/permissive geometry; NOT natural TCP combat. No token/lease.','roots':21,'events':events,'deathRoot':16,'ownerDeadRoot':17,'deadEntryRoot':18,'reviveRoot':19,'creditRoot':20,'connection':1,'oldDeathEpoch':2,'creditEpoch':3,'progress':1,'xp':70,'finalRoot':hs[-1]},indent=2)+'\n');print('PASS21roots sameconn delayed credit after actual revive')
