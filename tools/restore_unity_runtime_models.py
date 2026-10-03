#!/usr/bin/env python3
"""Restore only role1011 and two proven NPC idle omissions from inert Unity YAML.

All other 68-NPC models/props are validated and reused. No source Unity changes,
renaming guess, game binary, or whole-corpus export. --check recreates changed
models in a temporary directory and requires byte-identical production output.
"""
from __future__ import annotations
import argparse, copy, hashlib, json, tempfile
from pathlib import Path
from convert_characters import COMMIT, Export, guid_index, unity_docs

ROLE=1011
MODEL='player_unity_1011'
IDLE_REPAIRS={'npc_10094':'relax_82','npc_10167':'relax_38'}
CLIPS={'idle':'s_stand1_m1','run':'s_move_m1','attack':'act_j1_m1','hurt':'k_hit_m1','death':'die_m1',
    'ride_idle':'zq_ma_ss_stand_m1','ride_run':'zq_ma_ss_walk_m1','act_d1_m1':'act_d1_m1','act_j2_m1':'act_j2_m1',
    'skill_sl_1005_m1':'skill_sl_1005_m1','skill_sl_01_m1':'skill_sl_01_m1','skill_sl_1004_m1':'skill_sl_1004_m1'}
DB_SHA='53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def objsha(x):return hashlib.sha256(json.dumps(x,sort_keys=True,separators=(',',':')).encode()).hexdigest()
def data(p):return json.loads(p.read_text())
def jsonbytes(x):return (json.dumps(x,ensure_ascii=False,indent=2)+'\n').encode()
def verify_source(source,evidence):
    p=source/evidence['source']
    if not p.is_file() or sha(p)!=evidence['sha256']:raise ValueError('Source bytes changed: '+str(p))
    return p
def geometry(g):return {k:g.get(k) for k in ('nodes','meshes','skins','materials','textures','images','samplers','scenes','scene','extensionsUsed')}
def resource_files(root,gltf):
    g=data(gltf);paths=[gltf]
    for b in g.get('buffers',[]):paths.append(gltf.parent/b['uri'])
    for i in g.get('images',[]):paths.append(gltf.parent/i['uri'])
    result={}
    for p in paths:
        p=p.resolve()
        if not p.is_relative_to(root.resolve()) or not p.is_file():raise ValueError('Broken converted dependency: '+str(p))
        result[p.relative_to(root.resolve()).as_posix()]=sha(p)
    return result
def add_verified_clip(e,source,name,alias):
    path=source/'Assets/Resources'/(name+'.anim');doc=next(iter(unity_docs(path).values()))[1]
    e.add_animation(path,alias)
    if alias not in e.anim_info or e.anim_info[alias]['unmatched_paths']:raise ValueError('Missing animation tracks: '+name)
    if doc.get('m_FloatCurves') or doc.get('m_PPtrCurves') or doc.get('m_Events'):raise ValueError('Non-bone properties need separate review: '+name)
    return {'alias':alias,'source':path.relative_to(source).as_posix(),'sha256':sha(path),
        'tracks':e.anim_info[alias]['tracks'],'sampleRate':doc['m_SampleRate'],
        'stopTime':doc['m_AnimationClipSettings']['m_StopTime'],
        'maxKeyTime':max(k['time'] for group in ('m_RotationCurves','m_PositionCurves','m_ScaleCurves') for c in doc.get(group,[]) for k in c['curve']['m_Curve']),
        'unmatchedPaths':[],'events':0}
