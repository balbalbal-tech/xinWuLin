"""Independent literal fixture authoring. Does not import or run candidate or GS.
Visits below were transcribed from bounded Add/Remove ASM blocks. The helper
only serializes explicitly supplied before/after observations into trace rows.
"""
import json
from pathlib import Path
A,B,C=0x1170,0x1370,0x1570
CASES=[]
def trace(rows):
    out=[]
    for off,before,after in rows:
        out.append(dict(kind='Read',offset=off,before=before,after=before))
        if before != after: out.append(dict(kind='Write',offset=off,before=before,after=after))
    return out
def step(op,mode,rows=(),ret=1,x=2,y=3,value=0,status='SourceReturned',unknown=None):
    return dict(op=op,x=x,y=y,mode=mode,value=value,status=status,sourceReturn=ret,unknownOffset=unknown,accesses=trace(rows))
def case(id,steps,initial=(),defaults=(73,91,109),missing=False):
    CASES.append(dict(id=id,missingState=missing,defaults=list(defaults),initial=[dict(offset=o,value=v) for o,v in initial],steps=steps))
# Mode0/1 same arithmetic, distinct addressed plane, only selected byte known.
for mode,base in [(0,A),(1,B)]:
    for op,old,new,ret in [('add',0,1,1),('add',254,255,1),('add',255,255,0),('remove',0,0,0),('remove',1,0,1),('remove',255,254,1)]:
        case(f'm{mode}_{op}_{old}',[step(op,mode,[(base+50,old,new)],ret)],[(base+50,old)],(None,None,None))
    case(f'm{mode}_duplicate_count',[step('add',mode,[(base+50,0,1)]),step('add',mode,[(base+50,1,2)]),step('remove',mode,[(base+50,2,1)])],[(base+50,0)])
    case(f'm{mode}_unknown',[step('add',mode,[(base+50,None,None)],None,status='NewUnsupportedUnknownByte',unknown=base+50)],defaults=(None,None,None))
# Literal clipped visitation sets, NOT computed by a candidate-like grid routine.
positions=[('interior',2,3,50,[66,34,50,67,35,51,65,33,49]),('bottom_left',0,0,0,[16,0,17,1]),('top_right',15,31,511,[495,511,494,510]),('bottom_right',15,0,15,[31,15,30,14]),('top_left',0,31,496,[480,496,481,497]),('left_edge',0,3,48,[64,32,48,65,33,49]),('right_edge',15,3,63,[79,47,63,78,46,62]),('bottom_edge',2,0,2,[18,2,19,3,17,1]),('top_edge',2,31,498,[482,498,483,499,481,497])]
for name,x,y,idx,visits in positions:
    for op,old,new in [('add',0,1),('remove',1,0)]:
        init=[(A+idx,old)]+[(C+i,old) for i in visits]
        rows=[(A+idx,old,new)]+[(C+i,old,new) for i in visits]
        case(f'm2_{op}_{name}',[step(op,2,rows,x=x,y=y)],init)
for op,old in [('add',255),('remove',0)]:
    case(f'm2_{op}_center_terminal_unknown_footprint',[step(op,2,[(A+50,old,old)],0)],[(A+50,old)],(None,None,None))
visits=[66,34,50,67,35,51,65,33,49]
olds=[0,254,255,0,254,255,0,254,255]
added=[1,255,255,1,255,255,1,255,255]
removed=[0,254,254,0,254,254,0,254,254]
case('m2_saturation_noninverse',[step('add',2,[(A+50,10,11)]+[(C+i,b,a) for i,b,a in zip(visits,olds,added)]),step('remove',2,[(A+50,11,10)]+[(C+i,b,a) for i,b,a in zip(visits,added,removed)])],[(A+50,10)]+[(C+i,v) for i,v in zip(visits,olds)])
case('m2_remove_empty_skips',[step('remove',2,[(A+50,1,0)]+[(C+i,0,0) for i in visits])],[(A+50,1)]+[(C+i,0) for i in visits])
for op,old,new in [('add',7,8),('remove',7,6)]:
    case(f'm2_{op}_unknown_center',[step(op,2,[(A+50,None,None)],None,status='NewUnsupportedUnknownByte',unknown=A+50)],defaults=(None,None,None))
    for k,unknown in enumerate(visits):
        rows=[(A+50,old,new)]+[(C+i,old,new) for i in visits[:k]]+[(C+unknown,None,None)]
        case(f'm2_{op}_unknown_visit_{k}',[step(op,2,rows,None,status='NewUnsupportedUnknownByte',unknown=C+unknown)],[(A+50,old)]+[(C+i,old) for i in visits[:k]],(None,None,None))
for op in ['add','remove']:
    for x,y,label in [(-1,3,'xneg'),(16,3,'x16'),(2,-1,'yneg'),(2,32,'y32'),(-2147483648,2147483647,'extreme')]:
        case(f'{op}_invalid_{label}',[step(op,2,ret=0,x=x,y=y)],missing=True)
    for mode in [-2147483648,-1,4,2147483647]:
        case(f'{op}_invalid_mode_{mode}',[step(op,mode,ret=0)],missing=True)
    case(f'{op}_mode3_unsupported',[step(op,3,ret=None,status='NewUnsupportedMode3')],missing=True)
    case(f'{op}_mode3_invalid_coordinate',[step(op,3,ret=0,x=16)],missing=True)
    for mode in [0,1,2]:
        case(f'{op}_m{mode}_missing',[step(op,mode,ret=None,status='NewUnsupportedMissingState')],missing=True)
case('m2_value_ignored',[step('add',2,[(A+50,0,1)]+[(C+i,0,1) for i in visits],value=-2147483648)],[(A+50,0)]+[(C+i,0) for i in visits])
# Remove then Add same grid is not elided; an inconsistent saturated footprint
# can change despite identical grid, while return0 from Remove is retained.
case('m2_same_grid_remove0_then_add',[step('remove',2,[(A+50,0,0)],0),step('add',2,[(A+50,0,1)]+[(C+i,255,255) for i in visits])],[(A+50,0)]+[(C+i,255) for i in visits])
for mode,base in [(0,A),(1,B),(2,A)]:
    for value in [-2147483648,2147483647]:
        rows=[(base+50,0,1)] + ([(C+i,0,1) for i in visits] if mode==2 else [])
        case(f'm{mode}_r8_{value}',[step('add',mode,rows,value=value)],[(o,b) for o,b,a in rows])
DOCUMENT=dict(schema=1,scope='Synthetic isolated owned-region observations; not live activation',cases=CASES)
if __name__=='__main__':
    Path(__file__).with_name('fixtures.json').write_text(json.dumps(DOCUMENT,indent=2)+'\n')
    print(f'Authored {len(CASES)} cases / {sum(len(c["steps"]) for c in CASES)} steps')
