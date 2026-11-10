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
for name in ['source-pins.json','fixture-pins.json','fixed-01-input-pins.json']:
 for p,h in load(here/name,65536).items():assert sha(Path(p))==h,p
for key in ['HOME','DOTNET_CLI_HOME','NUGET_PACKAGES','NUGET_HTTP_CACHE_PATH','NUGET_SCRATCH','NUGET_PLUGINS_CACHE_PATH','TMPDIR','TMP','TEMP','XDG_DATA_HOME','XDG_CONFIG_HOME','XDG_CACHE_HOME','XDG_RUNTIME_DIR']:
 assert Path(os.environ[key]).resolve().is_relative_to(here),key
assert all(Path(os.environ[k]).resolve()==here/'tmp' for k in ['TMPDIR','TMP','TEMP'])
assert os.environ.get('DOTNET_GENERATE_ASPNET_CERTIFICATE')=='false'
assert (here/'xdg-runtime').stat().st_mode&0o777==0o700
inventory=load(repo/'docs/world-map-ui/curated-allmaps-design-20261110/NATIVE-RESOURCE-CACHE-INVENTORY.json',65536)
for p,h in load(here/'source-pins.json',65536).items():
 assert sha(here/'compiled-source'/Path(p).relative_to(repo))==h,p
for name,row in load(here/'first-01-preserved/preserved-manifest.json',65536).items():
 assert sha(here/'first-01-preserved'/name)==row['sha256'],name
for group,target in [('cacheFiles','local-packages'),('assetsFiles','assets')]:
 for p,row in inventory[group].items():assert sha(here/target/p)==row['sha256'],p
assert sha(here/'fixture.json')==load(here/'preparation.receipt.json',65536)['fixtureSha256']
assert sha(here/'qualification.json')==load(here/'preparation.receipt.json',65536)['qualificationSha256']
print('SOURCE_FIXTURE_CACHE_ASSET_ENV_PINS_MATCH')
