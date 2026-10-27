import copy,json
from pathlib import Path
import source_pose_math as m
f,source_error=m.load_fixture();checks=[]
def sample(source,t=.23):
 clip=f['clips'][source];hero=source=='act_k1_m1';bones={}
 for (name,kind),v in m.expected_pose(clip,t,hero).items():bones.setdefault(name,{'name':name})[kind]=v
 return {'source':source,'sampler':{'age':t,'boundTracks':123,'finished':False} if hero else None,'animation':None if hero else {'name':clip['importedAlias'],'playing':True,'position':t,'length':1,'tracks':m.import_contract()['clips'][clip['importedAlias']]['tracks'],'channels':copy.deepcopy(m.import_contract()['clips'][clip['importedAlias']]['channels'])},'skeletons':[{'bones':list(bones.values())}],'nodes':[]}
def verify(s):return m.compare_sample(s,f['clips'][s['source']],s['source']=='act_k1_m1')
for source in f['clips']:
 s=sample(source);verify(s);checks.append(source+'_synthetic_numeric_positive')
 for field,value in [('position',[9,9,9]),('rotation',[0,0,0,0]),('scale',[2,2,2])]:
  q=copy.deepcopy(s);q['skeletons'][0]['bones'][0][field]=value
  try:verify(q)
  except AssertionError:checks.append(source+'_'+field+'_rejected')
  else:raise AssertionError('bad pose accepted')
 for mutate in [lambda q:q.update(skeletons=[]),lambda q:q['skeletons'][0]['bones'].pop()]:
  q=copy.deepcopy(s);mutate(q)
  try:verify(q)
  except AssertionError:checks.append(source+'_missing_bindings_rejected')
  else:raise AssertionError('missing pose accepted')
for source in ['hit_181','die_267']:
 for field,value in [('tracks',99),('playing',False)]:
  s=sample(source);s['animation'][field]=value
  try:verify(s)
  except AssertionError:checks.append(source+'_bad_runtime_'+field)
  else:raise AssertionError('runtime contract accepted')
r={'status':'PASS','checks':checks,'count':len(checks),'sourceToGltfMaximumError':source_error,'syntheticNotEngineEvidence':True};Path(__file__).with_name('source-math-tests.json').write_text(json.dumps(r,indent=2)+'\n');print('PASS',len(checks))
