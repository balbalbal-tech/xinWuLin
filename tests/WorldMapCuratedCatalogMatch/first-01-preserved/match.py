from pathlib import Path
import json,hashlib,base64,zlib,collections,math,os,sys
here=Path(__file__).resolve().parent
assert Path.cwd()==here and len(sys.argv)==1 and (here/'first-01.started').is_file()
repo=here.parents[1]
def sha(b):return hashlib.sha256(b).hexdigest()
def bad_constant(value):raise ValueError("nonfinite JSON constant:"+value)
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
def load(path,limit):return json.loads(read(path,limit),object_pairs_hook=unique,parse_constant=bad_constant)
for name in ['source-pins.json','input-pins.json']:
 for path,h in load(here/name,65536).items():assert sha(read(Path(path),4*1024*1024))==h,path
wrapper=load(repo/'docs/configured-world-population/retained-source-fields.gzip-base64.json',1024*1024)
assert wrapper['kind']=='NEW-retained-population-source-fields-audit-v1' and wrapper['encoding']=='gzip-base64'
assert wrapper['inputSha256']=='53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7'
compressed=base64.b64decode(wrapper['data'],validate=True)
assert len(compressed)==wrapper['compressedBytes']==655829 and sha(compressed)==wrapper['compressedSha256']=='1fde7c1395dda7b3c04dcbe23136c6fee7cd3ae6feb266ddd229d7f24393c214'
limit=16*1024*1024;decoder=zlib.decompressobj(31);decoded=decoder.decompress(compressed,limit+1)
assert len(decoded)<=limit and decoder.eof and not decoder.unconsumed_tail and not decoder.unused_data,'actual bounded gzip EOF/tail'
assert sha(decoded)==wrapper['decodedSha256']=='c10d3a86b3e183617fe46d8a00ee95c1644c7bf4ed295aa05172fc646c838098'
actual_decoded=len(decoded);source=json.loads(decoded,object_pairs_hook=unique,parse_constant=bad_constant);del decoded,compressed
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

assert len(candidates)==758 and len(counts)==79,'previous exact source join control'
packed=load(repo/'config/new-configured-world/population.packed.v1.json',4*1024*1024)
assert packed['format']=='NEW-configured-population-packed-v1' and packed['version']==1 and packed['encoding']=='gzip-base64'
compressed=base64.b64decode(packed['data'],validate=True)
assert len(compressed)==packed['compressedBytes']==2157337 and sha(compressed)==packed['compressedSha256']=='fdf464f7cd6090c65ab00d57f88b52960982d55d1e26c87f50eec23a493c75a6'
limit_population=24*1024*1024;decoder=zlib.decompressobj(31);raw=decoder.decompress(compressed,limit_population+1)
assert len(raw)<=limit_population and len(raw)==packed['decodedBytes']==20819379 and decoder.eof and not decoder.unconsumed_tail and not decoder.unused_data,'bounded actual population gzip'
assert sha(raw)==packed['decodedSha256']=='0cc8f13dd07f5bd1923fb9e1c5cc66f4f0c826708b14b8110aab26b4933f9816'
population=json.loads(raw,object_pairs_hook=unique,parse_constant=bad_constant);del raw,compressed,source,spawns,prototypes,names,proto,text
assert population['inputSha256']==wrapper['inputSha256'] and population['profile']=='NEW-configured-per-map-population-v1'
entities=population['entities'];assert len(entities)<=50000
catalog=[e for e in entities if e['clientMapId'] in mapids]
by_key={(e['clientMapId'],e['sourceId']):e for e in catalog};assert len(by_key)==len(catalog),'actual Main catalog key uniqueness'
for e in catalog:
 assert e['sourceId']>0 and isinstance(e['name'],str) and e['name'].strip() and math.isfinite(e['x']) and math.isfinite(e['z'])
 if e['role']=='Npc':assert e['entityId']>0 and e['prototypeId']>0 and len(e['sourceRecordSha256'])==64 and all(c in '0123456789abcdefABCDEF' for c in e['sourceRecordSha256'])
