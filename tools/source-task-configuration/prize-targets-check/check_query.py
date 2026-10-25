#!/usr/bin/env python3
"""Bounded task-only adapter checks. Optional old reader proves existing JSON parity."""
import importlib.util,json,subprocess,sys,tempfile
from pathlib import Path
root,host,resources,output=map(lambda x:Path(x).absolute(),sys.argv[1:5])
old=Path(sys.argv[5]).absolute() if len(sys.argv)>5 else None
spec=importlib.util.spec_from_file_location('task_query',root/'tools/source-configuration-query/query.py');q=importlib.util.module_from_spec(spec);spec.loader.exec_module(q)
checks=0;cases=[]
def check(value,label):
 global checks
 checks+=1
 if not value:raise AssertionError(label)
def direct(reader,view,task,path=resources):
 done=subprocess.run(['dotnet',str(reader),'task',view,str(task),str(path)],capture_output=True,check=False)
 check(done.returncode in (0,2),'typed exit')
 value=json.loads(done.stdout);check(value['runtimeAcceptance']=='not-evaluated-not-implied','no runtime acceptance')
 return value
for task in (102,924,261,2147483647):
 value=direct(host,'prize-targets',task)
 wrapped=q.execute(root,'task',dict(id=str(task),view='prize-targets',resource_root=resources),host)
 check(wrapped['readerResult']==value['readerResult'],'direct/wrapper equality')
 check(wrapped['status']==value['status'],'direct/wrapper status')
 check(wrapped['gameplayExecuted'] is False and wrapped['grantsRuntimeAdmission'] is False,'wrapper no gameplay or admission')
 if task!=2147483647:
  check(value['readerResult']['runtimeEnabled'] is False and value['readerResult']['transactionAuthority'] is False,'source index disabled')
 else:check(value['status']=='NotFoundInPinnedScope' and value['readerResult']['tasks']==[],'unknown source main stays not-found')
 if task==102:
  task_view=value['readerResult']['tasks'][0]
  declaration=task_view['expressions'][0]['references'][0]['targetDeclarations'][0]
  check(len(declaration['targets'])==135 and declaration['configurationSupported'],'large Rand preserved')
 cases.append(dict(view='prize-targets',taskId=task,status=value['status']))
if old:
 for view,task in [('raw',261),('references',924),('finish-item-links',924),*[("finish-plan",i) for i in (924,949,1007,1009)]]:
  before=direct(old,view,task);after=direct(host,view,task)
  check(after==before,'exact existing direct JSON '+view+' '+str(task))
  cases.append(dict(view=view,taskId=task,status='exact-old-new-JSON-equal'))
with tempfile.TemporaryDirectory(prefix='task-prize-query-') as temp:
 missing=Path(temp)/'absent';partial=Path(temp)/'partial';partial.mkdir()
 check(direct(host,'prize-targets',261,missing)['status']=='BundleUnavailable','optional whole directory absence')
 check(direct(host,'prize-targets',261,partial)['status']=='ConfigurationIntegrityRejected','partial configuration not absence/default')
check('prize-targets' in q.VIEWS['task'],'additive view registered')
report=dict(status='PASS',checks=checks,cases=cases,baselineReaderSupplied=old is not None,
            gameplayExecuted=False,originalGsOrLuaExecuted=False,mutationExecuted=False,
            scope='task-only configuration query and exact existing view JSON compatibility')
output.write_text(json.dumps(report,indent=2)+'\n');print(json.dumps(dict(status='PASS',checks=checks,cases=len(cases))))
