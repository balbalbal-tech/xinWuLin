#!/usr/bin/env python3
"""Deterministically retain serialized Unity UI. Never modifies Unity source.

UGUI is the actual pinned boot path; retained NGUI forms are explicitly adapters.
Every GameObject, component, source line and original serialized field is kept.
"""
from pathlib import Path
import argparse,hashlib,json,re,shutil
import yaml
from PIL import Image

COMMIT='10997606fbcb870f23762487239e6a5fa9f7db72'
class UnityLoader(getattr(yaml,'CSafeLoader',yaml.SafeLoader)):pass
UnityLoader.yaml_implicit_resolvers={k:[r for r in v if r[0]!='tag:yaml.org,2002:bool']for k,v in UnityLoader.yaml_implicit_resolvers.items()}
LOADER=UnityLoader
HEADER=re.compile(r'^--- !u!(\d+) &(-?\d+)(?: stripped)?\n',re.M)
def read_docs(path):
 text=path.read_text('utf-8-sig');matches=list(HEADER.finditer(text));result={};line=1;last=0
 for i,m in enumerate(matches):
  line+=text.count('\n',last,m.start());last=m.start()
  raw=yaml.load(text[m.end():matches[i+1].start()if i+1<len(matches)else len(text)],Loader=LOADER)
  if raw:result[int(m[2])]={'class':int(m[1]),'line':line,'data':next(iter(raw.values()))}
 return result
def ref(v):return v.get('fileID',0)if isinstance(v,dict)else 0
def xy(v):return [v.get('x',0),v.get('y',0)]
def color(v):return [v.get(k,1)for k in ('r','g','b','a')]
def digest(path):return hashlib.sha256(path.read_bytes()).hexdigest()
def verify_atlas_texture(atlas,texture):
 meta=Path(str(texture)+'.meta')
 if not texture.is_file()or not meta.is_file():return False
 sprites=yaml.load(meta.read_text(),Loader=LOADER).get('TextureImporter',{}).get('spriteSheet',{}).get('sprites',[]);saved=atlas.get('mSprites',[])
 if not saved or len(saved)!=len(sprites):return False
 indexed={str(s['name']):s for s in sprites}
 if len(indexed)!=len(sprites)or len({str(s['name'])for s in saved})!=len(saved):return False
 with Image.open(texture)as image:height=image.height
 for s in saved:
  t=indexed.get(str(s['name']))
  if t is None:return False
  r=t['rect'];b=t.get('border',{})
  if [s[k]for k in ('x','y','width','height')]!=[r['x'],height-r['y']-r['height'],r['width'],r['height']]:return False
  if [s.get('border'+k,0)for k in ('Left','Top','Right','Bottom')]!=[b.get(k,0)for k in ('x','w','z','y')]:return False
 return True

FORM_SOURCES={n:'Assets/Resources/UI/Forms/'+n+'.prefab'for n in ['MainWindow','LoginForm','LoadingForm']}
FORM_SOURCES.update({'Legacy'+n:'Assets/Resources/'+n+'.prefab'for n in ['RoleBagForm','ItemTips','PromptBubblingBox']})
FORM_SOURCES.update({'Legacy'+n:'Assets/Resources/'+n+'.prefab'for n in ['RoleSelectorForm','RoleCreatorForm','InputForm','MessageBox']})
FORM_SOURCES.update({'Legacy'+n:'Assets/Resources/'+n+'.prefab'for n in ['NpcMainWindow','DialogueForm','QuestListForm','TaskForm']})
FORM_SOURCES.update({'Legacy'+n:'Assets/Resources/'+n+'.prefab'for n in ['SkillForm','MainWindow']})

