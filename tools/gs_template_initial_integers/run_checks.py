#!/usr/bin/env python3
import argparse,os,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];R=ROOT/'runtime/gs-foundation/template-initial-integers'
def run(cmd,env,name,cwd=ROOT):
 p=subprocess.run([str(x)for x in cmd],cwd=cwd,env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT);(R/name).write_text(p.stdout);print(name+':\n'+'\n'.join(p.stdout.rstrip().splitlines()[-5:]),flush=True)
 if p.returncode:raise RuntimeError(name)
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--dependency-root',type=Path,default=ROOT);p.add_argument('--elf',type=Path,required=True);p.add_argument('--settings',type=Path,required=True);p.add_argument('--loose-npcs',type=Path,required=True);p.add_argument('--current-only',action='store_true',help='Reuse already recorded historical results; rerun current combination');a=p.parse_args()
 root=a.dependency_root.resolve();elf=a.elf.resolve();settings=a.settings.resolve();loose=a.loose_npcs.resolve();R.mkdir(parents=True,exist_ok=True)
 env=dict(os.environ,DOTNET_GCHeapHardLimit='0x20000000',DOTNET_PROCESSOR_COUNT='2',GS_ELF=str(elf),GS_DEPENDENCY_ROOT=str(root))
 run([sys.executable,'-B',ROOT/'tools/gs_template_initial_integers/prepare_dependencies.py','--dependency-root',root],env,'prepare.log')
 run([sys.executable,'-B',ROOT/'tests/GsFoundation.TemplateInitialIntegers/test_elf_verifier.py'],env,'static.log')
 h=R/'historical';c=R/'current'
 for config in ['Debug','Release']:
  opts=['-c',config,'-p:UseSharedCompilation=false','-m:1','-v:q']
  run(['dotnet','build',ROOT/'tests/GsFoundation.TemplateInitialIntegers/GsFoundation.TemplateInitialIntegers.Tests.csproj',*opts,'-p:GsFoundationDependenciesRoot='+str(c/'server/GS')],env,f'build-new-{config}.log')
  run(['dotnet',R/f'bin/tests/{config}/net8.0/GsFoundation.TemplateInitialIntegers.Tests.dll',settings,loose,R/'pack-npcs.txt'],env,f'new-{config}.log')
  for tree,label in ([(c,'current')] if a.current_only else [(h,'historical'),(c,'current')]):
   suites=[('NpcTemplateQuery','npc-template-query',[loose,R/'pack-npcs.txt']),('TemplateQueryCapacity','template-query-capacity',[loose,R/f'memory-{label}-{config}.json']),('TabIntegerGetter','tab-integer-getter',[settings,loose])]
   for name,folder,args in suites:
    run(['dotnet','build',tree/f'tests/GsFoundation.{name}/GsFoundation.{name}.Tests.csproj',*opts,'-p:GsFoundationDependenciesRoot='+str(tree/'server/GS')],env,f'build-{label}-{name}-{config}.log')
    run(['dotnet',tree/f'runtime/gs-foundation/{folder}/bin/tests/{config}/net8.0/GsFoundation.{name}.Tests.dll',*args],env,f'{label}-{name}-{config}.log')
 print('PASS new prefix, exact baseline/delta, unchanged old C# assertions on historical and current assemblies')
