#!/usr/bin/env python3
"""Production SourceModelLoader isolated probe. No editor import cache or network."""
import copy,datetime,hashlib,json,os,re,shutil,subprocess,tempfile
from pathlib import Path
HERE=Path(__file__).resolve().parent;TARGET=HERE.parents[1]
MODELS=['player_unity_1011','npc_10094','npc_10167','monster_10001','npc_10164','wea_knife_5','wea_npc_10164_box','wea_npc_10164_fish']
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
    env=os.environ.copy();dotnet=shutil.which(env.get('DOTNET','dotnet'));godot=shutil.which(env.get('GODOT_BIN','godot'))
    if not dotnet or not godot:raise RuntimeError('Set DOTNET/GODOT_BIN to installed tools')
    runs=HERE/'.runs';runs.mkdir(exist_ok=True);run=Path(tempfile.mkdtemp(prefix=datetime.datetime.now(datetime.timezone.utc).strftime('%Y%m%d-%H%M%S-'),dir=runs));project=run/'project';assets=project/'assets/characters';assets.mkdir(parents=True)
    for name in ['SourceModelLoaderProbe.csproj','Harness.cs','Harness.tscn','project.godot']:shutil.copyfile(HERE/name,project/name)
    production=TARGET/'client/World/SourceModelLoader.cs';inputs={str(production.relative_to(TARGET)):sha(production)};original=TARGET/'client/assets/characters'
    for name in MODELS:
        p=original/(name+'.gltf');g=json.loads(p.read_text());paths=[p]+[original/x['uri'] for group in ['buffers','images'] for x in g.get(group,[])]
        for source in paths:
            inputs[str(source.relative_to(TARGET))]=sha(source);target=assets/source.relative_to(original);target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(source,target)
    manifest=json.loads((original/'manifest.json').read_text());inputs['client/assets/characters/manifest.json']=sha(original/'manifest.json')
    base=json.loads((assets/'wea_knife_5.gltf').read_text());binary=(assets/'wea_knife_5.bin').read_bytes()
    def fixture(name,group=None,uri=None):
        g=copy.deepcopy(base);g['buffers'][0]['uri']=name+'.bin';(assets/(name+'.bin')).write_bytes(binary)
        if group:g[group][0]['uri']=uri
        manifest['models'].append({'id':name,'scene':'res://assets/characters/'+name+'.gltf'})
        (assets/(name+'.gltf')).write_text(json.dumps(g));return g
    bad={'parent':'../outside.bin','absolute':'/tmp/outside.bin','network':'https://invalid.example/a.bin','data':'data:application/octet-stream;base64,AA==','percent':'%2e%2e/outside.bin','backslash':'..\\outside.bin'}
    for suffix,uri in bad.items():fixture('bad_buffer_'+suffix,'buffers',uri);fixture('bad_image_'+suffix,'images',uri)
    g=fixture('bad_buffer_size');g['buffers'][0]['byteLength']+=1;(assets/'bad_buffer_size.gltf').write_text(json.dumps(g))
    fixture('bad_png','images','textures/0000000000000000.png');(assets/'textures/0000000000000000.png').write_bytes(b'not a valid source PNG')
    fixture('symlink_buffer');(assets/'symlink_buffer.bin').unlink();(run/'outside.bin').write_bytes(binary);(assets/'symlink_buffer.bin').symlink_to(run/'outside.bin')
    (assets/'manifest.json').write_text(json.dumps(manifest))
    env.update(DOTNET_ROOT=str(Path(dotnet).parent),DOTNET_CLI_HOME=str(run/'dotnet-home'),DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_NOLOGO='1',DOTNET_GENERATE_ASPNET_CERTIFICATE='false',GODOT_SILENCE_ROOT_WARNING='1')
    env['PATH']=str(Path(dotnet).parent)+os.pathsep+env.get('PATH','')
    for key,d in [('XDG_DATA_HOME','data'),('XDG_CONFIG_HOME','config'),('XDG_CACHE_HOME','cache')]:env[key]=str(run/d)
    (project/'NuGet.Config').write_text('<configuration><packageSources><clear /></packageSources></configuration>\n')
    cmds=[('build',[dotnet,'build',str(project/'SourceModelLoaderProbe.csproj'),'--nologo','-v:q',f'-p:ProductionModelLoaderSource={production}','-p:NuGetAudit=false','-p:UseSharedCompilation=false','-m:1']),('runtime',[godot,'--headless','--audio-driver','Dummy','--path',str(project)])]
    for label,cmd in cmds:
        with (run/(label+'.log')).open('w') as stream:r=subprocess.run(cmd,cwd=project,env=env,stdout=stream,stderr=subprocess.STDOUT,timeout=180)
        log=(run/(label+'.log')).read_text();print(log[-8000:])
        if r.returncode:raise RuntimeError(label+' failed '+str(run))
        if label=='runtime' and ('SOURCE_MODEL_LOADER_PROBE_OK' not in log or re.search(r'(?m)^(?:ERROR|SCRIPT ERROR|WARNING):',log)):raise RuntimeError('unclean runtime '+str(run))
    for path,expected in inputs.items():
        if sha(TARGET/path)!=expected:raise RuntimeError('Production input changed during probe '+path)
    results=list((run/'data').rglob('loader-result.json'))
    if len(results)!=1:raise RuntimeError('Missing runtime result')
    result=json.loads(results[0].read_text());result.update(inputSha256=inputs,utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),preimportedGodotCache=False,unsafeUriFixtures=15)
    (run/'result.json').write_text(json.dumps(result,indent=2)+'\n');print('PASS production source model loader',run)
if __name__=='__main__':main()
