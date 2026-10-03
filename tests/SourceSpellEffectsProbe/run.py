#!/usr/bin/env python3
"""Isolated production source-spell renderer and real target model; no fullclient/server/GUI."""
import datetime,hashlib,json,os,re,shutil,subprocess,tempfile
from pathlib import Path
HERE=Path(__file__).resolve().parent;TARGET=HERE.parents[1]
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
    env=os.environ.copy();dotnet=shutil.which(env.get('DOTNET','dotnet'));godot=shutil.which(env.get('GODOT_BIN','godot'))
    if not dotnet or not godot:raise RuntimeError('Use installed DOTNET/GODOT_BIN; no download/install here')
    runs=HERE/'.runs';runs.mkdir(exist_ok=True);run=Path(tempfile.mkdtemp(prefix=datetime.datetime.now(datetime.timezone.utc).strftime('%Y%m%d-%H%M%S-'),dir=runs));project=run/'project';project.mkdir()
    for name in ['SourceSpellEffectsProbe.csproj','Harness.cs','Harness.tscn','project.godot']:shutil.copyfile(HERE/name,project/name)
    inputs={};effects=TARGET/'client/assets/source-spell-effects';shutil.copytree(effects,project/'assets/source-spell-effects')
    for f in effects.rglob('*'):
        if f.is_file():inputs[str(f.relative_to(TARGET))]=sha(f)
    original=TARGET/'client/assets/characters';model=original/'monster_10001.gltf';g=json.loads(model.read_text());paths=[model,original/'manifest.json']+[original/x['uri'] for group in ['buffers','images'] for x in g.get(group,[])]
    for source in paths:
        inputs[str(source.relative_to(TARGET))]=sha(source);dest=project/'assets/characters'/source.relative_to(original);dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(source,dest)
    for relative in ['client/World/SourceSpellEffects.cs','client/World/SourceModelLoader.cs','client/World/SourceRenderOrder.cs']:inputs[relative]=sha(TARGET/relative)
    env.update(DOTNET_ROOT=str(Path(dotnet).parent),DOTNET_CLI_HOME=str(run/'dotnet-home'),DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_NOLOGO='1',DOTNET_GENERATE_ASPNET_CERTIFICATE='false',GODOT_SILENCE_ROOT_WARNING='1');env['PATH']=str(Path(dotnet).parent)+os.pathsep+env.get('PATH','')
    for key,d in [('XDG_DATA_HOME','data'),('XDG_CONFIG_HOME','config'),('XDG_CACHE_HOME','cache')]:env[key]=str(run/d)
    (project/'NuGet.Config').write_text('<configuration><packageSources><clear /></packageSources></configuration>\n')
    for label,cmd in [('build',[dotnet,'build',str(project/'SourceSpellEffectsProbe.csproj'),'--nologo','-v:q',f'-p:ProductionRoot={TARGET}','-p:NuGetAudit=false','-p:UseSharedCompilation=false','-m:1']),('runtime',[godot,'--headless','--audio-driver','Dummy','--path',str(project)])]:
        with (run/(label+'.log')).open('w') as stream:r=subprocess.run(cmd,cwd=project,env=env,stdout=stream,stderr=subprocess.STDOUT,timeout=180)
        text=(run/(label+'.log')).read_text();print(text[-8000:])
        if r.returncode:raise RuntimeError(label+' failed '+str(run))
        if label=='runtime' and ('SOURCE_SPELL_EFFECTS_PROBE_OK' not in text or re.search(r'(?m)^(?:ERROR|SCRIPT ERROR|WARNING):',text)):raise RuntimeError('unclean native runtime '+str(run))
    for relative,value in inputs.items():
        if sha(TARGET/relative)!=value:raise RuntimeError('Production input changed during test '+relative)
    results=list((run/'data').rglob('spell-effects-result.json'));assert len(results)==1
    result=json.loads(results[0].read_text());result.update(inputSha256=inputs,utc=datetime.datetime.now(datetime.timezone.utc).isoformat());(run/'result.json').write_text(json.dumps(result,indent=2)+'\n')
    print('PASS isolated production source spell effects',run)
if __name__=='__main__':main()
