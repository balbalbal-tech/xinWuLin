#!/usr/bin/env python3
"""Link actual ActorView/material/order/model-loader + actual shared DTOs; no Main/UI/server run."""
import datetime,hashlib,json,os,re,shutil,subprocess,tempfile
from pathlib import Path
HERE=Path(__file__).resolve().parent;TARGET=HERE.parents[1]
MODELS=['player_unity_1011','npc_10094','npc_10167','monster_10001','npc_10164','wea_knife_5','wea_npc_10164_box','wea_npc_10164_fish']
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
    env=os.environ.copy();dotnet=shutil.which(env.get('DOTNET','dotnet'));godot=shutil.which(env.get('GODOT_BIN','godot'))
    if not dotnet or not godot:raise RuntimeError('Use installed DOTNET/GODOT_BIN')
    runs=HERE/'.runs';runs.mkdir(exist_ok=True);run=Path(tempfile.mkdtemp(prefix=datetime.datetime.now(datetime.timezone.utc).strftime('%Y%m%d-%H%M%S-'),dir=runs));project=run/'project';assets=project/'assets/characters';assets.mkdir(parents=True)
    for name in ['NativeActorProbe.csproj','Harness.cs','Harness.tscn','project.godot']:shutil.copyfile(HERE/name,project/name)
    inputs={};original=TARGET/'client/assets/characters'
    for name in MODELS:
        p=original/(name+'.gltf');g=json.loads(p.read_text());paths=[p]+[original/x['uri'] for group in ['buffers','images'] for x in g.get(group,[])]
        for source in paths:
            inputs[str(source.relative_to(TARGET))]=sha(source);target=assets/source.relative_to(original);target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(source,target)
    shutil.copyfile(original/'manifest.json',assets/'manifest.json')
    production=['client/World/'+n+'.cs' for n in ['ActorView','SourceActorBindings','SourceModelLoader','SourceMaterials','SourceRenderOrder']]+['client/UI/SourceFonts.cs','shared/Protocol.cs']
    for relative in production:inputs[relative]=sha(TARGET/relative)
    npcs=json.loads((TARGET/'server/data/unity_npcs.json').read_text())['npcs'];roles=json.loads((TARGET/'server/data/unity_roles.json').read_text())['roles'];items=json.loads((TARGET/'server/data/unity_items.json').read_text())['items']
    def native_model(m):return {'modelId':m['native']['Id'],'resourceName':m['native']['strFile'],'modelPath':'res://assets/characters/'+m['native']['strFile']+'.gltf','defaultAnimation':m['defaultAnimation']['name'] if m['defaultAnimation'] else ''}
    def npc(spawn):
        x=next(n for n in npcs if n['spawn']['spawnId']==spawn);model=native_model(x['model']);return {'id':spawn,'sourceSpawnId':spawn,'sourceEntryId':x['prototype']['charTypeId'],'sourceMapId':x['spawn']['map_id'],'name':x['name'],'modelId':model['modelId'],'modelResource':model['resourceName'],'modelPath':model['modelPath'],'defaultAnimation':model['defaultAnimation'],'headingDegrees':x['spawn']['o'],'modelScale':x['prototype']['modelScale'],'leftProp':native_model(x['leftWeapon']) if x['leftWeapon'] else None,'rightProp':native_model(x['rightWeapon']) if x['rightWeapon'] else None}
    role=next(x for x in roles if x['native']['Id']==1011);item=next(x for x in items if x['native']['itemTypeID']==1001)
    player={'id':1,'nativeRoleId':1011,'bodyType':1,'bodyModels':[native_model(role['defaultBodyModels'][k]) for k in ['modHr','modHd','modBd','modLe']], 'inventory':[{'nativeItemId':1001,'modelId':item['equipment']['itemModeId'],'modelPath':'res://assets/characters/'+item['model']['native']['strFile']+'.gltf','kind':'weapon','equipped':False}]}
    (project/'fixtures.json').write_text(json.dumps({'player':player,'fisher':npc(24890),'guide':npc(24849)},ensure_ascii=False))
    env.update(DOTNET_ROOT=str(Path(dotnet).parent),DOTNET_CLI_HOME=str(run/'dotnet-home'),DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_NOLOGO='1',DOTNET_GENERATE_ASPNET_CERTIFICATE='false',GODOT_SILENCE_ROOT_WARNING='1');env['PATH']=str(Path(dotnet).parent)+os.pathsep+env.get('PATH','')
    for key,d in [('XDG_DATA_HOME','data'),('XDG_CONFIG_HOME','config'),('XDG_CACHE_HOME','cache')]:env[key]=str(run/d)
    (project/'NuGet.Config').write_text('<configuration><packageSources><clear /></packageSources></configuration>\n')
    for label,cmd in [('build',[dotnet,'build',str(project/'NativeActorProbe.csproj'),'--nologo','-v:q',f'-p:ProductionRoot={TARGET}','-p:NuGetAudit=false','-p:UseSharedCompilation=false','-m:1']),('runtime',[godot,'--headless','--audio-driver','Dummy','--path',str(project)])]:
        with (run/(label+'.log')).open('w') as stream:r=subprocess.run(cmd,cwd=project,env=env,stdout=stream,stderr=subprocess.STDOUT,timeout=180)
        log=(run/(label+'.log')).read_text();print(log[-8000:])
        if r.returncode:raise RuntimeError(label+' failed '+str(run))
        if label=='runtime' and ('NATIVE_ACTOR_PROBE_OK' not in log or re.search(r'(?m)^(?:ERROR|SCRIPT ERROR|WARNING):',log)):raise RuntimeError('unclean runtime '+str(run))
    for path,expected in inputs.items():
        if sha(TARGET/path)!=expected:raise RuntimeError('Input changed during probe '+path)
    results=list((run/'data').rglob('native-actor-result.json'));assert len(results)==1
    result=json.loads(results[0].read_text());result.update(inputSha256=inputs,utc=datetime.datetime.now(datetime.timezone.utc).isoformat());(run/'result.json').write_text(json.dumps(result,indent=2)+'\n')
    print('PASS production native actor probe',run)
if __name__=='__main__':main()
