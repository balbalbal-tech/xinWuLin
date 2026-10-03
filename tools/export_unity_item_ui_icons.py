#!/usr/bin/env python3
"""Copy verified original initial-item icons; keep trimmed-sprite padding.

Consumes the separately audited native item-icon sidecar, verifies every source
asset and meta hash, and never modifies that sidecar or Unity source.
"""
from pathlib import Path
import argparse,json,hashlib,shutil
def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
def main():
 p=argparse.ArgumentParser();p.add_argument('--source',type=Path,required=True);p.add_argument('--target',type=Path,default=Path(__file__).resolve().parents[1]);p.add_argument('--check',action='store_true');a=p.parse_args();catalog=a.target/'server/data/unity_item_icons.json';data=json.loads(catalog.read_text());out=a.target/'client/assets/ui/source';out.mkdir(parents=True,exist_ok=True);icons={};items={};dependencies={}
 for record in data['records']:
  atlas=record['iconAtlas'];name=record['iconResource']['strFile'];key=atlas['name']+':'+name
  for field in ['prefab','material','texture']:
   asset=atlas[field];path=a.source/asset['source']
   if sha(path)!=asset['sha256']or sha(Path(str(path)+'.meta'))!=asset['metaSha256']:raise ValueError('source hash mismatch '+str(path))
  rect=atlas['rect'];pad=atlas['padding'];size=atlas['logicalSize'];sprite=atlas['sprite']
  if sprite['name']!=name or rect!=[sprite[k]for k in ['x','y','width','height']]:raise ValueError('source icon binding mismatch')
  if size!={'width':rect[2]+pad['left']+pad['right'],'height':rect[3]+pad['top']+pad['bottom']}:raise ValueError('source padding mismatch')
  texture=atlas['texture'];path=a.source/texture['source'];filename=path.stem+'_'+texture['sha256'][:10]+path.suffix.lower();dest=out/filename
  if dest.exists():
   if sha(dest)!=texture['sha256']:raise ValueError('altered target texture '+filename)
  elif a.check:raise ValueError('missing target texture '+filename)
  else:shutil.copyfile(path,dest)
  route='res://assets/ui/source/'+filename;dependencies[route]=texture
  icon={'texture':route,'rect':rect,'padding':[pad[k]for k in ['left','top','right','bottom']],'logicalSize':[size['width'],size['height']],'sourceAtlas':atlas['prefab']['source'],'sourceTextureSha256':texture['sha256']}
  if key in icons and icons[key]!=icon:raise ValueError('ambiguous atlas sprite '+key)
  icons[key]=icon;items[str(record['itemTypeID'])]={'iconId':record['itemIconId'],'key':key}
 result={'formatVersion':1,'sourceCommit':'10997606fbcb870f23762487239e6a5fa9f7db72','sourceCatalog':'server/data/unity_item_icons.json','sourceCatalogSha256':sha(catalog),'items':items,'icons':icons,'dependencies':dependencies,'coordinates':'original NGUI top-left pixel rectangle; logical dimensions retain all source padding'};encoded=(json.dumps(result,ensure_ascii=False,indent=2)+'\n').encode();target=out/'runtime-item-icons.json'
 if a.check:
  if not target.exists()or target.read_bytes()!=encoded:raise ValueError('stale native icon mapping')
 else:target.write_bytes(encoded)
 print(json.dumps({'status':'PASS'if a.check else 'EXPORTED','items':len(items),'icons':len(icons),'textures':len(dependencies),'sourceCatalogSha256':sha(catalog),'sourcePaddingPreserved':True},ensure_ascii=False))
if __name__=='__main__':main()
