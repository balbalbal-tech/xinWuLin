from pathlib import Path
import json,hashlib,argparse,copy
HERE=Path(__file__).resolve().parent
load=lambda p:json.loads(Path(p).read_text())
def need(v,m):
 if not v:raise AssertionError(m)
def validate(receipt,result,expected,artifacts,logs):
 need(receipt['status']=='PASSED' and receipt['protected_inputs_unchanged'] is True,'receipt')
 need(receipt['seconds']<=60 and len(receipt['commands'])==2,'bounded two stages')
 for stage,name in zip(receipt['commands'],['compile','checks']):
  need(stage['name']==name and stage['exit_code']==0 and stage['termination_reason'] is None and stage['process_group_closed'] is True,'closed stage')
  for kind in ['stdout','stderr']:
   b=logs[name+'.'+kind+'.log'];need(len(b)==stage[kind+'_bytes']and hashlib.sha256(b).hexdigest()==stage[kind+'_sha256'],'exact log')
 need(logs['compile.stdout.log']==logs['compile.stderr.log']==logs['checks.stderr.log']==b'','empty diagnostics')
 groups=[dict(name=n,assertions=c)for n,c in expected['groups']]
 need(result==dict(status='PASS',groups=groups,assertions=80,network=False,host=False,authentication=False,store=False,native=False),'exact result')
 lines=logs['checks.stdout.log'].decode().splitlines();need(lines[:6]==['CHECK '+n+' '+str(c)for n,c in expected['groups']]and len(lines)==7 and json.loads(lines[-1])==result,'exact output')
 need(sum(x['assertions']for x in groups)==80 and artifacts['compiled_sources']==34 and artifacts['BCL_references']==163,'counts')
 need(artifacts['diagnostics']==dict(info=0,warnings=0,errors=0),'diagnostics')
 need([{**x,'path':Path(x['path']).name}for x in receipt['outputs']]==artifacts['outputs'],'artifact identities')
def run(repo=None):
 content=load(HERE/'CONTENT.json');root=HERE.parents[1]
 for x in content:
  b=(root/x['path']).read_bytes();need(len(b)==x['bytes'] and hashlib.sha256(b).hexdigest()==x['sha256'],'public content '+x['path'])
 e=load(HERE/'evidence/expected.json');r=load(HERE/'evidence/receipt.json')['record'];a=load(HERE/'evidence/artifacts.json');v=load(HERE/'evidence/result.json');logs={p.name:p.read_bytes()for p in (HERE/'evidence').glob('*.log')if not p.name.startswith('prior-')}
 validate(r,v,e,a,logs)
 cases=[('status',lambda x:x[0].update(status='FAILED')),('closed',lambda x:x[0]['commands'][0].update(process_group_closed=False)),('exit',lambda x:x[0]['commands'][1].update(exit_code=1)),('result',lambda x:x[1].update(assertions=79)),('network',lambda x:x[1].update(network=True)),('count',lambda x:x[3].update(compiled_sources=33)),('diagnostics',lambda x:x[3]['diagnostics'].update(warnings=1)),('log',lambda x:x[4].update({'checks.stdout.log':b'PASS\n'})),('artifact',lambda x:x[3]['outputs'][0].update(sha256='0'*64)),('timeout',lambda x:x[0].update(seconds=61))]
 for label,mutate in cases:
  x=copy.deepcopy([r,v,e,a,logs]);mutate(x)
  try:validate(*x)
  except AssertionError:pass
  else:raise AssertionError('negative accepted '+label)
 f=load(HERE/'evidence/prior-failure.json');need(f['fixture_run'] is False and f['outputs_absent'] is True and 'CS0246' in (HERE/'evidence/prior-compile.stdout.log').read_text(),'prior failure retained')
 if repo:
  s=load(HERE/'evidence/source.json')
  for x in s['baseline']['files']+[s['candidate']]:
   b=(Path(repo)/x['path']).read_bytes();need(len(b)==x['bytes']and hashlib.sha256(b).hexdigest()==x['sha256'],'exact source '+x['path'])
 return dict(status='SAVED_RECORD_CONSISTENCY',groups=6,assertions_recorded=80,negative_record_models=10,CSharp_executed=False,PE_inspected=False,exact_source_gate=repo is not None)
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--repo');args=p.parse_args();print(json.dumps(run(args.repo),indent=2))
