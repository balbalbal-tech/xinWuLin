#!/usr/bin/env python3
"""Equipment delta using the published navigation helpers. Never launches .NET."""
from pathlib import Path
import argparse,hashlib,importlib.util,json,stat,sys

COMMON_PINS={'prepare.py':'2cb6eff8f3b224398843dd73763c6be86cd405b2a4b5843d4795c0580949a75a','check_sources.py':'b2ff34ef467d1522644ff48bb410cde8fa530c730c2fdb2d2dd38d391350d25b'}
PRODUCTION=['NewTrainingEquipmentClientState.cs','NewTrainingEquipmentAppearanceState.cs','NewTrainingRejectionGuidance.cs','NewTrainingSendFailureNotice.cs']
TESTS=['GlobalUsings.cs','RuntimeIdentity.cs','TestSupport.cs','DriverAssemblyInfo.cs','Bootstrap.cs','Golden14.cs','MainExcerpts.cs','ViewExcerpts.cs','Fixture.cs','Program.cs','Pump.cs']
COMMON_TESTS={'GlobalUsings.cs','RuntimeIdentity.cs','TestSupport.cs','DriverAssemblyInfo.cs','Golden14.cs'}

def load_common(root):
    sys.dont_write_bytecode=True
    modules=[]
    for name,expected in COMMON_PINS.items():
        p=Path(root).resolve()/name
        if not stat.S_ISREG(p.lstat().st_mode) or hashlib.sha256(p.read_bytes()).hexdigest()!=expected:
            raise ValueError('published_common_helper_changed:'+name)
        spec=importlib.util.spec_from_file_location('equipment_common_'+name.replace('.','_'),p)
        module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module);modules.append(module)
    return tuple(modules)

def checked_sources(repo,tests,common):
    recipe,gate=load_common(common)
    roots={k:recipe.path(v) for k,v in [('repo',repo),('own',tests),('common',common)]}
    lock_path=roots['own']/'suite-lock.json';lock=json.loads(gate.read_from(roots['own'],'suite-lock.json'))
    recipe.require(lock['format']==1 and lock['entry_sha256']==recipe.digest(__file__),'entry_identity')
    recipe.require([r['path'] for r in lock['production']]==['client/Business/'+n for n in PRODUCTION],'four_real_production_sources')
    recipe.require([(r['path'],r['root']) for r in lock['tests']]==[(n,'common' if n in COMMON_TESTS else 'own') for n in TESTS],'eleven_test_sources')
    inputs={};sources=[]
    def read(root,row):
        name=str(gate.relative(row['path']));data=gate.read_from(roots[root],name)
        recipe.require(len(data)==row['bytes'] and gate.digest(data)==row['sha256'],'source_identity:'+name)
        if 'git_blob_sha1' in row:
            recipe.require(hashlib.sha1(b'blob '+str(len(data)).encode()+b'\0'+data).hexdigest()==row['git_blob_sha1'],'source_git_blob:'+name)
        p=recipe.path(roots[root]/name);inputs[str(p)]=recipe.row(p);return p,data
    for row in lock['production']:
        p,_=read('repo',row);sources.append(recipe.row(p))
    for row in lock['tests']:
        p,_=read(row['root'],row);sources.append(recipe.row(p))
    recipe.require(len(lock['origin_files'])==5 and len({r['path'] for r in lock['origin_files']})==5 and len(lock['spans'])==8,'five_origins_eight_spans')
    origins={r['path']:read('repo',r)[1].decode('utf-8') for r in lock['origin_files']}
    for span in lock['spans']:
        origin=str(gate.relative(span['origin']));target=str(gate.relative(span['target']))
        recipe.require(origin in origins and target in {'MainExcerpts.cs','ViewExcerpts.cs'},'excerpt_path')
        a,b=span['start'],span['end'];recipe.require(type(a) is int and type(b) is int and 0<=a<b<=len(origins[origin]),'excerpt_bounds')
        body=origins[origin][a:b]
        recipe.require(gate.digest(body.encode())==span['sha256'] and body in gate.read_from(roots['own'],target).decode('utf-8'),'excerpt_identity')
    recipe.require([r['path'] for r in lock['common_files']]==['prepare.py','check_sources.py','InventoryNavigationDriver.runtimeconfig.json','base14-golden.json'],'exact_common_files')
    for row in lock['common_files']:read('common',row)
    for p in [lock_path,Path(__file__).resolve()]:inputs[str(p)]=recipe.row(p)
    return recipe,roots,dict(sources=sources,inputs=list(inputs.values()))