matched=[];rejected=[]
for c in candidates:
 e=by_key.get((c['MapId'],c['SpawnId']));reason=None
 if e is None:reason='missing_catalog_key'
 elif e['role']!='Npc':reason='not_SourceNpc_role:'+e['role']
 elif e['prototypeId']!=c['PrototypeId']:reason='prototype_mismatch'
 elif e['name']!=c['Name']:reason='name_mismatch'
 elif e['x']!=c['X'] or e['z']!=c['Z']:reason='coordinate_mismatch'
 elif e['sourceTable']!='creature_spawn':reason='source_table_mismatch'
 if reason:rejected.append({'MapId':c['MapId'],'SpawnId':c['SpawnId'],'reason':reason})
 else:matched.append({**c,'EntityId':e['entityId'],'SourceRecordSha256':e['sourceRecordSha256'],'CurrentRole':e['role']})
assert len({(c['MapId'],c['SpawnId']) for c in matched})==len(matched)
matched_counts=collections.Counter(c['MapId'] for c in matched)
assert len([c for c in matched if c['MapId']==25])==51
report={'status':'REAL_POPULATION_EXACT_SOURCE_MATCH','sourceDecodedBytes':actual_decoded,'populationDecodedBytes':packed['decodedBytes'],'sourceCandidateCount':len(candidates),'sourceCandidateMaps':len(counts),'catalogConfiguredMaps':len(mapids),'catalogEntityRows':len(catalog),'catalogNpcRows':sum(e['role']=='Npc' for e in catalog),'matchedCount':len(matched),'matchedMapCount':len(matched_counts),'matchedPerMap':dict(sorted(matched_counts.items())),'rejected':rejected,'map25Exact51':True,'sourceSha256':wrapper['decodedSha256'],'populationSha256':packed['decodedSha256'],'boundary':'static Main projection mirrored against actual decoded catalog; full Main/Host not run. Configured-map membership is NOT default playability, runtime presence or interaction permission. Generated index contains only exact Npc-role matches; original source758 is separate.'}
def write(name,obj):
 b=json.dumps(obj,ensure_ascii=False,indent=2).encode();assert len(b)<=1024*1024,'per-file output cap';(here/name).write_bytes(b+b'\n')
write('first-01.report.json',report);write('matched-candidates.json',{'rows':matched,'sourceCandidateCount':len(candidates),'sourceWorldSha256':wrapper['inputSha256'],'currentPopulationSha256':packed['decodedSha256']})
# Isolated generated data only. It is not copied into client or enabled by this audit.
lines=['namespace Jianxia2.Client.UI;','// Isolated exact source/current-catalog matches; no gameplay authority.','internal static class WorldMapCuratedSourceIndex','{',' internal sealed record Row(uint Map,uint Spawn,uint Prototype,string Name,double X,double Z,uint Order,string SourceRecordSha256);',' internal static readonly Row[] Rows =',' [']
for c in matched:
 fields=[str(c['MapId']),str(c['SpawnId']),str(c['PrototypeId']),json.dumps(c['Name'],ensure_ascii=False),repr(c['X']),repr(c['Z']),str(c['Inorder']),json.dumps(c['SourceRecordSha256'])]
 lines.append('  new('+','.join(fields)+'),')
lines+=[' ];','}'];generated=('\n'.join(lines)+'\n').encode();assert len(generated)<=512*1024;(here/'WorldMapCuratedSourceIndex.g.cs').write_bytes(generated)
for path,h in load(here/'source-pins.json',65536).items():assert sha(read(Path(path),4*1024*1024))==h,path
print(json.dumps({k:report[k] for k in ['status','sourceCandidateCount','sourceCandidateMaps','catalogConfiguredMaps','catalogNpcRows','matchedCount','matchedMapCount','rejected','map25Exact51']},ensure_ascii=False))
