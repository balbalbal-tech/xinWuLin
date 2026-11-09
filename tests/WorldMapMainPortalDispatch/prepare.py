from pathlib import Path
import argparse,hashlib,json,shutil,re
root=Path(__file__).resolve().parents[2];here=Path(__file__).parent
p=argparse.ArgumentParser();p.add_argument('--stage',type=Path,required=True);a=p.parse_args();assert not a.stage.exists();assert shutil.disk_usage(a.stage.parent).free>2*1024**3+150*1024**2
# Current Main closure, then current map UI/transport dependencies.
base=Path('/workspace/scratch/82170c2f696a/map518-client-mount-admission-complete-stage-20261108')
business=root/'client/Business';files={p:p.read_text() for p in (root/'client').rglob('*.cs')};defs={};internal={}
for path,s in files.items():
 for access,name in re.findall(r'^(public|internal)\s+(?:(?:sealed|static|partial|readonly|abstract)\s+)*(?:class|record(?:\s+struct)?|struct|enum|interface)\s+(\w+)',s,re.M):
  defs.setdefault(name,set()).add(path)
  if access=='internal':internal.setdefault(name,set()).add(path)
selected=set(business.glob('New_ConfiguredWorldMain*.cs'))|{business/'New_ConfiguredWorldClientInputs.cs',business/'New_ConfiguredWorldLaunchOptions.cs'}
for name in ['ActorView','GameConnection','NewConfiguredWorldPresentation','MapLoader','SourcePrefabView','SourceModelLoader','NewAll31ClientMapRegistry','NewSourceTaskFormResourceException','NewConfiguredPresentationPolicy','NewAll31CombatClientState','All31MotionState','NewConfiguredPortalCarrier','ConnectionReceiveDispatcher','ZhanmoSourceAnimation','ZhanmoSourceData','LuohanSourceAnimation','LuohanSourceData','JiayeSourceAnimation','JiayeSourceData','WeituoSourceAnimation','WeituoSourceData','FuhuSourceAnimation','FuhuSourceData','WenshuSourceAnimation','WenshuSourceData','BladeBasicPresentationProfile','DamoPresentationProfile','IndraPresentationProfile','JingangPresentationProfile','JinzhongPresentationProfile','LieyangPresentationProfile','MeihuaPresentationProfile','QilinPresentationProfile','ShidurenPresentationProfile','ShixuePresentationProfile','SourceSingleBodyVariant','SourceSinglePresentationProfile','StaffBasicPresentationProfile','TayingPresentationProfile','UnitySourceCurve','WubuPresentationProfile','WuchangPresentationProfile','WuxiangPresentationProfile','WuyingPresentationProfile','YanguPresentationProfile','YulongPresentationProfile','NewAll31DeathInteractionGate','UnarmedSourceData','YangyanPresentationProfile']:
 if name not in defs:raise ValueError('missing_source_type '+name)
 selected|=defs[name]
while True:
 previous=set(selected);tokens=set(re.findall(r'\b\w+\b','\n'.join(re.sub(r'^\s*//.*$', '',files[p],flags=re.M) for p in selected)))
 for name in tokens&internal.keys():selected|=internal[name]
 if selected==previous:break
assert len(selected)>=253
selected|={root/'shared/New_ConfiguredMapSourceContracts.cs',root/'shared/New_ConfiguredWorldIdentityGate.cs'}

main_selected=set(selected)
ui=root/'client/UI';selected=set(ui.glob('ConfiguredWorldMapView*.cs'))|{ui/name for name in ['WorldMapCatalog.cs','WorldMapEntitySearch.cs','WorldMapLocalZoom.cs','WorldMapRouteButton.cs','OriginalWorldMapLocalMap.cs','OriginalWorldMapRegions.cs','Ui.cs','SourceFonts.cs','SourceIcons.cs']}|set(ui.glob('SourcePrefabView*.cs'))|{root/'client/Business/ConfiguredWorld/NewConfiguredPortalFeedback.cs'}
selected|=main_selected
selected.add(root/"client/Business/New_WorldMapNpcAdmission.cs")
selected|=set((root/'client/Business').glob('New_ConfiguredWorldMain*.cs'))
selected|={f for f in (root/'client/Networking').glob('*.cs') if 'partial class GameConnection' in f.read_text()}
files={f:f.read_text() for f in (root/'client').rglob('*.cs')};internal={}
for path,text in files.items():
 for name in re.findall(r'^internal\s+(?:(?:sealed|static|partial|readonly|abstract)\s+)*(?:class|record(?:\s+struct)?|struct|enum|interface)\s+(\w+)',text,re.M):internal.setdefault(name,set()).add(path)
while True:
 before=set(selected);tokens=set(re.findall(r'\b\w+\b','\n'.join(re.sub(r'^\s*//.*$', '',f.read_text(),flags=re.M) for f in selected)))
 for name in tokens&internal.keys():selected|=internal[name]
 if before==selected:break
assert any(f.name=='New_ConfiguredWorldMain.cs' for f in selected)
a.stage.mkdir();current={}
for src in sorted(selected):
 rel=str(src.relative_to(root));target=a.stage/'source'/rel;target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(src,target);current[rel]=hashlib.sha256(src.read_bytes()).hexdigest()
for name,digest in {'Jianxia2.Client.dll':'09980b2db14ba79fce3ed092ca97ba3c30e2eaf62d7e540ddd03bca26ebde672','Jianxia2.Shared.dll':'65af5e86020539edbcb38303509a1382b574ff02ff8ed897f649999b24ed6b4d'}.items():assert hashlib.sha256((base/'assemblies'/name).read_bytes()).hexdigest()==digest,name
shutil.copytree(base/'assemblies',a.stage/'assemblies')
for name in ['Map518ClientMountAdmission.csproj','Probe.tscn','project.godot']:shutil.copyfile(base/name,a.stage/name)
shutil.copyfile(here/'Probe.cs',a.stage/'Probe.cs')
assets=Path('/workspace/scratch/82170c2f696a/map-zoom-center-20261108/client/assets');out=a.stage/'assets';out.mkdir()
(out/'fonts').mkdir();shutil.copyfile(assets/'fonts/simhei.ttf',out/'fonts/simhei.ttf')
(out/'ui/source').mkdir(parents=True);shutil.copyfile(assets/'ui/source_icons.png',out/'ui/source_icons.png')
for name in ['UI_Icon_0329f7e3ca.png']:
 shutil.copyfile(assets/'ui/source'/name,out/'ui/source'/name)
shutil.copytree(assets/'ui/source/worldmap',out/'ui/source/worldmap',ignore=shutil.ignore_patterns('*.import'))
for name in ['user-data','user-config','user-cache']:(a.stage/name).mkdir();(a.stage/name/'.gdignore').touch()
receipt={'currentSources':current,'currentMainIncluded':True,'assetChecksums':{str(f.relative_to(out)):hashlib.sha256(f.read_bytes()).hexdigest() for f in out.rglob('*') if f.is_file()},'mainPortalMethodsInvoked':True,'map518Opened':False}
shutil.copyfile(root/'config/configured-world/maps.v1.json',a.stage/'maps.json')
(a.stage/'receipt.json').write_text(json.dumps(receipt,indent=2)+'\n');print(json.dumps({'currentSourceFiles':len(current),'mainIncluded':True}))
