"""Append an explicitly NEW unarmed idle policy without replacing original combat clips."""
import json,sys,pathlib,hashlib,argparse,shutil,tempfile
repo=pathlib.Path(__file__).resolve().parents[2]
sys.path.insert(0,str(repo/'tools'));import convert_characters as c
parser=argparse.ArgumentParser();parser.add_argument('--base-assets',type=pathlib.Path,required=True,help='Pre-patch original character directory');parser.add_argument('--output',type=pathlib.Path,required=True);args=parser.parse_args()
original=args.base_assets.resolve();out=args.output.resolve();out.mkdir(parents=True,exist_ok=True)
tmp=tempfile.TemporaryDirectory();source=pathlib.Path(tmp.name);(source/'Assets/Resources').mkdir(parents=True)
for p in (repo/'client/LocomotionSource/Original').glob('*.anim'):shutil.copyfile(p,source/'Assets/Resources'/p.name)
changes=[]
for model,body in [('player_unity_1011','m1'),('player_unity_10212','w1')]:
 e=c.Export(source,out,model,{});e.g=json.loads((original/(model+'.gltf')).read_text());assert not any(a['name']=='locomotion_idle' for a in e.g['animations']), 'Supply pre-patch base assets';e.buf=bytearray((original/(model+'.bin')).read_bytes())
 def walk(i,p):
  e.paths[p]=i
  for ch in e.g['nodes'][i].get('children',[]):walk(ch,'/'.join(filter(None,[p,e.g['nodes'][ch]['name']])))
 walk(1,'');e.add_animation(source/'Assets/Resources'/('k_stand1_'+body+'.anim'),'locomotion_idle')
 if e.anim_info['locomotion_idle']['unmatched_paths'] or e.anim_info['locomotion_idle']['tracks']!=123:raise RuntimeError('binding incomplete')
 e.g['animations'][-1]['extras']['loop']=True;e.g['animations'][-1]['extras']['policy']='NEW unarmed adventure idle; original basic_actions mapping unavailable'
 e.g['buffers'][0]['byteLength']=len(e.buf)
 (out/(model+'.gltf')).write_text(json.dumps(e.g,separators=(',',':')));(out/(model+'.bin')).write_bytes(e.buf)
 changes.append({'model':model,'added':e.anim_info,'originalAnimationsPreserved':True})
(out/'locomotion-conversion.json').write_text(json.dumps(changes,indent=2))
