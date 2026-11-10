from pathlib import Path
import json,hashlib,base64,zlib,struct,math,collections,sys
here=Path(__file__).resolve().parent;repo=here.parents[1]
assert Path.cwd()==here and len(sys.argv)==1 and (here/'first-01.started').is_file()
def sha(b):return hashlib.sha256(b).hexdigest()
def unique(pairs):
 d={}
 for k,v in pairs:
  if k in d:raise ValueError('duplicate JSON key:'+k)
  d[k]=v
 return d
def bad(v):raise ValueError('nonfinite JSON constant:'+v)
def read(p,limit):
 with Path(p).open('rb') as f:b=f.read(limit+1)
 assert 0<len(b)<=limit,'input bytes limit:'+str(p)
 return b
def load(p,limit):return json.loads(read(p,limit),object_pairs_hook=unique,parse_constant=bad)
for manifest in ['source-pins.json','input-pins.json']:
 for p,h in load(here/manifest,65536).items():assert sha(read(p,4*1024*1024))==h,p
# Fixed compressed table only; never invoke the old selected-table parser target.
world=read(repo.parent/'feature-source-inputs-20261110/worlddb.bin',4*1024*1024)
assert len(world)==3607550 and sha(world)=='53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7'
block=world[912636:912636+2179586];del world
assert len(block)==2179586 and sha(block)=='2b8ec7a82304fbb67e681912b8dec00bd6bef89aba3498439d08dc8e7d7f94a8'
def decode(b,bits,expected_size,expected_sha):
 d=zlib.decompressobj(bits);out=d.decompress(b,16*1024*1024+1)
 assert len(out)<=16*1024*1024 and d.eof and not d.unused_data and not d.unconsumed_tail,'bounded decompression/EOF/tail'
 assert len(out)==expected_size and sha(out)==expected_sha,'decoded identity'
 return out
wrapper=load(repo/'docs/configured-world-population/retained-source-fields.gzip-base64.json',2*1024*1024)
compressed=base64.b64decode(wrapper['data'],validate=True)
assert len(compressed)==wrapper['compressedBytes']==655829 and sha(compressed)==wrapper['compressedSha256']=='1fde7c1395dda7b3c04dcbe23136c6fee7cd3ae6feb266ddd229d7f24393c214'
source=json.loads(decode(compressed,31,9546223,'c10d3a86b3e183617fe46d8a00ee95c1644c7bf4ed295aa05172fc646c838098'),object_pairs_hook=unique,parse_constant=bad);del compressed
assert source['inputSha256']=='53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7'
spawns=source['tables']['staticobject_spawn'];prototypes=source['staticPrototypes']
assert len(spawns)<100000 and len(prototypes)<20000
assert len({s['spawnId'] for s in spawns})==len(spawns)
proto={p['sobjTypeId']:p for p in prototypes};assert len(proto)==len(prototypes)
spawns=[s for s in spawns if s['map_id']==25];del source
needed={s['entry'] for s in spawns}
raw=decode(block,-15,11525512,'2ae7d9760e992e648c74c36bfca2302c826dea1e15c65e28906f3837086b7e2c');del block
class Reader:
 def __init__(self,b):self.b=b;self.pos=0
 def take(self,n):
  assert 0<=n<=len(self.b)-self.pos,'table truncated'
  b=self.b[self.pos:self.pos+n];self.pos+=n;return b
 def uint7(self):
  value=0
  for shift in range(0,35,7):
   b=self.take(1)[0];assert shift!=28 or b<=15,'uint7 overflow';value|=(b&127)<<shift
   if b<128:return value
  raise ValueError('unterminated uint7')
 def string(self):
  n=self.uint7();assert n<=1024*1024,'individual string limit'
  return self.take(n).decode('utf-8','strict') if n else None
reader=Reader(raw);count=reader.uint7();assert count==130767
seen=set();texts={}
for i in range(count):
 key=struct.unpack('<Q',reader.take(8))[0];assert key not in seen,'duplicate string key';seen.add(key)
 en=reader.string();cn=reader.string();vn=reader.string()
 if key>>32 in [11,13] and key&0xffffffff in needed:texts[key]=cn
