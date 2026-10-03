#!/usr/bin/env python3
"""Generate synthetic-only C# vectors from two pinned, self-written static references."""
import argparse,hashlib,importlib.util,json,sys
from pathlib import Path
p=argparse.ArgumentParser(description=__doc__);p.add_argument('--authority-root',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
SHAS={'selector':'5b334e47af6fa79a1c9b4e879f03660e32be4aedaacf4c727df089798dc50917','ini':'b07c8b768615f6d22ed45d273975fd0d91ab8e716cf0472998f13a5d1909a9c1'}
def load(name,path):
 assert hashlib.sha256(path.read_bytes()).hexdigest()==SHAS[name], 'reference SHA mismatch'
 spec=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(spec);sys.modules[name]=m;spec.loader.exec_module(m);return m
s=load('selector',a.authority_root/'config-selector/selector_reference.py');ini=load('ini',a.authority_root/'config-loading/config_reference.py')
P=b'\\settings\\npcs.txt'
def config(switch=1,count=1,paths=None):
 data=b'[Main]\n'+(b'' if switch is None else b'Switch='+str(switch).encode()+b'\n')+b'[FilePath_X]\nCount='+str(count).encode()+b'\n'
 for i,v in (paths if paths is not None else {1:P}).items():data+=b'X_'+str(i).encode()+b'='+v+b'\n'
 return data
ON=config();OFF=config(0)
def parse(raw):
 if raw is None:return None
 k=ini.KIniFile(raw);status,mode=k.get_integer(b'Main',b'Switch',0);_,count=k.get_integer(b'FilePath_X',b'Count',0)
 paths={i:k.get_string(b'FilePath_X',f'X_{i}'.encode(),b'',256) for i in range(1,count+1)}
 return s.RecoveredConfig(status,mode,count,paths)
def observation(raw):return {'kind':'missing'} if raw is None else {'kind':'opened','rawHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest()}
def loadstep(path=P,obs=(),**kwargs):return dict(op='load',path=path,obs=list(obs),**kwargs)
cases=[]
def case(name,steps):
 obj=s.KAesSelector();output=[]
 for st in steps:
  row=dict(op=st['op'])
  if st['op']=='load':
   row.update(pathHex=st['path'].hex(),observations=[observation(o) for o in st['obs']])
   options={k:v for k,v in st.items() if k not in ('op','path','obs')};row.update(options)
   result=obj.recovered_load_decision(st['path'],[parse(o) for o in st['obs']],**options);row['result']=result
  elif st['op']=='initialize':
   row['observation']=observation(st['raw']);row['result']=obj.recovered_initialize(parse(st['raw']))
  elif st['op']=='select-null':row['result']=obj.recovered_select(None,lambda:parse(ON))
  else:raise ValueError('unknown operation')
  row['state']=dict(inited=obj.inited,decodeMode=obj.decode_mode,pathCount=len(obj.paths),attempts=obj.init_attempts)
  output.append(row)
 cases.append(dict(id=name,steps=output))
case('cold-default',[])
case('pinned-Switch0-control-projection',[loadstep(obs=[OFF])])
case('exact-enabled',[loadstep(obs=[ON])])
case('no-extension-guess',[loadstep(b'\\settings\\another.txt',[ON])])
case('listed-bin',[loadstep(b'\\settings\\listed.bin',[config(paths={1:b'\\settings\\listed.bin'})])])
for i,path in enumerate([P.upper(),P.replace(b'\\',b'/'),P[1:],b' '+P,P+b' ',P+b'.extra']):case(f'exact-bytes-{i}',[loadstep(path,[ON])])
case('missing-config-repeated',[loadstep(obs=[None,None]),loadstep(obs=[None,None])])
case('missing-switch',[loadstep(obs=[config(None)])])
for val in (0,-1,2,2147483647):case(f'switch-{val}',[loadstep(obs=[config(val)])])
for val in (0,-1,-2147483648):case(f'count-{val}',[loadstep(obs=[config(1,val)])])
case('skip-empty-and-missing',[loadstep(obs=[config(1,3,{2:b'',3:P})])])
longpath=b'\\'+b'x'*255
case('truncate-miss',[loadstep(longpath,[config(paths={1:longpath})])])
case('truncate-match',[loadstep(longpath[:255],[config(paths={1:longpath})])])
case('cached-no-refresh',[loadstep(obs=[OFF]),loadstep(obs=[ON])])
case('stream-retry-flag-frozen',[loadstep(obs=[None,ON]),loadstep(obs=[])])
case('table-open-failed',[loadstep(obs=[ON],table_open=False)])
case('empty-missing',[loadstep(obs=[None,ON],byte_count=0)])
case('empty-selected',[loadstep(obs=[ON],byte_count=0)])
case('short-read',[loadstep(obs=[None,ON],read_success=False)])
case('writable',[loadstep(obs=[ON],writable=True)])
case('direct-null',[dict(op='select-null')])
case('direct-repeat-missing-switch',[dict(op='initialize',raw=ON),dict(op='initialize',raw=config(None))])
case('blank-switch',[loadstep(obs=[b'[Main]\nSwitch=\n[FilePath_X]\nCount=1\nX_1='+P])])
case('wrong-section-case',[loadstep(obs=[b'[MAIN]\nSwitch=1\n[FilePath_X]\nCount=1\nX_1='+P])])
case('numeric-prefix',[loadstep(obs=[b'[Main]\nSwitch=1tail\n[FilePath_X]\nCount=1garbage\nX_1='+P])])
case('non-ascii-path',[loadstep(b'\\settings\\\xff.bin',[config(paths={1:b'\\settings\\\xff.bin'})])])
doc=dict(schema=1,oracle='NEW pinned Python references; synthetic config bytes only; not original GS execution',referenceCommit='dbdf1043f79fb050ec18a28dabc86796e448d967',referenceSha256=SHAS,cases=cases)
a.output.write_text(json.dumps(doc,indent=2)+'\n');print(len(cases),'cases',sum(len(c['steps']) for c in cases),'steps',hashlib.sha256(a.output.read_bytes()).hexdigest())
