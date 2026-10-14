#!/usr/bin/env python3
"""Portable explicit-input reproducer. Run only with the documented official tools."""
import argparse, hashlib, json, os, subprocess, sys
from pathlib import Path
sys.dont_write_bytecode=True
from verify_release import verify, load_bundle, safe, require, normalize_raw

PROJECTS=[('MobileRuntimeAdmission','tests/MobileRuntimeAdmission/MobileRuntimeAdmission.csproj'),('MobileBootstrapHost','tests/MobileBootstrapHost/MobileBootstrapHost.csproj'),('MobileBootstrapCli','tests/MobileBootstrapCli/MobileBootstrapCli.csproj'),('MobileRegionSampling','server/GS/MobileRegionSampling/tests/Tests.csproj')]
def file_sha(path):
    h=hashlib.sha256()
    with path.open('rb') as f:
        for chunk in iter(lambda:f.read(1024*1024),b''): h.update(chunk)
    return h.hexdigest()
def prepare(a):
    root=a.repo_root.resolve();output=a.output.resolve()
    result=verify(root,a.recovery_zip);bundle=load_bundle(root)
    require(not output.exists(),'output must be a fresh nonexistent directory')
    require(not output.is_relative_to(root),'output must be outside source repository')
    dotnet=a.dotnet.resolve();maps=a.maps.resolve();native=a.native_dir.resolve();config=a.nuget_config.resolve()
    require(dotnet.is_file() and config.is_file(),'explicit SDK executable and NuGet config are required')
    require(file_sha(maps)==bundle['environment']['maps']['sha256'],'extracted maps_s.pak identity mismatch')
    require(file_sha(native/'libbusiness_lua.so')==bundle['environment']['nativeLua']['sha256'],'native Lua library identity mismatch')
    commands=[]
    for c in ('Debug','Release'):
        for name,project in PROJECTS:
            build=[str(dotnet),'build',project,'-c',c,'--no-incremental','--configfile',str(config),'-m:1','-nr:false','-p:UseSharedCompilation=false','-p:BuildInParallel=false']
            if name=='MobileRuntimeAdmission': run=[str(dotnet),f'tests/{name}/bin/{c}/net8.0/Jianxia2.BusinessHost.Tests.dll',str(root),str(maps),str(output/('final-'+c))]
            elif name=='MobileBootstrapHost': run=[str(dotnet),f'tests/{name}/bin/{c}/net8.0/Jianxia2.BusinessHost.Tests.dll',str(root),str(maps),str(safe(root,'tests/MobileBootstrapHost/projection/test-projection.json')),str(output/('static-'+c))]
            elif name=='MobileBootstrapCli': run=[str(dotnet),f'tests/{name}/bin/{c}/net8.0/MobileBootstrapCli.dll',str(safe(root,'docs/mobile-bootstrap-godot/godot-static-projection.json'))]
            else: run=[str(dotnet),f'runtime/gs-foundation/mobile-region-sampling/bin/tests/{c}/net8.0/Tests.dll',str(safe(root,bundle['environment']['samplerOracleRepositoryPath']))]
            commands.append({'name':name,'configuration':c,'build':build,'run':run})
    return root,output,dotnet,native,bundle,result,commands
def main():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('--repo-root',type=Path,default=Path(__file__).resolve().parents[2]);p.add_argument('--dotnet',type=Path,required=True);p.add_argument('--maps',type=Path,required=True);p.add_argument('--native-dir',type=Path,required=True);p.add_argument('--nuget-config',type=Path,required=True);p.add_argument('--output',type=Path,required=True);p.add_argument('--recovery-zip',type=Path);p.add_argument('--plan-only',action='store_true')
    a=p.parse_args();root,out,dotnet,native,bundle,static,commands=prepare(a)
    if a.plan_only:
        print(json.dumps({'status':'PASS_INPUTS_AND_COMMAND_PLAN_ONLY','sdkExecuted':False,'staticVerification':static,'commands':commands},indent=2));return
    env=os.environ.copy();env.update({'DOTNET_ROOT':str(dotnet.parent),'DOTNET_CLI_HOME':str(out/'dotnet-home'),'DOTNET_SKIP_FIRST_TIME_EXPERIENCE':'1','DOTNET_CLI_TELEMETRY_OPTOUT':'1','MSBUILDDISABLENODEREUSE':'1','DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE':'true','NUGET_PACKAGES':str(out/'nuget-packages'),'LD_LIBRARY_PATH':str(native)})
    out.mkdir();(out/'logs').mkdir()
    require(subprocess.check_output([str(dotnet),'--version'],cwd=root,env=env,text=True).strip()=='8.0.425','official SDK 8.0.425 required')
    def logged(cmd,path):
        with path.open('wb') as f: subprocess.run(cmd,cwd=root,env=env,stdout=f,stderr=subprocess.STDOUT,check=True)
    for entry in commands:
        label=entry['name']+'-'+entry['configuration']
        build=out/'logs'/('build-'+label+'.log');logged(entry['build'],build)
        log=build.read_text();require('0 Warning(s)' in log and '0 Error(s)' in log,'nonclean build: '+label)
        logged(entry['run'],out/'logs'/('run-'+label+'.log'))
    fresh=[]
    for e in bundle['evaluatedCompileBindings']:
        args=[str(dotnet),'msbuild',e['project'],'-property:Configuration='+e['configuration'],'-getItem:Compile,ProjectReference','-getProperty:TargetPath,MSBuildProjectFullPath','-m:1','-nr:false','-p:UseSharedCompilation=false']
        raw=json.loads(subprocess.check_output(args,cwd=root,env=env,text=True))
        actual=normalize_raw(raw,e)
        require(actual=={'project':e['project'],'target':e['target'],'compile':[f['path'] for f in e['compile']],'project_references':e['project_references']},'fresh evaluated graph differs: '+e['project'])
        fresh.append({'project':e['project'],'configuration':e['configuration'],'target':e['target'],'target_sha256':file_sha(safe(root,e['target']))})
    for c in ('Debug','Release'):
        actual=json.loads((out/('final-'+c)/'RESULT.json').read_text())
        require(actual==bundle['resultRecords']['final-'+c+'/RESULT.json'],'fresh admission result differs')
        actual_static=json.loads((out/('static-'+c)/'RESULT.json').read_text())
        expected_static=bundle['resultRecords']['static-'+c+'/RESULT.json']
        require(all(actual_static[k]==expected_static[k] for k in ('status','profile','tests','passed','boundaries','projectionSha256')),'fresh Host semantic result differs')
    final={'status':'PASS_FRESH_EXECUTION','staticVerification':static,'builds':8,'evaluatedConfigurations':72,'results':{c:json.loads((out/('final-'+c)/'RESULT.json').read_text()) for c in ('Debug','Release')},'freshTargetIdentities':fresh,'historicalDllByteEqualityRequired':False}
    (out/'REPRODUCTION_RESULT.json').write_text(json.dumps(final,indent=2)+'\n');print(json.dumps({'status':final['status'],'receipt':str(out/'REPRODUCTION_RESULT.json')},indent=2))
if __name__=='__main__':
    try: main()
    except (OSError,ValueError,KeyError,subprocess.SubprocessError) as e: sys.exit('Reproduction failed: '+str(e))
