"""Unexecuted portable method reproduction. No restore, Godot or Client runtime."""
import argparse,hashlib,json,os,subprocess
from pathlib import Path

def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
    ap=argparse.ArgumentParser();ap.add_argument('--dotnet',required=True);ap.add_argument('--output',required=True);a=ap.parse_args()
    here=Path(__file__).resolve().parent;dotnet=Path(a.dotnet).resolve(strict=True);sdk=dotnet.parent/'sdk/8.0.428';refdir=dotnet.parent/'packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0';runtime=dotnet.parent/'shared/Microsoft.NETCore.App/8.0.34'
    refs=sorted(refdir.glob('*.dll'));assert len(refs)==163 and (sdk/'Roslyn/bincore/csc.dll').is_file() and runtime.is_dir()
    sources=[]
    for row in json.loads((here/'SOURCE-PINS.json').read_text()):
        p=here/row['path'];assert p.is_file() and not p.is_symlink() and p.stat().st_size==row['bytes'] and sha(p)==row['sha256'];sources.append(p)
    assert len(sources)==6
    out=Path(a.output).absolute();assert not out.exists();out.mkdir(parents=True)
    env={'PATH':str(dotnet.parent)+':/usr/bin:/bin','LANG':'C.UTF-8','DOTNET_ROOT':str(dotnet.parent),'DOTNET_EnableDiagnostics':'0','DOTNET_MULTILEVEL_LOOKUP':'0','DOTNET_GCHeapHardLimit':'0x10000000','DOTNET_CLI_TELEMETRY_OPTOUT':'1','DOTNET_SKIP_FIRST_TIME_EXPERIENCE':'1'}
    for k in ['HOME','TMPDIR','DOTNET_CLI_HOME','XDG_RUNTIME_DIR','XDG_DATA_HOME','XDG_CACHE_HOME','XDG_CONFIG_HOME']:
        p=out/k.lower();p.mkdir(mode=0o700);env[k]=str(p)
    dll=out/'SlotHintMethod.dll';pdb=dll.with_suffix('.pdb');rc=out/'SlotHintMethod.runtimeconfig.json';rc.write_text(json.dumps({'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.34'},'rollForward':'Disable'}})+'\n')
    rsp=out/'compile.rsp';args=['-nologo','-nostdlib+','-target:exe','-langversion:12','-nullable:enable','-deterministic+','-debug:portable','-checksumalgorithm:SHA256','-warnaserror+','-out:'+str(dll),'-pdb:'+str(pdb)]+['-r:'+str(p) for p in refs]+[str(p) for p in sources];rsp.write_text('\n'.join('"'+s+'"' for s in args)+'\n')
    commands=[('compile',[str(dotnet),str(sdk/'Roslyn/bincore/csc.dll'),'-noconfig','@'+str(rsp)],35),('run',[str(dotnet),'exec','--runtimeconfig',str(rc),str(dll)],10)];results=[]
    for name,argv,timeout in commands:
        with (out/(name+'.log')).open('xb') as f:r=subprocess.run(argv,cwd=out,env=env,stdin=subprocess.DEVNULL,stdout=f,stderr=subprocess.STDOUT,timeout=timeout)
        assert r.returncode==0, name+' failed; retain fresh output'
        assert (out/(name+'.log')).stat().st_size<=16384
        results.append({'name':name,'exit_code':r.returncode})
    assert (out/'compile.log').read_bytes()==b''
    expected=json.loads((here/'ACTUAL-RESULT.json').read_text())['checks'];assert (out/'run.log').read_text().splitlines()==['CHECK '+x for x in expected]+['PASS MOBILE_COMBAT_SLOT_HINT_METHOD 16']
    result={'status':'PORTABLE_METHOD16_PASS','commands':results,'checks':16,'original_run_recreated':False,'GameUi':False,'artifacts':[{'name':p.name,'bytes':p.stat().st_size,'sha256':sha(p)} for p in (dll,pdb,rc)]};(out/'RESULT.json').open('x').write(json.dumps(result,indent=2)+'\n');print(json.dumps(result))
if __name__=='__main__':main()
