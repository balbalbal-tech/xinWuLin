#!/usr/bin/env python3
"""Read-only recorded evidence/source binding check. No C# process or write."""
import argparse,hashlib,json,pathlib
T=pathlib.Path(__file__).resolve().parent
def h(b):return hashlib.sha256(b).hexdigest()
def extract(s,start):
 a=s.index(start);o=s.index('{',a);d=0
 for i in range(o,len(s)):
  d+=(s[i]=='{')-(s[i]=='}')
  if d==0:return s[a:i+1]
 raise AssertionError(start)
def check(repo=None):
 b=json.loads((T/'SOURCE-BINDINGS.json').read_text());r=json.loads((T/'RECORDED.json').read_text())
 for p,sha in b['fixture_files'].items():assert h((T/'fixture'/p).read_bytes())==sha,p
 assert sorted(b['fixture_files'])==['ControllerMethods.cs','Facade.cs','Program.cs','Strike.cs']
 assert r['status']=='RECORDED_CONTROLLED_PASS' and r['groups']==3 and r['assertions']==10 and r['production_changes']==0
 assert r['protected_inputs_unchanged'] and r['input_pins']==384 and r['compile_sources']==4 and r['bcl_references']==163
 assert r['seconds']==1.251 and len(r['stage_results'])==2
 assert r['compiler_warning_count']==r['compiler_error_count']==0
 assert [s['name'] for s in r['stage_results']]==['compile','checks']
 for s in r['stage_results']:
  assert s['exit_code']==0 and s['termination_reason'] is None and s['process_group_closed']
  for stream in ['stdout','stderr']:
   data=(T/'logs'/(s['name']+'.'+stream+'.log')).read_bytes()
   assert h(data)==s[stream+'_sha256'] and len(data)==s[stream+'_bytes']
 assert (T/'logs/compile.stdout.log').read_bytes()==(T/'logs/compile.stderr.log').read_bytes()==b''
 assert (T/'logs/checks.stderr.log').read_bytes()==b''
 assert (T/'logs/checks.stdout.log').read_text().splitlines()==r['expected_stdout_lines']
 assert len(r['expected_stdout_lines'])==11 and all(x.startswith('PASS ') for x in r['expected_stdout_lines'][:10])
 assert r['expected_stdout_lines'][-1]=='RESULT groups=3 assertions=10 production_changes=0'
 assert len(r['outputs'])==2 and [x['name'] for x in r['outputs']]==['cue-age.dll','cue-age.pdb']
 assert r['stage_results'][1]['executed_input_sha256']==r['outputs'][0]['sha256']
 assert all(len(x['sha256'])==64 and x['bytes']>0 for x in r['outputs'])
 if repo:
  for x in b['production_sources']:
   data=(repo/x['path']).read_bytes()
   assert len(data)==x['bytes'] and h(data)==x['sha256'],x['path']
  s=(repo/'server-business/Online/FieldAi/NewMapScopedFieldAiController.cs').read_text()
  age=extract(s,'    internal bool TryGetCueAgeMilliseconds(');clock=extract(s,'    private bool Clock(')
  assert h(age.encode())==b['method_slices']['TryGetCueAgeMilliseconds'] and h(clock.encode())==b['method_slices']['Clock']
  assert (T/'fixture/ControllerMethods.cs').read_text()=='using System;\nnamespace Jianxia2.BusinessHost.ConfiguredWorld;\ninternal sealed partial class NewMapScopedFieldAiController\n{\n'+age+'\n'+clock+'\n}\n'
  s=(repo/'server-business/Online/FieldAi/NewFieldAiController.cs').read_text();dto=extract(s,'internal sealed record NewFieldAiStrike(')
  assert h(dto.encode())==b['strike_declaration_sha256']
  assert (T/'fixture/Strike.cs').read_text()=='using XinWuLin.All31SourceMonsters;\nnamespace Jianxia2.BusinessHost.ConfiguredWorld;\n'+dto+'\n'
 return {'recorded':'PASS','source_binding':'PASS' if repo else 'UNCHECKED','groups':3,'assertions':10,'production_changes':0}
if __name__=='__main__':
 a=argparse.ArgumentParser();a.add_argument('--repo',type=pathlib.Path);args=a.parse_args();print(json.dumps(check(args.repo),sort_keys=True))
