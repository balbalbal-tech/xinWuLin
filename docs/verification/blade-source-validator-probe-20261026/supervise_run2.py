import os,sys,json,time,pathlib,subprocess,selectors,signal,resource,datetime,hashlib
base=pathlib.Path('/workspace/scratch/82170c2f696a')
evidence=base/'audit-blade-runtime-initializers-20261026'
deploy=base/'semantic-integration-20261025/src/server-business/Online/bin/Release/net8.0'
log=evidence/'run2.log';result=evidence/'run2-result.json';process=evidence/'run2-process.json'
assert not any(p.exists() for p in (log,result,process)),'single_run2_only'
assert resource.getrlimit(resource.RLIMIT_FSIZE)[0]==resource.RLIM_INFINITY,'unexpected_inherited_file_limit'
assert hashlib.sha256((deploy/'ReadOnlyBladeAudit20261026.dll').read_bytes()).hexdigest()=='e87d6870d211094ddc6695978406b7e15a0565e3d1cd6adfc664938ee42b70a0'
command=[str(base/'recovery-20261024/sdk/dotnet'),'exec','--runtimeconfig',str(deploy/'Jianxia2.BusinessHost.runtimeconfig.json'),'--depsfile',str(deploy/'Jianxia2.BusinessHost.deps.json'),str(deploy/'ReadOnlyBladeAudit20261026.dll'),str(evidence/'input-manifest.json'),str(result)]
# Limit persistent captured output, not the runtime's anonymous/memory-backed files.
maximum=1024*1024;result_maximum=256*1024;timeout=110;grace=5
start=time.monotonic();started=datetime.datetime.now(datetime.timezone.utc).isoformat()
def child_limits(): resource.setrlimit(resource.RLIMIT_CORE,(0,0))
p=subprocess.Popen(command,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,start_new_session=True,preexec_fn=child_limits)
sel=selectors.DefaultSelector();sel.register(p.stdout,selectors.EVENT_READ)
read_bytes=saved=0;reason=None;terminated_at=None;killed=False
with log.open('xb') as output:
    while True:
        now=time.monotonic()
        if reason is None:
            if now-start>=timeout:reason='timeout'
            elif result.exists() and result.stat().st_size>result_maximum:reason='result_budget'
        if reason is not None and terminated_at is None:
            terminated_at=now
            try:os.killpg(p.pid,signal.SIGTERM)
            except ProcessLookupError:pass
        if terminated_at is not None and now-terminated_at>=grace and p.poll() is None and not killed:
            try:os.killpg(p.pid,signal.SIGKILL)
            except ProcessLookupError:pass
            killed=True
        ready=sel.select(0.1)
        for key,_ in ready:
            chunk=os.read(key.fd,65536)
            if not chunk:sel.unregister(key.fd);continue
            read_bytes+=len(chunk)
            room=maximum-saved
            if room>0:
                kept=chunk[:room];output.write(kept);output.flush();saved+=len(kept)
            if read_bytes>=maximum and reason is None:reason='combined_output_budget'
        if p.poll() is not None and not sel.get_map():break
        if killed and p.poll() is not None:break
code=p.wait();elapsed=time.monotonic()-start
summary={'schemaVersion':1,'attempt':2,'startedUtc':started,'finishedUtc':datetime.datetime.now(datetime.timezone.utc).isoformat(),'exitCode':code,'durationSeconds':elapsed,'timeoutSeconds':timeout,'killGraceSeconds':grace,'combinedOutputBudgetBytes':maximum,'combinedOutputReadBytes':read_bytes,'savedLogBytes':saved,'resultBudgetBytes':result_maximum,'terminationReason':reason,'sentSigterm':terminated_at is not None,'sentSigkill':killed,'coreDumpLimitBytes':0,'processFileSizeLimit':'inherited unlimited; persistent output separately supervised','command':command}
process.write_text(json.dumps(summary,indent=2)+'\n')
print(json.dumps(summary))
print(log.read_text())
sys.exit(0 if code==0 and reason is None else 1)
