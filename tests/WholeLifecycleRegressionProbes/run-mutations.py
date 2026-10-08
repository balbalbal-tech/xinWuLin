#!/usr/bin/env python3
"""Execute positive probes, then remove exactly one protective check per variant.
These isolated mutants reproduce the reported vulnerability classes, not an
assertion that historical artifact binaries contained identical code."""
import hashlib,json,os,pathlib,shutil,subprocess,sys,tempfile
root=pathlib.Path(__file__).resolve().parents[2]
dotnet=pathlib.Path(sys.argv[1]).resolve(); out=pathlib.Path(sys.argv[2]).resolve()
assert not out.exists();out.mkdir(parents=True)
work=out/'isolated-source';shutil.copytree(root,work,ignore=shutil.ignore_patterns('bin','obj','validation','.git','*.patch','*_BINDING.json','*_MANIFEST.json'))
env=os.environ.copy();env.update(DOTNET_CLI_HOME=str(out/'dotnet-home'),DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1')
project='tests/WholeLifecycleRegressionProbes/WholeLifecycleRegressionProbes.Tests.csproj';dll=work/'tests/WholeLifecycleRegressionProbes/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll'
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def build(label):
 cmd=[str(dotnet),'build',project,'-c','Release','-m:1','-p:UseSharedCompilation=false','--ignore-failed-sources']
 r=subprocess.run(cmd,cwd=work,env=env,stdout=subprocess.PIPE,stderr=subprocess.STDOUT);(out/(label+'-build.log')).write_bytes(r.stdout)
 assert r.returncode==0,(label,r.stdout.decode()[-3000:]);return cmd
mutations={
 'issuer':('server-business/Online/ActiveSkills/ActiveSkillService.WholeProposal.cs',' || !issuedWholeProposals.TryGetValue(proposal, out _)',''),
 'dirty':('server-business/Online/ActiveSkills/ActiveSkillService.WholeLifecycle.cs','''        if (!IsSaved && pendingWholeProposal is null && !wholeLifecyclePending &&
            (wholeUnsavedAdmission is not {} admission || admission.CharacterId != id || admission.Sha256 != beforeSha))
            throw new InvalidOperationException("whole_proposal_unowned_dirty_state");''',''),
 'notice':('server-business/Online/ActiveSkills/ActiveSkillService.cs','internal IReadOnlySet<uint> TakeWholeMutationNotices(){if(wholeProposalApplying)throw new InvalidOperationException("whole_proposal_notice_reentry");','internal IReadOnlySet<uint> TakeWholeMutationNotices(){'),
 'postreplace':('server-business/Online/BusinessStore.WholeProposal.cs','''        if (PreparedWholeTransition.Fingerprint(State) != beforeSha256)
            throw new InvalidOperationException("whole_proposal_stale_after_replace");''','')
}
records=[];build('fixed')
for probe in mutations:
 r=subprocess.run([str(dotnet),str(dll),probe],cwd=work,env=env,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
 (out/(probe+'-fixed.log')).write_bytes(r.stdout);assert r.returncode==0,r.stdout.decode()
 records.append({'probe':probe,'fixedExit':r.returncode,'fixedResult':json.loads(r.stdout),'fixedHostSha256':digest(dll.with_name('Jianxia2.BusinessHost.dll')),'fixedTestSha256':digest(dll)})
for row in records:
 probe=row['probe'];name,old,new=mutations[probe];path=work/name;original=path.read_text();assert original.count(old)==1,(probe,original.count(old))
 path.write_text(original.replace(old,new));cmd=build(probe+'-mutant')
 r=subprocess.run([str(dotnet),str(dll),probe],cwd=work,env=env,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
 (out/(probe+'-mutant.log')).write_bytes(r.stdout)
 assert r.returncode!=0 and b'CHECK_FAILED:' in r.stdout,(probe,r.stdout.decode())
 row.update(mutantExit=r.returncode,mutantSource=name,removedGuard=old,mutantSourceSha256=digest(path),mutantHostSha256=digest(dll.with_name('Jianxia2.BusinessHost.dll')),mutantTestSha256=digest(dll),buildCommand=cmd)
 path.write_text(original)
print(json.dumps({'passed':True,'probes':len(records),'result':str(out/'report.json')}))
(out/'report.json').write_text(json.dumps({'passed':True,'method':'one-guard removal in an isolated copy, positive fixed tests then expected assertion failures for each vulnerability class','records':records},indent=2)+'\n')
# Keep only evidence and the reproducible script; no vulnerable executable is a deliverable.
shutil.rmtree(work)
