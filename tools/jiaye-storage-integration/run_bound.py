#!/usr/bin/env python3
"""Serial bounded execution with actual pre/post source and binary identity capture."""
import datetime,hashlib,json,os,pathlib,shutil,subprocess,sys
root=pathlib.Path(__file__).resolve().parents[2]
label=sys.argv[1]; out=root/'validation/jiaye-storage-merged-r1'/label
out.mkdir(parents=True,exist_ok=False)
command=sys.argv[2:]; assert command
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def snap():
 if shutil.disk_usage(root).free<1024**3:raise RuntimeError('free_disk_below_1GiB')
 sources=[];bins=[]
 for name in ('server-business','server','shared','client','tests','tools','scripts','config','runtime'):
  for p in (root/name).rglob('*'):
   if not p.is_file():continue
   parts=p.relative_to(root).parts
   if '__pycache__' in parts:continue
   if any(v in parts for v in ('bin','obj','.godot')):
    if p.suffix in ('.dll','.pdb','.so') and 'obj' not in parts:bins.append({'path':p.relative_to(root).as_posix(),'sha256':sha(p),'bytes':p.stat().st_size})
   elif name!='runtime':sources.append({'path':p.relative_to(root).as_posix(),'sha256':sha(p),'bytes':p.stat().st_size})
 external=[]
 for key in ('JX2_MAPS_INPUT','JX2_NATIVE_INPUT'):
  value=os.environ.get(key)
  if value:
   p=pathlib.Path(value);external.append({'role':key,'name':p.name,'sha256':sha(p),'bytes':p.stat().st_size})
 return {'external':external,'capturedUtc':datetime.datetime.now(datetime.timezone.utc).isoformat(),'sources':sorted(sources,key=lambda x:x['path']),'binaries':sorted(bins,key=lambda x:x['path']),'freeBytes':shutil.disk_usage(root).free}
pre=snap();(out/'inputs-before.json').write_text(json.dumps(pre,indent=2)+'\n')
exe=pathlib.Path(shutil.which(command[0]) or command[0]).resolve();start=datetime.datetime.now(datetime.timezone.utc).isoformat()
with (out/'run.log').open('w') as log:
 p=subprocess.run(command,cwd=root,stdout=log,stderr=subprocess.STDOUT)
post=snap();(out/'inputs-after.json').write_text(json.dumps(post,indent=2)+'\n')
result={'label':label,'startedUtc':start,'finishedUtc':datetime.datetime.now(datetime.timezone.utc).isoformat(),'exitCode':p.returncode,'tool':{'name':exe.name,'sha256':sha(exe)},'sourceUnchanged':pre['sources']==post['sources'],'binariesUnchanged':pre['binaries']==post['binaries'],'commandKind':'build' if 'build' in command else 'execution','logSha256':sha(out/'run.log')}
(out/'execution.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result));sys.exit(p.returncode)
