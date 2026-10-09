#!/usr/bin/env python3
"""Convert source Unity YAML skinned prefabs and clips into portable glTF 2.0.

Source is read-only. No game/plugin binaries are loaded. PNGs are copied unchanged
(or hardlinked), bone curves are sampled from their original Hermite tracks.
"""
from __future__ import annotations
import argparse, base64, bisect, hashlib, json, math, os, re, shutil, struct
from pathlib import Path
from collections import defaultdict
import numpy as np
import yaml

COMMIT = '10997606fbcb870f23762487239e6a5fa9f7db72'
FORMAT = {0: ('f',4),1:('e',2),2:('B',1),3:('b',1),4:('H',2),5:('h',2),6:('B',1),7:('b',1),8:('H',2),9:('h',2),10:('I',4),11:('i',4)}
S = np.diag([1.,1.,-1.,1.])

def unity_docs(path: Path):
    txt = path.read_text(encoding='utf-8-sig')
    txt = re.sub(r'^(\s*(?:_typelessdata|m_IndexBuffer):)\s*([0-9a-fA-F]*)\s*$',r'\1 "\2"',txt,flags=re.M)
    result = {}
    for match in re.finditer(r'^--- !u!(\d+) &(-?\d+)(?: stripped)?\n(.*?)(?=^--- !u!|\Z)',txt,re.M|re.S):
        data = yaml.load(match[3],Loader=yaml.CSafeLoader)
        if data: result[int(match[2])] = (int(match[1]),next(iter(data.values())))
    if not result: raise ValueError(f'Not supported text Unity YAML: {path}')
    return result

def vec(d, n=3): return [float(d.get(k,0)) for k in 'xyzw'[:n]]
def cv(v): return [float(v[0]),float(v[1]),-float(v[2])]
def cq(v):
    q=np.array([-float(v[0]),-float(v[1]),float(v[2]),float(v[3])]); norm=np.linalg.norm(q)
    return (q/norm if norm>1e-12 else np.array([0.,0.,0.,1.])).tolist()
def matrix_pose(d):
    return np.array([[float(d[f'e{r}{c}']) for c in range(4)] for r in range(4)])

def decode_mesh(d):
    vd=d['m_VertexData']; n=int(vd['m_VertexCount']); channels=vd['m_Channels']
    raw=bytes.fromhex(vd['_typelessdata']); strides={}
    for c in channels:
        if c['dimension']:
            strides[c['stream']]=max(strides.get(c['stream'],0),c['offset']+FORMAT[c['format']][1]*c['dimension'])
    offsets={}; cursor=0
    for stream,stride in sorted(strides.items()):
        cursor=(cursor+15)//16*16;offsets[stream]=cursor;cursor+=stride*n
    if cursor>len(raw):raise ValueError(f'Vertex streams exceed buffer: {cursor}>{len(raw)}')
    arrays={}
    for i,c in enumerate(channels):
        dim=c['dimension']
        if not dim:continue
        fmt=c['format']; code,width=FORMAT[fmt]; stride=strides[c['stream']]
        out=np.array([struct.unpack_from('<'+code*dim,raw,offsets[c['stream']]+j*stride+c['offset']) for j in range(n)],dtype=np.float64)
        if fmt==2:out/=255
        elif fmt==3:out=np.maximum(out/127,-1)
        elif fmt==4:out/=65535
        elif fmt==5:out=np.maximum(out/32767,-1)
        arrays[i]=out
    if 0 not in arrays:raise ValueError('No POSITION channel')
    ibytes=bytes.fromhex(d['m_IndexBuffer']);idx=np.frombuffer(ibytes,dtype='<u2' if d.get('m_IndexFormat',0)==0 else '<u4')
    return arrays,idx

