from pathlib import Path
import json,hashlib
P=Path('recovery-2350/client/main-monster-active-click-current-run1');R=P/'save/aggregate';H=lambda b:hashlib.sha256(b).hexdigest();states=[];prev='0'*64;hits=[];oldmaps={}
for i,p in enumerate(sorted(R.glob('commit-*.json'))):
 raw=p.read_bytes();c=json.loads(raw);assert c['sequence']==i and c['previousCommitSha256']==prev;rawstate=(R/c['aggregateFile']).read_bytes();assert H(rawstate)==c['aggregateSha256'];s=json.loads(rawstate);assert s['storeRevision']==i
 assert s['questSnapshot']['experience']==0 and s['levelProgress']['receipts']==[]
 for mapid,h in s['mapHashes'].items():
  rawmap=(R/f'map-{h}.json').read_bytes();assert H(rawmap)==h;m=json.loads(rawmap)
  if oldmaps.get(mapid)!=h and m['kind']=='Damage':hits.append({'root':i,'mapSha256':h,'combatRevision':m['after']['revision'],'checkpoint':m['afterCheckpoint'],'entityId':m['entityId'],'damage':m['damage'],'proof':m['runtimeHit']})
 oldmaps=s['mapHashes'];states.append(s);prev=H(raw)
assert len(hits)==3 and [h['combatRevision'] for h in hits]==[1,2,3]
h=hits[2];assert h['checkpoint']=='2522a226913892aeedcd2d6cc12a4cfd0d6d15264084ff977ad3ca776f8fd0f9' and h['proof']['ownerWorldRevision']==15 and h['proof']['target']['poseRevision']==9
assert states[-1]['playerLife']['hp']==100
final=json.loads((R/('map-'+states[-1]['mapHashes']['1']+'.json')).read_text());damaged=[{'entityId':t['identity']['entityId'],'hp':t['hp']} for t in final['after']['targets'] if t['hp']<100];assert sorted(t['hp'] for t in damaged)==[50,75]
out={'passed':True,'run':str(P),'immutableRoots':len(states),'damageCommits':hits,'finalDamagedTargets':damaged,'finalPlayerHp':100,'xp':0,'scope':'Read-only immutable root/map hash chain proves three actual Damage commits, third exact reported checkpoint at actual pose9/world15. No original older failed run root-cause claim. No access token/lease/ready read.'}
Path('recovery-2350/store/active-click-current-audit/AUDIT.json').write_text(json.dumps(out,indent=2)+'\n');print(json.dumps({'passed':True,'roots':len(states),'hitRoots':[h['root'] for h in hits],'finalTargets':damaged}))
