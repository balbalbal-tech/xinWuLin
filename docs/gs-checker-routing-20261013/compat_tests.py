#!/usr/bin/env python3
"""Non-SDK transport/output-safety and original five portable fault regressions."""
from pathlib import Path
import os,json,shutil,subprocess,hashlib,sys,argparse
sys.dont_write_bytecode=True
D=Path(__file__).resolve().parent
ap=argparse.ArgumentParser();ap.add_argument('--repo',type=Path,default=D.parents[1]);ap.add_argument('--out',type=Path,required=True);a=ap.parse_args();R=a.repo.resolve();Q=a.out.absolute();C=Q.parent
assert R==D.parents[1], 'tests require their own same-repository root'
assert not Q.exists() and not any(p.is_symlink() for p in [Q,*Q.parents]), 'tests require fresh nonsymbolic output'
assert Q.resolve()!=R and R not in Q.resolve().parents and Q.resolve() not in R.parents, 'tests require output disjoint from repository'
Q.mkdir(parents=True)
sys.path.insert(0,str(D));from compat_prepare import prepare,owned_output,dependencies
h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
safety=[]
def reject(name,output):
 try:prepare(R,output)
 except (ValueError,OSError) as e:safety.append({'case':name,'result':'REJECTED','error':str(e)})
 else:raise AssertionError('unsafe output accepted: '+name)
reject('output-is-repository',R);reject('output-inside-repository',R/'new-runtime');reject('output-ancestor-of-repository',R.parent)
u=Q/'unowned';u.mkdir();(u/'sentinel').write_text('preserve');reject('existing-unowned-directory',u);assert (u/'sentinel').read_text()=='preserve'
valid=Q/'owned';prepare(R,valid);link=Q/'link';link.symlink_to(valid,target_is_directory=True);reject('symbolic-output',link)
parentlink=Q/'parentlink';parentlink.symlink_to(Q,target_is_directory=True);reject('symbolic-parent-component',parentlink/'child')
marker=valid/'.routing-compat-output.json';original=marker.read_bytes();owner=json.loads(original)
owner['repository']='unrelated';marker.write_text(json.dumps(owner));reject('wrong-runtime-source-owner',valid)
owner=json.loads(original);owner['dependencies_sha256']='0'*64;marker.write_text(json.dumps(owner));reject('wrong-runtime-dependency-identity',valid);marker.write_bytes(original)
internal=valid/'symbolic';internal.symlink_to(u,target_is_directory=True);reject('symbolic-entry-in-owned-runtime',valid);internal.unlink()
preflight=[]
for name,rel,action in [('missing-part','docs/gs-slot0-caller-core-20261013/source/oracle-fixtures.json.gz.part001','missing'),('bad-part','docs/gs-slot0-caller-core-20261013/source/oracle-fixtures.json.gz.part000','corrupt'),('missing-decoder','docs/gs-slot0-caller-core-20261013/fixture_transport.py','missing'),('bad-descriptor','docs/gs-slot0-caller-core-20261013/source/oracle-fixtures.json.gz.parts.json','corrupt')]:
 repo=Q/name;shutil.copytree(R,repo);runtime=Q/(name+'-runtime');sys.path[0]=str(repo/'docs/gs-checker-routing-20261013')
 # Prewarm output via current wrapper then damage its current source. Helper's
 # manifest bytes are identical; no cached gzip may make the damaged source pass.
 prepare(repo,runtime);target=repo/rel;before=[p.name for p in runtime.iterdir()]
 if action=='missing':target.unlink()
 else:
  b=bytearray(target.read_bytes());b[0]^=1;target.write_bytes(b)
 cmd=[sys.executable,str(repo/'docs/gs-checker-routing-20261013/compat_reproduce.py'),'--root',str(repo),'--sdk',str(Q/'SDK-MUST-NOT-BE-READ'),'--out',str(runtime)]
 cp=subprocess.run(cmd,text=True,capture_output=True,env=dict(os.environ,PYTHONDONTWRITEBYTECODE='1'))
 (Q/(name+'.log')).write_text(cp.stdout+cp.stderr)
 assert cp.returncode!=0 and rel in cp.stderr and 'SDK-MUST-NOT-BE-READ' not in cp.stderr and 'CSC ' not in cp.stdout,(name,cp.stderr)
 assert sorted(p.name for p in runtime.iterdir())==sorted(before)
 preflight.append({'case':name,'result':'REJECTED_BEFORE_SDK','exit':cp.returncode,'named_target':rel,'prewarmed_runtime_unchanged':True})