class Export:
    def __init__(self, source, out, name, guids):
        self.source=source;self.out=out;self.name=name;self.guids=guids
        self.g={'asset':{'version':'2.0','generator':'jianxia2 Unity YAML converter'},'scene':0,'scenes':[{'nodes':[0]}],
                'nodes':[{'name':name,'children':[]}],'meshes':[],'skins':[],'materials':[],'textures':[],'images':[],
                'samplers':[{'magFilter':9729,'minFilter':9987,'wrapS':10497,'wrapT':10497}],
                'accessors':[],'bufferViews':[],'animations':[], 'extensionsUsed':['KHR_materials_unlit']}
        self.buf=bytearray();self.paths={};self.names={};self.mat_cache={};self.material_uv={};self.used=set();self.warnings=[]
        self.vertex_count=0;self.triangle_count=0;self.anim_info={};self.source_root=None
    def load(self,p):
        if p is None:raise ValueError('Source reference is empty or a Unity built-in not exported')
        p=Path(p);self.used.add(p);return unity_docs(p)
    def resolve(self,r):
        g=r.get('guid')
        if not g or g.startswith('0000000'):return None
        p=self.guids.get(g)
        if not p or not p.exists():raise ValueError(f'Missing GUID {g}')
        return p
    def view(self,b,target=None):
        while len(self.buf)%4:self.buf.append(0)
        v={'buffer':0,'byteOffset':len(self.buf),'byteLength':len(b)}
        if target:v['target']=target
        i=len(self.g['bufferViews']);self.g['bufferViews'].append(v);self.buf.extend(b);return i
    def accessor(self,arr,typ='VEC3',component=5126,target=None,bounds=False):
        arr=np.array(arr,dtype={5126:'<f4',5123:'<u2',5125:'<u4'}[component]);count=len(arr)
        if not np.all(np.isfinite(arr)):raise ValueError('Nonfinite accessor')
        view=self.view(arr.tobytes(),target)
        a={'bufferView':view,'componentType':component,'count':count,'type':typ}
        if bounds:
            x=arr.reshape(count,-1);a['min']=x.min(axis=0).astype(float).tolist();a['max']=x.max(axis=0).astype(float).tolist()
        i=len(self.g['accessors']);self.g['accessors'].append(a);return i
    def add_skeleton(self,prefab):
        docs=self.load(prefab);tr={fid:d for fid,(cl,d) in docs.items() if cl==4};go={fid:d for fid,(cl,d) in docs.items() if cl==1}
        roots=[fid for fid,t in tr.items() if not t['m_Father']['fileID']]
        if len(roots)!=1:raise ValueError(f'Expected one prefab root: {prefab}')
        root=roots[0];self.source_root=root;self.skeleton_docs=docs;mapping={}
        def add(fid,path=''):
            t=tr[fid];name=str(go[t['m_GameObject']['fileID']]['m_Name']);idx=len(self.g['nodes']);mapping[fid]=idx
            node={'name':name,'translation':cv(vec(t['m_LocalPosition'])),'rotation':cq(vec(t['m_LocalRotation'],4)), 'scale':vec(t['m_LocalScale']),'children':[]}
            self.g['nodes'].append(node);self.paths[path]=idx
            if name not in self.names:self.names[name]=idx
            for c in t.get('m_Children',[]):
                cfid=c['fileID']
                if cfid not in tr:continue
                cname=str(go[tr[cfid]['m_GameObject']['fileID']]['m_Name'])
                node['children'].append(add(cfid,cname if not path else path+'/'+cname))
            return idx
        rid=add(root);self.g['nodes'][0]['children'].append(rid);self.skeleton_root=rid
        if prefab.stem.startswith('wea_'):
            self.g['nodes'][rid].update(translation=[0,0,0],rotation=[0,0,0,1],scale=[1,1,1])  # Source PartInfo.LoadAsset resets attachment prefab root
        return docs,mapping
    def material(self,path):
        key=str(path)
        if key in self.mat_cache:return self.mat_cache[key]
        d=next(iter(self.load(path).values()))[1];saved=d.get('m_SavedProperties',{});texenv={k:v for x in saved.get('m_TexEnvs',[]) for k,v in x.items()}
        colors={k:v for x in saved.get('m_Colors',[]) for k,v in x.items()};floats={k:v for x in saved.get('m_Floats',[]) for k,v in x.items()}
        tex=texenv.get('_MainTex',{});col=colors.get('_Color',{'r':1,'g':1,'b':1,'a':1})
        shader_path=self.resolve(d.get('m_Shader',{}))
        if shader_path and '_Color' not in shader_path.read_text(errors='replace'):
            col={'r':1,'g':1,'b':1,'a':1}  # Ignore serialized properties the source shader does not use
        factor=[min(1.,max(0.,float(col.get(k,1)))) for k in 'rgba']
        mat={'name':path.stem,'pbrMetallicRoughness':{'baseColorFactor':factor,'metallicFactor':0.,'roughnessFactor':1.},'doubleSided':True,'alphaMode':'MASK','alphaCutoff':float(floats.get('_AlphaCut',floats.get('_Cutoff',0.1))),'extensions':{'KHR_materials_unlit':{}}}
        tp=self.resolve(tex.get('m_Texture',{}))
        if tp:
            self.used.add(tp);texdir=self.out/'textures';texdir.mkdir(exist_ok=True,parents=True)
            h=hashlib.sha256(tp.read_bytes()).hexdigest()[:16];dst=texdir/(h+'.png')
            if not dst.exists():
                try:os.link(tp,dst)
                except OSError:shutil.copyfile(tp,dst)
            image=len(self.g['images']);self.g['images'].append({'uri':'textures/'+dst.name,'name':tp.stem})
            tid=len(self.g['textures']);self.g['textures'].append({'sampler':0,'source':image});mat['pbrMetallicRoughness']['baseColorTexture']={'index':tid}
        else:self.warnings.append(f'No main texture: {path.relative_to(self.source)}')
        idx=len(self.g['materials']);self.g['materials'].append(mat);self.mat_cache[key]=idx
        self.material_uv[idx]=(tex.get('m_Scale',{'x':1,'y':1}),tex.get('m_Offset',{'x':0,'y':0}))
        return idx
    def add_prefab_meshes(self,prefab,mapping=None):
        docs=self.load(prefab);tr={fid:d for fid,(cl,d) in docs.items() if cl==4};go={fid:d for fid,(cl,d) in docs.items() if cl==1};gotr={t['m_GameObject']['fileID']:fid for fid,t in tr.items()}
        filters={d['m_GameObject']['fileID']:d for cl,d in docs.values() if cl==33}
        for fid,(cl,d) in docs.items():
            if cl not in (23,137):continue
            if cl==23:
                if d['m_GameObject']['fileID'] not in filters:continue
                d=dict(d);d['m_Mesh']=filters[d['m_GameObject']['fileID']]['m_Mesh']
            try:
                mp=self.resolve(d['m_Mesh']);mesh=next(iter(self.load(mp).values()))[1]
            except (ValueError,TypeError) as exc:
                if cl!=23:raise
                self.warnings.append(f'Static attachment omitted due to source reference: {prefab.name}: {exc}');continue
            arrays,indices=decode_mesh(mesh)
            n=len(arrays[0])
            si=None
            if cl==137:
                joints=[]
                for b in d['m_Bones']:
                    bfid=b['fileID'];name=str(go[tr[bfid]['m_GameObject']['fileID']]['m_Name'])
                    idx=mapping[bfid] if mapping is not None else self.names.get(name)
                    if idx is None:raise ValueError(f'Missing skeleton bone {name} in {prefab}')
                    joints.append(idx)
                poses=mesh.get('m_BindPose',[])
                if len(joints)!=len(poses):raise ValueError(f'Bind count {len(poses)} != joints {len(joints)}: {mp}')
                skin={'name':prefab.stem+'_skin','joints':joints,'skeleton':self.skeleton_root,'inverseBindMatrices':self.accessor([(S@matrix_pose(b)@S).T.flatten() for b in poses],'MAT4')}
                si=len(self.g['skins']);self.g['skins'].append(skin)
            attrs={};pos=arrays[0].copy();pos[:,2]*=-1;attrs['POSITION']=self.accessor(pos,target=34962,bounds=True)
            if 1 in arrays:
                normals=arrays[1].copy();normals[:,2]*=-1;norms=np.linalg.norm(normals,axis=1);normals/=np.maximum(norms[:,None],1e-12);attrs['NORMAL']=self.accessor(normals,target=34962)
            if cl==137:
                if 13 not in arrays:raise ValueError(f'Missing joint vertex channel in {mp}')
                ji=arrays[13].astype(int)
                if 12 in arrays:weights=arrays[12].copy()
                elif ji.shape[1]==1:weights=np.ones((n,1))  # Unity optimized rigid one-bone skin
                else:raise ValueError(f'Missing multi-influence weight channel in {mp}')
                weights=np.pad(weights,((0,0),(0,4-weights.shape[1])))
                ji=np.pad(ji,((0,0),(0,4-ji.shape[1])))
                weights/=np.maximum(weights.sum(axis=1,keepdims=True),1e-12)
                if ji.max()>=len(joints):raise ValueError(f'Joint index outside skin {mp}')
                attrs['WEIGHTS_0']=self.accessor(weights,'VEC4',target=34962);attrs['JOINTS_0']=self.accessor(ji,'VEC4',5123,34962)
            prims=[]
            for subidx,sm in enumerate(mesh['m_SubMeshes']):
                if sm['topology']!=0:raise ValueError(f'Non-triangle topology {mp}')
                mrefs=d['m_Materials']
                try:mat=self.material(self.resolve(mrefs[min(subidx,len(mrefs)-1)]))
                except (ValueError,TypeError) as exc:
                    if cl!=23:raise
                    self.warnings.append(f'Static attachment primitive omitted due to source material: {prefab.name}: {exc}');continue
                at=dict(attrs)
                if 4 in arrays:
                    uv=arrays[4].copy();scale,off=self.material_uv[mat];uv[:,0]=uv[:,0]*float(scale['x'])+float(off['x']);uv[:,1]=1-(uv[:,1]*float(scale['y'])+float(off['y']));at['TEXCOORD_0']=self.accessor(uv,'VEC2',target=34962)
                start=sm['firstByte']//indices.dtype.itemsize;ii=indices[start:start+sm['indexCount']].astype(np.uint32)+sm.get('baseVertex',0)
                if len(ii)%3 or ii.max()>=n:raise ValueError(f'Invalid indices {mp}')
                # Unity clockwise and glTF CCW combined with mirrored Z: reverse indices.
                ii=ii.reshape(-1,3)[:,[0,2,1]].flatten();self.triangle_count+=len(ii)//3
                prims.append({'attributes':at,'indices':self.accessor(ii,'SCALAR',5125,34963),'material':mat})
            if not prims:continue
            self.vertex_count+=n
            mi=len(self.g['meshes']);self.g['meshes'].append({'name':mp.stem,'primitives':prims})
            if mapping is not None:
                nodeidx=mapping[gotr[d['m_GameObject']['fileID']]];self.g['nodes'][nodeidx]['mesh']=mi
                if si is not None:self.g['nodes'][nodeidx]['skin']=si
            else:
                nodeidx=len(self.g['nodes']);node={'name':prefab.stem+'_mesh','mesh':mi}
                if si is not None:node['skin']=si
                self.g['nodes'].append(node);self.g['nodes'][0]['children'].append(nodeidx)
    def add_animation(self,path,alias,duration_override=None):
        d=next(iter(self.load(path).values()))[1]
        if d.get('m_CompressedRotationCurves'):raise ValueError(f'Compressed animation not supported: {path}')
        settings=d.get('m_AnimationClipSettings',{});duration=float(settings.get('m_StopTime',1));rate=float(d.get('m_SampleRate',30))
        if duration_override is not None:
            duration=float(duration_override)
            if not math.isfinite(duration) or duration<=0:raise ValueError('invalid explicit animation duration')
        anim={'name':alias,'samplers':[],'channels':[],'extras':{'source':str(path.relative_to(self.source)),'loop':alias in ['idle','run','ride_idle','ride_run'],'duration':duration}}
        unmatched=[];weighted=0
        for key,target,n in [('m_RotationCurves','rotation',4),('m_PositionCurves','translation',3),('m_ScaleCurves','scale',3)]:
            for c in d.get(key,[]):
                p=c.get('path','');idx=self.paths.get(p)
                if idx is None:
                    suffixes=[v for k,v in self.paths.items() if k.endswith('/'+p)]
                    if len(suffixes)==1:idx=suffixes[0]
                if idx is None:
                    unmatched.append(p);continue
                keys=c['curve']['m_Curve']
                if not keys:continue
                weighted+=sum(bool(k.get('weightedMode',0)) for k in keys)
                times=[float(k['time']) for k in keys];end=max(duration,times[-1]);st=min(0.,times[0]);samples=np.linspace(st,end,max(2,int(math.ceil((end-st)*rate-1e-5))+1)) if duration_override is not None else np.linspace(st,end,max(2,int(math.ceil((end-st)*rate))+1))
                vals=[]
                for t in samples:
                    j=max(0,min(len(keys)-2,bisect.bisect_right(times,t)-1))
                    if len(keys)==1 or t<=times[0]:v=np.array(vec(keys[0]['value'],n))
                    elif t>=times[-1]:v=np.array(vec(keys[-1]['value'],n))
                    else:
                        a,b=keys[j],keys[j+1];dt=times[j+1]-times[j];u=(t-times[j])/dt
                        va=np.array(vec(a['value'],n));vb=np.array(vec(b['value'],n));oa=np.array(vec(a.get('outSlope',{}),n));ib=np.array(vec(b.get('inSlope',{}),n))
                        v=(2*u**3-3*u*u+1)*va+(u**3-2*u*u+u)*dt*oa+(-2*u**3+3*u*u)*vb+(u**3-u*u)*dt*ib
                        v=np.where(np.isfinite(v),v,va)
                    if target=='rotation':v=cq(v)
                    elif target=='translation':v=cv(v)
                    vals.append(v)
                if target=='rotation':
                    for k in range(1,len(vals)):
                        if np.dot(vals[k-1],vals[k])<0:vals[k]=(-np.array(vals[k])).tolist()
                ia=self.accessor(samples,'SCALAR',bounds=True);oa=self.accessor(vals,'VEC4' if n==4 else 'VEC3');sidx=len(anim['samplers']);anim['samplers'].append({'input':ia,'output':oa,'interpolation':'LINEAR'});anim['channels'].append({'sampler':sidx,'target':{'node':idx,'path':target}})
        if not anim['channels']:
            self.warnings.append(f'Animation not migrated (no matching bone/transform tracks): {path.name} alias={alias}')
            return
        if weighted:self.warnings.append(f'{path.name}: {weighted} weighted tangents baked as Hermite (approximation)')
        if unmatched:self.warnings.append(f'{path.name}: {len(unmatched)} unmatched tracks: {sorted(set(unmatched))}')
        if d.get('m_PPtrCurves') or d.get('m_FloatCurves') or d.get('m_Events'):self.warnings.append(f'{path.name}: non-bone property/event tracks not exported')
        self.anim_info[alias]={'source':str(path.relative_to(self.source)),'duration':duration,'tracks':len(anim['channels']),'unmatched_paths':sorted(set(unmatched)),'loop':alias in ['idle','run','ride_idle','ride_run']}
        self.g['animations'].append(anim)
    def finish(self):
        if not self.g['meshes']:raise ValueError('No renderable source mesh in prefab')
        for node in self.g['nodes']:
            if node.get('children')==[]:node.pop('children')
        self.g['buffers']=[{'byteLength':len(self.buf),'uri':self.name+'.bin'}]
        path=self.out/(self.name+'.gltf');path.write_text(json.dumps(self.g,separators=(',',':')),encoding='utf-8');path.with_suffix('.bin').write_bytes(self.buf)
        return {'id':self.name,'scene':f'res://assets/characters/{path.name}','vertices':self.vertex_count,'triangles':self.triangle_count,'skin_count':len(self.g['skins']),'kind':'skinned_prefab' if self.g['skins'] else 'static_prefab','animations':self.anim_info,'warnings':self.warnings,'source_files':[str(p.relative_to(self.source)) for p in sorted(self.used)],'buffer_bytes':len(self.buf),'coordinates':'Unity left-handed converted to glTF/Godot by reflecting Z; transforms and inverse bind matrices preserved. Native model height approx 1.2m for players; caller owns world scale.'}

