#!/usr/bin/env python3
"""Static provenance checks, separate from Godot rendering/interaction tests."""
from pathlib import Path
import argparse,json,hashlib
from convert_source_ui import FORM_SOURCES,read_docs,ref
def main():
 p=argparse.ArgumentParser();p.add_argument('--source',type=Path,required=True);p.add_argument('--target',type=Path,default=Path(__file__).resolve().parents[1]);a=p.parse_args();out=a.target/'client/assets/ui/source';checks=0;forms=[]
 def check(value,message):
  nonlocal checks
  if not value:raise AssertionError(message)
  checks+=1
 for name,sourcepath in FORM_SOURCES.items():
  path=a.source/sourcepath;docs=read_docs(path);actual=json.loads((out/(name+'.json')).read_text());gos={str(i):o for i,o in docs.items()if o['class']==1}
  check(actual['source']==sourcepath and actual['sha256']==hashlib.sha256(path.read_bytes()).hexdigest(),'source hash '+name)
  check(len(gos)==len(actual['nodes']),'source nodes '+name)
  for n in actual['nodes']:
   o=gos[n['id']];go=o['data'];components=[(ref(c['component']),docs[ref(c['component'])])for c in go['m_Component']if ref(c['component'])in docs];tid,t=next((i,c['data'])for i,c in components if c['class']in (4,224));transform=dict(t);transform['_fileId']=str(tid)
   check(n['name']==str(go['m_Name'])and n['active']==bool(go['m_IsActive'])and n['line']==o['line'],'source identity '+n['id'])
   check(n['transform']==transform,'source hierarchy/layout '+n['id']);expected=[(i,c)for i,c in components if c['class']not in (4,224)];check(len(expected)==len(n['components']),'source components '+n['id'])
   for (cid,c),result in zip(expected,n['components']):check(result['id']==str(cid)and result['serialized']==c['data']and result['class']==c['class'],'source component fields '+str(cid))
  forms.append({'form':name,'nodes':len(actual['nodes']),'components':sum(len(n['components'])for n in actual['nodes']),'sha256':actual['sha256']})
 manifest=json.loads((out/'manifest.json').read_text())
 for route,dep in manifest['dependencies'].items():
  check(hashlib.sha256((a.source/dep['source']).read_bytes()).hexdigest()==dep['sha256']==hashlib.sha256((a.target/'client'/route.removeprefix('res://')).read_bytes()).hexdigest(),'unaltered source dependency '+route)
 for name in ['GameUi.Source.cs','GameUi.SourcePanels.cs']:
  code=(a.target/'client/UI'/name).read_text();check('Ui.Panel('not in code and 'Ui.Card('not in code,'no handmade visible layout '+name)
 print(json.dumps({'status':'PASS','checks':checks,'forms':forms,'dependencyCount':len(manifest['dependencies']),'warnings':manifest['warnings'],'scope':'static serialized fields, source dependency bytes and routes; no GUI or TCP claim'},ensure_ascii=False,indent=2))
if __name__=='__main__':main()
