#!/usr/bin/env python3
"""Isolated, hash-pinned reproduction. NEW independent world, not original GS authority.
Default performs the full managed regression; --verify-only / --build-only do not run it.
Never builds or writes the shared tree; requires the exact audited Shared assembly.
"""
from pathlib import Path
import argparse, hashlib, json, os, shutil, subprocess, tempfile
from xml.sax.saxutils import escape

def digest(p):
    h=hashlib.sha256()
    with p.open('rb') as f:
        for b in iter(lambda:f.read(1024*1024),b''):h.update(b)
    return h.hexdigest()

def verify_one(p,row):
    if not p.is_file() or p.stat().st_size!=row['bytes'] or digest(p)!=row['sha256']:
        raise SystemExit(f'INPUT_MISMATCH: {p}')

def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--repo',type=Path,required=True,help='Repository root containing shared, server-business and config')
    parser.add_argument('--maps',type=Path,help='Directory containing exact per-resource navigation.json.gz; default REPO/client/assets/maps')
    parser.add_argument('--shared',type=Path,help='Audited Jianxia2.Shared.dll; default REPO/shared/bin/Release/net8.0/Jianxia2.Shared.dll')
    parser.add_argument('--dotnet',default='dotnet',help='.NET 8 SDK executable')
    parser.add_argument('--output',type=Path,help='New output directory for non-secret result files')
    flags=parser.add_mutually_exclusive_group();flags.add_argument('--verify-only',action='store_true');flags.add_argument('--build-only',action='store_true')
    a=parser.parse_args();repo=a.repo.resolve();here=Path(__file__).resolve().parent
    spec_path=here.parent.parent/'docs/configured-world/managed-integration/reproduction-inputs.json'
    spec=json.loads(spec_path.read_text());maps=(a.maps or repo/'client/assets/maps').resolve();shared=(a.shared or repo/'shared/bin/Release/net8.0/Jianxia2.Shared.dll').resolve()
    def verify():
        for row in spec['compile']+spec['data']:verify_one(repo/row['path'],row)
        for row in spec['navigation']:verify_one(maps/row['path'],row)
        verify_one(shared,spec['sharedAssembly'])
    verify()
    if a.verify_only:
        print(json.dumps({'status':'PASS','mode':'verify-only','productionSources':len(spec['compile']),'dataInputs':len(spec['data']),'navigationInputs':len(spec['navigation']),'sharedSha256':digest(shared),'runtimeExecuted':False}));return
    if a.output is None:parser.error('--output is required except for --verify-only')
    output=a.output.resolve();output.mkdir(parents=True,exist_ok=True)
    if list(output.iterdir()):raise SystemExit('OUTPUT_NOT_EMPTY: use a fresh directory, no existing result is overwritten')
    dotnet=shutil.which(a.dotnet)
    if dotnet is None:raise SystemExit('DOTNET_NOT_FOUND: provide an installed .NET 8 SDK with --dotnet')
    # All binaries, caches and temporary access-token/character/profile files are confined to this new disposable directory.
    with tempfile.TemporaryDirectory(prefix='new-world-managed-') as work:
        work=Path(work);project=work/'project';project.mkdir()
        for n in ['Program.cs','MemoryDuplex.cs','ProductionDependencies.cs']:shutil.copyfile(here/n,project/n)
        includes='\n'.join(f'<Compile Include="{escape(str(repo/r["path"]), {chr(34): "&quot;"})}" />' for r in spec['compile'])
        reference=escape(str(shared),{chr(34):'&quot;'})
        (project/'ManagedIntegration.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><TreatWarningsAsErrors>true</TreatWarningsAsErrors></PropertyGroup><ItemGroup><Reference Include="Jianxia2.Shared"><HintPath>'+reference+'</HintPath><Aliases>BaseShared</Aliases></Reference>'+includes+'</ItemGroup></Project>')
        (work/'NuGet.Config').write_text('<configuration><packageSources><clear /></packageSources></configuration>')
        env=os.environ.copy();env.update({'DOTNET_CLI_HOME':str(work/'dotnet-home'),'DOTNET_NOLOGO':'1','DOTNET_CLI_TELEMETRY_OPTOUT':'1','DOTNET_SKIP_FIRST_TIME_EXPERIENCE':'1','NUGET_PACKAGES':str(work/'nuget'),'XDG_CACHE_HOME':str(work/'cache')})
        with (output/'build.log').open('w') as log:
            for command in [[dotnet,'restore',str(project/'ManagedIntegration.csproj'),'--configfile',str(work/'NuGet.Config')],[dotnet,'build',str(project/'ManagedIntegration.csproj'),'-c','Release','--no-restore']]:
                subprocess.run(command,check=True,env=env,stdout=log,stderr=subprocess.STDOUT)
        verify()
        if a.build_only:
            result={'status':'PASS','mode':'build-only','runtimeExecuted':False,'authority':spec['authority'],'sharedSha256':digest(shared)}
        else:
            with (output/'run.log').open('w') as log:
                subprocess.run([dotnet,str(project/'bin/Release/net8.0/ManagedIntegration.dll'),str(repo),str(output),str(maps),str(work/'test-saves')],check=True,env=env,stdout=log,stderr=subprocess.STDOUT)
            verify();result=json.loads((output/'results/integration.json').read_text())
            for field,want in spec['expectedCoverage'].items():
                if result.get(field)!=want:raise SystemExit('UNEXPECTED_COVERAGE: '+field)
            if result.get('status')!='PASS' or result.get('listenersOpened')!=0 or result.get('engineExecuted') or result.get('gsLuaExecuted'):raise SystemExit('UNEXPECTED_RUN_RESULT')
            result['mode']='full-managed-regression'
        result['temporarySaveAndTokenFilesRemovedOnExit']=True
    (output/'reproduction-summary.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result))
if __name__=='__main__':main()
