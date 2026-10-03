#!/usr/bin/env python3
import argparse,os,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];R=ROOT/'runtime/gs-foundation/tab-integer-getter'
def run(cmd,env,name,cwd=ROOT):
    p=subprocess.run([str(x)for x in cmd],cwd=cwd,env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT);(R/name).write_text(p.stdout);print(name+':\n'+'\n'.join(p.stdout.rstrip().splitlines()[-5:]),flush=True)
    if p.returncode:raise RuntimeError(name)
if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--dependency-root',type=Path,default=ROOT);p.add_argument('--elf',type=Path,required=True);p.add_argument('--settings',type=Path,required=True);p.add_argument('--loose-npcs',type=Path,required=True);a=p.parse_args()
    root=a.dependency_root.resolve();elf=a.elf.resolve();settings=a.settings.resolve();loose=a.loose_npcs.resolve();R.mkdir(parents=True,exist_ok=True)
    env=dict(os.environ,DOTNET_GCHeapHardLimit='0x20000000',DOTNET_PROCESSOR_COUNT='2',GS_ELF=str(elf),GS_DEPENDENCY_ROOT=str(root))
    run([sys.executable,'-B',ROOT/'tools/gs_tab_integer_getter/prepare_dependencies.py','--dependency-root',root],env,'prepare.log')
    run([sys.executable,'-B',ROOT/'tests/GsFoundation.TabIntegerGetter/test_elf_verifier.py'],env,'static-new.log')
    h=R/'historical';c=R/'current'
    run(['sha256sum','-c','docs/gs-foundation/config-dotnet/FROZEN.sha256'],env,'historical-config-hashes.log',h)
    run([sys.executable,'-B',h/'docs/gs-server-authority/config-loading/verify_evidence.py','--elf',elf],env,'historical-config-static.log')
    for config in ['Debug','Release']:
        opts=['-c',config,'-p:UseSharedCompilation=false','-m:1','-v:q']
        run(['dotnet','build',ROOT/'tests/GsFoundation.TabIntegerGetter/GsFoundation.TabIntegerGetter.Tests.csproj',*opts,'-p:GsFoundationDependenciesRoot='+str(c/'server/GS')],env,f'build-new-{config}.log')
        run(['dotnet',R/f'bin/tests/{config}/net8.0/GsFoundation.TabIntegerGetter.Tests.dll',settings,loose],env,f'new-{config}.log')
        run(['dotnet','build',c/'tests/GsFoundation.Configuration/Recovered.GsConfiguration.Tests.csproj',*opts],env,f'build-old-{config}.log')
        run(['dotnet',c/f'runtime/gs-foundation/config/bin/tests/{config}/net8.0/Recovered.GsConfiguration.Tests.dll',c/'tests/GsFoundation.Configuration/reference-vectors.json'],env,f'old-{config}.log')
    print('PASS final aggregate: new getter, historical proof and unchanged old C# assertions on current one-file overlay')
