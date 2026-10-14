from pathlib import Path
import os,subprocess,json,hashlib,time
R=Path(__file__).resolve().parent;S=R/'source';D='/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet'
proj=S/'tests/MobilePlayerBacking/MobilePlayerBacking.csproj';maps='/tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak'
backing=S/'server/GS/WalkStep/NewMobileRuntimeRegistry.PlayerBacking.cs'
registry=S/'server/GS/WalkStep/NewMobileRuntimeRegistry.cs'
binding=S/'server-business/Online/BusinessServer.MobilePlayerBinding.cs'
bootstrap=S/'server-business/Online/BusinessServer.MobileBootstrap.cs'
env=os.environ.copy();env.update(DOTNET_CLI_HOME=str(R/'dotnet-home'),NUGET_PACKAGES=str(R/'nuget-packages'),TMPDIR=str(R/'tmp'),TMP=str(R/'tmp'),TEMP=str(R/'tmp'),DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_USE_MSBUILD_SERVER='0',MSBUILDDISABLENODEREUSE='1',LD_LIBRARY_PATH='/tmp/jianxia-runtime-dependencies-20261014/native-build'+(':'+env['LD_LIBRARY_PATH'] if env.get('LD_LIBRARY_PATH') else ''))
def sha(b):return hashlib.sha256(b).hexdigest()
pins=json.loads((R/'review-snapshot-v11/MANIFEST.json').read_text())
def verify():
 for e in pins:assert sha((S/e['path']).read_bytes())==e['sha256'],e['path']
def build(config,tag):
 cmd=[D,'build',str(proj),'-c',config,'--no-restore','--disable-build-servers','-m:1','-nr:false','-p:UseSharedCompilation=false']
 with (R/f'logs/{tag}-build-{config}.log').open('w') as f:code=subprocess.run(cmd,cwd=R,env=env,stdout=f,stderr=subprocess.STDOUT).returncode
 assert code==0,(tag,'compile failure is NOT a detected negative control',code)
 return code
def run(config,tag):
 cmd=[D,str(proj.parent/f'bin/{config}/net8.0/Jianxia2.BusinessHost.Tests.dll'),str(S),maps,str(R/f'results-{tag}-{config}')]
 with (R/f'logs/{tag}-run-{config}.log').open('w') as f:code=subprocess.run(cmd,cwd=R,env=env,stdout=f,stderr=subprocess.STDOUT).returncode
 return code,(R/f'logs/{tag}-run-{config}.log').read_text()
variants=[
 ('unknown-zero-fallback',backing,'if(!known![offset+i])throw new InvalidOperationException("NEW Player source byte is unknown.");','','Metric unknown never borrows Idle compatibility default'),
 ('npc-id-not-pool-index',registry,'player.NewBindNpc(root.CurrentIndexAt0c,topology);','player.NewBindNpc(unchecked((int)root.CurrentIdentityAt08),topology);','NPC index and registered root address'),
 ('upgrade-retired-sender',binding,'var peer=ValidateMobilePlayerSender(lease);','lease=_mobilePlayerLinks[lease.Link]??lease;\n            var peer=ValidateMobilePlayerSender(lease);','old sender never upgrades into same peer new selection'),
 ('publish-failure-leaks-lease',bootstrap,'catch {try {RetireMobilePlayerConnection(scope);}finally {_mobileRegistry.Retire(runtime);}throw;}','catch {_mobileRegistry.Retire(runtime);throw;}','registered then Publish failure releases lease'),
 ('closing-as-source-fault',binding,'validatedPeer=peer;return !peer.Stop.IsCancellationRequested;','validatedPeer=peer;if(peer.Stop.IsCancellationRequested)throw new InvalidOperationException("negative_closing_as_source_fault");return true;','ordinary stopped sample cannot cancel Host')]
verify();originals={p:p.read_bytes() for p in [backing,registry,binding,bootstrap]};records=[]
try:
 for name,p,a,b,target in variants:
  verify();s=originals[p].decode();assert s.count(a)==1,(name,s.count(a));mutated=s.replace(a,b).encode();p.write_bytes(mutated)
  tag='negative-'+name;start=time.time();code=build('Debug',tag);run_code,log=run('Debug',tag)
  marker=('FAIL_TARGET:' if name=='closing-as-source-fault' else 'ASSERT:')+target
  assert run_code!=0 and marker in log,(name,run_code,log[-3000:])
  if name=='closing-as-source-fault':assert 'negative_closing_as_source_fault' in log,(name,'missing exact mutated source-fault identity',log[-3000:])
  records.append(dict(name=name,path=str(p.relative_to(S)),originalSha256=sha(originals[p]),mutatedSha256=sha(mutated),before=a,after=b,buildExit=code,runExit=run_code,target=target,requiredMarker=marker,targetFailed=True,elapsedSeconds=time.time()-start))
  print('REJECTED',name,flush=True);p.write_bytes(originals[p])
finally:
 for p,b in originals.items():p.write_bytes(b)
verify();(R/'NEGATIVE_CONTROLS.json').write_text(json.dumps(records,indent=2)+'\n')
assert len(records)==len(variants)
for config in ['Debug','Release']:
 build(config,'restored-v11');code,log=run(config,'restored-v11');assert code==0,(config,code,log[-3000:]);print(config,log.splitlines()[-1],flush=True)
verify();(R/'FINAL_INPUTS_UNCHANGED.json').write_text(json.dumps({'snapshot':'review-snapshot-v11/MANIFEST.json','snapshotSha256':sha((R/'review-snapshot-v11/MANIFEST.json').read_bytes()),'all11RestoredAndFinalDebugReleasePassed':True,'files':pins},indent=2)+'\n')
