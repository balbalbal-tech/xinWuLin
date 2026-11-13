"""Original result-check functions, exact source spans; original precomputed counts remain in CONTRACT."""
import copy,re
def result_check(q,c,mode,oracle):
 assert set(q)=={'schema','mode','status','checks','check_count','observations','matrix','regression','oracle_before_sha256','oracle_candidate_sha256','baseline_sha256','error','native_executed','network_executed','scope'}
 assert q['schema']==1 and q['mode']==mode and q['status']==c['statuses'][mode] and q['error']is None
 assert q['checks']==c['checks'][mode] and q['check_count']==len(c['checks'][mode])
 assert q['observations']==[dict(Label=x,Assertions=n)for x,n in zip(c['checks'][mode],c['assertions'][mode])]
 assert q['native_executed']is False and q['network_executed']is False and q['scope']==c['result_scope']
 assert q['oracle_before_sha256']==c['oracles']['before']['sha256'] and q['oracle_candidate_sha256']==c['oracles']['candidate']['sha256']
 expected={k:oracle[k]for k in ['checks','observations','matrix','check_count']}
 assert q['regression']==expected and expected['check_count']==12
 assert [x['Id']for x in q['matrix']]==c['scenario_ids']
 for x in q['matrix']:
  assert set(x)==set(c['observation_fields'])
  assert x['EventCalls']==0 and x['StartSubscribers']==x['CancelSubscribers']==1 and x['InputEditable']is False
  assert x['CountText']==x['InputText'] and x['SliderTooltip']==x['Text'] and x['StartTooltip'].startswith(x['Text']+'\nNEW 数量')
  for k in ['StartDisabled','CancelDisabled','AddDisabled','SubtractDisabled']:assert type(x[k])is bool
  assert type(x['Fill'])in(int,float)and 0<=x['Fill']<=1
 if mode=='before':assert q['baseline_sha256']is None
 else:assert isinstance(q['baseline_sha256'],str)and re.fullmatch('[0-9a-f]{64}',q['baseline_sha256'])

def pair_check(before,after,c,oracle):
 result_check(before,c,'before',oracle);result_check(after,c,'candidate',oracle)
 for old,new in zip(before['matrix'],after['matrix']):
  line=c['line_by_scenario'].get(old['Id'],'');suffix='\n'+line if line else ''
  assert new['Display']==old['Display']+suffix
  assert new['Text']==old['Text']+suffix
  assert new['StartTooltip']==old['StartTooltip'].replace(old['Text'],old['Text']+suffix)
  rest=copy.deepcopy(new)
  for k in ['Display','Text','StartTooltip','SliderTooltip']:rest[k]=old[k]
  assert rest==old
 b={x['Id']:x for x in before['matrix']};a={x['Id']:x for x in after['matrix']}
 for key,missing in [('craft_interrupted','制造中断'),('craft_inventory_full','行囊已满')]:
  assert b[key]['Display']=='已取消制造'and missing not in b[key]['Text']and b[key]['StartDisabled']is False
  assert a[key]['Display']=='已取消制造\n'+c['reasons'][key]
 assert a['current-and-history']['Display']=='当前不可制作：精力不足\n已取消制造\n上次制造已取消：行囊已满'
 assert a['craft_cancelled']['Display']=='已取消制造\n上次制造已取消'
 assert a['craft_interrupted']['Display']=='已取消制造\n上次制造已取消：制造中断'

def selftest(c,oracle):
 # Synthetic shape models only, never reported as C# execution.
 q=dict(schema=1,mode='candidate',status=c['statuses']['candidate'],checks=c['checks']['candidate'],check_count=12,
 observations=[dict(Label=x,Assertions=n)for x,n in zip(c['checks']['candidate'],c['assertions']['candidate'])],
 matrix=[],regression={k:oracle[k]for k in ['checks','observations','matrix','check_count']},
 oracle_before_sha256=c['oracles']['before']['sha256'],oracle_candidate_sha256=c['oracles']['candidate']['sha256'],
 baseline_sha256='a'*64,error=None,native_executed=False,network_executed=False,scope=c['result_scope'])
 for name in c['scenario_ids']:
  row={k:''for k in c['observation_fields']};row.update(Id=name,Display='x',Text='x',SliderTooltip='x',StartTooltip='x\nNEW 数量1',
   EventCalls=0,StartSubscribers=1,CancelSubscribers=1,InputEditable=False,StartDisabled=False,CancelDisabled=False,AddDisabled=False,SubtractDisabled=False,Fill=0)
  q['matrix'].append(row)
 result_check(q,c,'candidate',oracle)
 mutations=[
 ('status',lambda x:x.update(status='PASS')),('checks',lambda x:x['checks'].reverse()),('count',lambda x:x.update(check_count=11)),
 ('assertion',lambda x:x['observations'][0].update(Assertions=0)),('matrix-missing',lambda x:x['matrix'].pop()),
 ('matrix-duplicate',lambda x:x['matrix'].__setitem__(1,x['matrix'][0])),('event',lambda x:x['matrix'][0].update(EventCalls=1)),
 ('subscription',lambda x:x['matrix'][0].update(StartSubscribers=2)),('editable',lambda x:x['matrix'][0].update(InputEditable=True)),
 ('tooltip',lambda x:x['matrix'][0].update(SliderTooltip='bad')),('bool',lambda x:x['matrix'][0].update(CancelDisabled=0)),
 ('fill',lambda x:x['matrix'][0].update(Fill=2)),('regression-check',lambda x:x['regression']['checks'].pop()),
 ('regression-value',lambda x:x['regression']['matrix'][0].update(Display='bad')),('old-before-sha',lambda x:x.update(oracle_before_sha256='b'*64)),
 ('old-candidate-sha',lambda x:x.update(oracle_candidate_sha256='b'*64)),('baseline',lambda x:x.update(baseline_sha256=None)),
 ('native',lambda x:x.update(native_executed=True)),('network',lambda x:x.update(network_executed=True)),
 ('scope',lambda x:x.update(scope='network accepted')),('error',lambda x:x.update(error='failure')),('unknown-field',lambda x:x.update(extra=True))]
 for name,mutate in mutations:
  bad=copy.deepcopy(q);mutate(bad)
  try:result_check(bad,c,'candidate',oracle)
  except AssertionError:pass
  else:raise AssertionError('accepted '+name)
 return len(mutations)

