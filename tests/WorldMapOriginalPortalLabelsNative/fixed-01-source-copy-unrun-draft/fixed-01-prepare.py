from pathlib import Path
import os,sys,json,hashlib,shutil,base64,zlib
here=Path(__file__).resolve().parent;repo=here.parents[1]
assert Path.cwd()==here and (here/'first-01.started').is_file() and (here/'fixed-01.started').is_file()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def unique(pairs):
 d={}
 for k,v in pairs:
  if k in d:raise ValueError('duplicate JSON key')
  d[k]=v
 return d
def bad(v):raise ValueError('nonfinite JSON constant:'+v)
def load(p,limit):
 with p.open('rb') as f:b=f.read(limit+1)
 assert 0<len(b)<=limit,str(p)
 return json.loads(b,object_pairs_hook=unique,parse_constant=bad)
for name in ['source-pins.json','fixture-pins.json','input-pins.json']:
 for p,h in load(here/name,65536).items():assert sha(Path(p))==h,p
for key in ['HOME','DOTNET_CLI_HOME','NUGET_PACKAGES','NUGET_HTTP_CACHE_PATH','NUGET_SCRATCH','NUGET_PLUGINS_CACHE_PATH','TMPDIR','TMP','TEMP','XDG_DATA_HOME','XDG_CONFIG_HOME','XDG_CACHE_HOME','XDG_RUNTIME_DIR']:
 assert Path(os.environ[key]).resolve().is_relative_to(here),key
assert all(Path(os.environ[k]).resolve()==here/'tmp' for k in ['TMPDIR','TMP','TEMP'])
assert os.environ.get('DOTNET_GENERATE_ASPNET_CERTIFICATE')=='false'
assert (here/'xdg-runtime').stat().st_mode&0o777==0o700
inventory=load(repo/'docs/world-map-ui/curated-allmaps-design-20261110/NATIVE-RESOURCE-CACHE-INVENTORY.json',65536)
if sys.argv[1]=='prepare':
 for target in ['fixture.json','compiled-source','preparation.receipt.json']:assert not(here/target).exists(),target
 for group,donor,target in [('cacheFiles','cacheDonor','local-packages'),('assetsFiles','assetsDonor','assets')]:
  for path,row in inventory[group].items():
   src=Path(inventory[donor])/path;assert src.stat().st_size==row['bytes'] and sha(src)==row['sha256'];dst=here/target/path;assert dst.is_file() and dst.stat().st_size==row['bytes'] and sha(dst)==row['sha256'],'existing first preparation copy changed'
 original=load(repo/'tests/WorldMapCuratedAllMapsNative/fixed-01-preserved/fixture.json',2*1024*1024)
 assert original['populationSha256']=='0cc8f13dd07f5bd1923fb9e1c5cc66f4f0c826708b14b8110aab26b4933f9816'
 plan=load(repo/'docs/new-world-all31-normal-input-qa-20261026/source-portal-plan-NOT-ENGINE/portal-plan.json',1088*1024)
 labels=load(repo/'tests/WorldMapPortalLabelSourceAudit/first-01-preserved/first-01.report.json',1024*1024)['rows'];assert len(labels)==3
 portals=[]
 for source in plan['sourceLinks']:
  e=source['portal']
  if e['sourceClientMapId']!=25:continue
  match=next(v for v in labels if v['spawn']==e['spawnId'])
  assert (e['prototypeId'],e['name'],e['x'],e['z'],e['teleportPointId'],source['sourceRecordSha256'])==(match['prototype'],match['currentName'],match['x'],match['z'],match['teleportPointId'],match['currentRecordShaNotRederived'])
  portals.append({'Key':e['key'],'SourceMapId':25,'SpawnId':e['spawnId'],'Name':e['name'],'X':e['x'],'Z':e['z'],'TargetMapId':e['targetClientMapId'],'Available':False,'AvailabilityKnown':False,'AvailabilityCode':'','Provenance':'retained source metadata; test availability deliberately unknown'})
 assert len(portals)==3
 config=load(repo/'config/configured-world/maps.v1.json',256*1024);selected={1,2,8,9,25,46,67,501}
 rows=original['rows'];output={'maps':[{'Id':m['clientMapId'],'Name':m['displayName']} for m in config['maps'] if m['clientMapId'] in selected],'rows':rows,'portals':portals,'originalLabels':labels,'boundary':'actual projected rows, retained source portal metadata; availability intentionally unknown fixture, not online roster'}
 blob=json.dumps(output,ensure_ascii=False).encode();assert len(blob)<2*1024*1024;(here/'fixture.json').write_bytes(blob)
 for p,h in load(here/'source-pins.json',65536).items():
  src=Path(p);dst=here/'compiled-source'/src.relative_to(repo);assert dst.is_file() and dst.stat().st_size==row['bytes'] and sha(dst)==row['sha256'],'existing first preparation copy changed';assert sha(dst)==h
 (here/'preparation.receipt.json').write_text(json.dumps({'fixtureSha256':sha(here/'fixture.json'),'rowCount':len(rows),'sourcePins':42,'allWritableDirectoriesInside':True,'cacheAndAssetsCopiedInside':True},indent=2)+'\n')
for group,target in [('cacheFiles','local-packages'),('assetsFiles','assets')]:
 for p,row in inventory[group].items():assert sha(here/target/p)==row['sha256'],p
assert sha(here/'fixture.json')==load(here/'preparation.receipt.json',65536)['fixtureSha256']
print('SOURCE_FIXTURE_CACHE_ASSET_ENV_PINS_MATCH')
