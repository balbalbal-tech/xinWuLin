from pathlib import Path
import json,hashlib,base64,zlib,collections,math,os,sys
here=Path(__file__).resolve().parent
assert Path.cwd()==here and len(sys.argv)==1 and (here/'first-01.started').is_file()
repo=here.parents[1]
def sha(b):return hashlib.sha256(b).hexdigest()
def unique(pairs):
 d={}
 for k,v in pairs:
  if k in d:raise ValueError('duplicate JSON key:'+k)
  d[k]=v
 return d
def read(path,limit):
 with path.open('rb') as f:b=f.read(limit+1)
 assert len(b)<=limit and b,'input budget '+str(path)
 return b
def load(path,limit):return json.loads(read(path,limit),object_pairs_hook=unique)
for name in ['source-pins.json','input-pins.json']:
 for path,h in load(here/name,65536).items():assert sha(read(Path(path),2*1024*1024))==h,path
wrapper=load(repo/'docs/configured-world-population/retained-source-fields.gzip-base64.json',1024*1024)
assert wrapper['kind']=='NEW-retained-population-source-fields-audit-v1' and wrapper['encoding']=='gzip-base64'
assert wrapper['inputSha256']=='53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7'
compressed=base64.b64decode(wrapper['data'],validate=True)
assert len(compressed)==wrapper['compressedBytes']==655829 and sha(compressed)==wrapper['compressedSha256']=='1fde7c1395dda7b3c04dcbe23136c6fee7cd3ae6feb266ddd229d7f24393c214'
limit=16*1024*1024;decoder=zlib.decompressobj(31);decoded=decoder.decompress(compressed,limit+1)
assert len(decoded)<=limit and decoder.eof and not decoder.unconsumed_tail and not decoder.unused_data,'actual bounded gzip EOF/tail'
assert sha(decoded)==wrapper['decodedSha256']=='c10d3a86b3e183617fe46d8a00ee95c1644c7bf4ed295aa05172fc646c838098'
actual_decoded=len(decoded);source=json.loads(decoded,object_pairs_hook=unique);del decoded,compressed
assert source['inputSha256']==wrapper['inputSha256'] and source['sourceSchemaRevision']=='28a9d045635b830e32b03ef55364de13c1c4f6d8'
spawns=source['tables']['creature_spawn'];prototypes=source['charPrototypes'];names=source['textNames']
assert len(spawns)==29896 and len(prototypes)<=20000 and len(names)<=40000
proto={p['charTypeId']:p for p in prototypes};text={p['stringID']:p['stringCN'] for p in names};assert len(proto)==len(prototypes) and len(text)==len(names)
assert len({s['spawnId'] for s in spawns})==len(spawns)
show_source=load(repo/'tests/WorldMapCuratedNpcPure/source-mapnpcshow.json',128*1024);assert show_source['worlddbSha256']==wrapper['inputSha256']
show={p['Id']:p for p in show_source['rows']};assert len(show)==len(show_source['rows'])==754
maps=load(repo/'config/configured-world/maps.v1.json',512*1024);assert maps['worlddbSha256']==wrapper['inputSha256']
mapids={m['clientMapId'] for m in maps['maps']};assert len(mapids)==len(maps['maps'])==189
counts=collections.Counter();examples=collections.defaultdict(list);reasons=collections.Counter();negative={};candidates=[]
for s in spawns:
 p=proto.get(s['entry']);row=show.get(s['entry']);reason=None
 if s['map_id'] not in mapids:reason='map_absent_from_source_catalog'
 elif s['flags']['isPlaceholder']:reason='placeholder'
 elif p is None:reason='prototype_missing'
 elif not p['charFlags']['isShowMinimap']:reason='prototype_not_minimap'
 elif row is None:reason='no_MapNpcshow_Id'
 elif not row['show']:reason='MapNpcshow_show_false'
 if reason:
  reasons[reason]+=1
  if reason not in negative:negative[reason]={'MapId':s['map_id'],'SpawnId':s['spawnId'],'PrototypeId':s['entry']}
  continue
 name=text.get((9<<32)+row['Id']);assert isinstance(name,str) and name,'missing original character text'
 assert 0<s['map_id']<=65535 and all(isinstance(s[k],(int,float)) and math.isfinite(s[k]) for k in ['x','z'])
 candidates.append({'MapId':s['map_id'],'SpawnId':s['spawnId'],'PrototypeId':s['entry'],'Name':name,'X':s['x'],'Z':s['z'],'Inorder':row['inorder'],'IgnoredSourceMapid':row['mapid'],'SourceMapType':s['map_type']})
candidates.sort(key=lambda v:(v['MapId'],v['Inorder'],v['SpawnId']))
for c in candidates:
 counts[c['MapId']]+=1
 if len(examples[c['MapId']])<3:examples[c['MapId']].append(c)
assert len(counts)<=189 and len(candidates)<=29896
old=load(repo/'tests/WorldMapCuratedNpcPure/source-candidates.json',32*1024)['rows']
map25=[{k:v for k,v in c.items() if k!='SourceMapType'} for c in candidates if c['MapId']==25]
assert map25==old and len(map25)==51,'existing map25 exact regression'
mis_map=[c for c in candidates if c['IgnoredSourceMapid']!=c['MapId']]
ties=collections.Counter((c['MapId'],c['Inorder']) for c in candidates)
report={'status':'BOUNDED_READ_ONLY_SOURCE_JOIN','actualDecodedBytes':actual_decoded,'hardDecodedLimit':limit,'sourceWorldSha256':wrapper['inputSha256'],'decodedSha256':wrapper['decodedSha256'],'creatureRows':len(spawns),'prototypeRows':len(prototypes),'showRows':len(show),'candidateCount':len(candidates),'mapCounts':dict(sorted(counts.items())),'examplesAtMostThreePerMap':dict(sorted(examples.items())),'exclusionCounts':dict(reasons),'firstCounterexamplePerReason':negative,'differentTableMapidCount':len(mis_map),'differentTableMapidExamples':mis_map[:8],'equalOrderGroups':sum(n>1 for n in ties.values()),'map25Existing51Exact':True,'limits':'original list rule only; NEW map-id/spawn-id tie ordering; no stage/script/GS/runtime authority; map106 marker TID rule is separate from this original left list; no UI or permissions changed'}
b=json.dumps(report,ensure_ascii=False,indent=2).encode();assert len(b)<1024*1024,'bounded summary output';(here/'first-01.report.json').write_bytes(b+b'\n')
for path,h in load(here/'source-pins.json',65536).items():assert sha(read(Path(path),2*1024*1024))==h,path
print(json.dumps({k:report[k] for k in ['status','actualDecodedBytes','candidateCount','mapCounts','exclusionCounts','map25Existing51Exact']},ensure_ascii=False))
