import json,pathlib,hashlib
p=pathlib.Path('recovery-2350/server/default-quest-integration/boundary-save5')
H=lambda b:hashlib.sha256(b).hexdigest()
m=json.loads((p/'combat-quest.profile.json').read_text());previous='0'*64; states=[];chain=[]
for i,c in enumerate(sorted(p.glob('commit-*.json'))):
 b=c.read_bytes();r=json.loads(b);assert r['sequence']==i and r['previousCommitSha256']==previous
 if i==0:assert H(b)==m['genesisCommitSha256']
 assert r['aggregateFile']=='state-'+r['aggregateSha256']+'.json'
 raw=(p/r['aggregateFile']).read_bytes();assert H(raw)==r['aggregateSha256'];s=json.loads(raw)
 assert s['schemaVersion']==12 and s['storeRevision']==i and s['characterId']==m['characterId']
 for h in s['mapHashes'].values():assert H((p/('map-'+h+'.json')).read_bytes())==h
 assert s['inventory']=={} and s['questSnapshot']['experience']==0
 g=s.get('genericRoot');old=states[-1].get('genericRoot') if states else None
 if g!=old:
  assert g['rootRevision']==i and g['beforeRootSha256']==chain[-1]['rootSha']
  keep=lambda r:{k:v for k,v in r.items() if k not in ('storeRevision','genericRoot')}
  assert keep(s)==keep(states[-1]);assert g['transaction']['after']['totalEarned']==0
 states.append(s);chain.append({'root':i,'rootSha':H(raw),'connection':s['connectionGeneration'],'map':s['position']['mapId'],'epoch':s['position']['mapEpoch'],'hp':s['playerLife']['hp'],'life':s['playerLife']['lifeSequence'],'genericRootRevision':g and g['rootRevision'],'genericKind':g and g['transaction']['kind']});previous=H(b)
assert len(states)==12
assert states[3]['position']['mapId']==25 and states[4]['position']['mapId']==1
assert states[2]['genericRoot']==states[3]['genericRoot']==states[4]['genericRoot']
assert all(states[i]['genericRoot']==states[5]['genericRoot'] for i in range(6,11))
assert all(states[i]['playerLife']['hp']==0 for i in range(6,10))
assert states[8]['connectionGeneration']==2 and states[10]['playerLife']['lifeSequence']==2
assert states[11]['genericRoot']['transaction']['kind']=='RootResume'
assert states[5]['genericRoot']['transaction']['after']['quests']==states[11]['genericRoot']['transaction']['after']['quests']
print(json.dumps({'passed':True,'scope':'PURE actual Store/coordinator permissive-navigation fixture, not TCP death. No token or lease access; outer hashes checked, inner canonical hashes not recomputed.','chain':chain},indent=2))
