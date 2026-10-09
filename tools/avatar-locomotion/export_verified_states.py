"""Replace provisional locomotion aliases using recovered original action-table rows."""
import argparse,hashlib,json,pathlib,sys,tempfile,shutil
repo=pathlib.Path(__file__).resolve().parents[2]
sys.path.insert(0,str(repo/'tools'));import convert_characters as c
p=argparse.ArgumentParser();p.add_argument('--base-assets',type=pathlib.Path,required=True);p.add_argument('--output',type=pathlib.Path,required=True);a=p.parse_args();a.output.mkdir(parents=True,exist_ok=True)
manifest=json.loads((repo/'client/LocomotionSource/verified-state-manifest.json').read_text())
with tempfile.TemporaryDirectory() as td:
 source=pathlib.Path(td);(source/'Assets/Resources').mkdir(parents=True)
 for entry in manifest:
  f=repo/'client/LocomotionSource/Original'/pathlib.Path(entry['path']).name;b=f.read_bytes()
  assert hashlib.sha256(b).hexdigest()==entry['sha256']
  assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==entry['gitBlob']
  shutil.copyfile(f,source/entry['path'])
 report=[]
 for model,body,bodytype in [('player_unity_1011','m1',1),('player_unity_10212','w1',2)]:
  e=c.Export(source,a.output,model,{});e.g=json.loads((a.base_assets/(model+'.gltf')).read_text());e.buf=bytearray((a.base_assets/(model+'.bin')).read_bytes());old=e.g['animations'];oldbuf=bytes(e.buf)
  preserved=[x for x in old if x['name'] not in ['locomotion_idle','locomotion_run']];e.g['animations']=preserved.copy()
  def walk(i,path):
   e.paths[path]=i
   for ch in e.g['nodes'][i].get('children',[]):walk(ch,'/'.join(filter(None,[path,e.g['nodes'][ch]['name']])))
  walk(1,'')
  for alias,clip,state in [('locomotion_idle','k_stand2',0),('locomotion_run','k_walk',3)]:
   e.add_animation(source/'Assets/Resources'/(clip+'_'+body+'.anim'),alias);info=e.anim_info[alias]
   assert info['tracks']==123 and not info['unmatched_paths'],info
   info['loop']=True;info['basicActionIndex']=bodytype*10000+state
   e.g['animations'][-1]['extras'].update(loop=True,basicActionIndex=bodytype*10000+state,sourceState='Normal_Stand' if state==0 else 'Run',weaponThirdClass=0)
  assert e.g['animations'][:len(preserved)]==preserved
  assert bytes(e.buf[:len(oldbuf)])==oldbuf
  assert len({x['name'] for x in e.g['animations']})==len(e.g['animations'])
  e.g['buffers'][0]['byteLength']=len(e.buf)
  (a.output/(model+'.gltf')).write_text(json.dumps(e.g,separators=(',',':')));(a.output/(model+'.bin')).write_bytes(e.buf)
  report.append(dict(model=model,animations=e.anim_info,warnings=e.warnings,originalAnimationsPreserved=True,originalBufferPrefixPreserved=True,baseGltfSha256=hashlib.sha256((a.base_assets/(model+'.gltf')).read_bytes()).hexdigest(),baseBinSha256=hashlib.sha256(oldbuf).hexdigest()))
 (a.output/'verified-state-conversion.json').write_text(json.dumps(report,indent=2)+'\n')
 print(json.dumps(report,indent=2))
