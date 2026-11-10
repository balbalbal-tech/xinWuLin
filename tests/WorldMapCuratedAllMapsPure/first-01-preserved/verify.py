from pathlib import Path
import hashlib,json,sys,os
here=Path(__file__).resolve().parent
assert Path.cwd()==here and (here/'first-01.started').is_file()
for key in ['TMPDIR','HOME','DOTNET_CLI_HOME','NUGET_PACKAGES','NUGET_HTTP_CACHE_PATH','NUGET_SCRATCH','NUGET_PLUGINS_CACHE_PATH','XDG_DATA_HOME','XDG_CONFIG_HOME','XDG_CACHE_HOME']:
 assert Path(os.environ[key]).resolve().is_relative_to(here),key
assert os.environ.get('DOTNET_GENERATE_ASPNET_CERTIFICATE')=='false'
for name in ['source-pins.json','fixture-pins.json','input-pins.json']:
 for p,h in json.loads((here/name).read_text()).items():assert hashlib.sha256(Path(p).read_bytes()).hexdigest()==h,p
print('PRODUCTION_FIXTURE_INPUT_PINS_MATCH')