def guid_index(source):
    result={}
    for p in (source/'Assets').rglob('*.meta'):
        m=re.search(r'^guid: ([a-f0-9]{32})$',p.read_text(errors='replace'),re.M)
        if m:result[m[1]]=Path(str(p)[:-5])
    return result

def clip_for_monster(source,guids,prefab):
    docs=unity_docs(prefab);clips={}
    for cl,d in docs.values():
        if cl==111:
            for ref in d.get('m_Animations',[])+[d.get('m_Animation',{})]:
                p=guids.get(ref.get('guid'))
                if p:
                    stem=p.stem.lower()
                    alias='idle' if stem.startswith('stand') else 'run' if stem.startswith(('run','walk','move')) else 'attack' if stem.startswith(('act','attack')) else 'hurt' if stem.startswith('hit') else 'death' if stem.startswith('die') else None
                    if alias and alias not in clips:clips[alias]=p
    if prefab.parent.name=='Pet':
        clips.update(idle=source/'Assets/Resources/ma_stand.anim',run=source/'Assets/Resources/ma_run.anim')
    return clips

def main():
    ap=argparse.ArgumentParser();ap.add_argument('--source',type=Path,required=True);ap.add_argument('--output',type=Path,required=True);ap.add_argument('--all-monsters',action='store_true');ap.add_argument('--all-npcs',action='store_true');ap.add_argument('--all-pets',action='store_true');ap.add_argument('--all-parts',action='store_true');ap.add_argument('--all-weapons',action='store_true');ap.add_argument('--retry-failed',action='store_true');args=ap.parse_args()
    source=args.source.resolve();out=args.output.resolve();out.mkdir(parents=True,exist_ok=True);guids=guid_index(source)
    manifest={'source_commit':COMMIT,'format':'glTF 2.0 + unchanged source PNG','models':[],'failed':[],'material_note':'Source unlit alpha materials mapped to KHR_materials_unlit, double sided and source _AlphaCut/_Cutoff. Serialized _Color is applied only when the source shader uses it. Alpha mask preserves cutout/depth; exact semitransparent blending requires visual review.'}
    retry_ids=None
    if args.retry_failed:
        manifest=json.loads((out/'manifest.json').read_text())
        retry_ids={x['id'] for x in manifest['failed']};manifest['failed']=[]
    for body in ['m1','w1','m2','w2']:
        name='player_'+body
        if retry_ids is not None and name not in retry_ids:continue
        try:
            e=Export(source,out,name,guids);e.add_skeleton(source/f'Assets/Resources/Model/skeleton_{body}.prefab')
            variant='1004' if body=='m1' else '1001'
            for part in range(4):e.add_prefab_meshes(source/f'Assets/AssetUse/Role/mod_{body}_{variant}_{part}.prefab')
            clips={'idle':f's_stand1_{body}','run':f's_move_{body}','attack':f'act_j1_{body}','hurt':f'k_hit_{body}','death':f'die_{body}','ride_idle':f'zq_ma_ss_stand_{body}','ride_run':f'zq_ma_ss_walk_{body}'}
            for alias,fn in clips.items():e.add_animation(source/f'Assets/Resources/{fn}.anim',alias)
            info=e.finish()
            if name.startswith('wea_'):info['kind']='weapon';info['attachment_root_reset']='Unity PartInfo.LoadAsset resets weapon root to identity'
            manifest['models'].append(info);print(json.dumps({'ready':name,'vertices':info['vertices'],'animations':list(info['animations']),'warnings':info['warnings']}),flush=True)
        except Exception as ex:manifest['failed'].append({'id':name,'error':str(ex)});print(name,repr(ex),flush=True)
    monsters=sorted((source/'Assets/AssetUse/Monster').glob('*.prefab')) if args.all_monsters else [source/f'Assets/AssetUse/Monster/monster_{i}.prefab' for i in [10001,10005]]
    if args.all_npcs:monsters+=sorted((source/'Assets/AssetUse/NPC').glob('*.prefab'))
    if args.all_pets:monsters+=sorted((source/'Assets/AssetUse/Pet').glob('*.prefab'))
    if args.all_weapons:monsters+=sorted((source/'Assets/Resources').glob('wea_*.prefab'))
    for prefab in monsters:
        name=prefab.stem
        if retry_ids is not None and name not in retry_ids:continue
        try:
            e=Export(source,out,name,guids);_,mapping=e.add_skeleton(prefab);e.add_prefab_meshes(prefab,mapping)
            clips=clip_for_monster(source,guids,prefab)
            for alias,p in clips.items():e.add_animation(p,alias)
            info=e.finish()
            if name.startswith('wea_'):info['kind']='weapon';info['attachment_root_reset']='Unity PartInfo.LoadAsset resets weapon root to identity'
            manifest['models'].append(info);print(json.dumps({'ready':name,'vertices':info['vertices'],'animations':list(info['animations']),'warnings':info['warnings']}),flush=True)
        except Exception as ex:manifest['failed'].append({'id':name,'error':str(ex)});print(name,repr(ex),flush=True)
    if args.all_parts:
        for prefab in sorted((source/'Assets/AssetUse/Role').glob('mod_*.prefab')):
            name=prefab.stem;match=re.match(r'mod_([mw][12])_',name)
            if not match or (retry_ids is not None and name not in retry_ids):continue
            try:
                e=Export(source,out,name,guids);e.add_skeleton(source/f'Assets/Resources/Model/skeleton_{match[1]}.prefab')
                try:
                    if any(c==23 for c,d in unity_docs(prefab).values()):raise ValueError('Missing skeleton bone: mixed source attachment graph')
                    e.add_prefab_meshes(prefab)
                except ValueError as exc:
                    if not str(exc).startswith('Missing skeleton bone'):raise
                    e=Export(source,out,name,guids);_,mapping=e.add_skeleton(prefab);e.add_prefab_meshes(prefab,mapping)
                    e.warnings.append('Uses original part skeleton to retain special accessory bones absent from base skeleton')
                info=e.finish();info['kind']='modular_part';info['body']=match[1];manifest['models'].append(info)
                print(json.dumps({'ready':name,'vertices':info['vertices']}),flush=True)
            except Exception as ex:manifest['failed'].append({'id':name,'error':str(ex)});print(name,repr(ex),flush=True)
    (out/'manifest.json').write_text(json.dumps(manifest,indent=2,ensure_ascii=False),encoding='utf8')
    print(json.dumps({'converted':len(manifest['models']),'failed':manifest['failed']}),flush=True)
    return 1 if manifest['failed'] else 0
if __name__=='__main__':raise SystemExit(main())
