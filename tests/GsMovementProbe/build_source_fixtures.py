#!/usr/bin/env python3
"""Independent, manually enumerated expectations from 6da1f2/6cf854 ASM. No candidate import."""
import json, pathlib, hashlib
ROOT=pathlib.Path(__file__).parent
cases=[]
def cell(kind,r,x,y,v):
    return {'kind':kind,'region':r,'index':x*32+y if kind=='static' else y*16+x,'known':v is not None,'value':v or 0}
def neighbor(r,axis,v): return {'kind':'neighbor','region':r,'index':axis,'known':v is not None,'value':v or 0}
def key(f): return f"{f['kind']}:{f['region']}:{f['index']}"
def add(id,i=None,fields=None,code=7,target=None,status='SourceReturn',site=0x6da478,reads=None,count=4,anchor='6da478'):
    i=i or [0,2,3,0,0,0,0]
    fields=fields if fields is not None else [cell('static',0,2,3,7)]
    target=target if target is not None else (i[:5] if status=='SourceReturn' and code!=255 else None)
    cases.append(dict(id=id,input=i,regionCount=count,fields=fields,expected=dict(status=status,code=code if status=='SourceReturn' else None,site=site,target=target,reads=reads if reads is not None else [key(f) for f in fields]),anchor=anchor))
add('static-unknown-unread-overlays')
add('unknown-static',fields=[cell('static',0,2,3,None)],status='Unsupported',site=None,anchor='6cf890')
for label,ov1570,ov1170,code,site in [('both-clear',0,0,0,0x6da478),('samecell-four-cleared',0,9,0,0x6da471),('samecell-five-retained',255,None,5,0x6da478)]:
    fs=[cell('static',0,2,3,0),cell('1570',0,2,3,ov1570)]
    if ov1570==0: fs.append(cell('1170',0,2,3,ov1170))
    add(label,fields=fs,code=code,site=site,anchor='6cf8ed..6cf925;6da46b..6da471')
add('unknown-first-overlay',fields=[cell('static',0,2,3,0),cell('1570',0,2,3,None)],status='Unsupported',site=None,anchor='6cf8ed')
add('unknown-second-overlay',fields=[cell('static',0,2,3,0),cell('1570',0,2,3,0),cell('1170',0,2,3,None)],status='Unsupported',site=None,anchor='6cf91e')
add('samecell-static-four-cleared',fields=[cell('static',0,2,3,4)],code=0,site=0x6da471,anchor='6da46b')
# Literal shape branch points, not calls to production static evaluator.
for shape,x,y,code in [(2,16,16,7),(2,16,17,0),(3,15,16,0),(3,16,16,7),(3,17,16,7),(4,15,16,7),(4,16,16,7),(4,17,16,0),(5,15,16,0),(5,16,16,7)]:
    add(f'shape{shape}-{x}-{y}',[0,2,3,x*1024,y*1024,0,0],[cell('static',0,2,3,shape*16+7)],code=code,anchor='6cf953..6cf9a2')
for shape in [0,1,6,7,8,9,10,11,12,13,14,15]:
    add(f'undefined-shape-{shape}',fields=[cell('static',0,2,3,0xf0000000+shape*16+15)],code=15,anchor='6cf933..6cf951')
add('shape-zero-code-still-dynamic',fields=[cell('static',0,2,3,0x50),cell('1570',0,2,3,1)],code=5,anchor='6cf8c1')
# Explicit normalization expectations, including fixed=32768 unlike the commit routine.
for name,i,t in [
('fixed32767',[0,2,3,32767,32767,0,0],[0,2,3,32767,32767]),
('fixed32768-x',[0,2,3,32768,0,0,0],[0,3,3,0,0]),
('fixed32768-y',[0,2,3,0,32768,0,0],[0,2,4,0,0]),
('negative-one-x',[0,2,3,0,0,-1,0],[0,1,3,32767,0]),
('negative-one-y',[0,2,3,0,0,0,-1],[0,2,2,0,32767]),
('positive-one-x',[0,2,3,32767,0,1,0],[0,3,3,0,0]),
('positive-one-y',[0,2,3,0,32767,0,1],[0,2,4,0,0]),
('negative-max-both',[0,2,3,0,0,-31744,-31744],[0,1,2,1024,1024]),
('positive-max-both',[0,2,3,32768,32768,31744,31744],[0,3,4,31744,31744]),
('fixed-boundary-cancel-delta',[0,2,3,32768,32768,-1,-1],[0,2,3,32767,32767]),
('lower-grid-bounds',[0,0,0,0,0,0,0],[0,0,0,0,0]),
('upper-grid-bounds',[3,15,31,32767,32767,0,0],[3,15,31,32767,32767])]:
    add(name,i,[cell('static',*t[:3],7)],target=t,anchor='6da230..6da290')
