import copy,importlib.util,json,os,tempfile
from pathlib import Path
from unittest.mock import patch
P=Path(__file__).resolve().parent
spec=importlib.util.spec_from_file_location('preflight',P/'check_tools.py');m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
checks=[]
with tempfile.TemporaryDirectory(prefix='gs36-preflight-contract-') as tmp:
 root=Path(tmp)
 for name in ['godot','dotnet','libbusiness_lua.so','maps_s.pak']:
  q=root/name;q.write_bytes(name.encode());q.chmod(0o700)
 api=root/'GodotSharp/Api';api.mkdir(parents=True);(api/'Test.dll').write_bytes(b'non-executable synthetic file')
 config={'godot':str(root/'godot'),'dotnet':str(root/'dotnet'),'native':str(root/'libbusiness_lua.so'),'nativeSha256':m.digest(root/'libbusiness_lua.so'),'maps':str(root/'maps_s.pak'),'environment':{'LD_LIBRARY_PATH':str(root)}}
 real=m.digest
 def mocked(p):return m.MAPS_SHA256 if p.name=='maps_s.pak' else real(p)
 with patch.object(m,'digest',mocked):
  assert m.validate(config)['passed'];checks.append('synthetic_valid_contract')
  mutations=[('missing_key',lambda c:c.pop('godot')),('unexpected_key',lambda c:c.update(password='forbidden')),('secret_environment',lambda c:c['environment'].update(API_KEY='forbidden')),('relative_executable',lambda c:c.update(dotnet='dotnet')),('invalid_hash',lambda c:c.update(nativeSha256='invalid')),('stale_native',lambda c:c.update(nativeSha256='0'*64)),('wrong_maps_pin',lambda c:c.update(mapsSha256='0'*64)),('bad_environment_type',lambda c:c.update(environment=[])),('missing_native_lookup',lambda c:c.update(environment={})),('missing_tool',lambda c:c.update(godot=str(root/'absent')))]
  for name,mutate in mutations:
   c=copy.deepcopy(config);mutate(c)
   try:m.validate(c)
   except (ValueError,TypeError):checks.append(name)
   else:raise AssertionError(name)
  with patch.dict(os.environ,{},clear=True):
   try:m.validate(config,True)
   except ValueError as e:assert str(e)=='existing_x11_display_declared';checks.append('rendered_missing_x11')
   else:raise AssertionError('display')
   c=copy.deepcopy(config);c['environment']['DISPLAY']=':synthetic'
   with patch.object(m.shutil,'which',return_value=None):
    try:m.validate(c,True)
    except ValueError as e:assert str(e)=='ffmpeg_on_path';checks.append('rendered_missing_ffmpeg')
    else:raise AssertionError('ffmpeg')
   with patch.object(m.shutil,'which',return_value='synthetic-not-executed'):
    assert m.validate(c,True)['passed'];checks.append('synthetic_render_contract')
 try:m.validate(config)
 except ValueError as e:assert str(e)=='maps_original_bytes';checks.append('wrong_actual_map_bytes')
 else:raise AssertionError('maps')
result={'passed':True,'checks':len(checks),'cases':checks,'syntheticContractTests':True,'originalMapContentMockedForPositiveCases':True,'programsLaunched':False,'networkUsed':False,'gameplayRerun':False}
print(json.dumps(result))
