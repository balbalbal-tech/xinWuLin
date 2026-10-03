#!/usr/bin/env python3
"""Strict source11017 impact effect conversion and bounded binding/gap audit.

Five original burst emitters only; no generic visual composition or guessed alias.
Reads inert YAML and exact DTO-framed runtime bytes. Never executes game code.
"""
from __future__ import annotations
import argparse,hashlib,json,math,re
from pathlib import Path
from convert_characters import COMMIT,unity_docs,guid_index,cv,cq,vec
from decode_unity_worlddb import Schemas,indexed_blocks,decode_table

DB_SHA='53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7'
IDS=(1001,1038,11017,11027,11033,11036,11254)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def encode(x):return (json.dumps(x,ensure_ascii=False,indent=2,allow_nan=False)+'\n').encode()
def constant(x):
    if x.get('minMaxState')!=0:raise ValueError('Expected a source constant')
    value=float(x['scalar'])
    if not math.isfinite(value):raise ValueError('Nonfinite constant')
    return value
def curve(x):
    mode=x['minMaxState']
    if mode not in (0,1):raise ValueError('Random/two-curve not supported')
    keys=x['maxCurve']['m_Curve'] if mode else []
    if mode and (not keys or any(k.get('weightedMode',0) for k in keys)):raise ValueError('Weighted/empty curve unsupported')
    if any(keys[i]['time']>=keys[i+1]['time'] for i in range(len(keys)-1)):raise ValueError('Non-increasing curve')
    return {'mode':mode,'scalar':x['scalar'],'keys':[{k:p[k] for k in ('time','value','inSlope','outSlope')} for p in keys]}
def evaluate(c,t):
    if not c['mode']:return c['scalar']
    ks=c['keys']
    if t<=ks[0]['time']:return c['scalar']*ks[0]['value']
    for a,b in zip(ks,ks[1:]):
        if t>b['time']:continue
        h=b['time']-a['time'];u=(t-a['time'])/h
        return c['scalar']*((2*u**3-3*u*u+1)*a['value']+(u**3-2*u*u+u)*h*a['outSlope']+(-2*u**3+3*u*u)*b['value']+(u**3-u*u)*h*b['inSlope'])
    return c['scalar']*ks[-1]['value']

