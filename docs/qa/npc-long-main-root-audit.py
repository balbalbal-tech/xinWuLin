import pathlib,json,hashlib
B=pathlib.Path('recovery-2350');p=B/'client/main-npc-long-approach-run1';r=p/'save/aggregate';H=lambda b:hashlib.sha256(b).hexdigest();x=json.loads((p/'main-result.json').read_text());assert x['passed'] and len(x['checks'])==20 and not x['requests'];marker=json.loads((r/'combat-quest.profile.json').read_text());ss=[];previous='0'*64
for i,f in enumerate(sorted(r.glob('commit-*.json'))):
 raw=f.read_bytes();c=json.loads(raw);assert c['sequence']==i and c['previousCommitSha256']==previous
 if i==0:assert H(raw)==marker['genesisCommitSha256']
 ar=(r/c['aggregateFile']).read_bytes();assert H(ar)==c['aggregateSha256'];s=json.loads(ar);assert s['storeRevision']==i and s['schemaVersion']==12 and s['characterId']==marker['characterId']
 assert s['questSnapshot']['experience']==0 and s['questSnapshot']['revision']==0 and s['inventory']=={} and s['levelProgress']=={'derivedLevel':1,'receipts':[]} and s['playerLife']['hp']==100 and s['playerLife']['lifeSequence']==1
 for h in s['mapHashes'].values():assert H((r/('map-'+h+'.json')).read_bytes())==h
 if s.get('genericRoot'):
  g=s['genericRoot']['transaction'];assert g['kind']=='Genesis' and g['after']['totalEarned']==0 and g['after']['quests']==[] and g['after']['rewards']==[]
 if i>=3:assert {k:v for k,v in s.items() if k not in ('position','storeRevision')}=={k:v for k,v in ss[-1].items() if k not in ('position','storeRevision')}
 ss.append(s);previous=H(raw)
assert len(ss)==5 and [s['position']['revision'] for s in ss]==[1,2,2,3,4]
assert ss[3]['position']['x']==-44.54883575439453 and ss[3]['position']['z']==28.315141677856445
out={'passed':True,'checks':20,'roots':5,'mutations':['Genesis','entry','GenericGenesis','long native Move terminal','postclose Move'],'finalPosition':ss[-1]['position'],'hp':100,'xp':0,'scope':'Actual Main long NPC approach >128m scenario; authoritative final endpoints only commit, not each rendered segment. Both movement roots preserve every nonposition partition. No attack/task execution/reward. Source readonly menu and 151m/7corner path/render traversal evidence owned by client lane; this audit does not independently recompute navigation or camera. No token/lease reads.'}
O=B/'store/npc-long-main-audit';(O/'AUDIT.json').write_text(json.dumps(out,indent=2)+'\n');print(json.dumps(out))
