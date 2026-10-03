#!/usr/bin/env python3
"""Read-only source GroundMask collider exporter; no texture/model imports.
Preserves active collider world transforms, trigger/layer state, mesh triangle
winding, and convex hull planes. Requires existing numpy and PyYAML only.
"""
from __future__ import annotations
import argparse,functools,gzip,hashlib,itertools,json,pathlib,re
import numpy as np
import yaml
from convert_maps import Converter,DOC,matrix,transform,geometry,vec,PIN
MASK=(1<<0)|(1<<21)|(1<<28)
def scene_documents(path):
    parts=DOC.split(path.read_text());out={}
    for i in range(1,len(parts),3):
        typ=int(parts[i])
        if typ in (1,4,64,65,135,136,143,146,154):out[int(parts[i+1])]=(typ,next(iter(yaml.load(parts[i+2],Loader=yaml.CSafeLoader).values())))
    return out

def hull_planes(vertices):
    v=np.unique(vertices,axis=0)
    if len(v)>128:raise ValueError('Convex source point budget exceeded')
    planes={}
    for a,b,c in itertools.combinations(v,3):
        n=np.cross(b-a,c-a);length=np.linalg.norm(n)
        if length<1e-9:continue
        n/=length;d=-n@a;side=v@n+d
        if side.max()<=1e-6:pass
        elif side.min()>=-1e-6:n=-n;d=-d
        else:continue
        p=np.r_[n,d];planes.setdefault(tuple(np.round(p,6)),p.tolist())
    if len(planes)<4:raise ValueError('Degenerate source convex collider')
    return [planes[k] for k in sorted(planes)]

def convert(c,path):
    docs=scene_documents(path);gos={i:d for i,(t,d) in docs.items() if t==1};trs={i:d for i,(t,d) in docs.items() if t==4};gtr={d['m_GameObject']['fileID']:i for i,d in trs.items()}
    @functools.lru_cache(None)
    def world(i):
        d=trs[i];parent=d['m_Father']['fileID'];return (world(parent) if parent else np.eye(4))@matrix(d)
    @functools.lru_cache(None)
    def active(i):
        d=trs[i];parent=d['m_Father']['fileID'];return bool(gos[d['m_GameObject']['fileID']]['m_IsActive']) and (active(parent) if parent else True)
    shapes=[];unsupported=[]
    for fid,(typ,d) in docs.items():
        if typ not in (64,65,135,136,143,146,154):continue
        go=gos[d['m_GameObject']['fileID']];tr=gtr[d['m_GameObject']['fileID']];layer=go['m_Layer']
        if not active(tr) or not d.get('m_Enabled',1) or not (MASK&(1<<layer)):continue
        if typ not in (64,65):unsupported.append((fid,typ));continue
        wm=world(tr);out=dict(id=fid,name=go['m_Name'],layer=layer,trigger=bool(d['m_IsTrigger']),matrix=wm[:3].ravel().tolist())
        if typ==64:
            guid=d['m_Mesh']['guid'];v,_,ix=geometry(c.asset(guid));v=transform(v,wm);convex=bool(d['m_Convex']);out.update(kind='convex' if convex else 'mesh',sourceMesh=guid,vertices=v.ravel().tolist(),indices=ix.tolist())
            if convex:out['planes']=hull_planes(v)
        else:
            size=vec(d['m_Size']);center=vec(d['m_Center']);basis=wm[:3,:3];scale=np.linalg.norm(basis,axis=0)
            if min(scale)<1e-10 or max(size)<=0:raise ValueError('Degenerate collider '+str(fid))
            axes=basis/scale
            if np.abs(axes.T@axes-np.eye(3)).max()>1e-5:raise ValueError('Sheared BoxCollider requires source PhysX handling '+str(fid))
            wc=transform(center[None,:],wm)[0];extent=size*scale/2;planes=[]
            for i in range(3):
                for sign in (-1,1):
                    n=axes[:,i]*sign;planes.append([*n,-float(n@wc)-extent[i]])
            v=transform(np.array(list(itertools.product((-1,1),repeat=3)))*size/2+center,wm)
            out.update(kind='box',center=center.tolist(),size=size.tolist(),planes=planes)
        out['bounds']=[*v.min(0).tolist(),*v.max(0).tolist()];shapes.append(out)
    if unsupported:raise ValueError('Unsupported eligible source colliders: '+str(unsupported))
    return dict(schemaVersion=1,sourceCommit=PIN,sourceSceneSha256=hashlib.sha256(path.read_bytes()).hexdigest(),coordinateSystem='source Unity XYZ',mask=MASK,queriesHitTriggers=True,queriesHitBackfaces=False,shapes=shapes)

def main():
    ap=argparse.ArgumentParser(description=__doc__);ap.add_argument('--source',type=pathlib.Path,required=True);ap.add_argument('--maps-root',type=pathlib.Path,required=True);ap.add_argument('--maps',nargs='*');a=ap.parse_args();source=a.source.resolve();root=a.maps_root.resolve();c=Converter(source,root,'hardlink')
    settings=(source/'ProjectSettings/DynamicsManager.asset').read_text()
    if not re.search(r'm_QueriesHitTriggers: 1\b',settings) or not re.search(r'm_QueriesHitBackfaces: 0\b',settings):raise ValueError('Source query policy changed')
    for mp in sorted(root.glob('*/map.json')):
        if a.maps and mp.parent.name not in a.maps:continue
        data=convert(c,source/'Assets/AssetUse/Scene'/(mp.parent.name+'.unity'));raw=(json.dumps(data,sort_keys=True,separators=(',',':'),ensure_ascii=False,allow_nan=False)+'\n').encode();blob=gzip.compress(raw,compresslevel=6,mtime=0)
        if gzip.decompress(blob)!=raw:raise ValueError('Gzip mismatch')
        dest=mp.with_name('ground.json.gz');temp=dest.with_suffix('.gz.tmp');temp.write_bytes(blob);temp.replace(dest);print(mp.parent.name,len(data['shapes']),len(blob),flush=True);c.asset.cache_clear()
    rows=[]
    for p in sorted(root.glob('*/ground.json.gz')):
        blob=p.read_bytes();raw=gzip.decompress(blob);d=json.loads(raw);rows.append(dict(map=p.parent.name,shapes=len(d['shapes']),bytes=len(blob),decodedBytes=len(raw),sha256=hashlib.sha256(blob).hexdigest(),decodedSha256=hashlib.sha256(raw).hexdigest(),sourceSceneSha256=d['sourceSceneSha256']))
    (root/'source-ground-manifest.json').write_text(json.dumps(dict(schemaVersion=1,sourceCommit=PIN,compression='gzip level6 mtime0',maps=rows),sort_keys=True,separators=(',',':'))+'\n')
if __name__=='__main__':main()
