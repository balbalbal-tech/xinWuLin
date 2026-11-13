"""Read-only source/log/excerpt validation. Does not launch a compiler or a game."""
from pathlib import Path
import json,hashlib,importlib.util,argparse,copy
ROOT=Path(__file__).resolve().parent
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def load(p):return json.loads(Path(p).read_text())
def module(name):
 spec=importlib.util.spec_from_file_location(name,ROOT/(name+'.py'));m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m);return m
def check(p,r):
 assert Path(p).stat().st_size==r['bytes']and sha(p)==r['sha256'],str(p)
def validate_record_data(r):
 assert r['schema']=='world-map-portal-intent-recorded-v1'
 a=r['pure30'];b=r['known_Client_compile']
 assert a['status']=='PASSED'and a['rows']==30 and len(a['stages'])==2
 assert b['status']=='PASSED_COMPILE_ONLY'and b['fixed_base']=='f75f73c9c05a37b211e080657a943261e416431e'
 assert b['source_inputs']==1532 and b['support_inputs']==1 and b['references']==167 and b['generated_sources']==2480
 assert b['info_CS9258']==12 and b['warnings']==b['errors']==0
 assert b['output_DLL_executed']is False and b['loaded_MVID_observed']is False
 assert r['portable_recipe_executed']is False
 assert a['original_receipt_sha256']=='c0eff5623a8863af47d344b07baf97d190a171bf39cfc4d4712d3a933a8b7a16'
 assert b['original_receipt_sha256']=='2296e5d280959fc836f2f4228cd6b09cedc6eec2e9ccfd14087a4b567a8298b5'
 for item in [a,b]:
  for stage in item['stages']:
   assert stage['exit_code']==0 and stage['termination_reason']is None and stage['process_group_closed']is True
 return True
def source_check(repo):
 bind=load(ROOT/'SOURCE-BINDING.json')
 assert sha(ROOT/'SOURCE-BINDING.json')=='b73d94dc10537d369d66a019c7769ee075585b29a3ba07add6381b2d81de7ef0'
 for row in bind['files']:check(repo/row['path'],row)
 for row in bind['test_inputs']:check(ROOT/row['path'],row)
 for path,pairs in bind['patches'].items():
  text=(repo/path).read_text()
  for before,after in reversed(pairs):
   assert text.count(after)==1;text=text.replace(after,before)
  assert hashlib.sha256(text.encode()).hexdigest()==bind['before_hashes'][path]
 return bind
def run(repo):
 bind=source_check(repo)
 assert sha(ROOT/'RECORDED.json')=='73fe04737033107690bb1d9cb15c67f642d26e869e7dc31ea7814f5e0d78374f'
 record=load(ROOT/'RECORDED.json');validate_record_data(record)
 for item in [record['pure30'],record['known_Client_compile']]:
  for stage in item['stages']:
   for log in stage['logs']:check(ROOT/log['path'],log)
 oracle=module('compare_output');result=oracle.compare(oracle.decode((ROOT/'logs/projection-run.stdout.log').read_text()))
 stdout=(ROOT/'logs/client-compile.stdout.projected.log').read_text()
 assert stdout.count('$SOURCE_ROOT/')==12 and len(stdout.splitlines())==12
 assert all(': info CS9258:'in l for l in stdout.splitlines())
 assert all(line.startswith('$SOURCE_ROOT/')for line in stdout.splitlines())
 check(ROOT/'generated-bridges.json',record['bridge_excerpt_file'])
 bridges=load(ROOT/'generated-bridges.json');assert len(bridges)==4
 data={}
 keys={'ScriptProperties':'properties','ScriptMethods':'methods','ScriptSerialization':'serialization','ScriptPath':'path'}
 for row in bridges:
  previous=0;text=''
  for section in row['sections']:
   assert previous<section['first_line']<=section['last_line'];previous=section['last_line']
   assert len(section['text'].splitlines())==section['last_line']-section['first_line']+1
   assert hashlib.sha256(section['text'].encode()).hexdigest()==section['sha256']
   text+=section['text']
  data[keys[row['kind']]]=text
 module('check_bridges').validate_view(data)
 return {'status':'RECORDED_SOURCE_LOGS_EXCERPTS_VERIFIED','actual_pure_rows':result['rows'],'known_Client_compile_only':True,'native_Main_UI_runtime':False,'source_files_checked':len(bind['files']),'logs_checked':6,'exact_generated_excerpt_files':4,'portable_recipe_executed':False,'later_MapLoader_not_in_compile':True}
def models():
 r=load(ROOT/'RECORDED.json');bad=[]
 for key,value in [('rows',29),('status','PLANNED')]:
  x=copy.deepcopy(r);x['pure30'][key]=value;bad.append(x)
 x=copy.deepcopy(r);x['known_Client_compile']['output_DLL_executed']=True;bad.append(x)
 x=copy.deepcopy(r);x['known_Client_compile']['fixed_base']=load(ROOT/'SOURCE-BINDING.json')['publication_base'];bad.append(x)
 x=copy.deepcopy(r);x['known_Client_compile']['stages'][0]['exit_code']=1;bad.append(x)
 for x in bad:
  try:validate_record_data(x)
  except AssertionError:pass
  else:raise AssertionError('bad record accepted')
 return {'record_negative_models':len(bad),'oracle_negative_models':module('compare_output').selftest()['negative_models'],'new_CSharp_execution':False}
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--repo',type=Path,default=ROOT.parents[1]);p.add_argument('--self-test',action='store_true');a=p.parse_args()
 print(json.dumps(models()if a.self_test else run(a.repo.resolve()),ensure_ascii=False,indent=2))
