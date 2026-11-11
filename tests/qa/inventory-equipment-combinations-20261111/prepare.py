#!/usr/bin/env python3
"""Two exact-byte suites using published helpers; never executes an SDK.

The relocated recipe has Python-only checks. Earlier C# results certify their
original exact inputs, not a run of this new prepare/finalize entry.
"""
from pathlib import Path
import argparse,hashlib,importlib.util,json,re,stat,sys

HERE='tests/qa/inventory-equipment-combinations-20261111'
COMMON='tests/qa/equipment-inventory-navigation-20261111'
ASYNC='tests/qa/equipment-async-send-20261111/prepare.py'
ASYNC_SHA='0da6f51d6ea15909615150edb7531729c0d332ad60caf9aabdf0fab6f2066187'
SUITES={'flow':('InventoryEquipmentFlowDriver',19,13,20),'stream':('InventoryEquipmentStreamDriver',25,14,19)}

def load_helpers(repo):
    sys.dont_write_bytecode=True
    p=Path(repo).resolve()/ASYNC
    if not p.resolve().is_relative_to(Path(repo).resolve()) or not stat.S_ISREG(p.lstat().st_mode) or hashlib.sha256(p.read_bytes()).hexdigest()!=ASYNC_SHA:
        raise ValueError('published_async_helper_changed')
    spec=importlib.util.spec_from_file_location('combination_published_async',p)
    helper=importlib.util.module_from_spec(spec);spec.loader.exec_module(helper)
    return helper.load_common(Path(repo)/COMMON)

def fingerprint(value):
    return hashlib.sha256(json.dumps(value,sort_keys=True,separators=(',',':')).encode()).hexdigest()

def verify_sources(lock,suite,read,recipe,gate,entry_sha):
    """Pure byte-reader form permits honest mapped-source Python checks."""
    recipe.require(suite in SUITES and lock['format']==1 and lock['entry_sha256']==entry_sha,'entry_or_suite_identity')
    spec=lock['suites'][suite];assembly,count,cases,spans=SUITES[suite]
    recipe.require(spec['assembly_name']==assembly and spec['run_tag']==suite and len(spec['sources'])==count and len(spec['case_names'])==cases and len(spec['spans'])==spans,'suite_shape')
    inputs={};bodies={}
    def checked(row):
        name=str(gate.relative(row['path']));data=read(name)
        recipe.require(len(data)==row['bytes'] and gate.digest(data)==row['sha256'],'source_identity:'+name)
        if 'git_blob_sha1' in row:
            recipe.require(hashlib.sha1(b'blob '+str(len(data)).encode()+b'\0'+data).hexdigest()==row['git_blob_sha1'],'source_git_blob:'+name)
        if name in inputs:recipe.require(inputs[name]==row,'conflicting_input:'+name)
        inputs[name]=row;bodies[name]=data;return data
    for row in spec['sources']+spec['origin_files']+lock['common_files']:checked(row)
    names=[r['path'] for r in spec['sources']];recipe.require(len(set(names))==count,'unique_compiler_sources')
    program=bodies[HERE+'/'+suite+'/Program.cs'].decode()
    recipe.require(re.findall(r'Case\("([^"]+)"',program)==spec['case_names'],'exact_case_names_and_order')
    expected_scope={'mainHostGodotStoreOrNetworkExercised':False} if suite=='flow' else {'mainHostGodotStoreOrTcpExercised':False,'realGameConnectionOwnedStreamInScope':True}
    recipe.require(spec['scope_fields']==expected_scope,'exact_scope_fields')
    for span in spec['spans']+[spec['close_callback']]:
        origin,target=str(gate.relative(span['origin'])),str(gate.relative(span['target']))
        recipe.require(origin in bodies and target in names,'excerpt_source_and_target')
        text=bodies[origin].decode();a,b=span['start'],span['end']
        recipe.require(type(a) is int and type(b) is int and 0<=a<b<=len(text),'excerpt_bounds')
        body=text[a:b];recipe.require(gate.digest(body.encode())==span['sha256'] and body in bodies[target].decode(),'exact_excerpt')
    return dict(spec=spec,sources=spec['sources'],inputs=list(inputs.values()))

