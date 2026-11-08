"""Optional source-role package and exact precompiled ActorView subset receipt."""
from pathlib import Path
import argparse,json,hashlib,shutil,subprocess,sys
root=Path(__file__).resolve().parents[2];here=Path(__file__).parent
p=argparse.ArgumentParser();p.add_argument('--stage',type=Path,required=True);a=p.parse_args()
subprocess.run([sys.executable,str(root/'tests/Map518JailerClientLoader/prepare.py'),'--stage',str(a.stage)],check=True)
# Keep prior probe sources for provenance but compile only the new Probe.cs.
asset=a.stage/'assets';candidate=asset/'characters';candidate.mkdir()
for f in list(asset.iterdir()):
 if f==candidate:continue
 if f.is_dir():shutil.copytree(f,candidate/f.name)
 else:shutil.copyfile(f,candidate/f.name)
gltf=candidate/'npc_10092.gltf';g=json.loads(gltf.read_text());before=json.loads(gltf.read_text());stand=[x for x in g['animations'] if x['name']=='stand'];assert len(stand)==1 and not any(x['name']=='idle' for x in g['animations'])
stand[0]['name']='idle';stand[0]['extras']['sourceOriginalClipName']='stand';stand[0]['extras']['presentationRole']='idle';gltf.write_text(json.dumps(g,separators=(',',':')))
check=json.loads(gltf.read_text());idle=next(x for x in check['animations'] if x['name']=='idle');idle['name']='stand';idle['extras'].pop('sourceOriginalClipName');idle['extras'].pop('presentationRole');assert check==before
module=Path('/workspace/scratch/82170c2f696a/map518-client-mount-admission-complete-stage-20261108');pins=json.loads((module/'source-pins.json').read_text());excluded={'client/Business/New_ConfiguredWorldMain.cs','shared/New_ConfiguredMapSourceContracts.cs'}
bad={k for k,v in pins.items() if not (root/k).exists() or hashlib.sha256((root/k).read_bytes()).hexdigest()!=v};assert bad==excluded,'unexpected_current_source_drift'
verified={k:v for k,v in pins.items() if k not in excluded};assert len(verified)==253
out=module/'.godot/mono/temp/bin/Debug';assemblies=a.stage/'assemblies';assemblies.mkdir()
for name in ['Map518ClientMountAdmission.dll','Map518ClientMountAdmission.pdb','Jianxia2.Client.dll','Jianxia2.Shared.dll','MobileAttributeProtocol.dll','MobileWorldProtocol.dll']:shutil.copyfile(out/name,assemblies/name)
for name in ['Probe.cs','Probe.tscn','project.godot','Map518JailerActorView.csproj']:shutil.copyfile(here/name,a.stage/name)
r={'verifiedCurrentSourceChecksums':verified,'excludedOlderNotInvoked':{k:pins[k] for k in sorted(excluded)},'assemblies':{f.name:hashlib.sha256(f.read_bytes()).hexdigest() for f in assemblies.iterdir()},'candidateFiles':{str(f.relative_to(a.stage)):hashlib.sha256(f.read_bytes()).hexdigest() for f in candidate.rglob('*') if f.is_file()},'roleAlias':{'stand':'idle'},'mainInvoked':False,'headingApplied':False,'mapOpened':False}
(a.stage/'actor-receipt.json').write_text(json.dumps(r,indent=2)+'\n');print(json.dumps({'verifiedCurrentSources':len(verified),'excludedNotInvoked':sorted(excluded),'roleAlias':r['roleAlias']}))
