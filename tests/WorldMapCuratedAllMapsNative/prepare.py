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
 for target in ['local-packages','assets','fixture.json','compiled-source','preparation.receipt.json']:assert not(here/target).exists(),target
 for group,donor,target in [('cacheFiles','cacheDonor','local-packages'),('assetsFiles','assetsDonor','assets')]:
  for path,row in inventory[group].items():
   src=Path(inventory[donor])/path;assert src.stat().st_size==row['bytes'] and sha(src)==row['sha256'];dst=here/target/path;dst.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(src,dst)
 packed=load(repo/'config/new-configured-world/population.packed.v1.json',4*1024*1024);data=base64.b64decode(packed['data'],validate=True)
 assert len(data)==packed['compressedBytes']==2157337 and hashlib.sha256(data).hexdigest()==packed['compressedSha256']=='fdf464f7cd6090c65ab00d57f88b52960982d55d1e26c87f50eec23a493c75a6'
 dec=zlib.decompressobj(31);raw=dec.decompress(data,24*1024*1024+1)
 assert len(raw)==packed['decodedBytes']==20819379 and len(raw)<=24*1024*1024 and dec.eof and not dec.unused_data and not dec.unconsumed_tail
 assert hashlib.sha256(raw).hexdigest()==packed['decodedSha256']=='0cc8f13dd07f5bd1923fb9e1c5cc66f4f0c826708b14b8110aab26b4933f9816'
 pop=json.loads(raw,object_pairs_hook=unique,parse_constant=bad);del raw,data
 assert pop['inputSha256']=='53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7' and pop['profile']=='NEW-configured-per-map-population-v1'
 maps=load(repo/'config/configured-world/maps.v1.json',128*1024);selected={1,2,25,67,501}
 rows=[{'MapId':e['clientMapId'],'SpawnId':e['sourceId'],'Name':e['name'],'X':e['x'],'Z':e['z'],'Monster':e['role']=='Monster','SourceNpc':e['role']=='Npc','EntityId':e['entityId'],'PrototypeId':e['prototypeId'],'SourceRecordSha256':e['sourceRecordSha256']} for e in pop['entities'] if e['clientMapId'] in selected]
 output={'maps':[{'Id':m['clientMapId'],'Name':m['displayName']} for m in maps['maps'] if m['clientMapId'] in selected],'rows':rows,'populationSha256':packed['decodedSha256'],'boundary':'real fields and role from current population, five-map representative subset; no Main/Host/permission execution'}
 blob=json.dumps(output,ensure_ascii=False).encode();assert len(blob)<2*1024*1024;(here/'fixture.json').write_bytes(blob)
 for p,h in load(here/'source-pins.json',65536).items():
  src=Path(p);dst=here/'compiled-source'/src.relative_to(repo);dst.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(src,dst);assert sha(dst)==h
 (here/'preparation.receipt.json').write_text(json.dumps({'fixtureSha256':sha(here/'fixture.json'),'rowCount':len(rows),'sourcePins':41,'allWritableDirectoriesInside':True,'cacheAndAssetsCopiedInside':True},indent=2)+'\n')
for group,target in [('cacheFiles','local-packages'),('assetsFiles','assets')]:
 for p,row in inventory[group].items():assert sha(here/target/p)==row['sha256'],p
assert sha(here/'fixture.json')==load(here/'preparation.receipt.json',65536)['fixtureSha256']
print('SOURCE_FIXTURE_CACHE_ASSET_ENV_PINS_MATCH')