def checked_sources(repo,suite):
    recipe,gate=load_helpers(repo);repo=recipe.path(repo)
    lock_path=repo/HERE/'source-lock.json';lock=json.loads(gate.read_from(repo,HERE+'/source-lock.json'))
    entry=repo/HERE/'prepare.py'
    recipe.require(entry==Path(__file__).resolve(),'entry_repository_location')
    checked=verify_sources(lock,suite,lambda n:gate.read_from(repo,n),recipe,gate,recipe.digest(entry))
    def actual(row):return recipe.row(repo/row['path'])
    return recipe,lock,dict(spec=checked['spec'],sources=[actual(r) for r in checked['sources']],inputs=[actual(r) for r in checked['inputs']]+[recipe.row(entry),recipe.row(lock_path)])

def response_text(out,assembly_name,sources,framework,shared):
    assembly=out/(assembly_name+'.dll');pdb=assembly.with_suffix('.pdb')
    flags=['-nologo','-nostdlib+','-langversion:12.0','-nullable:enable','-target:exe','-main:NavigationBootstrap','-deterministic+','-debug:portable','-checksumalgorithm:SHA256','-embed','-out:"'+str(assembly)+'"','-pdb:"'+str(pdb)+'"']
    return '\n'.join(flags+['-r:"'+r['path']+'"' for r in framework+[shared]]+['"'+r['path']+'"' for r in sources])+'\n'

def manifest_value(plan,recipe):
    assembly=Path(plan['assembly']);pdb=Path(plan['pdb'])
    harness=dict(role='harness',path=str(assembly),sha256=recipe.digest(assembly),pdb_sha256=recipe.digest(pdb),sources=[dict(path=r['path'],sha256=r['sha256']) for r in plan['sources']],resources=[])
    return dict(assemblies=[plan['shared'],harness],runtime_version=recipe.VERSION,corelib_path=plan['corelib']['path'],corelib_sha256=plan['corelib']['sha256'],content=[])

def facts(repo,suite,sdk,out,proof):
    recipe,lock,checked=checked_sources(repo,suite)
    repo,sdk,out,proof=map(recipe.path,[repo,sdk,out,proof]);spec=checked['spec']
    recipe.require(not out.is_relative_to(repo),'outputs_outside_repository')
    shared=recipe.checked_dependency(proof);deps=lock['dependencies']
    # Ignore workstation names but require the identical source/resource bytes.
    shared_vector=sorted(r['sha256'] for r in shared['sources'])
    resource_vector=sorted((r['logical_name'],r['sha256']) for r in shared['resources'])
    recipe.require(fingerprint(shared_vector)==deps['shared_source_hashes_sha256'] and fingerprint(resource_vector)==deps['shared_resources_sha256'],'shared_source_resource_identity')
    refs=sorted((sdk/'packs/Microsoft.NETCore.App.Ref'/recipe.VERSION/'ref/net8.0').glob('*.dll'))
    framework=[recipe.row(p) for p in refs]
    recipe.require(len(refs)==163 and fingerprint([(Path(r['path']).name,r['bytes'],r['sha256']) for r in framework])==deps['framework_sha256'],'framework163_identity')
    tools={k:recipe.row(p) for k,p in [('corelib',sdk/'shared/Microsoft.NETCore.App'/recipe.VERSION/'System.Private.CoreLib.dll'),('compiler',sdk/'sdk'/recipe.SDK/'Roslyn/bincore/csc.dll'),('dotnet',sdk/'dotnet')]}
    for k,r in tools.items():recipe.require(r['sha256']==deps[k+'_sha256'],'sdk_tool_identity:'+k)
    runtimeconfig=repo/COMMON/'InventoryNavigationDriver.runtimeconfig.json';cfg=json.loads(runtimeconfig.read_text())['runtimeOptions']
    recipe.require(cfg['rollForward']=='Disable' and cfg['framework']['version']==recipe.VERSION,'runtime8_0_34_pinned')
    golden=repo/COMMON/'base14-golden.json';assembly=out/(spec['assembly_name']+'.dll');pdb=assembly.with_suffix('.pdb');manifest=out/'runtime-manifest.json';identity=out/'loaded-identity.json';rsp=out/'driver.rsp'
    text=response_text(out,spec['assembly_name'],checked['sources'],framework,shared)
    recipe.require(len(text.encode())<=64*1024,'bounded_response')
    plan=dict(kind='inventory-equipment-combinations-v1',suite=suite,repo_root=str(repo),sdk_root=str(sdk),output=str(out),sources=checked['sources'],inputs=checked['inputs'],framework=framework,shared_proof=recipe.row(proof),shared=shared,golden=recipe.row(golden),runtimeconfig=recipe.row(runtimeconfig),assembly=str(assembly),pdb=str(pdb),runtime_manifest=str(manifest),loaded_identity=str(identity),expected_cases=spec['case_names'],scope_fields=spec['scope_fields'],**tools,
      compile_argv=[tools['dotnet']['path'],'exec','--fx-version',recipe.VERSION,'--roll-forward','Disable',tools['compiler']['path'],'-noconfig','@'+str(rsp)],
      run_argv=[tools['dotnet']['path'],'exec','--fx-version',recipe.VERSION,'--roll-forward','Disable','--runtimeconfig',str(runtimeconfig),str(assembly),str(manifest),str(identity),suite,str(golden),'none'])
    return recipe,plan,text

