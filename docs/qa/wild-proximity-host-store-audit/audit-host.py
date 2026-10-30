from pathlib import Path
import json,hashlib,sys
H=lambda b:hashlib.sha256(b).hexdigest()
for name in sys.argv[1:]:
 base=Path('recovery-2350/server/wild-proximity-pilot')/name;r=base/'aggregate';marker=json.loads((r/'combat-quest.profile.json').read_text());prev='0'*64;states=[];maps=[];life=[]
 for i,p in enumerate(sorted(r.glob('commit-*.json'))):
  raw=p.read_bytes();c=json.loads(raw);assert c['sequence']==i and c['previousCommitSha256']==prev
  if i==0:assert H(raw)==marker['genesisCommitSha256']
  rawstate=(r/c['aggregateFile']).read_bytes();assert H(rawstate)==c['aggregateSha256'];s=json.loads(rawstate);assert s['storeRevision']==i and s['characterId']==marker['characterId'] and s['name']=='AiPilot' and s['questSnapshot']['genesis']['careerEnum']==2
  assert s['questSnapshot']['experience']==0 and s['questSnapshot']['receipts']==[] and s['levelProgress']['receipts']==[] and s['killQuest']['rewardReceipt'] is None
  if s.get('genericRoot'):assert s['genericRoot']['transaction']['after']['totalEarned']==0 and not s['genericRoot']['transaction']['after']['rewards']
  for mid,h in s['mapHashes'].items():
   b=(r/f'map-{h}.json').read_bytes();assert H(b)==h
   if not states or states[-1]['mapHashes'].get(mid)!=h:
    m=json.loads(b);row={'root':i,'kind':m['kind']}
    if m['kind']=='Damage':
     t=next(t for t in m['after']['targets'] if t['identity']['entityId']==m['entityId']);row.update(entity=m['entityId'],damage=m['damage'],targetHp=t['hp'],generation=t['generation'])
    maps.append(row)
  if states and s['playerLife']!=states[-1]['playerLife']:
   before=states[-1];a={k:v for k,v in s.items() if k not in ('storeRevision','playerLife')};b={k:v for k,v in before.items() if k not in ('storeRevision','playerLife')};assert a==b
   life.append({'root':i,'beforeHp':before['playerLife']['hp'],'afterHp':s['playerLife']['hp'],'lifeSequence':s['playerLife']['lifeSequence'],'nonLifeFieldsPreserved':True})
  states.append(s);prev=H(raw)
 assert states[0]['playerLife']['hp']==100 and states[0]['playerLife']['lifeSequence']==1
 result={'rootAuditPassed':True,'run':str(base),'freshName':'AiPilot','career':2,'character':states[-1]['characterId'],'roots':len(states),'finalHp':states[-1]['playerLife']['hp'],'xp':0,'mapTransactions':maps,'playerLifeChanges':life,'scope':'Fresh legitimate Host WorldSave created by test helper, not directory/Main; read-only authoritative commit/state/map chain. Test outcome tracked separately, no runtime PASS inferred.'}
 out=Path('recovery-2350/store/wild-proximity-audit')/(name+'-ROOT_AUDIT.json');out.write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result))
