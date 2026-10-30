from pathlib import Path
import json,hashlib,sys
B=Path('recovery-2350/client/wild-ai-production-run1');O=Path('recovery-2350/store/wild-production-entry-audit');H=lambda b:hashlib.sha256(b).hexdigest();names=['01-create','02-field-travel','03-default-off','04-default-on']
for name in sys.argv[1:]:
 run=B/name;save=run/'save';main=json.loads((run/'main-result.json').read_text());observer=json.loads((run/'traffic-observer.json').read_text());assert observer['complete'];inputs=json.loads((run/'replay-inputs.json').read_text());terminal=json.loads((run/'host-terminal.json').read_text());assert inputs['productionEntry'] and not inputs['hostOnlyUsed'] and terminal['exit']==0 and terminal['saveEnvelopeUnmodifiedByDriver'];assert not (save/'host.stop').exists() and not (save/'host-terminal.json').exists();idx=int(name[:2])-1;prefix=[]
 if idx:
  source=B/names[0 if idx==1 else 1]/'save'
  for p in (source/'directory').rglob('*.json'):
   rel=p.relative_to(source);assert p.read_bytes()==(save/rel).read_bytes();prefix.append(str(rel))
 dirs=sorted((save/'directory').glob('directory-*.json'));assert len(dirs)==3;ds=[json.loads(p.read_text()) for p in dirs];assert ds[0]['entries']==[] and ds[1]['entries'][0]['stage']=='Pending' and ds[2]['entries'][0]['stage']=='Committed';e=ds[2]['entries'][0];assert e['character']=='ab02080990d6492c9f281daeace4a84f' and e['career']==2 and e['name']=='QingHeEr'
 for i in range(1,3):assert ds[i]['previousHash']==H(dirs[i-1].read_bytes())
 r=save/'directory/characters'/e['slot']/'aggregate';marker=json.loads((r/'combat-quest.profile.json').read_text());ss=[];prev='0'*64;life=[];combat=[]
 for i,p in enumerate(sorted(r.glob('commit-*.json'))):
  raw=p.read_bytes();c=json.loads(raw);assert c['sequence']==i and c['previousCommitSha256']==prev
  if i==0:assert H(raw)==marker['genesisCommitSha256']
  sb=(r/c['aggregateFile']).read_bytes();assert H(sb)==c['aggregateSha256'];s=json.loads(sb);assert s['storeRevision']==i and s['characterId']==e['character'] and s['name']==e['name'] and s['questSnapshot']['genesis']['careerEnum']==2
  assert s['questSnapshot']['experience']==0 and s['questSnapshot']['receipts']==[] and s['levelProgress']['receipts']==[] and s['killQuest']['rewardReceipt'] is None
  if s.get('genericRoot'):assert s['genericRoot']['transaction']['after']['totalEarned']==0 and not s['genericRoot']['transaction']['after']['rewards']
  for mid,h in s['mapHashes'].items():
   mb=(r/f'map-{h}.json').read_bytes();assert H(mb)==h
   if not ss or ss[-1]['mapHashes'].get(mid)!=h:
    m=json.loads(mb);row={'root':i,'map':mid,'kind':m['kind']}
    if m['kind']=='Damage':
     t=next(t for t in m['after']['targets'] if t['identity']['entityId']==m['entityId']);row.update(entity=m['entityId'],generation=t['generation'],damage=m['damage'],hp=t['hp'])
    combat.append(row)
  if ss and ss[-1]['playerLife']!=s['playerLife']:
   before=ss[-1];assert {k:v for k,v in before.items() if k not in ('storeRevision','playerLife')}=={k:v for k,v in s.items() if k not in ('storeRevision','playerLife')};life.append({'root':i,'beforeHp':before['playerLife']['hp'],'afterHp':s['playerLife']['hp'],'lifeSequence':s['playerLife']['lifeSequence'],'nonLifeFieldsPreserved':True})
  ss.append(s);prev=H(raw)
 assert ss[0]['playerLife']['hp']==100 and ss[0]['playerLife']['lifeSequence']==1
 if idx<2:assert observer['outgoingAttackFrames']==0 and not life
 result={'rootAuditPassed':True,'mainPassed':main['passed'],'episode':name,'source':str(source) if idx else 'fresh empty production ordinary directory','prefixExactJsonCount':len(prefix),'character':e['character'],'name':e['name'],'career':e['career'],'roots':len(ss),'finalMap':ss[-1]['position']['mapId'],'hp':ss[-1]['playerLife']['hp'],'xp':0,'playerLifeChanges':life,'combatTransactions':combat,'observerComplete':observer['complete'],'outgoingAttackFrames':observer['outgoingAttackFrames'],'productionInputs':inputs,'productionTerminal':terminal,'mainChecks':len(main['checks']),'mainResultSha256':H((run/'main-result.json').read_bytes()),'scope':'Actual fresh ordinary directory Main; source/prefix/commit/state/map hashes checked read-only; no secret files read.'}
 (O/(name+'-ROOT_AUDIT.json')).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result))