def prepare(args):
    recipe,plan,text=facts(args.repo_root,args.suite,args.sdk_root,args.output,args.shared_proof)
    out=Path(plan['output']);recipe.require(out.is_dir() and not any(out.iterdir()),'fresh_empty_output')
    rsp=out/'driver.rsp'
    with rsp.open('x') as stream:stream.write(text)
    plan['response']=recipe.row(rsp);recipe.put(out/'plan.json',plan);return plan

def finalize(plan_path):
    plan_path=Path(plan_path).resolve();plan=json.loads(plan_path.read_text())
    if plan.get('kind')!='inventory-equipment-combinations-v1':raise ValueError('wrong_plan_kind')
    recipe,current,text=facts(plan['repo_root'],plan['suite'],plan['sdk_root'],plan['output'],plan['shared_proof']['path'])
    out=Path(current['output']);recipe.require(plan_path==out/'plan.json','plan_path')
    response=plan['response'];recipe.check(response)
    recipe.require(Path(response['path'])==out/'driver.rsp' and Path(response['path']).read_text()==text,'exact_response')
    recipe.require({k:v for k,v in plan.items() if k!='response'}==current,'plan_changed')
    recipe.row(plan['assembly']);recipe.row(plan['pdb'])
    value=manifest_value(plan,recipe);recipe.put(Path(plan['runtime_manifest']),value);return value

def main(argv=None):
    parser=argparse.ArgumentParser();sub=parser.add_subparsers(dest='mode',required=True)
    for mode in ['check','prepare']:
        p=sub.add_parser(mode);p.add_argument('--repo-root',required=True);p.add_argument('--suite',choices=SUITES,required=True)
        if mode=='prepare':
            for name in ['sdk-root','shared-proof','output']:p.add_argument('--'+name,required=True)
    p=sub.add_parser('finalize');p.add_argument('--plan',required=True);args=parser.parse_args(argv)
    if args.mode=='check':
        _,_,checked=checked_sources(args.repo_root,args.suite);result=dict(sources=len(checked['sources']),checked_inputs=len(checked['inputs']))
    else:result=prepare(args) if args.mode=='prepare' else finalize(args.plan)
    print(json.dumps(dict(status=args.mode.upper()+'_ONLY',SDK_started=False)));return result
if __name__=='__main__':main()