class Export:
    def __init__(self,source,db,output,check=False):
        self.source=source.resolve();self.db=db;self.output=output.resolve();self.check=check;self.files={};self.sources={};self.guids=guid_index(self.source)
    def source_ref(self,p):
        relative=p.relative_to(self.source).as_posix();r={'path':relative,'sha256':sha(p)};self.sources[relative]=r;return r
    def write(self,name,b):
        self.files[name]=hashlib.sha256(b).hexdigest();p=self.output/name
        if self.check:
            if not p.is_file() or p.read_bytes()!=b:raise ValueError('Export differs '+name)
        else:p.parent.mkdir(parents=True,exist_ok=True);p.write_bytes(b)
    def material(self,r):
        p=self.guids.get(r['m_Materials'][0].get('guid'))
        if not p:raise ValueError('Exact material missing')
        m=next(iter(unity_docs(p).values()))[1];sp=self.guids.get(m['m_Shader'].get('guid'))
        if not sp or sp.name!='UnlitTransparent.shader':raise ValueError('Unexpected shader')
        code=sp.read_text()
        if not all(x in code for x in ('Blend SrcAlpha OneMinusSrcAlpha','ZWrite Off','Cull Off','tex2D(_MainTex, i.uv) * _Color')):raise ValueError('Changed shader semantics')
        props=m['m_SavedProperties'];env={k:v for x in props['m_TexEnvs'] for k,v in x.items()}['_MainTex'];tp=self.guids.get(env['m_Texture'].get('guid'))
        if not tp or tp.suffix.lower()!='.png':raise ValueError('Bound PNG missing')
        name='textures/'+sha(tp)+'.png';self.write(name,tp.read_bytes());meta=Path(str(tp)+'.meta');text=meta.read_text();sampler={}
        for k in ('filterMode','wrapU','wrapV','enableMipMap'):
            match=re.search(r'\b'+k+r': (-?\d+)',text)
            if not match:raise ValueError('Missing source sampler '+k)
            sampler[k]=int(match[1])
        if sampler!={'filterMode':1,'wrapU':0,'wrapV':0,'enableMipMap':1}:raise ValueError('Unsupported sampler profile')
        colors={k:v for x in (props.get('m_Colors') or []) for k,v in x.items()};tint=colors.get('_Color',dict(r=1,g=1,b=1,a=1))
        return {'material':self.source_ref(p),'shader':self.source_ref(sp),'textureSource':self.source_ref(tp),'textureMeta':self.source_ref(meta),
            'texture':name,'sampler':sampler,'tint':[tint[k] for k in 'rgba'],'uvScale':[env['m_Scale'][k] for k in 'xy'],
            'uvOffset':[env['m_Offset'][k] for k in 'xy'],'sourceQueue':3000 if m['m_CustomRenderQueue']<0 else m['m_CustomRenderQueue'],
            'blend':'SrcAlpha OneMinusSrcAlpha','zwrite':False,'cull':'Off','particleVertexColor':False}
    def impact(self):
        p=self.source/'Assets/AssetUse/Effect/sfx_d_hit.prefab';docs=unity_docs(p)
        gos={k:d for k,(t,d) in docs.items() if t==1};trs={k:d for k,(t,d) in docs.items() if t==4};gotr={d['m_GameObject']['fileID']:k for k,d in trs.items()}
        renderers={d['m_GameObject']['fileID']:d for t,d in docs.values() if t==199};roots=[(k,d) for k,d in trs.items() if not d['m_Father']['fileID']]
        if len(roots)!=1:raise ValueError('Multiple roots')
        root_id,root=roots[0];effect=next(d for t,d in docs.values() if t==114 and 'm_fDuration' in d)
        if effect['m_fDuration']!=1.5 or effect['m_bLoop'] or effect['m_CantRotate']:raise ValueError('EffectInstance lifetime changed')
        layers=[];ignored=[]
        for fid,(typ,d) in docs.items():
            if typ!=198:continue
            initial=d['InitialModule']
            if initial['maxNumParticles']==0:ignored.append({'fileId':str(fid),'reason':'maxNumParticles=0 source container'});continue
            r=renderers[d['m_GameObject']['fileID']];modules={k for k,v in d.items() if isinstance(v,dict) and v.get('enabled')}
            if modules-{'InitialModule','EmissionModule','SizeModule','ColorModule','UVModule'}:raise ValueError('Unsupported enabled module')
            if initial['maxNumParticles']!=1 or initial['size3D'] or constant(initial['startSpeed'])!=0 or constant(initial['gravityModifier'])!=0:raise ValueError('Nonstationary/non-single burst')
            if d['moveWithTransform']!=0 or d['scalingMode']!=1 or d['prewarm'] or d['looping']:raise ValueError('Unexpected simulation profile')
            if r['m_RenderMode']!=0 or r['m_RenderAlignment']!=0 or r['m_Pivot']!=dict(x=0,y=0,z=0):raise ValueError('Unsupported billboard alignment/pivot')
            em=d['EmissionModule'];bursts=em['m_Bursts']
            if constant(em['rateOverTime']) or constant(em['rateOverDistance']) or len(bursts)!=1:raise ValueError('Not single burst')
            b=bursts[0]
            if constant(b['countCurve'])!=1 or b['probability']!=1 or b['cycleCount']!=1:raise ValueError('Nondeterministic burst')
            rot=[constant(initial[k]) for k in ('startRotationX','startRotationY','startRotation')]
            if not initial['rotation3D']:rot[:2]=[0,0]
            size=d['SizeModule'];uv=d['UVModule'];uvdata=None
            if uv['enabled']:
                if any(uv.get(k) for k in ('mode','timeMode','animationType','flipU','flipV')) or uv['cycles']!=1 or constant(uv['startFrame'])!=0:raise ValueError('Unsupported UV animation')
                uvdata={'columns':uv['tilesX'],'rows':uv['tilesY'],'frameCurve':curve(uv['frameOverTime'])}
            if size['enabled'] and size['separateAxes']:raise ValueError('Unsupported separate size axes')
            layers.append({'sourceFileId':str(fid),'transformId':str(gotr[d['m_GameObject']['fileID']]),'sourceName':str(gos[d['m_GameObject']['fileID']]['m_Name']),
                'birth':constant(d['startDelay'])+b['time'],'lifetime':constant(initial['startLifetime']),'simulationSpeed':d['simulationSpeed'],
                'size':constant(initial['startSize']),'rotation':rot,'sizeCurve':curve(size['curve']) if size['enabled'] else None,
                'uv':uvdata,'material':self.material(r),'sortingLayer':r['m_SortingLayer'],'sortingOrder':r['m_SortingOrder'],
                'sourceParticle':d,'sourceRenderer':r})
        if len(layers)!=5 or len(ignored)!=1:raise ValueError('Expected source five-layer effect')
        return {'name':'sfx_d_hit','prefab':self.source_ref(p),'rootTransformId':str(root_id),'duration':1.5,
            'rootOffsetUnity':vec(root['m_LocalPosition']),'rootOffsetGodot':cv(vec(root['m_LocalPosition'])),
            'socket':'$hit/1','socketWorldRotationAtSpawn':'identity','effectWorldRotationAtSpawn':'identity',
            'transforms':[{'id':str(k),'parent':str(d['m_Father']['fileID']),'name':str(gos[d['m_GameObject']['fileID']]['m_Name']),
                'position':cv(vec(d['m_LocalPosition'])),'rotation':cq(vec(d['m_LocalRotation'],4)),'scale':vec(d['m_LocalScale'])} for k,d in trs.items()],
            'emitters':layers,'ignored':ignored}
    def run(self):
        if sha(self.db)!=DB_SHA:raise ValueError('WorldDB hash mismatch')
        schemas=Schemas(self.source);blocks={b['name']:b for b in indexed_blocks(self.db.read_bytes())};tables={};validation=[]
        for cls in ('Spell_Cast','SpellLevelInfo','SpellLevelEffectInfo','SpellMissileInfo'):
            schema=schemas.classes[cls];block=blocks[schema.table];rows,report=decode_table(block['data'],schema,schemas,schema.table)
            tables[cls]=rows;validation.append({'table':schema.table,'source':schema.source,'sourceSha256':schema.source_sha256,**report})
        statuses={1001:'source-empty',1038:'source-empty',11017:'supported-five-source-bursts',11027:'blocked-null-sprite-shape-and-unsupported-stretch',
            11033:'visual-source-exists-host201-213-unrestored-not-enabled',11036:'blocked-missing-custom-trail-and-exact-cast-hurt-resource',11254:'source-npc-only-missile-not-player-grant-not-enabled'}
        matrix=[]
        for sid in IDS:
            cast=next(x for x in tables['Spell_Cast'] if x['id']==sid)
            matrix.append({'skillId':sid,'status':statuses[sid],'cast':cast,
                'levels':[x for x in tables['SpellLevelInfo'] if x['spellID']==sid],
                'effects':[x for x in tables['SpellLevelEffectInfo'] if x['spellID']==sid],
                'missiles':[x for x in tables['SpellMissileInfo'] if x['spellCastID']==sid]})
        gaps=[]
        for name in ('sfx_ks_hit','sfx_sl_skr1004_sf','sfx_sl_ty_dg','sfx_sl_skr1011','sfx_ym_ty_dd'):
            p=self.source/'Assets/AssetUse/Effect'/(name+'.prefab');entry={'name':name,'exists':p.is_file()}
            if p.is_file():
                entry['prefab']=self.source_ref(p);docs=unity_docs(p);entry['components']=sorted(set(t for t,d in docs.values()))
                entry['spriteShapeMissingIds']=[str(fid) for fid,(t,d) in docs.items() if t==198 and d.get('ShapeModule',{}).get('enabled') and d['ShapeModule'].get('type')==19 and d['ShapeModule'].get('m_Sprite',{}).get('fileID')==0]
                entry['unresolvedScriptGuids']=[d['m_Script']['guid'] for t,d in docs.values() if t==114 and d['m_Script'].get('guid') not in self.guids]
            gaps.append(entry)
        impact=self.impact()
        for relative in ['Combat/HealthComponent.cs','Combat/ParserCache.cs','Combat/Effect/SpellEffect.cs','Combat/Effect/EffectInstance.cs','Combat/Effect/SpellEffectComponent.cs','Combat/Effect/SpellExhibitionMgr.cs','Resource/AddressableManager.cs','Core/UnityEngine.AddressableAssets.cs']:
            self.source_ref(self.source/'Assets/Scripts/Assembly-CSharp'/relative)
        result={'schemaVersion':1,'sourceCommit':COMMIT,'worldDbSha256':DB_SHA,'tableValidation':validation,'bindingMatrix':matrix,
            'impact':impact,'gapEvidence':gaps,'sourceFiles':list(self.sources.values()),'outputTextures':dict(self.files),
            'limits':['This slice supports only11017 exact five-burst impact; other bindings remain empty or fail-closed as recorded.',
                'No Unity Editor run or pixel-identical native particle renderer claim.',
                'Source Shader ignores particle color/alpha; material tint and alpha texture are preserved, not an invented fade.',
                'No alias catalogue found; no _hit suffix substitution. Source11036 comments explicitly say XftWeapon not included.',
                'Available AssetUse/Effect prefabs are ported by exact database binding; supplied Resources shim itself is not proof of working Unity effect loading.',
                'Local simulation and local particle scaling are ported; view-aligned billboard rotation requires graphical review alongside Unity if pixel parity is desired.']}
        self.write('manifest.json',encode(result));return result
def main():
    p=argparse.ArgumentParser();p.add_argument('--source',type=Path,default=Path('../source/jianxia2'));p.add_argument('--db',type=Path,default=Path('../inputs/runtime-db/db/worlddb.bin'))
    p.add_argument('--output',type=Path,default=Path('client/assets/source-spell-effects'));p.add_argument('--check',action='store_true');a=p.parse_args()
    result=Export(a.source,a.db,a.output,a.check).run();print(json.dumps({'supportedSkill':11017,'emitters':len(result['impact']['emitters']),'bindings':len(result['bindingMatrix']),'check':a.check}))
if __name__=='__main__':main()