safety.append({'case':'prewarmed-runtime-does-not-mask-missing-or-corrupt-current-source','result':'PASS'})
portable=[]
for name,rel,action in [('missing-source-inputs','docs/gs-checker-routing-20261013/source/source.inputs.jsonl.gz','missing'),('corrupted-source-expected','docs/gs-checker-routing-20261013/source/source.expected.jsonl.gz','corrupt'),('changed-routing-pe','docs/gs-checker-routing-20261013/proof/assemblies/GsFoundation.CheckerRouting.dll','corrupt'),('changed-raw-interface','server/GS/InplaceAttributeCallers/IRecovered_CheckerRawMemory.cs','corrupt'),('changed-response-file','docs/gs-checker-routing-20261013/proof/response-files/GsFoundation.CheckerRouting.rsp','corrupt')]:
 repo=Q/name;shutil.copytree(R,repo);target=repo/rel
 if action=='missing':target.unlink()
 else:
  b=bytearray(target.read_bytes());b[0]^=1;target.write_bytes(b)
 cmd=[sys.executable,str(repo/'docs/gs-checker-routing-20261013/compat_verify.py'),'--repo',str(repo),'--out',str(Q/(name+'-out'))]
 cp=subprocess.run(cmd,text=True,capture_output=True,env=dict(os.environ,PYTHONDONTWRITEBYTECODE='1'))
 (Q/(name+'.log')).write_text(cp.stdout+cp.stderr)
 assert cp.returncode!=0 and Path(rel).name in cp.stderr,(name,cp.stderr)
 portable.append({'case':name,'result':'REJECTED','exit':cp.returncode,'target_named_in_failure':True})
regen=Q/'source-only-regeneration';shutil.copytree(D/'source',regen)
for name in ['build_fixtures.py','split_fixtures.py','verify_oracle.py']:
 cp=subprocess.run([sys.executable,str(regen/name)],text=True,capture_output=True,env=dict(os.environ,PYTHONDONTWRITEBYTECODE='1'))
 (Q/(name+'.log')).write_text(cp.stdout+cp.stderr);assert cp.returncode==0,(name,cp.stderr)
source_products=[]
for name in ['oracle-fixtures.json.gz','source.inputs.jsonl.gz','source.expected.jsonl.gz']:
 assert (regen/name).read_bytes()==(D/'source'/name).read_bytes(),name
 source_products.append({'path':name,'bytes':(regen/name).stat().st_size,'sha256':h(regen/name)})
cp=subprocess.run([sys.executable,str(D/'compat_verify.py'),'--repo',str(R),'--out',str(Q/'portable-restored')],text=True,capture_output=True,env=dict(os.environ,PYTHONDONTWRITEBYTECODE='1'))
(Q/'portable-restored.log').write_text(cp.stdout+cp.stderr);assert cp.returncode==0,cp.stderr
result={'result':'PASS','output_safety':safety,'test_sha256':h(Path(__file__)),'source_only_generation':{'result':'PASS','products':source_products,'checks':json.loads((regen/'ORACLE_VERIFICATION.json').read_text())},'restored_portable_pass':True,'transport_preflight':preflight,'portable_original_faults':portable,'sdk_or_candidate_executed':False,'cleanup_performed':False}
(Q/'RESULT.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,indent=2))
