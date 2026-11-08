import argparse,hashlib,json,pathlib,shutil
p=argparse.ArgumentParser();p.add_argument('stage',type=pathlib.Path);p.add_argument('client',type=pathlib.Path);a=p.parse_args()
root=pathlib.Path(__file__).resolve().parents[2];here=pathlib.Path(__file__).resolve().parent
if a.stage.exists():raise ValueError('fresh_stage_required')
if shutil.disk_usage(a.stage.parent).free<2*1024**3+256*1024**2:raise ValueError('disk_reserve')
a.stage.mkdir();(a.stage/'assemblies').mkdir()
for name in ['NativeBag.csproj','project.godot','Probe.cs','Probe.tscn']:shutil.copyfile(here/name,a.stage/name)
assemblies=a.client/'.godot/mono/temp/bin/Release'
for name in ['Jianxia2.Client.dll','Jianxia2.Client.pdb','Jianxia2.Shared.dll','Jianxia2.Shared.pdb','MobileAttributeProtocol.dll','MobileWorldProtocol.dll']:shutil.copyfile(assemblies/name,a.stage/'assemblies'/name)
shutil.copytree(a.client/'assets/ui/source',a.stage/'assets/ui/source',ignore=shutil.ignore_patterns('*.import'))
shutil.copytree(a.client/'assets/fonts',a.stage/'assets/fonts',ignore=shutil.ignore_patterns('*.import'))
for name in ['user-data','user-config','user-cache']:(a.stage/name).mkdir();(a.stage/name/'.gdignore').touch()
manifest={'status':'ISOLATED_NATIVE_UI_NOT_DEFAULT','assemblies':{f.name:hashlib.sha256(f.read_bytes()).hexdigest() for f in (a.stage/'assemblies').iterdir()},'sources':{str(f.relative_to(root)):hashlib.sha256(f.read_bytes()).hexdigest() for f in [root/'client/UI/NewMultiPartBagEntry.cs',root/'client/UI/NewMultiPartSourceBagView.cs',root/'client/Business/NewMultiPartBagController.cs',root/'client/Business/NewMultiPartSelectedClient.cs',root/'client/Business/NewMultiPartSelectedClient.Dispatched.cs',root/'client/Business/NewMultiPartConnectionDispatch.cs',root/'client/Networking/GameConnection.cs',root/'client/Networking/ConnectionGracefulClose.cs',root/'client/Networking/ConnectionMultiPartFence.cs',root/'client/Networking/ConnectionReceiveDispatcher.cs']},'assets':{str(f.relative_to(a.stage)):hashlib.sha256(f.read_bytes()).hexdigest() for f in (a.stage/'assets').rglob('*') if f.is_file()}}
(a.stage/'manifest.json').write_text(json.dumps(manifest,indent=2)+'\n');print(json.dumps({'stage':str(a.stage),'assets':len(manifest['assets']),'bytes':sum(f.stat().st_size for f in (a.stage/'assets').rglob('*') if f.is_file())}))