assert reader.pos==len(raw),'unread table bytes'
del reader,raw,seen
fixture=load(repo/'tests/WorldMapCuratedAllMapsNative/fixed-01-preserved/fixture.json',2*1024*1024)
assert fixture['populationSha256']=='0cc8f13dd07f5bd1923fb9e1c5cc66f4f0c826708b14b8110aab26b4933f9816'
current=[r for r in fixture['rows'] if r['MapId']==25];assert len({r['EntityId'] for r in current})==len(current),'duplicate current entity identity'
# NPC and static object IDs can in principle collide; use the static entity identity, not only spawn.
current=[r for r in current if r['EntityId']==200000000+r['SpawnId'] and not r['SourceNpc'] and not r['Monster']]
byspawn={r['SpawnId']:r for r in current};assert len(byspawn)==len(current)
counts=collections.Counter();examples={};matches=[]
for s in spawns:
 p=proto.get(s['entry']);row=byspawn.get(s['spawnId']);reason=None
 if s['flags']['isPlaceholder']:reason='placeholder'
 elif p is None:reason='prototype_not_retained_for_current_portals'
 elif not p['sobjFlags']['isShowMinimap']:reason='not_show_minimap'
 elif not p['teleportPointID']:reason='not_original_teleport_label_branch'
 elif row is None:reason='not_current_static_projection'
 else:
  assert all(isinstance(s[k],(int,float)) and math.isfinite(s[k]) for k in ['x','z'])
  projected_name=texts.get((13<<32)+s['entry']) or p['sobjRemark'] or '[传送点名称未提供] '+str(s['entry'])
  if (row['PrototypeId'],row['X'],row['Z'],row['Name'])!=(s['entry'],s['x'],s['z'],projected_name):reason='projection_identity_mismatch'
  elif not(isinstance(row['SourceRecordSha256'],str) and len(row['SourceRecordSha256'])==64 and all(c in '0123456789abcdef' for c in row['SourceRecordSha256'])):raise ValueError('invalid current row hash format')
 if reason:
  counts[reason]+=1
  if reason not in examples:examples[reason]={'spawn':s['spawnId'],'prototype':s['entry']}
  continue
 label=texts.get((11<<32)+s['entry'])
 if not label:
  counts['original_minimap_text_empty']+=1
  if 'original_minimap_text_empty' not in examples:examples['original_minimap_text_empty']={'spawn':s['spawnId'],'prototype':s['entry'],'currentName':row['Name']}
  continue
 assert len(label.encode())<=4096,'bounded source label'
 matches.append({'map':25,'spawn':s['spawnId'],'prototype':s['entry'],'x':s['x'],'z':s['z'],'entityId':row['EntityId'],'currentName':row['Name'],'originalMapLabel':label,'sameName':label==row['Name'],'teleportPointId':p['teleportPointID'],'currentRecordShaNotRederived':row['SourceRecordSha256']})
assert len(matches)<=500,'bounded map25 rows'
report={'status':'READ_ONLY_MAP25_PORTAL_LABEL_SOURCE_AUDIT','decodedStringBytes':11525512,'stringRows':count,'sourceDecodedBytes':9546223,'eachDecodedHardCap':16777216,'defaultMap':25,'map25StaticSpawns':len(spawns),'currentStaticRows':len(current),'qualifiedNamedMatches':len(matches),'differentLabels':sum(not r['sameName'] for r in matches),'sameLabels':sum(r['sameName'] for r in matches),'rows':matches,'excluded':dict(counts),'firstExclusionExamples':examples,'boundary':'current projected five-map fixture, not live roster/permissions; sourceRecordSha preserved not independently rederived; original type11 text with no type13 fallback; no UI change or travel request; same names do not merge distinct spawns'}
b=json.dumps(report,ensure_ascii=False,indent=2).encode();assert len(b)<=1024*1024;(here/'first-01.report.json').write_bytes(b+b'\n')
for p,h in load(here/'source-pins.json',65536).items():assert sha(read(p,4*1024*1024))==h,p
print(json.dumps({k:report[k] for k in ['status','map25StaticSpawns','currentStaticRows','qualifiedNamedMatches','differentLabels','sameLabels','excluded']},ensure_ascii=False))
