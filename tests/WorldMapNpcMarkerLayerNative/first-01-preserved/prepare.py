from pathlib import Path
import os,sys,json,hashlib,shutil,base64,zlib
here=Path(__file__).resolve().parent;repo=here.parents[1]
assert Path.cwd()==here and (here/'first-01.started').is_file()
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
 for target in ['local-packages','assets','fixture.json','compiled-source','preparation.receipt.json','qualification.json']:assert not(here/target).exists(),target
 for group,donor,target in [('cacheFiles','cacheDonor','local-packages'),('assetsFiles','assetsDonor','assets')]:
  for path,row in inventory[group].items():
   src=Path(inventory[donor])/path;assert src.stat().st_size==row['bytes'] and sha(src)==row['sha256'];dst=here/target/path;dst.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(src,dst)
 fixtureSource=repo/'tests/WorldMapOriginalPortalLabelsNative/fixed-01-preserved/fixture.json'
 original=load(fixtureSource,2*1024*1024);rows=original['rows']
 qualificationSource=repo/'docs/world-map-ui/npc-marker-layer-design-20261110/SOURCE-COMPARISON.json'
 qualification=load(qualificationSource,65536)
 assert qualification['sourceRows']==qualification['exactCurrentMatches']==65 and qualification['eligibleOriginalMarkers']==55
 actual=[row for row in rows if row['MapId']==25 and row['SourceNpc']]
 assert len(actual)==65 and all(not row['Monster'] for row in actual)
 bySpawn={row['SpawnId']:row for row in actual};assert len(bySpawn)==65
 for originalRow in qualification['rows']:
  row=bySpawn[originalRow['spawn']]
  assert (row['PrototypeId'],row['EntityId'],row['Name'],row['X'],row['Z'],row['SourceRecordSha256'])==(originalRow['prototype'],originalRow['entityId'],originalRow['name'],originalRow['x'],originalRow['z'],originalRow['currentRecordShaNotRederived'])
 shutil.copyfile(fixtureSource,here/'fixture.json');shutil.copyfile(qualificationSource,here/'qualification.json')
 assert sha(here/'fixture.json')==sha(fixtureSource) and sha(here/'qualification.json')==sha(qualificationSource)
 for p,h in load(here/'source-pins.json',65536).items():
  src=Path(p);dst=here/'compiled-source'/src.relative_to(repo);dst.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(src,dst);assert sha(dst)==h
 (here/'preparation.receipt.json').write_text(json.dumps({'fixtureSha256':sha(here/'fixture.json'),'qualificationSha256':sha(here/'qualification.json'),'rowCount':len(rows),'sourcePins':44,'allWritableDirectoriesInside':True,'cacheAndAssetsCopiedInside':True},indent=2)+'\n')
for group,target in [('cacheFiles','local-packages'),('assetsFiles','assets')]:
 for p,row in inventory[group].items():assert sha(here/target/p)==row['sha256'],p
assert sha(here/'fixture.json')==load(here/'preparation.receipt.json',65536)['fixtureSha256']
assert sha(here/'qualification.json')==load(here/'preparation.receipt.json',65536)['qualificationSha256']
print('SOURCE_FIXTURE_CACHE_ASSET_ENV_PINS_MATCH')
