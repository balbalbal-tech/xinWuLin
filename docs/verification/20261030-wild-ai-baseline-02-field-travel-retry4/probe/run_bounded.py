import argparse,os,pathlib,subprocess,signal,time,json,sys
p=argparse.ArgumentParser();p.add_argument('--timeout',type=int,required=True);p.add_argument('--total-mib',type=int,required=True);p.add_argument('--process-mib',type=int,required=True);p.add_argument('--log',required=True);p.add_argument('command',nargs=argparse.REMAINDER);a=p.parse_args();cmd=a.command
if cmd and cmd[0]=='--':cmd=cmd[1:]
env=dict(os.environ);env['DOTNET_GCHeapHardLimit']=hex(a.process_mib*1024*1024*3//4);env['DOTNET_CLI_USE_MSBUILD_SERVER']='0';env['DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER']='1'
start=time.monotonic();peak=0;maxproc=0;reason=None
with open(a.log,'w') as log:
 child=subprocess.Popen(cmd,stdout=log,stderr=subprocess.STDOUT,start_new_session=True,env=env)
 while child.poll() is None:
  usage=[]
  for d in pathlib.Path('/proc').iterdir():
   if not d.name.isdigit():continue
   try:
    stat=(d/'stat').read_text().split(') ',1)[1].split()
    if int(stat[2])!=child.pid:continue
    status=(d/'status').read_text();rss=next((int(x.split()[1]) for x in status.splitlines() if x.startswith('VmRSS:')),0)
    usage.append(rss)
   except (FileNotFoundError,PermissionError,ProcessLookupError):pass
  peak=max(peak,sum(usage));maxproc=max(maxproc,max(usage,default=0))
  if time.monotonic()-start>a.timeout:reason='timeout'
  elif sum(usage)>a.total_mib*1024:reason='group_rss_limit'
  elif max(usage,default=0)>a.process_mib*1024:reason='process_rss_limit'
  if reason:
   os.killpg(child.pid,signal.SIGTERM)
   try:child.wait(10)
   except subprocess.TimeoutExpired:os.killpg(child.pid,signal.SIGKILL)
   break
  time.sleep(.25)
 code=child.wait()
 # Retire only descendants of this owned session even after an ordinary failure.
 try:os.killpg(child.pid,signal.SIGKILL)
 except ProcessLookupError:pass
result={'exit':code,'bounded_failure':reason,'elapsed_seconds':round(time.monotonic()-start,2),'peak_group_rss_kib':peak,'peak_process_rss_kib':maxproc,'command':cmd}
pathlib.Path(a.log+'.result.json').write_text(json.dumps(result,indent=2));print(json.dumps(result));sys.exit(124 if reason else code)
