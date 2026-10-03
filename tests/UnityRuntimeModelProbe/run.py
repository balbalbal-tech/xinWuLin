#!/usr/bin/env python3
"""Offline isolated glTF/bone/CPU-skin probe; embeds unchanged buffers/textures, no full import scan."""
import base64,datetime,hashlib,json,os,re,shutil,subprocess,tempfile
from pathlib import Path
HERE=Path(__file__).resolve().parent;TARGET=HERE.parents[1]
MODELS=['player_unity_1011','npc_10094','npc_10167','monster_10001','npc_10164','wea_knife_5','wea_npc_10164_box','wea_npc_10164_fish']
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
    env=os.environ.copy();dotnet=shutil.which(env.get('DOTNET','dotnet'));godot=shutil.which(env.get('GODOT_BIN','godot'))
    if not dotnet or not godot:raise RuntimeError('Set DOTNET/GODOT_BIN to installed tools; this runner never installs')
    runs=HERE/'.runs';runs.mkdir(exist_ok=True);run=Path(tempfile.mkdtemp(prefix=datetime.datetime.now(datetime.timezone.utc).strftime('%Y%m%d-%H%M%S-'),dir=runs));project=run/'project';(project/'models').mkdir(parents=True)
    for name in ['UnityRuntimeModelProbe.csproj','Harness.cs','Harness.tscn','project.godot']:shutil.copyfile(HERE/name,project/name)
    inputs={};assets=TARGET/'client/assets/characters'
    for name in MODELS:
        p=assets/(name+'.gltf');g=json.loads(p.read_text());inputs[str(p.relative_to(TARGET))]=sha(p)
        for group,mime in [('buffers','application/octet-stream'),('images','image/png')]:
            for item in g.get(group,[]):
                resource=(assets/item['uri']).resolve()
                if not resource.is_relative_to(assets.resolve()):raise RuntimeError('Unsafe glTF dependency')
                inputs[str(resource.relative_to(TARGET))]=sha(resource)
                item['uri']='data:'+mime+';base64,'+base64.b64encode(resource.read_bytes()).decode()
        (project/'models'/(name+'.json')).write_text(json.dumps(g,separators=(',',':')))
    env.update(DOTNET_ROOT=str(Path(dotnet).parent),DOTNET_CLI_HOME=str(run/'dotnet-home'),DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_NOLOGO='1',DOTNET_GENERATE_ASPNET_CERTIFICATE='false',GODOT_SILENCE_ROOT_WARNING='1')
    env['PATH']=str(Path(dotnet).parent)+os.pathsep+env.get('PATH','')
    for key,d in [('XDG_DATA_HOME','data'),('XDG_CONFIG_HOME','config'),('XDG_CACHE_HOME','cache')]:env[key]=str(run/d)
    (project/'NuGet.Config').write_text('<configuration><packageSources><clear /></packageSources></configuration>\n')
    commands=[('build',[dotnet,'build',str(project/'UnityRuntimeModelProbe.csproj'),'--nologo','-v:q','-p:NuGetAudit=false','-p:UseSharedCompilation=false','-m:1']),('runtime',[godot,'--headless','--audio-driver','Dummy','--path',str(project)])]
    for label,cmd in commands:
        with (run/(label+'.log')).open('w') as stream:r=subprocess.run(cmd,cwd=project,env=env,stdout=stream,stderr=subprocess.STDOUT,timeout=180)
        log=(run/(label+'.log')).read_text();print(log[-8000:])
        if r.returncode:raise RuntimeError(label+' failed '+str(run))
        if label=='runtime' and ('UNITY_RUNTIME_MODELS_PROBE_OK' not in log or re.search(r'(?m)^(?:ERROR|SCRIPT ERROR|WARNING):',log)):raise RuntimeError('unclean runtime '+str(run))
    for relative,expected in inputs.items():
        if sha(TARGET/relative)!=expected:raise RuntimeError('Model changed during probe: '+relative)
    results=list((run/'data').rglob('model-result.json'))
    if len(results)!=1:raise RuntimeError('Missing native runtime result')
    result=json.loads(results[0].read_text());result['inputSha256']=inputs;result['utc']=datetime.datetime.now(datetime.timezone.utc).isoformat()
    (run/'result.json').write_text(json.dumps(result,indent=2)+'\n')
    print('PASS source runtime-model probe',run)
if __name__=='__main__':main()
