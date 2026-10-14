#!/usr/bin/env python3
"""Portable movement payload verification; SDK is opt-in and must have one owner."""
from pathlib import Path
import argparse,hashlib,json,os,shutil,subprocess,sys,tempfile,xml.etree.ElementTree as ET
D=Path(__file__).resolve().parent;DEFAULT_REPO=D.parents[1]
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
    p=argparse.ArgumentParser();mode=p.add_mutually_exclusive_group();mode.add_argument('--verify-only',action='store_true');mode.add_argument('--build',action='store_true');p.add_argument('--repo-root',type=Path,default=DEFAULT_REPO);p.add_argument('--output-dir',type=Path);p.add_argument('--dotnet');a=p.parse_args()
    repo=a.repo_root.resolve();out=(a.output_dir or Path(tempfile.mkdtemp(prefix='jianxia-mobile-movement-repro-'))).resolve();out.mkdir(parents=True,exist_ok=True)
    manifest=json.loads((D/'BUNDLE_MANIFEST.json').read_text())
    for f in manifest['files']:
        path=repo/f['path'];assert path.is_file() and sha(path)==f['sha256'],f['path']
    project=repo/'tests/MobileMovementProtocol.SourceFixtures/MobileMovementProtocol.SourceFixtures.csproj'
    xml=ET.fromstring(project.read_text());fixtures=[n for n in xml.iter('None')if n.get('Link')=='source-fixtures.json'];assert len(fixtures)==1
    assert (project.parent/fixtures[0].get('Include')).resolve()==(D/'fixtures/source-fixtures.json').resolve()
    assert fixtures[0].get('TargetPath')=='source-fixtures.json' and fixtures[0].get('CopyToOutputDirectory')=='PreserveNewest'
    actual=D/'artifacts';sdk=False
    if a.build:
        executable=a.dotnet or shutil.which('dotnet')
        if not executable:raise RuntimeError('Supply the offline .NET8.0.425 executable with --dotnet.')
        common=(repo/'shared/MobileWorldProtocol/MobileWorldProtocol.csproj').resolve()
        if not common.is_file():raise FileNotFoundError('Apply the MobileWorldProtocol dependency first: '+str(common))
        env=dict(os.environ,DOTNET_CLI_HOME=str(out/'dotnet-home'),NUGET_PACKAGES=str(out/'nuget'),DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_CLI_USE_MSBUILD_SERVER='0',DOTNET_GENERATE_ASPNET_CERTIFICATE='false')
        version=subprocess.check_output([executable,'--version'],cwd=D,env=env,text=True).strip();assert version=='8.0.425',version
        def invoke(name,args):
            with (out/name).open('w') as log:subprocess.run([executable,*map(str,args)],cwd=D,env=env,stdout=log,stderr=subprocess.STDOUT,check=True)
        shared=['-p:BuildInParallel=false','--disable-build-servers','-p:UseSharedCompilation=false','-m:1','-nr:false']
        invoke('restore.log',['restore',project,'--configfile',D/'NuGet.Config',*shared])
        actual=out/'actual';actual.mkdir(exist_ok=True)
        for configuration in ['Debug','Release']:
            lower=configuration.lower();invoke(lower+'-build.log',['build',project,'-c',configuration,'--no-restore',*shared])
            assembly=project.parent/'bin'/configuration/'net8.0/MobileMovementProtocol.SourceFixtures.dll'
            invoke(lower+'-tests.json',[assembly,actual/(lower+'-decoded.json')])
            result=json.loads((out/(lower+'-tests.json')).read_text());assert result['status']=='PASS' and result['fixtureCases']==29 and result['assertions']>=1278
        sdk=True
    command=[sys.executable,D/'verification/portable_review.py','--repo',repo,'--actual',actual,'--output',out/'independent-review']
    with (out/'portable-review.log').open('w')as log:subprocess.run(list(map(str,command)),stdout=log,stderr=subprocess.STDOUT,check=True)
    summary=dict(status='PASS',filesVerified=len(manifest['files']),sdkInvoked=sdk,fixtureRelocationVerified=True,csharpChanged=False,output=str(out),integrationPrerequisite='Main shared project Compile glob must exclude MobileMovementProtocol/**/*.cs; full Host/Shared shifted integration is a separate owner check.')
    (out/'REPRODUCTION_RESULT.json').write_text(json.dumps(summary,indent=2)+'\n');print(json.dumps(summary,indent=2))
if __name__=='__main__':main()
