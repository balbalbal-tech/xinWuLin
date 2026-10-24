#!/usr/bin/env python3
"""Derive fresh helper fixtures from supplied exact inputs; never edits original source."""
import copy,json,pathlib,subprocess,sys,tempfile
if len(sys.argv)!=4:raise SystemExit('envelope spec source-root')
helper=pathlib.Path(__file__).resolve().parents[2]/'tools/source-contract-preparation/attach_text_preview_input.py'
envelope=pathlib.Path(sys.argv[1]).resolve();spec=json.loads(pathlib.Path(sys.argv[2]).read_text());source=pathlib.Path(sys.argv[3]).resolve();checks=0
with tempfile.TemporaryDirectory(prefix='fixed-text-helper-') as d:
 root=pathlib.Path(d)
 def run(value,ok):
  global checks
  number=checks;file=root/f'spec-{number}.json';file.write_text(value if isinstance(value,str) else json.dumps(value,ensure_ascii=False));out=root/f'out-{number}'
  result=subprocess.run([sys.executable,str(helper),'--envelope',str(envelope),'--spec',str(file),'--source-root',str(source),'--output-dir',str(out)],capture_output=True)
  assert (result.returncode==0)==ok,(number,result.stderr.decode())
  assert ok or not out.exists(),number
  checks+=1
 run(spec,True)
 for field,value in [('profile','unknown'),('sourceRevisionSha1','0'*40),('version',True),('bindings',[])]:
  bad=copy.deepcopy(spec);bad[field]=value;run(bad,False)
 bad=copy.deepcopy(spec);bad['extra']=1;run(bad,False)
 bad=copy.deepcopy(spec);bad['bindings'].append(copy.deepcopy(bad['bindings'][0]));run(bad,False)
 for field,value in [('originIdentitySha256','A'*64),('scriptVirtualPath','\\script\\wrong.lua')]:
  bad=copy.deepcopy(spec);bad['bindings'][0][field]=value;run(bad,False)
 for field,value in [('sha256','0'*64),('path','../escape.lua'),('path','/absolute.lua')]:
  bad=copy.deepcopy(spec);bad['bindings'][0]['script'][field]=value;run(bad,False)
 run(json.dumps(spec).replace('"version": 1','"version": 1, "version": 1',1),False)
 run(json.dumps(spec).replace('"version": 1','"version": NaN',1),False)
 print(json.dumps({'passed':True,'checks':checks,'originalInputsUnmodified':True}))
