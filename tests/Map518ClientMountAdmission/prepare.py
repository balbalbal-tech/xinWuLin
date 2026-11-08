import argparse,hashlib,json,re,shutil
from pathlib import Path
root=Path(__file__).resolve().parents[2];here=Path(__file__).resolve().parent
p=argparse.ArgumentParser();p.add_argument('--stage',type=Path,required=True);a=p.parse_args()
if a.stage.exists():raise ValueError('fresh_stage_required')
if shutil.disk_usage(a.stage.parent).free<2*1024**3+128*1024**2:raise ValueError('disk_reserve')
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
assert len(selected)==253
selected|={root/'shared/New_ConfiguredMapSourceContracts.cs',root/'shared/New_ConfiguredWorldIdentityGate.cs'}
a.stage.mkdir();pins={}
for path in sorted(selected):
 rel=path.relative_to(root);target=a.stage/'source'/rel;target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(path,target);pins[str(rel)]=hashlib.sha256(target.read_bytes()).hexdigest()
assembly=Path('/workspace/scratch/82170c2f696a/map-zoom-center-20261108/tests/WorldMapInputReview/.godot/mono/temp/bin/Debug');(a.stage/'assemblies').mkdir()
expected={'Jianxia2.Client.dll':'09980b2db14ba79fce3ed092ca97ba3c30e2eaf62d7e540ddd03bca26ebde672','Jianxia2.Shared.dll':'65af5e86020539edbcb38303509a1382b574ff02ff8ed897f649999b24ed6b4d'}
for name in ['Jianxia2.Client.dll','Jianxia2.Shared.dll','MobileAttributeProtocol.dll','MobileWorldProtocol.dll']:
 data=(assembly/name).read_bytes()
 if name in expected:assert hashlib.sha256(data).hexdigest()==expected[name]
 shutil.copyfile(assembly/name,a.stage/'assemblies'/name)
for name in ['Probe.cs','Probe.tscn','project.godot','Map518ClientMountAdmission.csproj']:shutil.copyfile(here/name,a.stage/name)
shutil.copyfile(root/'config/configured-world/maps.v1.json',a.stage/'maps.json');shutil.copyfile(root/'tests/Map518SourceContract/selection.json',a.stage/'selection.json')
for name in ['user-data','user-config','user-cache']:(a.stage/name).mkdir();(a.stage/name/'.gdignore').touch()
(a.stage/'source-pins.json').write_text(json.dumps(pins,indent=2)+'\n');print(json.dumps({'sourceFiles':len(selected),'sourceBytes':sum(p.stat().st_size for p in selected),'stage':str(a.stage)}))
