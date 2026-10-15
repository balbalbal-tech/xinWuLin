from pathlib import Path
import hashlib,json,os,shutil,subprocess
R=Path(__file__).resolve().parent;S=R/'source';P=S/'server-business/Online/BusinessServer.MobileBootstrap.cs'
D='/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet'
original=P.read_text(); original_bytes=P.read_bytes(); project=S/'tests/MobileReadySubjectAdmission/MobileReadySubjectAdmission.csproj'
start=original.index('                if(MobileMetricEnabled)\n                {\n                    var subject=selected.Subject')
end=original.index('                if(!_mobileSampler!.TryAttachReceiver',start)
eager=original[:start]+original[end:]
eager=eager.replace('            MobilePlayerSenderLease? readyLease=null;\n','').replace('var lease=readyLease=selected.PlayerConnection','var lease=selected.PlayerConnection')
eager=eager.replace('if(!MobileMetricEnabled&&!_mobileSampler!.TryAddSubject(subject))','if(!_mobileSampler!.TryAddSubject(subject))')
rollback=original.replace('if(addedHere is not null&&!selected.Ready)_mobileSampler!.TryRemoveSubject(addedHere);','if(addedHere is not null&&!selected.Ready) { /* negative: omit owned rollback */ }')
stop=original.replace('if(!TryValidateMobilePlayerSender(readyLease!,out var readyPeer,requireReady:false))return true;','_ = TryValidateMobilePlayerSender(readyLease!,out var readyPeer,requireReady:false); // negative: ignore precise closing outcome')
controls=[('eager_subject',eager,'ASSERT:pending Player has no heartbeat resource counter or save changes'),('omit_rollback',rollback,'ASSERT:immediate rollback before Run finally removes only newly added subject'),('ignore_stop_between_memberships',stop,'ASSERT:rollback does not reset source cursor or activation')]
assert all(x[1]!=original for x in controls)
records=[]
try:
 for name,text,marker in controls:
  out=R/'negative'/name;out.mkdir(parents=True,exist_ok=False);P.write_text(text);(out/'BusinessServer.MobileBootstrap.cs').write_bytes(P.read_bytes())
  cmd=[D,'build',str(project),'-c','Release','--configfile',str(S/'NuGet.Config'),'-m:1','-nr:false','-p:UseSharedCompilation=false','--disable-build-servers']
  with (out/'build.log').open('wb') as f:build=subprocess.run(cmd,cwd=R,stdout=f,stderr=subprocess.STDOUT)
  assert build.returncode==0,(name,'compile failure is not negative success')
  output=S/'tests/MobileReadySubjectAdmission/bin/Release/net8.0'
  kept=[];(out/'bin').mkdir()
  for item in sorted(output.iterdir()):
   if item.is_file() and item.suffix in ('.dll','.pdb','.json'):
    dst=out/'bin'/item.name;shutil.copyfile(item,dst);b=dst.read_bytes();kept.append({'path':str(dst.relative_to(R)),'sha256':hashlib.sha256(b).hexdigest(),'bytes':len(b)})
  run_cmd=[D,str(output/'Jianxia2.BusinessHost.Tests.dll'),str(S),'/tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak',str(out/'results')]
  with (out/'run.log').open('wb') as f:run=subprocess.run(run_cmd,cwd=R,stdout=f,stderr=subprocess.STDOUT)
  log=(out/'run.log').read_text(); record={'name':name,'buildExit':build.returncode,'runExit':run.returncode,'requiredMarker':marker,'matched':marker in log,'mutatedSourceSha256':hashlib.sha256(P.read_bytes()).hexdigest(),'outputs':kept}
  records.append(record);(R/'NEGATIVE_RUNS.json').write_text(json.dumps(records,indent=2)+'\n')
  assert run.returncode!=0 and marker in log,(name,run.returncode,log[-2000:])
  print(name,'compiled0','run',run.returncode,'targeted PASS',flush=True)
finally:
 P.write_bytes(original_bytes)
 assert P.read_bytes()==original_bytes
 (R/'NEGATIVE_SOURCE_RESTORED.json').write_text(json.dumps({'restored':True,'sha256':hashlib.sha256(original_bytes).hexdigest(),'controlsCompleted':len(records)},indent=2)+'\n')
