"""Replace provisional locomotion aliases using recovered original action-table rows."""
import argparse,hashlib,json,pathlib,sys,tempfile,shutil
repo=pathlib.Path(__file__).resolve().parents[2]
sys.path.insert(0,str(repo/'tools'));import convert_characters as c
p=argparse.ArgumentParser();p.add_argument('--base-assets',type=pathlib.Path,required=True);p.add_argument('--output',type=pathlib.Path,required=True);p.add_argument('--run-only',action='store_true');a=p.parse_args();a.output.mkdir(parents=True,exist_ok=True)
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
  states=[('locomotion_run','k_walk',3)] if a.run_only else [('locomotion_idle','k_stand2',0),('locomotion_run','k_walk',3)];preserved=[x for x in old if x['name'] not in [x[0] for x in states]];e.g['animations']=preserved.copy()
  def walk(i,path):
   e.paths[path]=i
   for ch in e.g['nodes'][i].get('children',[]):walk(ch,'/'.join(filter(None,[path,e.g['nodes'][ch]['name']])))
  walk(1,'')
  for alias,clip,state in states:
   clip_path=source/'Assets/Resources'/(clip+'_'+body+'.anim');duration_override=None
   if state==3:
    # These two exact Legacy Run sources end at frame 19/30. Their generic
    # AnimationClipSettings StopTime=1 is not an authored skeletal hold.
    # Keep source times; never stretch a .6333334s cycle into a padded 1s clip.
    data=next(iter(c.unity_docs(clip_path).values()))[1]
    assert data['m_Legacy']==1 and data['m_WrapMode']==2
    duration_override=max(float(k['time']) for key in ['m_RotationCurves','m_PositionCurves','m_ScaleCurves'] for curve in data.get(key,[]) for k in curve['curve']['m_Curve'])
    assert abs(duration_override-.6333334)<1e-7
   e.add_animation(clip_path,alias,duration_override=duration_override);info=e.anim_info[alias]
   if state==3:info['durationSource']='maximum actual legacy transform-curve key; no synthetic tail'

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
