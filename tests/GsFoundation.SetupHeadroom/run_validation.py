#!/usr/bin/env python3
"""Build isolated own-code snapshots; never edits old evidence or source manifests."""
import hashlib, json, os, re, shutil, subprocess, sys
from pathlib import Path
ROOT = Path(__file__).resolve().parents[2]
DOC = ROOT / 'docs/gs-foundation/setup-headroom'
EVIDENCE = DOC / 'evidence'
BASELINE = json.loads((DOC / 'baseline.json').read_text())
DOTNET = os.environ.get('DOTNET', 'dotnet')

def normalized(text):
    return text.replace(str(ROOT), '<stage>').replace(str(ROOT.parents[2]), '<workspace>')

def run(command, cwd, log):
    result = subprocess.run(command,cwd=cwd,capture_output=True,text=True,timeout=90)
    output = result.stdout + result.stderr
    log.append(normalized('$ ' + ' '.join(map(str,command)) + '\n' + output))
    if result.returncode:
        raise RuntimeError('Command failed:\n' + log[-1])
    return output

def main():
    EVIDENCE.mkdir(parents=True,exist_ok=True)
    subprocess.run([sys.executable,'-B',str(ROOT/'tests/GsFoundation.SetupHeadroom/verify_scope.py')],check=True)
    records=[]
    for profile in ['before-source-before-tests','current-source-before-tests','current-source-current-tests']:
        snapshot = ROOT / 'runtime/gs-foundation/setup-headroom' / profile
        snapshot.mkdir(parents=True,exist_ok=True)
        copied=[]
        for row in BASELINE['files']:
            path=row['path']
            old = profile=='before-source-before-tests' or (profile=='current-source-before-tests' and path.startswith('tests/'))
            source=ROOT/(row['beforePath'] if old else path)
            destination=snapshot/path;destination.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(source,destination)
            copied.append({'path':path,'sha256':hashlib.sha256(destination.read_bytes()).hexdigest(),'fromBefore':old})
        log=[];runs=[]
        for configuration in ['Debug','Release']:
            for module,directory in [('TransportBuffer','transport-buffer'),('SetupPayload','setup-payload')]:
                project='tests/GsFoundation.'+module+'/GsFoundation.'+module+'.Tests.csproj'
                build=run([DOTNET,'build',project,'-c',configuration,'-p:UseSharedCompilation=false','-m:1'],snapshot,log)
                assert '0 Warning(s)' in build and '0 Error(s)' in build
                output=run([DOTNET,'runtime/gs-foundation/'+directory+'/bin/tests/'+configuration+'/net8.0/GsFoundation.'+module+'.Tests.dll'],snapshot,log)
                match=re.search(r'RESULT scenarios=(\d+) assertions=(\d+)',output);assert match,output
                scenarios,assertions=map(int,match.groups())
                if profile!='current-source-current-tests':
                    assert (scenarios,assertions)==({'TransportBuffer':(9,200343),'SetupPayload':(8,79796)}[module]),(profile,module,scenarios,assertions)
                runs.append({'module':module,'configuration':configuration,'scenarios':scenarios,'assertions':assertions,'warnings':0,'errors':0})
                print(profile+' '+module+' '+configuration+' '+match.group(),flush=True)
        (EVIDENCE/(profile+'.txt')).write_text('\n'.join(log))
        records.append({'profile':profile,'copiedSources':copied,'runs':runs})
    (EVIDENCE/'snapshot-validation.json').write_text(json.dumps({'profiles':records,'originalGsNativeLuaExecuted':False,'socketsOpened':False},indent=2)+'\n')

if __name__=='__main__':main()
