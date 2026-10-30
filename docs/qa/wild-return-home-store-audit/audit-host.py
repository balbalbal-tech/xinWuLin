from pathlib import Path
import json,hashlib,sys,math
H=lambda b:hashlib.sha256(b).hexdigest();B=Path('recovery-2350');O=B/'store/wild-return-home-audit'
for name in sys.argv[1:]:
 r=B/'server/wild-return-home'/name/'aggregate';marker=json.loads((r/'combat-quest.profile.json').read_text());ss=[];prev='0'*64;life=[];maps=[];poses=[];homes={}
 for i,p in enumerate(sorted(r.glob('commit-*.json'))):
  raw=p.read_bytes();c=json.loads(raw);assert c['sequence']==i and c['previousCommitSha256']==prev
  if i==0:assert H(raw)==marker['genesisCommitSha256']
  sb=(r/c['aggregateFile']).read_bytes();assert H(sb)==c['aggregateSha256'];s=json.loads(sb);assert s['storeRevision']==i and s['characterId']==marker['characterId'] and s['name']=='ReturnPilot' and s['questSnapshot']['genesis']['careerEnum']==2
  assert s['questSnapshot']['experience']==0 and not s['questSnapshot']['receipts'] and not s['levelProgress']['receipts'] and s['killQuest']['rewardReceipt'] is None
  if s.get('genericRoot'):assert s['genericRoot']['transaction']['after']['totalEarned']==0 and not s['genericRoot']['transaction']['after']['rewards']
  for mid,h in s['mapHashes'].items():
   mb=(r/f'map-{h}.json').read_bytes();assert H(mb)==h;m=json.loads(mb)
   for t in m['after']['targets']:
    eid=t['identity']['entityId'];assert eid not in homes or homes[eid]==t['identity'];homes[eid]=t['identity']
   if not ss or ss[-1]['mapHashes'].get(mid)!=h:
    row={'root':i,'map':mid,'kind':m['kind']}
    if m['kind']=='Damage':
     t=next(t for t in m['after']['targets'] if t['identity']['entityId']==m['entityId']);row.update(entity=m['entityId'],generation=t['generation'],hp=t['hp'],damage=m['damage']);assert m['damage']==25 and t['hp']==75
    maps.append(row)
  if ss:
   old=ss[-1];changed=[k for k in set(s)|set(old) if k!='storeRevision' and s.get(k)!=old.get(k)]
   if 'playerLife' in changed:
    assert changed==['playerLife'];life.append({'root':i,'before':old['playerLife']['hp'],'after':s['playerLife']['hp'],'otherFieldsPreserved':True})
   if changed==['ordinaryPoses']:
    part=s['ordinaryPoses'];op=old['ordinaryPoses'];assert part['instanceId']==op['instanceId'] and part['mapEpoch']==op['mapEpoch'] and part['poseRevision']==op['poseRevision']+1
    es={e['entityId']:e for e in part['entries']};os={e['entityId']:e for e in op['entries']}
    for eid in set(es)|set(os):
     n=es.get(eid,homes[eid]);o=os.get(eid,homes[eid]);
     if n==o:continue
     step=math.hypot(n['x']-o['x'],n['z']-o['z']);assert step<=.400001
     poses.append({'root':i,'entity':eid,'epoch':part['mapEpoch'],'generation':n.get('generation',1),'x':n['x'],'z':n['z'],'moving':n.get('moving',False),'step':step,'distanceHome':math.hypot(n['x']-homes[eid]['x'],n['z']-homes[eid]['z']),'nonPoseFieldsPreserved':True})
  ss.append(s);prev=H(raw)
 result={'passed':True,'run':str(r.parent),'roots':len(ss),'freshTrustedApiRole':'ReturnPilot Career2 (not UI/Directory/Main)','hp':ss[-1]['playerLife']['hp'],'xp':0,'sourceIdentitiesUnchanged':True,'life':life,'mapTransactions':maps,'poseTrace':poses,'finalPoses':ss[-1]['ordinaryPoses'],'boundary':'Root life damage does not persist attacker ID; wire helper assertion supplies attacker attribution. Resume source-pose reset is preexisting, not completed return. No runtime pass inferred from root audit alone.'}
 (O/(name+'-ROOT_AUDIT.json')).write_text(json.dumps(result,indent=2)+'\n');print(name,len(ss),'roots',len(poses),'pose updates',life,maps)
