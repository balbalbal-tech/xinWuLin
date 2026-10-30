from pathlib import Path
import json,hashlib,sys
O=Path('recovery-2350/store/wild-death-interaction-audit');plan=json.loads(Path('recovery-2350/store/wild-death-presentation-audit/PLAN.json').read_text());source=Path(plan['sourceSave']);H=lambda b:hashlib.sha256(b).hexdigest()
for name in sys.argv[1:]:
 run=Path('recovery-2350/client')/name;save=run/'save';m=json.loads((run/'main-result.json').read_text());t=json.loads((run/'traffic-observer.json').read_text());assert t['complete']
 for rel,h in plan['prefixSha256'].items():assert H((source/rel).read_bytes())==h==H((save/rel).read_bytes())
 r=save/'directory/characters/59a21608a93e443d84811742b33d42f7/aggregate';marker=json.loads((r/'combat-quest.profile.json').read_text());ss=[];prev='0'*64;mutations=[];hits=[];life=[];generic=[]
 for i,p in enumerate(sorted(r.glob('commit-*.json'))):
  raw=p.read_bytes();c=json.loads(raw);assert c['sequence']==i and c['previousCommitSha256']==prev
  if i==0:assert H(raw)==marker['genesisCommitSha256']
  rawstate=(r/c['aggregateFile']).read_bytes();assert H(rawstate)==c['aggregateSha256'];s=json.loads(rawstate);assert s['characterId']=='ab02080990d6492c9f281daeace4a84f' and s['storeRevision']==i and s['name']=='QingHeEr' and s['questSnapshot']['genesis']['careerEnum']==2
  assert s['questSnapshot']['experience']==0 and not s['questSnapshot']['receipts'] and not s['levelProgress']['receipts'] and s['killQuest']['rewardReceipt'] is None
  if s.get('genericRoot'):
   g=s['genericRoot']['transaction']['after'];assert g['totalEarned']==0 and not g['rewards']
   if not ss or s['genericRoot']!=ss[-1].get('genericRoot'):generic.append({'root':i,'kind':s['genericRoot']['transaction']['kind'],'xp':g['totalEarned']})
  for mid,h in s['mapHashes'].items():
   mb=(r/f'map-{h}.json').read_bytes();assert H(mb)==h
   if not ss or ss[-1]['mapHashes'].get(mid)!=h:
    mutation=json.loads(mb);row={'root':i,'kind':mutation['kind'],'map':mid,'observedAtMilliseconds':mutation['observedAtMilliseconds']}
    target=next((x for x in mutation['after']['targets'] if x['identity']['entityId']==100013634),None)
    if target:row.update(targetHp=target['hp'],generation=target['generation'],targetRevision=target['revision'],diedAtMilliseconds=target['diedAtMilliseconds'])
    if mutation['kind']=='Damage':
     assert mutation['entityId']==100013634 and mutation['damage']==25 and mutation['killerCharacterId']==(s['characterId'] if target['hp']==0 else None);hit=mutation['runtimeHit'];assert hit['target']['entityId']==100013634 and hit['target']['generation']==target['generation'];assert (hit['ownerX']-hit['target']['x'])**2+(hit['ownerZ']-hit['target']['z'])**2<=2.25;assert hit['ownerWorldRevision']==s['position']['revision'];row.update(damage=25,deathId=mutation['deathId'],killer=mutation['killerCharacterId'],runtimeHit=hit);hits.append(row)
    mutations.append(row)
  if ss and ss[-1]['playerLife']!=s['playerLife']:
   before=ss[-1];assert {k:v for k,v in before.items() if k not in ('storeRevision','playerLife')}=={k:v for k,v in s.items() if k not in ('storeRevision','playerLife')};life.append({'root':i,'oldHp':before['playerLife']['hp'],'hp':s['playerLife']['hp'],'lifeSequence':s['playerLife']['lifeSequence'],'nonLifeFieldsPreserved':True})
  ss.append(s);prev=H(raw)
 attackFrames=[e for e in t['events'] if e.get('direction')=='client-to-host' and e.get('opcode')==63028]
 assert len(attackFrames)==t['outgoingAttackFrames']==len(hits)
 for frame,hit in zip(attackFrames,hits):
  a=frame['attack'];proof=hit['runtimeHit'];assert a['entityid']==100013634 and a['generation']==hit['generation'] and a['worldrevision']==proof['ownerWorldRevision'] and a['runtimeposerevision']==proof['target']['poseRevision'] and a['targetrevision']==proof['target']['targetRevision']
 deaths=[h for h in hits if h['targetHp']==0];respawns=[x for x in mutations if x['kind']=='Respawn'];assert len(deaths)<=1
 if deaths:
  assert len(hits)==4 and [h['targetHp'] for h in hits]==[75,50,25,0] and all(h['generation']==deaths[0]['generation'] for h in hits) and deaths[0]['deathId']
  for respawn in respawns:assert respawn['observedAtMilliseconds']-deaths[0]['diedAtMilliseconds']>=30000 and respawn['generation']==deaths[0]['generation']+1 and respawn['targetHp']==100
 result={'rootAuditPassed':True,'mainPassed':m['passed'],'run':str(run),'source':str(source),'prefixExactSafeJson':26,'roots':len(ss),'playerHp':ss[-1]['playerLife']['hp'],'xp':0,'outgoingAttackFrames':t['outgoingAttackFrames'],'observerComplete':True,'hits':hits,'deaths':len(deaths),'respawns':respawns,'genericChanges':generic,'playerLifeChanges':life,'scope':'Authoritative store death/respawn root and source owner audit, not pixel/animation proof; failed Main stays failed.'};(O/(name+'-ROOT_AUDIT.json')).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps({k:v for k,v in result.items() if k!='hits'}))
