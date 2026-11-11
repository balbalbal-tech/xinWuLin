#!/usr/bin/env python3
"""Portable direct-csc recipe for actual inventory/navigation components.

This helper never launches SDK code. Prepare → compile argv → finalize → run argv.
The supervisor must authorize and bound compiler/fixture execution separately.
Shared is a supplied real built dependency with an explicit source/resource proof,
not a copied surrogate or an implicit rebuild of the entire game.
"""
from pathlib import Path
import argparse,hashlib,json,stat
SOURCE_NAMES=['GlobalUsings.cs','RuntimeIdentity.cs','Golden14.cs','TestSupport.cs','DriverAssemblyInfo.cs','Bootstrap.cs','Fixture.cs','MainExcerpts.cs','ViewExcerpts.cs','Program.cs']
PRODUCTION=['client/Business/NewTrainingEquipmentClientState.cs','client/Business/NewTrainingEquipmentAppearanceState.cs','client/Business/NewTrainingRejectionGuidance.cs','client/Business/NewTrainingEquipmentInventoryEntry.cs','client/Business/Inventory/NewConfiguredInventoryReadClientState.cs','client/Business/Inventory/NewTrainingInventoryRootReadout.cs']
VERSION='8.0.34';SDK='8.0.428'
def require(ok,why):
 if not ok:raise ValueError(why)
def path(value):
 p=Path(value).resolve();require(not any(x in str(p) for x in ['"','\n','\r','\0']),'unsafe_response_path');return p
def digest(p):
 with Path(p).open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
def row(p):p=path(p);require(stat.S_ISREG(p.lstat().st_mode),'regular_file');return dict(path=str(p),bytes=p.stat().st_size,sha256=digest(p))
def check(r):
 p=path(r['path']);require(digest(p)==r['sha256'],'dependency_hash:'+str(p))
 if 'bytes' in r:require(p.stat().st_size==r['bytes'],'dependency_size:'+str(p))
 return p
def put(p,value):
 data=(json.dumps(value,indent=2)+'\n').encode();require(len(data)<=256*1024,'bounded_plan');
 with p.open('xb') as f:f.write(data)
def checked_dependency(proof_path):
 proof=json.loads(proof_path.read_text());found=[a for a in proof['assemblies'] if a['role']=='shared'];require(len(found)==1,'one_real_shared');s=found[0]
 check(s);check(dict(path=str(Path(s['path']).with_suffix('.pdb')),sha256=s['pdb_sha256']))
 require(len(s['sources'])==271 and len(s['resources'])==11,'shared271_11')
 for r in s['sources']+s['resources']:check(r)
 require(proof['runtime_version']==VERSION,'dependency_runtime');return s

