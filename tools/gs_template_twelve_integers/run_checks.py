#!/usr/bin/env python3
import argparse,os,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];R=ROOT/'runtime/gs-foundation/template-twelve-integers'
def run(cmd,env,name):
 p=subprocess.run([str(x)for x in cmd],cwd=ROOT,env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT);(R/name).write_text(p.stdout);print(name+':\n'+'\n'.join(p.stdout.rstrip().splitlines()[-5:]),flush=True)
 if p.returncode:raise RuntimeError(name)
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--dependency-root',type=Path,default=ROOT);p.add_argument('--elf',type=Path,required=True);p.add_argument('--settings',type=Path,required=True);p.add_argument('--loose-npcs',type=Path,required=True);a=p.parse_args()
 root=a.dependency_root.resolve();R.mkdir(parents=True,exist_ok=True);settings=a.settings.resolve();loose=a.loose_npcs.resolve()
 env=dict(os.environ,DOTNET_GCHeapHardLimit='0x20000000',DOTNET_PROCESSOR_COUNT='2',GS_DEPENDENCY_ROOT=str(root),GS_ELF=str(a.elf.resolve()))
 run([sys.executable,'-B',ROOT/'tools/gs_template_twelve_integers/prepare_dependencies.py','--dependency-root',root],env,'prepare.log')
 run([sys.executable,'-B',ROOT/'tests/GsFoundation.TemplateTwelveIntegers/test_contract.py'],env,'static.log')
 h=R/'historical';c=R/'current'
 for config in ['Debug','Release']:
  opts=['-c',config,'-p:UseSharedCompilation=false','-m:1','-v:q']
  run(['dotnet','build',ROOT/'tests/GsFoundation.TemplateTwelveIntegers/GsFoundation.TemplateTwelveIntegers.Tests.csproj',*opts,'-p:GsFoundationDependenciesRoot='+str(c/'server/GS')],env,f'build-new-{config}.log')
  run(['dotnet',R/f'bin/tests/{config}/net8.0/GsFoundation.TemplateTwelveIntegers.Tests.dll',settings,loose,R/'pack-npcs.txt',R/f'memory-{config}.json'],env,f'new-{config}.log')
  for tree,label in [(h,'historical'),(c,'current')]:
   suites=[('NpcTemplateQuery','npc-template-query',[loose,R/'pack-npcs.txt']),('TemplateQueryCapacity','template-query-capacity',[loose,R/f'capacity-{label}-{config}.json']),('TemplateInitialIntegers','template-initial-integers',[settings,loose,R/'pack-npcs.txt']),('TabIntegerGetter','tab-integer-getter',[settings,loose]),('TabAsciiEqualsTail','tab-ascii-equals-tail',[settings,loose,R/'pack-npcs.txt'])]
   for name,folder,args in suites:
    run(['dotnet','build',tree/f'tests/GsFoundation.{name}/GsFoundation.{name}.Tests.csproj',*opts,'-p:GsFoundationDependenciesRoot='+str(tree/'server/GS')],env,f'build-{label}-{name}-{config}.log')
    run(['dotnet',tree/f'runtime/gs-foundation/{folder}/bin/tests/{config}/net8.0/GsFoundation.{name}.Tests.dll',*args],env,f'{label}-{name}-{config}.log')
 print('PASS exact source contract, complete Pack fragment, loose refusal cleanup, five unchanged suites on before/current assemblies in both configurations')
