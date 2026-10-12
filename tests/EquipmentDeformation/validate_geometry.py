#!/usr/bin/env python3
"""Consume actual Godot-import observations. All-vertex CPU regression, not pixels/GPU proof."""
import json,math,sys,hashlib
from pathlib import Path
EXPECTED=['base_idle','sword_idle']+['sword_blue_idle']*3+['sword_blue_run']*3+['sword_base_run']
BODY=['mod_m1_1010_'+str(i)+'_mesh' for i in range(4)]
def transform(t,v):return [sum(t[c][r]*v[c] for c in range(3))+t[3][r] for r in range(3)]
def points(mesh):return [transform(mesh['global'],v) for s in mesh['surfaces'] for v in s['vertices']]
def center(v):return [sum(p[i] for p in v)/len(v) for i in range(3)]
def distance(a,b):return math.sqrt(sum((x-y)**2 for x,y in zip(a,b)))
def close(a,b):return max(abs(x-y) for c,d in zip(a,b) for x,y in zip(c,d))<2e-5
def validate(data,reference):
 checks=[];errors=[];metrics=[]
 def check(ok,name):
  (checks if ok else errors).append(name)
 samples=data['samples'];check([x['phase'] for x in samples]==EXPECTED,'nine_original_ordered_samples')
 if len(samples)!=9:return {'passed':False,'checks':checks,'errors':errors,'metrics':metrics}
 initial={x['path'].split('/')[-1]:x for x in samples[0]['meshes']}
 check([x['phase'] for x in reference['samples']]==EXPECTED,'reference_nine_real_prefixed_samples')
 for index,sample in enumerate(samples):
  meshes={x['path'].split('/')[-1]:x for x in sample['meshes']};phase=sample['phase'];prefix=str(index)+'_'+phase
  prior=reference['samples'][index];reference_meshes={x['path'].split('/')[-1]:x for x in prior['meshes']}
  aligned=sample['animation']==prior['animation'] and abs(sample['time']-prior['time'])<1e-8
  check(aligned,prefix+'_actual_animation_time_matches_reference')
  for name in BODY+(['mod_m1_1030_2_mesh'] if 'blue' in phase else []):
   current=meshes.get(name);previous=reference_meshes.get(name);same=False
   if aligned and current is not None and previous is not None:
    now=[v for s in current['surfaces'] for v in s['vertices']];before=[v for s in previous['surfaces'] for v in s['vertices']]
    same=len(now)==len(before) and max((distance(a,b) for a,b in zip(now,before)),default=0)<2e-5
    same=same and current['binds']==previous['binds']
   check(same,prefix+'_'+name+'_weighted_local_vertices_and_all_binds_preserved')
  check(all(x in meshes for x in BODY),prefix+'_four_original_body_parts')
  if not all(x in meshes for x in BODY):continue
  for name in BODY:
   body=meshes[name];original=initial[name]
   check(body['path']==original['path'] and body['skeletonPath']==original['skeletonPath'] and close(body['global'],body['skeletonGlobal']),prefix+'_'+name+'_original_attachment')
   check([(b['index'],b['bone'],b['pose'],b['globalRest']) for b in body['binds']]==[(b['index'],b['bone'],b['pose'],b['globalRest']) for b in original['binds']],prefix+'_'+name+'_original_bind_unchanged')
   check(body['visible']==(name!=BODY[2] or 'blue' not in phase),prefix+'_'+name+'_visibility')
  cloth=meshes.get('mod_m1_1030_2_mesh');check((cloth is not None)==('blue' in phase),prefix+'_cloth_lifecycle')
  if cloth is not None:
   base=points(meshes[BODY[2]]);vertices=points(cloth)
   check(len(vertices)==328 and all(math.isfinite(c) for p in vertices for c in p),prefix+'_all328_weighted_vertices_finite')
   error=distance(center(vertices),center(base));metrics.append({'phase':phase,'time':sample['time'],'centroidDistance':error})
   check(error<.03,prefix+'_clothing_centroid_within_3cm_of_original_upper')
   lo=[min(p[i] for p in base)-.03 for i in range(3)];hi=[max(p[i] for p in base)+.03 for i in range(3)]
   check(all(all(lo[i]<=p[i]<=hi[i] for i in range(3)) for p in vertices),prefix+'_all_vertices_within_original_upper_envelope_3cm')
   check(close(cloth['global'],cloth['skeletonGlobal']),prefix+'_mesh_uses_real_skeleton_world_space')
  if index>0:
   check(len(sample['sockets'])==1 and sample['handWorld'] is not None,prefix+'_original_socket_and_hand_present')
   if len(sample['sockets'])==1 and sample['handWorld'] is not None:
    gap=distance(sample['sockets'][0]['global'][3],sample['handWorld'][3]);metrics.append({'phase':phase,'time':sample['time'],'socketHandDistance':gap})
    # Original source idle .055 m and run .035 m; .065 also covers the actual .12 s crossfade.
    check(gap<.065,prefix+'_socket_hand_within_original_animation_envelope')
   check(sum('wea_sword_16' in n for n in meshes)==1,prefix+'_one_original_sword_preserved')
 check(samples[4]['animation']=='idle' and samples[4]['time']>.4,'actual_idle_advanced_over_0_4s')
 check(samples[7]['animation']=='run' and samples[7]['time']>.4,'actual_run_advanced_over_0_4s')
 return {'passed':not errors,'scope':'actual imported mesh CPU weighted geometry; no GPU bake or pixels claimed','checks':checks,'errors':errors,'metrics':metrics}
if __name__=='__main__':
 reference=Path(sys.argv[2]);assert hashlib.sha256(reference.read_bytes()).hexdigest()=='b0b0295d07c6250e1e48942fcea662e38da5456b123d2893a40dcf6da2778bbc','original_actual_reference_changed'
 report=validate(json.loads(Path(sys.argv[1]).read_text()),json.loads(reference.read_text()));print(json.dumps(report,indent=2));sys.exit(0 if report['passed'] else 1)