def prepare(args):
 repo,tests,sdk,out=map(path,[args.repo_root,args.tests_root,args.sdk_root,args.output]);lock=json.loads((tests/'source-lock.json').read_text())
 require(out.is_dir() and not any(out.iterdir()),'fresh_empty_output_directory')
 require(not out.is_relative_to(repo) and not out.is_relative_to(tests),'outputs_outside_sources')
 require([r['path'] for r in lock['production']]==PRODUCTION and [r['path'] for r in lock['tests']]==SOURCE_NAMES,'explicit16_sources')
 sources=[]
 for root,section in [(repo,'production'),(tests,'tests')]:
  for r in lock[section]:
   p=path(root/r['path']);require(p.is_relative_to(root),'relative_source_escape');check(dict(r,path=str(p)));sources.append(str(p))
 golden=path(args.golden);require(digest(golden)==lock['golden_sha256'],'golden_baseline')
 proof_path=path(args.shared_proof);shared=checked_dependency(proof_path)
 framework=sdk/'packs/Microsoft.NETCore.App.Ref'/VERSION/'ref/net8.0';refs=sorted(framework.glob('*.dll'));require(len(refs)==163,'framework163')
 core=sdk/'shared/Microsoft.NETCore.App'/VERSION/'System.Private.CoreLib.dll';runtimeconfig=tests/'InventoryNavigationDriver.runtimeconfig.json'
 cfg=json.loads(runtimeconfig.read_text())['runtimeOptions'];require(cfg['rollForward']=='Disable' and cfg['framework']['version']==VERSION,'runtime_pinned')
 compiler=sdk/'sdk'/SDK/'Roslyn/bincore/csc.dll';dotnet=sdk/'dotnet';require(compiler.is_file() and dotnet.is_file(),'sdk_inputs')
 assembly=out/'InventoryNavigationDriver.dll';pdb=assembly.with_suffix('.pdb');rsp=out/'driver.rsp';manifest=out/'runtime-manifest.json';identity=out/'loaded-identity.json'
 flags=['-nologo','-nostdlib+','-langversion:12.0','-nullable:enable','-target:exe','-main:NavigationBootstrap','-deterministic+','-debug:portable','-checksumalgorithm:SHA256','-embed','-out:"'+str(assembly)+'"','-pdb:"'+str(pdb)+'"']
 response='\n'.join(flags+['-r:"'+str(p)+'"' for p in refs+[Path(shared['path'])]]+['"'+p+'"' for p in sources])+'\n'
 require(len(response.encode())<=64*1024,'bounded_response')
 with rsp.open('x') as f:f.write(response)
 plan=dict(version=1,repo_root=str(repo),tests_root=str(tests),sdk_root=str(sdk),output=str(out),source_lock=row(tests/'source-lock.json'),sources=[row(p) for p in sources],framework=[row(p) for p in refs],shared_proof=row(proof_path),shared=shared,golden=row(golden),runtimeconfig=row(runtimeconfig),corelib=row(core),compiler=row(compiler),dotnet=row(dotnet),response=row(rsp),assembly=str(assembly),pdb=str(pdb),runtime_manifest=str(manifest),loaded_identity=str(identity),compile_argv=[str(dotnet),'exec','--fx-version',VERSION,'--roll-forward','Disable',str(compiler),'-noconfig','@'+str(rsp)],run_argv=[str(dotnet),'exec','--fx-version',VERSION,'--roll-forward','Disable','--runtimeconfig',str(runtimeconfig),str(assembly),str(manifest),str(identity),'navigation',str(golden),'none'])
 put(out/'plan.json',plan);return plan

def finalize(plan_path):
 plan_path=path(plan_path);plan=json.loads(plan_path.read_text());out=path(plan['output']);require(plan_path==out/'plan.json','plan_path')
 for name in ['source_lock','shared_proof','golden','runtimeconfig','corelib','compiler','dotnet','response']:check(plan[name])
 for r in plan['sources']+plan['framework']:check(r)
 require(len(plan['sources'])==16 and len(plan['framework'])==163,'explicit_closure')
 require(checked_dependency(Path(plan['shared_proof']['path']))==plan['shared'],'dependency_proof_unchanged')
 assembly=path(plan['assembly']);pdb=path(plan['pdb']);target=path(plan['runtime_manifest']);require(assembly==out/'InventoryNavigationDriver.dll' and pdb==assembly.with_suffix('.pdb') and target==out/'runtime-manifest.json','outputs_confined')
 h=dict(role='harness',path=str(assembly),sha256=digest(assembly),pdb_sha256=digest(pdb),sources=[dict(path=r['path'],sha256=r['sha256']) for r in plan['sources']],resources=[])
 value=dict(assemblies=[plan['shared'],h],runtime_version=VERSION,corelib_path=plan['corelib']['path'],corelib_sha256=plan['corelib']['sha256'],content=[])
 put(target,value);return value

def main(argv=None):
 p=argparse.ArgumentParser();sub=p.add_subparsers(dest='mode',required=True)
 q=sub.add_parser('prepare')
 for name in ['repo-root','tests-root','sdk-root','shared-proof','golden','output']:q.add_argument('--'+name,required=True)
 q=sub.add_parser('finalize');q.add_argument('--plan',required=True)
 a=p.parse_args(argv);result=prepare(a) if a.mode=='prepare' else finalize(a.plan)
 print(json.dumps(dict(status='PREPARED' if a.mode=='prepare' else 'FINALIZED',SDK_started=False)));return result
if __name__=='__main__':main()
