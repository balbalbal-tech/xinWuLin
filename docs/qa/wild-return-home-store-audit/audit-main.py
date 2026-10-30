from pathlib import Path
import json,hashlib,math
H=lambda b:hashlib.sha256(b).hexdigest()
B=Path('recovery-2350');O=B/'store/wild-return-home-audit';run=B/'client/wild-return-home-run1';src=B/'client/wild-ai-production-run1/02-field-travel/save';save=run/'save'
prefix=[]
for p in (src/'directory').rglob('*.json'):
 rel=p.relative_to(src);assert p.read_bytes()==(save/rel).read_bytes();prefix.append({'path':str(rel),'sha256':H(p.read_bytes())})
r=next(save.rglob('combat-quest.profile.json')).parent;marker=json.loads((r/'combat-quest.profile.json').read_text());states=[];prev='0'*64;life=[];pose=[];maps=[];targetid=100013634
for i,p in enumerate(sorted(r.glob('commit-*.json'))):
 raw=p.read_bytes();c=json.loads(raw);assert c['sequence']==i and c['previousCommitSha256']==prev
 if i==0:assert H(raw)==marker['genesisCommitSha256']
 sb=(r/c['aggregateFile']).read_bytes();assert H(sb)==c['aggregateSha256'];s=json.loads(sb);assert s['storeRevision']==i and s['characterId']=='ab02080990d6492c9f281daeace4a84f'
 assert s['questSnapshot']['experience']==0 and not s['questSnapshot']['receipts'] and not s['levelProgress']['receipts'] and s['killQuest']['rewardReceipt'] is None
 for mid,h in s['mapHashes'].items():
  mb=(r/f'map-{h}.json').read_bytes();assert H(mb)==h;m=json.loads(mb)
  if not states or states[-1]['mapHashes'].get(mid)!=h:maps.append({'root':i,'map':mid,'kind':m['kind']})
  assert m['kind']!='Damage'
  if mid=='3':
   t=next(t for t in m['after']['targets'] if t['identity']['entityId']==targetid);assert t['hp']==100 and t['generation']==1;home=t['identity']
 if states:
  old=states[-1];changed=[k for k in s if k!='storeRevision' and s[k]!=old.get(k)]
  if 'playerLife' in changed:
   assert changed==['playerLife'];life.append({'root':i,'beforeHp':old['playerLife']['hp'],'afterHp':s['playerLife']['hp'],'otherFieldsPreserved':True})
  if changed==['ordinaryPoses']:
   part=s['ordinaryPoses'];op=old['ordinaryPoses'];assert part['instanceId']==op['instanceId'] and part['mapEpoch']==op['mapEpoch'] and part['poseRevision']==op['poseRevision']+1
   entries={e['entityId']:e for e in part['entries']};oldentries={e['entityId']:e for e in op['entries']};assert set(entries)|set(oldentries)<={targetid}
   n=entries.get(targetid,home);o=oldentries.get(targetid,home);step=math.hypot(n['x']-o['x'],n['z']-o['z']);assert step<=.400001
   pose.append({'root':i,'epoch':part['mapEpoch'],'generation':n.get('generation',1),'x':n['x'],'z':n['z'],'moving':n.get('moving',False),'step':step,'distanceHome':math.hypot(n['x']-home['x'],n['z']-home['z']),'nonPoseFieldsPreserved':True})
 states.append(s);prev=H(raw)
a=json.loads((run/'main-result.json').read_text());obs=json.loads((run/'traffic-observer.json').read_text());assert a['passed'] and obs['complete'] and obs['outgoingAttackFrames']==0
assert life==[{'root':life[0]['root'],'beforeHp':100,'afterHp':75,'otherFieldsPreserved':True}]
assert pose[-1]['distanceHome']<=.0001 and not pose[-1]['moving'];peak=max(range(len(pose)),key=lambda j:pose[j]['distanceHome']);returnrows=pose[peak+1:];assert returnrows and all(x['epoch']==pose[peak]['epoch'] for x in returnrows)
assert not any(m['root']>pose[peak]['root'] for m in maps)
result={'passed':True,'run':str(run),'source':str(src),'prefixExactJsonCount':len(prefix),'prefix':prefix,'roots':len(states),'playerLifeChanges':life,'mapTransactions':maps,'poseOnlyCommits':len(pose),'poseTrace':pose,'peakDistanceHome':pose[peak]['distanceHome'],'postPeakPoseCommits':len(returnrows),'noResumeOrCombatTransactionAfterPeak':True,'finalPlayerHp':states[-1]['playerLife']['hp'],'xp':0,'targetHp':100,'generation':1,'relayComplete':True,'outgoingAttackFrames':0,'mainChecks':len(a['checks']),'boundary':'Authoritative hashes and per-root semantic preservation plus bounded persisted steps; native collision admission is source/Main evidence, not reconstructed from roots. Final heading may remain return heading; home means source coordinates, not sparse override deletion.'}
(O/'MAIN_ROOT_AUDIT.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps({k:v for k,v in result.items() if k not in ('prefix','poseTrace')}))
