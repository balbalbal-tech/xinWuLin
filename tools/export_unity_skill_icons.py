#!/usr/bin/env python3
"""Read-only source joins for skill presentation, not learned state or cast rules.

Preserves all native study rows/costs and exact icon sprite padding. Missing or
ambiguous icons are explicit gaps, never substituted with a generic picture.
"""
from pathlib import Path
import argparse,json,re,struct,shutil
from decode_unity_worlddb import Schemas,decode_table,indexed_blocks,sha256,SOURCE_COMMIT
from export_unity_item_icons import parse_atlas_sprites,sprite_layout,index_guids,guid_of,source_record

def encode(value):return (json.dumps(value,ensure_ascii=False,indent=2)+'\n').encode()
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--source-root',type=Path,required=True);p.add_argument('--worlddb',type=Path,required=True);p.add_argument('--target',type=Path,default=Path(__file__).resolve().parents[1]);p.add_argument('--check',action='store_true');a=p.parse_args();source=a.source_root;target=a.target
 catalogue=target/'server/data/unity_skills.json';catalogue_bytes=catalogue.read_bytes();catalogue_data=json.loads(catalogue_bytes);world=a.worlddb.read_bytes()
 if catalogue_data['provenance']['sourceCommit']!=SOURCE_COMMIT or catalogue_data['provenance']['worlddbSha256']!=sha256(world):raise ValueError('skill catalogue provenance mismatch')
 schemas=Schemas(source);block=next(x for x in indexed_blocks(world)if x['name']=='auto_resource_texture');schema=schemas.tables['auto_resource_texture'];rows,validation=decode_table(block['data'],schema,schemas,'auto_resource_texture');resources={r['Id']:r for r in rows}
 materials=index_guids(source/'Assets/Material','*.mat.meta');images=index_guids(source/'Assets/Texture2D','*.png.meta');matches={}
 for path in sorted((source/'Assets/Resources').glob('UI_*.prefab')):
  text=path.read_text('utf-8-sig')
  for name,sprite in parse_atlas_sprites(text).items():matches.setdefault(name,[]).append((path,text,sprite))
 icons={};skills={};dependencies={};atlas_cache={};gaps=[];out=target/'client/assets/ui/source';out.mkdir(parents=True,exist_ok=True)
 for skill in catalogue_data['skills']:
  native=skill['native'];identity=native['spellID'];icon_id=native['spellIconId'];resource=resources.get(icon_id);found=matches.get((resource or {}).get('strFile',''),[]);key=''
  if len(found)==1:
   prefab,text,sprite=found[0]
   if prefab not in atlas_cache:
    match=re.search(r'^  material: \{fileID: \d+, guid: ([a-f0-9]+), type: \d+\}',text,re.M)
    if not match or match[1]not in materials:raise ValueError('missing atlas material '+str(prefab))
    material=materials[match[1]];tex=re.search(r'- _MainTex:\s*\n\s*m_Texture: \{fileID: \d+, guid: ([a-f0-9]+), type: \d+\}',material.read_text('utf-8-sig'))
    if not tex or tex[1]not in images:raise ValueError('missing atlas texture '+str(material))
    texture=images[tex[1]];pixels=texture.read_bytes();w,h=struct.unpack('>II',pixels[16:24]);digest=sha256(pixels);filename=texture.stem+'_'+digest[:10]+texture.suffix.lower();destination=out/filename
    if destination.exists():
     if sha256(destination.read_bytes())!=digest:raise ValueError('modified destination '+filename)
    elif a.check:raise ValueError('missing destination '+filename)
    else:shutil.copyfile(texture,destination)
    route='res://assets/ui/source/'+filename
    provenance={'prefab':source_record(prefab,source,guid_of(Path(str(prefab)+'.meta'))),'material':source_record(material,source,match[1]),'texture':source_record(texture,source,tex[1])}
    dependencies[route]=provenance;atlas_cache[prefab]=(route,w,h,provenance)
   route,w,h,provenance=atlas_cache[prefab];layout=sprite_layout(sprite,w,h);key=prefab.stem+':'+sprite['name'];pad=layout['padding'];size=layout['logicalSize']
   icons[key]={'texture':route,'rect':layout['rect'],'padding':[pad[k]for k in ['left','top','right','bottom']],'logicalSize':[size['width'],size['height']],'border':[sprite['border'+k]for k in ['Left','Top','Right','Bottom']],'sourceAtlas':provenance['prefab']['source'],'sourceTextureSha256':provenance['texture']['sha256']}
  else:gaps.append({'spellId':identity,'iconId':icon_id,'resource':resource,'reason':'icon_resource_missing'if resource is None else 'sprite_missing'if not found else 'ambiguous_sprite','candidates':[str(x[0].relative_to(source))for x in found]})
  skills[str(identity)]={'sourceSpellId':identity,'name':skill['name'],'nameText':skill['nameText'],'descriptionText':skill['descriptionText'],'iconId':icon_id,'iconResource':resource,'iconKey':key,'flags':native['spellFlags'],'weaponMask':native['spellLimitWeapons'],'careerMask':native['spellLimitCareers'],'scriptPath':native['spellLevelScript'],'scriptStatus':skill['scriptStatus'],'study':skill['study'],'studyCosts':skill['studyCosts'],'levels':skill['levels'],'declaredInitialSkill':skill['initialSkill'],'sourceRoleAction':skill['sourceRoleAction']}
 result={'formatVersion':1,'sourceCommit':SOURCE_COMMIT,'sourceCatalogue':'server/data/unity_skills.json','sourceCatalogueSha256':sha256(catalogue_bytes),'worlddbSha256':sha256(world),'iconTable':{'name':'auto_resource_texture','source':schema.source,'sourceSha256':schema.source_sha256,'storedSha256':sha256(block['data']),**validation},'scope':'Static original skill descriptions, study constraints and icon joins. Never grants ownership, authorizes a cast, or invents missing cost rows. Live learned/executable state comes only from the server.','skills':skills,'icons':icons,'dependencies':dependencies,'gaps':gaps}
 destination=out/'runtime-skill-ui.json';encoded=encode(result)
 if a.check:
  if not destination.exists()or destination.read_bytes()!=encoded:raise ValueError('stale skill presentation index')
 else:destination.write_bytes(encoded)
 assert len(skills)==473
 expected={1038:(30039,'tu_mo_dao_fa'),11027:(10024,'wu_bu_dao_fa'),11033:(30095,'zhu_fa_kong_xiang'),11036:(30045,'zhan_mo_dao_fa'),11017:(10008,'dan_dao_pu_gong')}
 for identity,(icon,name)in expected.items():
  record=skills[str(identity)];assert record['iconId']==icon and record['iconKey']=='UI_Skill:'+name
 assert skills['11036']['study'][0]['fence']==4 and skills['11036']['study'][0]['userLevel']==12 and not skills['11036']['declaredInitialSkill']
 for identity in ['11034','11039']:assert not any(row['spellLv']==1 for row in skills[identity]['studyCosts'])
 print(json.dumps({'status':'PASS'if a.check else 'EXPORTED','skills':len(skills),'icons':len(icons),'atlases':len(dependencies),'gapCount':len(gaps),'referenceAssertions':9,'sourceCatalogueSha256':sha256(catalogue_bytes)},ensure_ascii=False))
if __name__=='__main__':main()
