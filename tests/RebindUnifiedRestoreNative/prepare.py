import pathlib,sys,json,hashlib,shutil,os,xml.etree.ElementTree as E
root=pathlib.Path(__file__).resolve().parents[2];stage=pathlib.Path(sys.argv[1]);base=pathlib.Path(sys.argv[2])
if stage.exists():raise ValueError('fresh_stage_required')
if shutil.disk_usage(stage.parent).free<2*1024**3+256*1024**2:raise ValueError('disk_reserve')
pinned=json.loads((root/'docs/qa/task-guide-native-actions/manifest.json').read_text())
source=base/'Probe.cs'
if hashlib.sha256(source.read_bytes()).hexdigest()!=pinned['generated_probe_sha256']:raise ValueError('published_base_probe_mismatch')
assets=[]
for f in sorted((base/'assets').rglob('*')):
 if not f.is_file():continue
 if f.is_symlink():raise ValueError('asset_symlink')
 rel=f.relative_to(base);original=root/'client'/rel
 digest=hashlib.sha256(f.read_bytes()).hexdigest()
 if not original.is_file() or hashlib.sha256(original.read_bytes()).hexdigest()!=digest:raise ValueError('asset_source_mismatch:'+str(rel))
 assets.append((f,rel,digest))
if len(assets)!=135:raise ValueError('full_asset_closure_required')
stage.mkdir()
# Only exact PNG/JSON/font inputs read by the native loaders are hardlinked.
# Never link sources, Probe, save, .godot, metadata or a writable import sidecar.
for f,rel,digest in assets:
 target=stage/rel;target.parent.mkdir(parents=True,exist_ok=True)
 if f.suffix in ('.png','.json','.ttf','.otf'):os.link(f,target)
 else:shutil.copy2(f,target)
for name in ['project.godot','Probe.tscn']:shutil.copy2(base/name,stage/name)
for name in ['user-data','user-config','user-cache']:(stage/name).mkdir();(stage/name/'.gdignore').touch()
s=source.read_text()
# Reuse the real mouse helper with a Control target and exact recovery button name.
a=s.index(' async Task ClickCompletion(');b=s.index('\nasync Task Run(',a)
helper=s[a:b].replace('ClickCompletion(', 'ClickRestore(').replace('NewRebindGuideCompletionView view','Control view').replace('NewRebindCompletionConfirm','NewRebindRestoreConfirm')
helper+='\n'+helper.replace('ClickRestore(', 'ClickRestoreCancel(').replace('NewRebindRestoreConfirm','NewRebindRestoreCancel')
s=s[:b]+helper+s[b:]
needle='var restore=lifetime.PrepareRestore();var captured=selected.Current;'
assert needle in s
s=s.replace(needle,'''var restoreView=new NewRebindTaskRestoreView();AddChild(restoreView);
 var cancelRestore=lifetime.PrepareRestore();var rootBeforeRecovery=store.ReadCommittedBytes();var observationBeforeRecovery=selected.Current;
 restoreView.Bind(lifetime,cancelRestore);await ClickRestoreCancel(restoreView);
 Check("unified native recovery cancellation sends nothing",!lifetime.IsCurrent(cancelRestore)&&ReferenceEquals(selected.Current,observationBeforeRecovery)&&store.ReadCommittedBytes().SequenceEqual(rootBeforeRecovery));
 var restore=lifetime.PrepareRestore();restoreView.Bind(lifetime,restore);var captured=selected.Current;''')
needle='restore=lifetime.PrepareRestore();Check("explicit lifetime restores actual old Active root",await Round(()=>lifetime.RestoreAsync(restore,stop.Token))&&lifetime.LastRestoreOutcome==NewRebindGuideCode.Restored);'
assert needle in s
s=s.replace(needle,'''await WaitUi(()=>Desc(restoreView).OfType<Button>().Single(b=>b.Name=="NewRebindRestoreConfirm").Disabled);Check("unified movement disables stale native restore",true);restoreView.Dismiss();
 restore=lifetime.PrepareRestore();restoreView.Bind(lifetime,restore);await ClickRestore(restoreView);
 Check("native recovery cannot queue duplicate",!await lifetime.RestoreAsync(restore,stop.Token));
 Check("native recovery uses sole unified receiver",await route.ProcessNextAsync(stop.Token));await WaitUi(()=>lifetime.LastRestoreOutcome==NewRebindGuideCode.Restored);
 Check("explicit native unified recovery confirms binding only",Desc(restoreView).OfType<Label>().Single(l=>l.Name=="NewRebindRestoreStatus").Text.Contains("尚未提交任务或发放奖励"));
 restoreView.Dismiss();restoreView.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);''')
s=s.replace('ACTUAL_NATIVE_UNIFIED_COMPLETION_ACTIONS','ACTUAL_NATIVE_UNIFIED_RESTORE_AND_COMPLETION');(stage/'Probe.cs').write_text(s)
project=E.parse(base/'NativeDialogue.csproj');group=E.SubElement(project.getroot(),'ItemGroup');E.SubElement(group,'Compile',Include=str(root/'client/UI/NewRebindTaskRestoreView.cs'));project.write(stage/'NativeDialogue.csproj',encoding='unicode')
m={'base_generated_probe_sha256':pinned['generated_probe_sha256'],'generated_probe_sha256':hashlib.sha256(s.encode()).hexdigest(),'base_project_sha256':hashlib.sha256((base/'NativeDialogue.csproj').read_bytes()).hexdigest(),'assets':{str(rel):digest for f,rel,digest in assets},'source_layout':'fresh Probe/project/save/cache; hardlinked immutable asset bytes only','sources':{}}
for f in ['client/UI/NewRebindTaskRestoreView.cs','client/UI/SourceFonts.cs','client/UI/SourceUiResourceAssets.cs','client/World/AssetFile.cs','tests/RebindUnifiedRestoreNative/prepare.py']:m['sources'][f]=hashlib.sha256((root/f).read_bytes()).hexdigest()
(stage/'manifest.json').write_text(json.dumps(m,indent=2)+'\n');print('PREPARED_FRESH_UNIFIED_NATIVE_RESTORE_WITH_135_IDENTICAL_ASSETS')