def main():
    ap=argparse.ArgumentParser();ap.add_argument('--source',type=Path,default=Path('../source/jianxia2'))
    ap.add_argument('--data',type=Path,default=Path('server/data'));ap.add_argument('--output',type=Path,default=Path('client/assets/characters'));ap.add_argument('--check',action='store_true');a=ap.parse_args()
    source=a.source.resolve();out=a.output.resolve();inputs=a.data.resolve()
    roles=data(inputs/'unity_roles.json');npcs=data(inputs/'unity_npcs.json');items=data(inputs/'unity_items.json');manifestpath=out/'manifest.json';manifest=data(manifestpath);models={x['id']:x for x in manifest['models']}
    for x in (roles,npcs):
        if x['provenance']['sourceCommit']!=COMMIT or x['provenance']['worlddbSha256']!=DB_SHA:raise ValueError('Unexpected runtime/source provenance')
    role=next(x for x in roles['roles'] if x['native']['Id']==ROLE)
    if [role['native'][x][1] for x in ('modHr','modHd','modBd','modLe')]!=[1135,1136,1137,1138]:raise ValueError('Role appearance changed')
    if len(npcs['npcs'])!=68:raise ValueError('Expected65 neutral NPC plus3 initial quest NPC')
    auditpath=out/'source-runtime-models.json';old_audit=data(auditpath) if auditpath.exists() else {}
    guids=guid_index(source);updates={};proof={};output_hashes={}
    with tempfile.TemporaryDirectory(prefix='unity-model-slice-') as td:
        temp=Path(td)
        e=Export(source,temp,MODEL,guids);e.add_skeleton(source/'Assets/Resources/Model/skeleton_m1.prefab')
        for part in ('modHr','modHd','modBd','modLe'):
            e.add_prefab_meshes(verify_source(source,role['defaultBodyModels'][part]['prefab']))
        clip_evidence=[add_verified_clip(e,source,name,alias) for alias,name in CLIPS.items()]
        if len(e.g['skins'])!=4 or any(c['tracks']!=123 for c in clip_evidence):raise ValueError('Incomplete four-part role skeleton')
        if e.warnings:raise ValueError('Role conversion warnings: '+str(e.warnings))
        info=e.finish();info.update(native_role_id=ROLE,worlddb_sha256=DB_SHA,
            part_selection_source='PlayerController.ReloadPrototype: RoleCreateData.modHr/Hd/Bd/Le[1] when unequipped',
            runtime_clip_evidence=clip_evidence)
        updates[MODEL]=info
        proof['role']={'id':ROLE,'bodyModelIds':[1135,1136,1137,1138],'rawRole':role['native'],'bodyModelBindings':role['defaultBodyModels'],
            'gltf':MODEL+'.gltf','skinCount':4,'clips':clip_evidence,'sockets':[]}
        g=data(temp/(MODEL+'.gltf'));proof['role']['sockets']=[{'node':i,'name':n['name']} for i,n in enumerate(g['nodes']) if n['name'] in ('$hit','$youshou','$zuoshou')]
        proof['npcIdleRepairs']=[]
        for name,clip in IDLE_REPAIRS.items():
            entry=next(x['model'] for x in npcs['npcs'] if x['model']['native']['strFile']==name)
            if entry['defaultAnimation']['name']!=clip:raise ValueError('Exact default idle binding changed')
            verify_source(source,entry['defaultAnimation']);prefab=verify_source(source,entry['prefab'])
            original=data(out/(name+'.gltf'));oldbin=(out/(name+'.bin')).read_bytes()
            before=old_audit.get('npcIdleRepairs',[]);saved=next((x for x in before if x['model']==name),None)
            if any(x['name']=='idle' for x in original.get('animations',[])):
                if not saved:raise ValueError('Preexisting idle has no baseline audit: '+name)
                original=copy.deepcopy(original)
                for field in ('animations','accessors','bufferViews'):original[field]=original[field][:saved['beforeCounts'][field]]
                oldbin=oldbin[:saved['originalBufferBytes']];original['buffers'][0]['byteLength']=len(oldbin)
                if hashlib.sha256(oldbin).hexdigest()!=saved['originalBufferSha256']:raise ValueError('NPC baseline buffer mismatch')
            locator=Export(source,temp,name,guids);locator.add_skeleton(prefab)
            for path,index in locator.paths.items():
                if original['nodes'][index]['name']!=locator.g['nodes'][index]['name']:raise ValueError('NPC skeleton index changed')
            e=Export(source,temp,name,guids);e.g=copy.deepcopy(original);e.buf=bytearray(oldbin);e.paths=locator.paths;e.names=locator.names
            oldinfo=models[name];e.vertex_count=oldinfo['vertices'];e.triangle_count=oldinfo['triangles']
            e.anim_info={k:v for k,v in oldinfo['animations'].items() if k!='idle'};e.used={source/x for x in oldinfo['source_files']};e.warnings=list(oldinfo['warnings'])
            clipproof=add_verified_clip(e,source,clip,'idle')
            if e.warnings!=oldinfo['warnings']:raise ValueError('New NPC animation warnings: '+str(e.warnings))
            info=e.finish()
            if geometry(e.g)!=geometry(original) or bytes(e.buf[:len(oldbin)])!=oldbin:raise ValueError('NPC geometry/prefix changed')
            updates[name]=info
            proof['npcIdleRepairs'].append({'model':name,'clip':clipproof,'beforeCounts':{k:len(original[k]) for k in ('animations','accessors','bufferViews')},
                'originalBufferBytes':len(oldbin),'originalBufferSha256':hashlib.sha256(oldbin).hexdigest(),
                'geometrySha256':objsha(geometry(original)),'geometryAndBufferPrefixUnchanged':True})
        # Publish only these three models plus referenced texture files; no broad asset scan/write.
        for p in sorted(temp.rglob('*')):
            if not p.is_file():continue
            relative=p.relative_to(temp);dest=out/relative;output_hashes[relative.as_posix()]=sha(p)
            if a.check:
                if not dest.is_file() or dest.read_bytes()!=p.read_bytes():raise ValueError('Deterministic model export differs: '+str(relative))
            elif not dest.is_file() or dest.read_bytes()!=p.read_bytes():
                dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(p.read_bytes())
    # Validate existing corpus references and exact socket targets, retain raw source IDs.
    audit_npcs=[];references={};bound_models={};props=set()
    for x in npcs['npcs']:
        model=x['model']['native']['strFile'];prefab=verify_source(source,x['model']['prefab']);p=out/(model+'.gltf');g=data(p)
        references.update(resource_files(out,p));bound_models[model]=True
        idle=next((c for c in g.get('animations',[]) if c['name']=='idle'),None)
        if idle:
            sourceclip=source/idle['extras']['source']
            if not sourceclip.is_file():raise ValueError('Missing idle source')
            idleproof={'alias':'idle','source':idle['extras']['source'],'sha256':sha(sourceclip)}
        else:
            if g.get('skins') or x['model']['defaultAnimation']:raise ValueError('Animated NPC lacks exact idle: '+model)
            idleproof=None # npc10109 is source-static, not an invented animation fallback
        binding={'spawnId':x['spawn']['spawnId'],'entryId':x['prototype']['charTypeId'],'name':x['name'],
            'clientModel':model+'.gltf','nativeModelId':x['prototype']['modelId'],'prefab':x['model']['prefab'],
            'rawSpawn':x['spawn'],'rawModelScale':x['prototype']['modelScale'],'rawDefaultScale':x['model']['native']['defaultScale'],
            'sourceDefaultAnimation':x['model']['defaultAnimation'],'runtimeIdle':idleproof,'props':[]}
        for side,socket in [('leftWeapon','$zuoshou'),('rightWeapon','$youshou')]:
            res=x[side]
            if res is None:continue
            verify_source(source,res['prefab']);propname=res['native']['strFile'];pp=out/(propname+'.gltf');pg=data(pp)
            if not any(n.get('name')==socket for n in g['nodes']):raise ValueError('Missing exact NPC socket '+model+'/'+socket)
            rt=pg['nodes'][1]
            if rt.get('translation')!=[0,0,0] or rt.get('rotation')!=[0,0,0,1] or rt.get('scale')!=[1,1,1]:raise ValueError('Weapon root not source reset identity')
            references.update(resource_files(out,pp));props.add(propname)
            binding['props'].append({'side':side,'socket':socket,'nativeModelId':res['native']['Id'],'clientModel':propname+'.gltf',
                'prefab':res['prefab'],'rawResourceModel':res['native'],'attachmentTransform':'identity per PartInfo.LoadAsset'})
        audit_npcs.append(binding)
    # Monster10001 already has source hurt/death and both source claw meshes; reuse it.
    mp=out/'monster_10001.gltf';mg=data(mp);references.update(resource_files(out,mp))
    expected={'attack':'act_290','hurt':'hit_196','death':'die_283','run':'walk_336','idle':'stand_532'}
    for alias,name in expected.items():
        animation=next(c for c in mg['animations'] if c['name']==alias)
        if animation['extras']['source']!='Assets/Resources/'+name+'.anim':raise ValueError('Monster exact source binding changed')
    item=next(x for x in items['items'] if x['native']['itemTypeID']==1001)
    if item['equipment']['itemModeId']!=3009 or item['model']['native']['strFile']!='wea_knife_5':raise ValueError('Initial item model binding changed')
    verify_source(source,item['model']['prefab']);references.update(resource_files(out,out/'wea_knife_5.gltf'))
    audit={'schemaVersion':1,'sourceCommit':COMMIT,'worlddbSha256':DB_SHA,
        'sourceDataFiles':{name:sha(inputs/name) for name in ('unity_roles.json','unity_npcs.json','unity_items.json')},**proof,
        'initialInventoryWeapon':{'itemTypeId':1001,'name':item['name'],'equipment':item['equipment'],'model':item['model'],
            'socket':'$youshou','initiallyEquipped':False,'note':'Role data grants inventory item; source itemModeId3009 resolves exact wea_knife_5 only when equipped.'},
        'npcBindings':audit_npcs,'counts':{'npcSpawns':68,'uniqueNpcModels':len(bound_models),'uniqueNpcProps':len(props),'newPlayerModels':1,'repairedNpcIdleModels':2},
        'outputFiles':dict(sorted(output_hashes.items())),'reusedFiles':dict(sorted((k,v) for k,v in references.items() if k not in output_hashes)),
        'monsterAnimationBindings':expected,
        'sourceCodeEvidence':['Assets/Scripts/Assembly-CSharp/Character/PlayerController.cs',
            'Assets/Scripts/Assembly-CSharp/Character/CreatureController.cs','Assets/Scripts/Assembly-CSharp/Character/AnimationComponent.cs'],
        'limits':['No Unity engine execution or pixel-equivalence assertion.',
            'Default prefab animation is recorded but not blindly used as idle: source runtime chooses stand.',
            'Only exact relax82/relax38 omissions are mapped to idle from their single referenced source clip.',
            'Animation data is baked from original curves at source sample rate; runtime behavior and source shaders are separate verification.',
            'No weapon/left-right attachment gameplay integration is performed by this exporter.']}
    if a.check:
        if not auditpath.is_file() or data(auditpath)!=audit:raise ValueError('Runtime model audit differs')
        for name,info in updates.items():
            if models.get(name)!=info:raise ValueError('Model manifest entry differs: '+name)
    else:
        pending=updates.copy();manifest['models']=[pending.pop(x['id'],x) for x in manifest['models']]+list(pending.values())
        manifestpath.write_bytes(jsonbytes(manifest));auditpath.write_bytes(jsonbytes(audit))
    print(json.dumps({'mode':'check' if a.check else 'write','counts':audit['counts'],'changedModels':list(updates),'roleClips':len(CLIPS),'unchangedReusedFiles':len(audit['reusedFiles'])},ensure_ascii=False))
if __name__=='__main__':main()
