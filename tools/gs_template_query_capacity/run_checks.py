#!/usr/bin/env python3
"""Historical static proofs plus unchanged C# tests against current exact overlay."""
import argparse,os,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
R=ROOT/'runtime/gs-foundation/template-query-capacity'
def run(argv,env,log):
    p=subprocess.run([str(x)for x in argv],cwd=ROOT,env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
    (R/log).write_text(p.stdout);print(log+': '+('\n'.join(p.stdout.rstrip().splitlines()[-3:])),flush=True)
    if p.returncode:raise RuntimeError('Failed '+log+'; see runtime log')
if __name__=='__main__':
    a=argparse.ArgumentParser();a.add_argument('--dependency-root',type=Path,default=ROOT);a.add_argument('--elf',type=Path,required=True);a.add_argument('--settings',type=Path,required=True);a.add_argument('--loose-npcs',type=Path,required=True);args=a.parse_args()
    args.dependency_root=args.dependency_root.resolve();args.elf=args.elf.resolve();args.settings=args.settings.resolve();args.loose_npcs=args.loose_npcs.resolve()
    R.mkdir(parents=True,exist_ok=True);env=dict(os.environ,DOTNET_GCHeapHardLimit='0x20000000',DOTNET_PROCESSOR_COUNT='2',GS_ELF=str(args.elf),GS_DEPENDENCY_ROOT=str(args.dependency_root))
    run([sys.executable,'-B',ROOT/'tools/gs_template_query_capacity/prepare_dependencies.py','--dependency-root',args.dependency_root],env,'prepare.log')
    run([sys.executable,'-B',ROOT/'tests/GsFoundation.TemplateQueryCapacity/test_delta.py'],env,'delta.log')
    h=R/'historical';c=R/'current'
    run([sys.executable,'-B',h/'tools/gs_npc_template_query/prepare_test_input.py','--settings',args.settings,'--dependency-root',h],env,'prepare-input.log')
    suites={'IdentityRegistryNodes':'identity-registry-nodes','IdentityRegistry':'identity-registry','NpcTemplateQuery':'npc-template-query','NpcCreationPrefix':'npc-creation-prefix'}
    for name in suites:
        old=R/'historical-nodes' if name=='IdentityRegistryNodes' else h
        run([sys.executable,'-B',old/f'tests/GsFoundation.{name}/test_elf_verifier.py'],dict(env,GS_DEPENDENCY_ROOT=str(old)),f'static-{name}.log')
    for config in ['Debug','Release']:
        options=['-c',config,'-p:GsFoundationDependenciesRoot='+str(c/'server/GS'),'-p:UseSharedCompilation=false','-m:1','-v:q']
        run(['dotnet','build',ROOT/'tests/GsFoundation.TemplateQueryCapacity/GsFoundation.TemplateQueryCapacity.Tests.csproj',*options],env,f'build-new-{config}.log')
        run(['dotnet',R/f'bin/tests/{config}/net8.0/GsFoundation.TemplateQueryCapacity.Tests.dll',args.loose_npcs,R/f'memory-{config.lower()}.json'],env,f'new-{config}.log')
        for name,folder in suites.items():
            run(['dotnet','build',c/f'tests/GsFoundation.{name}/GsFoundation.{name}.Tests.csproj',*options],env,f'build-old-{name}-{config}.log')
            cmd=['dotnet',c/f'runtime/gs-foundation/{folder}/bin/tests/{config}/net8.0/GsFoundation.{name}.Tests.dll']
            if name=='NpcTemplateQuery':cmd.extend([args.loose_npcs,h/'runtime/gs-foundation/npc-template-query/pack-npcs.txt'])
            run(cmd,env,f'old-{name}-{config}.log')
    print('All historical/current checks passed. Original programs were never executed.')
