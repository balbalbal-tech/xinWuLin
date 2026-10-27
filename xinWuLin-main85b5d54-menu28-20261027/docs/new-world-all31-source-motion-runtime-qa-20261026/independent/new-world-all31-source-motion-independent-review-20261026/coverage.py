import json,gzip,base64,hashlib,math
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1];QA=ROOT/'new-world-all31-source-motion-runtime-qa-20261026';RUN=QA/'runs/20261026T234636Z'
def load(p):return json.loads(p.read_text())
def ids(a):
 assert all(type(x) in (int,float) and math.isfinite(x) and x==int(x) and 0<x<=2**32-1 for x in a)
 a=[int(x) for x in a];assert len(a)==len(set(a));return sorted(a)
f=load(QA/'coverage-fixture/expected-coverage.json');expected={m['mapId']:m for m in f['maps']};reg=load(ROOT/'new-world-all31-combat-registry-20261026/config/registry.v1.json');monsters={r['entityId']:r for r in reg['monsters']}
p=load(ROOT/'new-world-all31-integrated-host-20261026/inputs/runtime/population.packed.v1.json');raw=gzip.decompress(base64.b64decode(p['data']));assert hashlib.sha256(raw).hexdigest()==p['decodedSha256'];pop={r['entityId']:r for r in json.loads(raw)['entities']}
report=load(RUN/'fresh/pointer-result.json');assert all(x['passed'] for x in report['checks']);covered=set();readonly={};samples=[]
for o in report['all31MapObservations']:
 m=expected[o['mapId']];covered.add(o['mapId']);assert o['runtimeMapId']==m['runtimeMapId']
 for a,b in [('actorEntityIds','expectedActorEntityIds'),('healthEntityIds','eligibleEntityIds'),('hpEntityIds','eligibleEntityIds'),('readonlyEntityIds','readonlyEntityIds'),('portalCarrierSpawnIds','expectedPortalCarrierSpawnIds')]:assert ids(o[a])==ids(m[b]),(o['mapId'],a)
 assert o['healthPageCount']==m['healthPageCount']
 source=[r for r in monsters.values() if r['mapId']==o['mapId']];assert ids(m['eligibleEntityIds'])==ids([r['entityId'] for r in source if r['sourceJoinCombat'] and not r['sourceUndead']])
 assert ids([x['entityId'] for x in o['readonlyObservations']])==ids(m['readonlyEntityIds'])
 for x in o['readonlyObservations']:
  eid=x['entityId'];r=monsters[eid];assert r['sourceUndead'] or not r['sourceJoinCombat'];assert x['actualName']==pop[eid]['name'] and x['sourceNumericId']==eid
  assert x['identityVisibleInTree'] and not x['hasHealthNode'] and eid not in o['hpEntityIds']
  assert x['readonlyReason']==('来源标记不死：当前NEW模式只读，不生成HP或击杀' if r['sourceUndead'] else '来源标记不参与战斗：当前NEW模式只读，不生成HP或击杀')
  readonly[eid]={'entityId':eid,'mapId':o['mapId'],'name':x['actualName'],'reason':x['readonlyReason'],'noHp':True}
 samples.append({'mapId':o['mapId'],'actors':len(o['actorEntityIds']),'hp':len(o['hpEntityIds']),'pages':o['healthPageCount']})
assert covered==set(expected) and len(readonly)==9
out={'status':'PASS','maps':len(covered),'observations':samples,'readonlySourceActors':list(readonly.values()),'limitations':['Actual actor-tree identity/name/reason and no-HP, not screenshot OCR or all labels on-screen.','All31 normal UI travel uses NEW 四海 guide. Original source portal traversal has not been exercised by this run.','Source-retained configured population is not proof of all original GS dynamic spawns.']}
(Path(__file__).parent/'coverage-results.json').write_text(json.dumps(out,ensure_ascii=False,indent=2)+'\n');print('PASS31maps9readonly')