def main():
 parser=argparse.ArgumentParser(description=__doc__);parser.add_argument('--source',type=Path,required=True);parser.add_argument('--target',type=Path,default=Path(__file__).resolve().parents[1]);parser.add_argument('--check',action='store_true');a=parser.parse_args();source=a.source.resolve();target=a.target.resolve();out=target/'client/assets/ui/source';out.mkdir(parents=True,exist_ok=True)
 guids={}
 for meta in (source/'Assets').rglob('*.meta'):
  with meta.open(errors='replace')as f:head=f.read(256)
  match=re.search(r'^guid: (\w+)',head,re.M)
  if match:guids[match[1]]=Path(str(meta)[:-5])
 dependencies={};texture_cache={};sprite_cache={};atlas_cache={};warnings=[];recovered_materials=[];recovered_textures=[]
 def asset(guid):return guids.get(guid)
 def copy_texture(path):
  if path in texture_cache:return texture_cache[path]
  if not path or not path.is_file():return ''
  sha=digest(path);name=path.stem+'_'+sha[:10]+path.suffix.lower();destination=out/name
  if a.check:
   if not destination.exists()or digest(destination)!=sha:raise ValueError('stale dependency '+name)
  elif not destination.exists():shutil.copyfile(path,destination)
  elif digest(destination)!=sha:raise ValueError('refusing to overwrite changed source asset '+name)
  route='res://assets/ui/source/'+name;texture_cache[path]=route;dependencies[route]={'source':str(path.relative_to(source)),'sha256':sha};return route
 def font(v):
  p=asset(v.get('guid',''))
  if not p:return ''
  if p.suffix.lower()in ('.ttf','.otf'):return copy_texture(p)
  if p.suffix=='.asset':
   match=re.search(r'm_SourceFontFile:.*guid: (\w+)',p.read_text('utf-8-sig'))
   if match:return font({'guid':match[1]})
  return ''
 def sprite(v):
  guid=v.get('guid','');fid=ref(v)
  if not guid or not fid:return None
  key=f'{guid}:{fid}'
  if key in sprite_cache:return sprite_cache[key]
  p=asset(guid)
  if not p or not p.is_file():warnings.append('missing UGUI sprite '+key);return None
  imp=yaml.load(Path(str(p)+'.meta').read_text(),Loader=LOADER).get('TextureImporter',{});sprites=imp.get('spriteSheet',{}).get('sprites',[]);chosen=next((s for s in sprites if s.get('internalID')==fid),None)
  with Image.open(p)as image:w,h=image.size
  if chosen is None and sprites:warnings.append('missing UGUI sprite internalID '+key);return None
  r=chosen['rect']if chosen else {'x':0,'y':0,'width':w,'height':h};b=(chosen or {}).get('border',imp.get('spriteBorder',{}))
  result={'name':str(chosen['name'])if chosen else p.stem,'texture':copy_texture(p),'rect':[r['x'],h-r['y']-r['height'],r['width'],r['height']],'border':[b.get(k,0)for k in ('x','w','z','y')],'guid':guid,'fileId':str(fid),'pixelsPerUnit':imp.get('spritePixelsToUnits',100)};sprite_cache[key]=result;return result
 def material_texture(mat):
  if not mat or not mat.is_file():return None
  data=next(iter(read_docs(mat).values()))['data']
  for e in data.get('m_SavedProperties',{}).get('m_TexEnvs',[]):
   if '_MainTex'in e:return asset(e['_MainTex']['m_Texture'].get('guid',''))
  return None
 def ngui_sprite(c):
  guid=c.get('mAtlas',{}).get('guid','');name=str(c.get('mSpriteName')or '')
  if not guid or not name:return None
  if guid not in atlas_cache:
   p=asset(guid)
   if not p:warnings.append('missing NGUI atlas '+guid);return None
   atlas=next((x['data']for x in read_docs(p).values()if 'mSprites'in x['data']),{});old=atlas.get('material',{}).get('guid','');mat=asset(old);texture=material_texture(mat)
   if mat is None:
    candidates=[q for q in guids.values()if q.suffix=='.mat'and q.stem==p.stem]
    if len(candidates)==1:
     candidate=candidates[0];candidate_data=next(iter(read_docs(candidate).values()))['data'];tex=material_texture(candidate)
     if candidate_data.get('m_Name')==p.stem and tex and verify_atlas_texture(atlas,tex):
      mat=candidate;texture=tex;recovered_materials.append({'atlas':str(p.relative_to(source)),'atlasGuid':guid,'atlasSha256':digest(p),'serializedMaterialGuid':old,'resolvedMaterialGuid':next(g for g,q in guids.items()if q==mat),'material':str(mat.relative_to(source)),'materialSha256':digest(mat),'texture':str(texture.relative_to(source)),'textureSha256':digest(texture),'textureImporterSha256':digest(Path(str(texture)+'.meta')),'matchedSpriteCount':len(atlas['mSprites']),'verification':'all source atlas names, top-origin rectangles and slicing borders equal texture importer metadata'})
   if mat is not None and texture is None:
    candidates=[q for q in guids.values()if q.suffix.lower()in ('.png','.tga')and q.stem==p.stem and verify_atlas_texture(atlas,q)]
    if len(candidates)==1:
     texture=candidates[0];recovered_textures.append({'atlas':str(p.relative_to(source)),'atlasSha256':digest(p),'material':str(mat.relative_to(source)),'materialSha256':digest(mat),'texture':str(texture.relative_to(source)),'textureSha256':digest(texture),'textureImporterSha256':digest(Path(str(texture)+'.meta')),'matchedSpriteCount':len(atlas['mSprites']),'verification':'complete source sprite-sheet identity; original material unchanged'})
   atlas_cache[guid]=(atlas,texture)
  atlas,texture=atlas_cache[guid];chosen=next((s for s in atlas.get('mSprites',[])if str(s['name'])==name),None)
  if not chosen or not texture:warnings.append('missing NGUI sprite '+guid+':'+name+(' (name absent from source atlas)'if not chosen else ' (unresolved material/texture)'));return None
  return {'name':name,'texture':copy_texture(texture),'rect':[chosen[k]for k in ('x','y','width','height')],'border':[chosen.get('border'+k,0)for k in ('Left','Top','Right','Bottom')],'padding':[chosen.get('padding'+k,0)for k in ('Left','Top','Right','Bottom')],'guid':guid}
 def write(path,data):
  encoded=(json.dumps(data,ensure_ascii=False,separators=(',',':'))+'\n').encode()
  if a.check:
   if not path.exists()or path.read_bytes()!=encoded:raise ValueError('stale generated file '+str(path))
  elif not path.exists()or path.read_bytes()!=encoded:
   temporary=path.with_suffix(path.suffix+'.tmp');temporary.write_bytes(encoded);temporary.replace(path)
 reports=[]
 for name,relative in FORM_SOURCES.items():
  path=source/relative;docs=read_docs(path);ugui=not name.startswith('Legacy');nodes=[]
  for fid,o in docs.items():
   if o['class']!=1:continue
   go=o['data'];components=[(ref(c['component']),docs[ref(c['component'])])for c in go['m_Component']if ref(c['component'])in docs];transform=next(((i,c['data'])for i,c in components if c['class']in (4,224)),None)
   if transform is None:continue
   t=dict(transform[1]);t['_fileId']=str(transform[0]);n={'id':str(fid),'name':str(go['m_Name']),'line':o['line'],'active':bool(go['m_IsActive']),'transform':t,'components':[]}
   for cid,co in components:
    if co['class']in (4,224):continue
    c=co['data'];item={'id':str(cid),'class':co['class'],'line':co['line'],'serialized':c}
    if ugui:
     if 'm_Sprite'in c:item.update(kind='image',sprite=sprite(c['m_Sprite']),color=color(c.get('m_Color',{})),imageType=c.get('m_Type',0),fill=c.get('m_FillAmount',1),fillMethod=c.get('m_FillMethod',0),fillOrigin=c.get('m_FillOrigin',0),preserveAspect=bool(c.get('m_PreserveAspect',0)))
     elif 'm_Texture'in c and co['class']==114:item.update(kind='rawImage',texture=copy_texture(asset(c['m_Texture'].get('guid',''))),color=color(c.get('m_Color',{})))
     elif 'm_fontAsset'in c:item.update(kind='text',text=str(c.get('m_text')or ''),font=font(c['m_fontAsset']),fontSize=c.get('m_fontSize',30),color=color(c.get('m_fontColor',{})),align=c.get('m_HorizontalAlignment',1),vertical=c.get('m_VerticalAlignment',512),wrap=bool(c.get('m_enableWordWrapping',0)),overflow=c.get('m_overflowMode',0),margin=c.get('m_margin',{}))
     elif 'm_TextComponent'in c:
      tx=docs.get(ref(c['m_TextComponent']),{}).get('data',{});ph=docs.get(ref(c.get('m_Placeholder')),{}).get('data',{});item.update(kind='input',placeholder=str(ph.get('m_text')or ''),secret=c.get('m_InputType')==2,font=font(tx.get('m_fontAsset',{})),fontSize=tx.get('m_fontSize',30),textComponent=str(ref(c['m_TextComponent'])),placeholderComponent=str(ref(c.get('m_Placeholder'))))
     elif 'm_OnClick'in c:item.update(kind='button',target=str(ref(c.get('m_TargetGraphic'))),colors=c.get('m_Colors',{}),transition=c.get('m_Transition',0),interactable=bool(c.get('m_Interactable',1)))
     elif 'm_IsOn'in c:item.update(kind='toggle',target=str(ref(c.get('m_TargetGraphic'))),graphic=str(ref(c.get('graphic'))),isOn=bool(c.get('m_IsOn')))
    else:
     if 'mSpriteName'in c:item.update(kind='image',sprite=ngui_sprite(c),color=color(c.get('mColor',{})),imageType=c.get('mType',0),fill=c.get('mFillAmount',1),fillMethod=c.get('mFillDirection',0),fillOrigin=1 if c.get('mInvert')else 0,preserveAspect=False)
     elif 'mTexture'in c:item.update(kind='rawImage',texture=copy_texture(asset(c['mTexture'].get('guid',''))),color=color(c.get('mColor',{})))
     elif 'mText'in c:item.update(kind='text',text=str(c.get('mText')or ''),font=font(c.get('mTrueTypeFont',{})),fontSize=c.get('mFontSize',30),color=color(c.get('mColor',{})),align={0:1,1:2,2:4}.get(c.get('mAlignment',0),1),vertical=512,wrap=c.get('mOverflow')!=2,overflow=c.get('mOverflow',0),outline=c.get('mEffectStyle',0),outlineColor=color(c.get('mEffectColor',{})))
     elif 'm_path'in c and 'm_width'in c:
      # Preserve dynamic UIItemTexture dependencies even where the original
      # retained NGUI consumer (default size/pivot) is missing in this port.
      named=str(c.get('m_path')or '');matches=list((source/'Assets/OtherAssets/Texture/uitexture').glob(named+'.*'))if named else [];matches=[p for p in matches if p.suffix.lower()in ('.png','.jpg','.tga')]
      if len(matches)==1:
       with Image.open(matches[0])as image:natural=list(image.size)
       item.update(dynamicTexture=copy_texture(matches[0]),dynamicTextureNaturalSize=natural,dynamicTextureDeclaredSize=[c.get('m_width',0),c.get('m_height',0)])
       warnings.append('retained dynamic UIItemTexture '+named+' (NGUI sizing/pivot consumer unavailable; no invented layout)')
      elif named:warnings.append('unresolved dynamic UIItemTexture '+named)
     elif 'inputType'in c and 'label'in c and 'onSubmit'in c:
      label=docs.get(ref(c['label']),{}).get('data',{});piv=label.get('mPivot',4);w=label.get('mWidth',0);h=label.get('mHeight',0);item.update(kind='input',placeholder=str(label.get('mText')or ''),secret=c.get('inputType')==2,font=font(label.get('mTrueTypeFont',{})),fontSize=label.get('mFontSize',30),color=color(c.get('activeTextColor',{})),textComponent=str(ref(c['label'])),maxLength=c.get('characterLimit',0),rect=[-w*(piv%3)*.5,-h*(piv//3)*.5,w,h],depth=label.get('mDepth',0))
     elif 'onClick'in c or ('startsActive'in c and 'activeSprite'in c):
      collider=next((x['data']for _,x in components if x['class']==65),{});sz=xy(collider.get('m_Size',{}));center=xy(collider.get('m_Center',{}));item.update(kind='button',target='',transition=0,interactable=bool(c.get('m_Enabled',1)),rect=[center[0]-sz[0]/2,-center[1]-sz[1]/2,*sz])
      if 'startsActive'in c:item.update(kind='toggle',graphic=str(ref(c['activeSprite'])),hideGraphic=str(ref(c.get('hideSprite'))),isOn=bool(c.get('startsActive')),group=c.get('group',0))
     if 'mWidth'in c:
      piv=c.get('mPivot',4);w=c['mWidth'];h=c['mHeight'];item.update(rect=[-w*(piv%3)*.5,-h*(piv//3)*.5,w,h],depth=c.get('mDepth',0),flip=c.get('mFlip',0))
    n['components'].append(item)
   nodes.append(n)
  write(out/(name+'.json'),{'format':1,'sourceCommit':COMMIT,'source':relative,'sha256':digest(path),'runtime':'UGUI'if ugui else 'NGUI retained layout; adapter only, not loaded by pinned FormManager','referenceSize':[1920,1080],'nodes':nodes});reports.append({'form':name,'source':relative,'nodes':len(nodes),'components':sum(len(n['components'])for n in nodes),'live':ugui})
 manifest={'sourceCommit':COMMIT,'forms':reports,'dependencies':dependencies,'warnings':sorted(set(warnings)),'spriteCount':len(sprite_cache),'recoveredNguiMaterials':recovered_materials,'recoveredNguiTextureReferences':recovered_textures};write(out/'manifest.json',manifest)
 print(json.dumps({'forms':reports,'dependencies':len(dependencies),'warnings':manifest['warnings'],'check':a.check},ensure_ascii=False,indent=2))
 if any('NGUI'not in w for w in warnings):raise SystemExit(1)
if __name__=='__main__':main()