for axis,i,t,site in [
('NegativeX',[0,0,3,0,0,-1,0],[1,15,3,32767,0],0x6da2b7),
('PositiveX',[0,15,3,32767,0,1,0],[1,0,3,0,0],0x6da315),
('NegativeY',[0,2,0,0,0,0,-1],[1,2,31,0,32767],0x6da374),
('PositiveY',[0,2,31,0,32767,0,1],[1,2,0,0,0],0x6da3d2)]:
    add('neighbor-'+axis,i,[neighbor(0,axis,1),cell('static',*t[:3],7)],target=t,anchor='6da2ac/30a/369/3c7')
    add('missing-'+axis,i,[neighbor(0,axis,-1)],code=255,site=site,anchor=f'{site:x}')
    for label,v in [('unknown',None),('bad-negative',-2),('out-of-range',4),('intmax',2147483647)]:
        add(label+'-'+axis,i,[neighbor(0,axis,v)],status='Unsupported',site=None,anchor='NEW bounded neighbor guard')
# Every corner routes Y through the updated region, which has a different Y neighbor.
for label,i,t,xa,ya in [
('nn',[0,0,0,0,0,-1,-1],[2,15,31,32767,32767],'NegativeX','NegativeY'),
('np',[0,0,31,0,32767,-1,1],[2,15,0,32767,0],'NegativeX','PositiveY'),
('pn',[0,15,0,32767,0,1,-1],[2,0,31,0,32767],'PositiveX','NegativeY'),
('pp',[0,15,31,32767,32767,1,1],[2,0,0,0,0],'PositiveX','PositiveY')]:
    fs=[neighbor(0,xa,1),neighbor(1,ya,2),cell('static',*t[:3],7)]
    add('diagonal-'+label,i,fs+[neighbor(0,ya,-1)],target=t,reads=[key(f) for f in fs],anchor='6da33d/6da2df then 6da369/6da3c7')
add('diagonal-second-missing',[0,15,31,32767,32767,1,1],[neighbor(0,'PositiveX',1),neighbor(1,'PositiveY',-1)],code=255,site=0x6da3d2,anchor='6da3d2')
add('diagonal-first-missing-short-circuit',[0,15,31,32767,32767,1,1],[neighbor(0,'PositiveX',-1)],code=255,site=0x6da315,anchor='6da315')
# Same-cell exception compares all three coordinates, and applies even to static code 4.
add('changed-grid-four-retained',[0,2,3,32767,0,1,0],[cell('static',0,3,3,0),cell('1570',0,3,3,0),cell('1170',0,3,3,1)],code=4,target=[0,3,3,0,0],anchor='6da459')
add('changed-region-four-retained',[0,15,3,32767,0,1,0],[neighbor(0,'PositiveX',1),cell('static',1,0,3,4)],code=4,target=[1,0,3,0,0],anchor='6da459..6da46f')
# Actual 512-slot fixture uses 67 static and 50 dynamic, with contradictory poison slots.
fs=[cell('static',0,2,3,0),cell('1570',0,2,3,1),{'kind':'static','region':0,'index':50,'known':True,'value':9},{'kind':'1570','region':0,'index':67,'known':True,'value':0}]
add('asymmetric-layout-indices',fields=fs,code=5,reads=['static:0:67','1570:0:50'],anchor='6cf884 vs 6cf8dc')
for idx,label,values in [(0,'region',[-1,4,2147483647]),(1,'gridX',[-1,16]),(2,'gridY',[-1,32]),(3,'fixedX',[-1,32769,2147483647,-2147483648]),(4,'fixedY',[-1,32769]),(5,'deltaX',[-31745,31745,2147483647,-2147483648]),(6,'deltaY',[-31745,31745])]:
    for v in values:
        i=[0,2,3,0,0,0,0];i[idx]=v
        add(f'invalid-{label}-{v}',i,[],status='InvalidInput',site=0,anchor='NEW bounded input domain')
for n in [0,-1]: add(f'invalid-regionCount-{n}',fields=[],status='InvalidInput',site=0,count=n,anchor='NEW finite snapshot domain')
# Pin diagnostic sites separately from branch-result arithmetic.
for c in cases:
    e=c['expected']
    if e['status']=='Unsupported':
        last=c['fields'][-1]
        e['site']={'static':0x6cf890,'1570':0x6cf8ed,'1170':0x6cf91e}.get(last['kind'])
        if last['kind']=='neighbor':
            e['site']={'NegativeX':0x6da2ac,'PositiveX':0x6da30a,'NegativeY':0x6da369,'PositiveY':0x6da3c7}[last['index']]
        else: e['target']=c['input'][:5]
doc={'schema':1,'sourcePins':{'6da1f2':'fab160c4508e01b873503cd66b24ee20004a10551451685d423a4a6fc644bf5e','6cf854':'ebba08c1ee7ff23e31a4936af516d0dba1b65f8f60b1eb25f2e255d4b5a55520'},'cases':cases}
raw=(json.dumps(doc,ensure_ascii=False,separators=(',',':'))+'\n').encode();(ROOT/'source-fixtures.json').write_bytes(raw)
print(len(cases),hashlib.sha256(raw).hexdigest())