def prepare(args):
    recipe,roots,checked=checked_sources(args.repo_root,args.tests_root,args.common_tests_root)
    out=recipe.path(args.output);sdk=recipe.path(args.sdk_root)
    recipe.require(out.is_dir() and not any(out.iterdir()),'fresh_empty_output')
    recipe.require(not any(out.is_relative_to(p) for p in roots.values()),'outputs_outside_sources')
    proof=recipe.path(args.shared_proof);shared=recipe.checked_dependency(proof)
    framework=sdk/'packs/Microsoft.NETCore.App.Ref'/recipe.VERSION/'ref/net8.0'
    refs=sorted(framework.glob('*.dll'));recipe.require(len(refs)==163,'framework163')
    runtimeconfig=roots['common']/'InventoryNavigationDriver.runtimeconfig.json';config=json.loads(runtimeconfig.read_text())['runtimeOptions']
    recipe.require(config['rollForward']=='Disable' and config['framework']['version']==recipe.VERSION,'runtime8_0_34_pinned')
    core=sdk/'shared/Microsoft.NETCore.App'/recipe.VERSION/'System.Private.CoreLib.dll';compiler=sdk/'sdk'/recipe.SDK/'Roslyn/bincore/csc.dll';dotnet=sdk/'dotnet'
    golden=roots['common']/'base14-golden.json';assembly=out/'EquipmentSendDriver.dll';pdb=assembly.with_suffix('.pdb');manifest=out/'runtime-manifest.json';identity=out/'loaded-identity.json';response=out/'driver.rsp'
    flags=['-nologo','-nostdlib+','-langversion:12.0','-nullable:enable','-target:exe','-main:EquipmentSendBootstrap','-deterministic+','-debug:portable','-checksumalgorithm:SHA256','-embed','-out:"'+str(assembly)+'"','-pdb:"'+str(pdb)+'"']
    text='\n'.join(flags+['-r:"'+str(p)+'"' for p in refs+[Path(shared['path'])]]+['"'+r['path']+'"' for r in checked['sources']])+'\n'
    recipe.require(len(text.encode())<=64*1024,'bounded_response')
    # Resolve and hash every executable input before creating the first output.
    tools={k:recipe.row(p) for k,p in [('corelib',core),('compiler',compiler),('dotnet',dotnet)]}
    framework_rows=[recipe.row(p) for p in refs]
    with response.open('x') as f:f.write(text)
    plan=dict(kind='equipment-common-entry-v1',repo_root=str(roots['repo']),tests_root=str(roots['own']),common_root=str(roots['common']),output=str(out),sources=checked['sources'],inputs=checked['inputs'],framework=framework_rows,shared_proof=recipe.row(proof),shared=shared,golden=recipe.row(golden),runtimeconfig=recipe.row(runtimeconfig),response=recipe.row(response),assembly=str(assembly),pdb=str(pdb),runtime_manifest=str(manifest),loaded_identity=str(identity),**tools,
      compile_argv=[str(dotnet),'exec','--fx-version',recipe.VERSION,'--roll-forward','Disable',str(compiler),'-noconfig','@'+str(response)],
      run_argv=[str(dotnet),'exec','--fx-version',recipe.VERSION,'--roll-forward','Disable','--runtimeconfig',str(runtimeconfig),str(assembly),str(manifest),str(identity),'equipment',str(golden),'none'])
    recipe.put(out/'plan.json',plan);return plan

def finalize(plan_path):
    plan_path=Path(plan_path).resolve();plan=json.loads(plan_path.read_text())
    if plan.get('kind')!='equipment-common-entry-v1':raise ValueError('wrong_plan_kind')
    recipe,_,checked=checked_sources(plan['repo_root'],plan['tests_root'],plan['common_root'])
    out=recipe.path(plan['output']);recipe.require(plan_path==out/'plan.json','plan_path')
    recipe.require(plan['sources']==checked['sources'] and plan['inputs']==checked['inputs'],'source_plan_changed')
    for name in ['shared_proof','golden','runtimeconfig','corelib','compiler','dotnet','response']:recipe.check(plan[name])
    for row in plan['inputs']+plan['sources']+plan['framework']:recipe.check(row)
    recipe.require(len(plan['sources'])==15 and len(plan['framework'])==163,'exact_closure')
    recipe.require(recipe.checked_dependency(Path(plan['shared_proof']['path']))==plan['shared'],'shared_changed')
    assembly=recipe.path(plan['assembly']);pdb=recipe.path(plan['pdb']);target=recipe.path(plan['runtime_manifest'])
    recipe.require(assembly==out/'EquipmentSendDriver.dll' and pdb==assembly.with_suffix('.pdb') and target==out/'runtime-manifest.json','outputs_confined')
    harness=dict(role='harness',path=str(assembly),sha256=recipe.digest(assembly),pdb_sha256=recipe.digest(pdb),sources=[dict(path=r['path'],sha256=r['sha256']) for r in plan['sources']],resources=[])
    value=dict(assemblies=[plan['shared'],harness],runtime_version=recipe.VERSION,corelib_path=plan['corelib']['path'],corelib_sha256=plan['corelib']['sha256'],content=[])
    recipe.put(target,value);return value

def main(argv=None):
    parser=argparse.ArgumentParser();sub=parser.add_subparsers(dest='mode',required=True)
    here=Path(__file__).resolve().parent
    for mode in ['check','prepare']:
        p=sub.add_parser(mode);p.add_argument('--repo-root',required=True);p.add_argument('--tests-root',default=str(here));p.add_argument('--common-tests-root',default=str(here.parent/'equipment-inventory-navigation-20261111'))
        if mode=='prepare':
            for name in ['sdk-root','shared-proof','output']:p.add_argument('--'+name,required=True)
    p=sub.add_parser('finalize');p.add_argument('--plan',required=True)
    args=parser.parse_args(argv)
    if args.mode=='check':
        _,_,proof=checked_sources(args.repo_root,args.tests_root,args.common_tests_root);result=dict(sources=len(proof['sources']),checked_inputs=len(proof['inputs']),excerpts=8)
    else:result=prepare(args) if args.mode=='prepare' else finalize(args.plan)
    print(json.dumps(dict(status=args.mode.upper()+'_ONLY',SDK_started=False)));return result

if __name__=='__main__':main()
