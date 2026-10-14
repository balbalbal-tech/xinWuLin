#!/usr/bin/env python3
"""Explicit-input minimal metric/idle regression runner; no Godot engine invocation."""
import argparse,json,os,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
from verify_release import verify,bundle,safe,sha,require
NAMES=['MobileMetricTransaction','MobileMetricWire','MobileMovementClient','MobileMetricAction','IndependentMetric','MobileRuntimeAdmission','MobileMetricPersistence']
def main():
    p=argparse.ArgumentParser();p.add_argument('--repo-root',type=Path,default=Path(__file__).resolve().parents[2]);p.add_argument('--dotnet',type=Path,required=True);p.add_argument('--maps',type=Path,required=True);p.add_argument('--native-dir',type=Path,required=True);p.add_argument('--nuget-config',type=Path,required=True);p.add_argument('--output',type=Path,required=True);p.add_argument('--plan-only',action='store_true');a=p.parse_args()
    root=a.repo_root.resolve();out=a.output.resolve();verify(root);d=bundle(root)
    dotnet=a.dotnet.resolve();maps=a.maps.resolve();native=a.native_dir.resolve();config=a.nuget_config.resolve()
    require(not out.exists() and not out.is_relative_to(root),'fresh output outside repository required')
    require(dotnet.is_file() and config.is_file(),'explicit official SDK and package config required')
    require(sha(maps.read_bytes())==d['environment']['mapsPakSha256'],'extracted maps identity mismatch')
    require(sha((native/'libbusiness_lua.so').read_bytes())==d['environment']['nativeLuaSha256'],'native library identity mismatch')
    nav=str(safe(root,'server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz'));commands=[]
    for c in ['Debug','Release']:
        for name in NAMES:
            project='tests/'+name+'/'+name+'.csproj';binding=next(x for x in d['coreEvaluatedBindings'] if x['project']==project and x['configuration']==c)
            if name in ('MobileMetricTransaction','MobileRuntimeAdmission'):args=[str(root),str(maps),str(out/('final-'+name+'-'+c))]
            elif name=='MobileMetricPersistence':args=[str(root),str(out/('final-MobileMetricTransaction-'+c)),str(out/('final-MobileRuntimeAdmission-'+c)),str(out/('final-'+name+'-'+c))]
            elif name=='MobileMetricWire':args=[str(safe(root,'docs/mobile-movement-protocol-20261014/fixtures/source-fixtures.json')),nav]
            else:args=[nav]
            commands.append({'name':name,'configuration':c,'build':[str(dotnet),'build',project,'-c',c,'--no-incremental','--configfile',str(config),'-m:1','-nr:false','-p:UseSharedCompilation=false','-p:BuildInParallel=false'],'run':[str(dotnet),str(safe(root,binding['target']))]+args})
    if a.plan_only:print(json.dumps({'status':'PASS_PLAN_ONLY','sdkExecuted':False,'commands':commands},indent=2));return
    out.mkdir();(out/'logs').mkdir();env=dict(os.environ,DOTNET_ROOT=str(dotnet.parent),DOTNET_CLI_HOME=str(out/'dotnet-home'),NUGET_PACKAGES=str(out/'nuget'),DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',MSBUILDDISABLENODEREUSE='1',LD_LIBRARY_PATH=str(native))
    require(subprocess.check_output([str(dotnet),'--version'],cwd=root,env=env,text=True).strip()=='8.0.425','SDK8.0.425 required')
    receipts=[]
    for item in commands:
        for step in ['build','run']:
            log=out/'logs'/(step+'-'+item['name']+'-'+item['configuration']+'.log')
            with log.open('wb') as f:subprocess.run(item[step],cwd=root,env=env,stdout=f,stderr=subprocess.STDOUT,check=True)
            b=log.read_bytes()
            if step=='build':require(b'0 Warning(s)' in b and b'0 Error(s)' in b,'unclean build')
            receipts.append({'path':log.relative_to(out).as_posix(),'sha256':sha(b)})
    for c in ['Debug','Release']:
        for name in ['MobileMetricTransaction','MobileRuntimeAdmission']:
            key='final-'+name+'-'+c+'/RESULT.json';require(json.loads((out/key).read_text())==d['selectedResults'][key],'fresh semantic result mismatch')
    (out/'REPRODUCTION_RESULT.json').write_text(json.dumps({'status':'PASS_FRESH_SELECTED_CORE_REGRESSIONS','configurations':['Debug','Release'],'projects':NAMES,'logs':receipts,'godotEngineRun':False,'fullHistoricalNativeMatrixRerun':False},indent=2)+'\n')
    print('PASS: selected metric/idle regressions; '+str(out/'REPRODUCTION_RESULT.json'))
if __name__=='__main__':
    try:main()
    except (OSError,ValueError,KeyError,StopIteration,subprocess.SubprocessError) as e:sys.exit('Reproduction failed: '+str(e))
