#!/usr/bin/env python3
import argparse,os,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];R=ROOT/'runtime/gs-foundation/tab-ascii-equals-tail'
def run(cmd,env,name):
 p=subprocess.run([str(x)for x in cmd],cwd=ROOT,env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT);(R/name).write_text(p.stdout);print(name+':\n'+'\n'.join(p.stdout.rstrip().splitlines()[-4:]),flush=True)
 if p.returncode:raise RuntimeError(name)
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--dependency-root',type=Path,default=ROOT);p.add_argument('--settings',type=Path,required=True);p.add_argument('--loose-npcs',type=Path,required=True);a=p.parse_args();root=a.dependency_root.resolve();settings=a.settings.resolve();loose=a.loose_npcs.resolve();R.mkdir(parents=True,exist_ok=True)
 env=dict(os.environ,DOTNET_GCHeapHardLimit='0x20000000',DOTNET_PROCESSOR_COUNT='2',GS_DEPENDENCY_ROOT=str(root))
 run([sys.executable,'-B',ROOT/'tools/gs_tab_ascii_equals_tail/prepare_dependencies.py','--dependency-root',root],env,'prepare.log')
 run([sys.executable,'-B',ROOT/'tests/GsFoundation.TabAsciiEqualsTail/test_delta.py'],env,'delta.log')
 c=R/'current';h=R/'historical'
 for config in ['Debug','Release']:
  opts=['-c',config,'-p:UseSharedCompilation=false','-m:1','-v:q']
  run(['dotnet','build',ROOT/'tests/GsFoundation.TabAsciiEqualsTail/GsFoundation.TabAsciiEqualsTail.Tests.csproj',*opts,'-p:GsFoundationDependenciesRoot='+str(c/'server/GS')],env,f'build-new-{config}.log')
  run(['dotnet',R/f'bin/tests/{config}/net8.0/GsFoundation.TabAsciiEqualsTail.Tests.dll',settings,loose,R/'pack-npcs.txt'],env,f'new-{config}.log')
  for tree,label in [(h,'historical'),(c,'current')]:
   suites=[('TabIntegerGetter','tab-integer-getter','GsFoundation.TabIntegerGetter.Tests',[settings,loose]),('Configuration','config','Recovered.GsConfiguration.Tests',[tree/'tests/GsFoundation.Configuration/reference-vectors.json']),('IniMomentumGetters','ini-momentum-getters','GsFoundation.IniMomentumGetters.Tests',[]),('TemplateInitialIntegers','template-initial-integers','GsFoundation.TemplateInitialIntegers.Tests',[settings,loose,R/'pack-npcs.txt']),('MomentumGeneral','momentum-general','GsFoundation.MomentumGeneral.Tests',[settings,R/f'momentum-{label}-{config}.json'])]
   for name,folder,assembly,args in suites:
    run(['dotnet','build',tree/f'tests/GsFoundation.{name}/{assembly}.csproj',*opts,'-p:GsFoundationDependenciesRoot='+str(tree/'server/GS')],env,f'build-{label}-{name}-{config}.log')
    run(['dotnet',tree/f'runtime/gs-foundation/{folder}/bin/tests/{config}/net8.0/{assembly}.dll',*args],env,f'{label}-{name}-{config}.log')
 print('PASS new bounded route and unchanged strict/INI/template behavior against exact before and after assemblies')
