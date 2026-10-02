#!/usr/bin/env python3
"""Extract a bounded, provenance-checked set of original Unity effect textures.

No Unity code executes. PNG bytes are copied unchanged; source UV sheet layout
is recorded for runtime animation. These are authored Godot compositions, not
a complete conversion of the original ParticleSystem simulation.
"""
from __future__ import annotations
import argparse, hashlib, json, shutil
from pathlib import Path
from PIL import Image, ImageDraw
from convert_characters import COMMIT, guid_index, unity_docs

# alias, original prefab, named particle object, exact bound texture stem
SELECTION = [
 ('strike_flash','sfx_wd_skr1001_hit','Particle System (1)','武当剑法_(闪光01)_1'),
 ('strike_arc','sfx_wd_skr1001_hit','Particle System (2)','燃木刀法_(光线02)_1'),
 ('power_slash','sfx_j_hit','Particle System','flashd_03'),
 ('power_ring','sfx_ty_sx','quanquan','diver_02'),
 ('power_smoke','sfx_ty_sx','xulie','yan_01_7'),
 ('heal_swirl','sfx_em_skr1007_buff','yun2','流水决_(晕2)_10'),
 ('heal_glow','sfx_em_skr1007_buff','ghuangyun2 (2)','普济众生_(晕)_10'),
 ('heal_stars','sfx_em_skr1005_buff','shang xingxing','观音诀_(星光)_10'),
 ('level_rays','sfx_ty_sj','dahuan','罗汉阵_(喷射光芒)_2'),
 ('level_ring','sfx_ty_sj','dihuan','佛光战气_(圆光02)'),
 ('level_streak','sfx_ty_sj','luoxuan','升级_(光条)_1'),
 ('level_stars','sfx_ty_sj','xingxing','不灭心法_0'),
 ('loot_flash','sfx_ty_dl','shexian','flashd_02'),
 ('loot_glow','sfx_ty_dl','guangyun','lightd_01_0'),
]

def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
 ap=argparse.ArgumentParser();ap.add_argument('--source',type=Path,required=True);ap.add_argument('--output',type=Path,required=True);args=ap.parse_args()
 s=args.source.resolve();out=args.output.resolve();out.mkdir(parents=True,exist_ok=True);g=guid_index(s);items=[]
 def provenance(p):return {'path':str(p.relative_to(s)),'sha256':sha(p),'url':f'https://github.com/balbalbal-tech/jianxia2/blob/{COMMIT}/'+str(p.relative_to(s))}
 for alias,prefab,object_name,tex_stem in SELECTION:
  pp=s/'Assets/AssetUse/Effect'/f'{prefab}.prefab';docs=unity_docs(pp)
  gos={fid for fid,(typ,d) in docs.items() if typ==1 and d.get('m_Name')==object_name}
  choices=[]
  renderers=[d for typ,d in docs.values() if typ==199 and d.get('m_GameObject',{}).get('fileID') in gos]
  for renderer in renderers:
   particle=next(d for typ,d in docs.values() if typ==198 and d.get('m_GameObject')==renderer.get('m_GameObject'))
   for mr in renderer['m_Materials']:
    mp=g.get(mr.get('guid'))
    if not mp:continue
    mat=next(iter(unity_docs(mp).values()))[1]
    for env in mat['m_SavedProperties']['m_TexEnvs']:
     for key,v in env.items():
      tp=g.get(v.get('m_Texture',{}).get('guid'))
      if tp and tp.stem==tex_stem:choices.append((mp,mat,tp,key,v,particle))
  if not choices:raise RuntimeError(f'Expected source binding missing: {prefab}/{object_name}/{tex_stem}')
  mp,mat,tp,key,env,particle=choices[0];sp=g[mat['m_Shader']['guid']];shader=sp.read_text()
  if 'Blend SrcAlpha OneMinusSrcAlpha' not in shader or 'ZWrite Off' not in shader:raise RuntimeError(f'Inspect unsupported blend shader: {sp}')
  dest=out/(alias+'.png');shutil.copyfile(tp,dest)
  with Image.open(tp) as im:width,height=im.size
  uv=particle.get('UVModule',{});cols=int(uv.get('tilesX',1)) if uv.get('enabled') else 1;rows=int(uv.get('tilesY',1)) if uv.get('enabled') else 1
  curves=uv.get('frameOverTime',{}).get('maxCurve',{}).get('m_Curve',[])
  reverse=bool(len(curves)>1 and curves[0]['value']>curves[-1]['value'])
  items.append({'alias':alias,'output':dest.name,'source_object':object_name,'prefab':provenance(pp),'material':provenance(mp),'shader':provenance(sp),'texture':provenance(tp),'output_sha256':sha(dest),'width':width,'height':height,'texture_property':key,'source_texture_transform':env,'blend':'alpha','depth_write':False,'sheet':{'columns':cols,'rows':rows,'frames':cols*rows,'reverse':reverse,'source_uv_module':uv},'source_start_lifetime':particle.get('InitialModule',{}).get('startLifetime',{}).get('scalar')})
 manifest={'source_commit':COMMIT,'scope':'14 bound PNGs from 7 source prefabs; 5 authored Godot compositions','compositions':{'strike':['strike_flash','strike_arc'],'power':['power_slash','power_ring','power_smoke'],'heal':['heal_swirl','heal_glow','heal_stars'],'levelup':['level_rays','level_ring','level_streak','level_stars'],'loot':['loot_flash','loot_glow']},'textures':items,'deviations':['Godot timing, scale, screen placement and finite lifetimes are authored for the new server rules.','Original particle emitters, mesh deformation, trails and complete prefab transform graphs are not translated.','PNG bytes and source alpha blend are preserved; native colors are kept white-tinted because the supplied Unlit/Transparent shader ignores particle vertex color.','Sprite-sheet frames follow source grid and direction; original random seeds and distribution are replaced with bounded deterministic layers.']}
 (out/'manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n')
 # Contact sheet for offline inspection only; runtime reads original PNG bytes.
 canvas=Image.new('RGB',(800,240*((len(items)+3)//4)),(26,30,40));draw=ImageDraw.Draw(canvas)
 for i,item in enumerate(items):
  with Image.open(out/item['output']) as im:
   im=im.convert('RGBA');im.thumbnail((190,195));x=i%4*200;y=i//4*240;canvas.paste(im,(x+(200-im.width)//2,y+30),im);draw.text((x+5,y+8),item['alias'],fill='white')
 (out/'validation').mkdir(exist_ok=True);canvas.save(out/'validation/source-texture-preview.png')
 print(json.dumps({'textures':len(items),'source_prefabs':len(set(x[1] for x in SELECTION)),'bytes':sum((out/x['output']).stat().st_size for x in items),'unchanged_sha256':all(x['texture']['sha256']==x['output_sha256'] for x in items)}))
if __name__=='__main__':main()
