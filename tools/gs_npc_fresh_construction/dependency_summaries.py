from pathlib import Path
import json

def build_summaries(dependency_root):
    d=dependency_root/"docs/gs-foundation"
    def read(p):return json.loads((d/p).read_text())
    sums={}
    a=read('attribute-construction/evidence/attribute-construction-contract.json');sums[0x60633c]=dict(writes=a['rootOrderedWrites'],evidence='attribute-construction/evidence/attribute-construction-contract.json')
    a=read('attribute-fresh-reset/evidence/attribute-fresh-reset-contract.json');sums[0x606ee2]=dict(writes=a['proof']['writes'],reads=a['proof']['reads'],evidence='attribute-fresh-reset/evidence/attribute-fresh-reset-contract.json')
    a=read('npc-child-1240/evidence/child-construction-contract.json')['proof']['writes'];sums[0x4f501a]=dict(writes=a[:3],evidence='npc-child-1240/evidence/child-construction-contract.json')
    b=[]
    for old in a[3:]:
     w=dict(old);w['offset']-=24
     if isinstance(w['value'],list):w['value']=[w['value'][0],w['value'][1]-24]
     b.append(w)
    sums[0x5e0904]=dict(writes=b,evidence='npc-child-1240/evidence/child-construction-contract.json')
    a=read('npc-child-14d8/evidence/construction-contract.json')['success']['writes'];b=[]
    for old in a:
     if old['region']!='child':continue
     w={k:v for k,v in old.items() if k!='region'}
     if isinstance(w['value'],list) and w['value'][0]=='backing':w['value']=['index14d8',0]
     b.append(w)
    sums[0x6b2a58]=dict(writes=b,evidence='npc-child-14d8/evidence/construction-contract.json')
    a=read('npc-late-children/evidence/1928-construction-contract.json')['proof']['writes'];sums[0xcc1df8]=dict(writes=a,evidence='npc-late-children/evidence/1928-construction-contract.json')
    a=read('ef8-allocation-contract/evidence/allocation-contract.json');b=[]
    # This is an explicit FINAL-fact summary, not invented per-instruction sites; source lives in the pinned local allocation/copy proof.
    for info,offset in zip(a['layouts'],[a['heldState']['firstHeaderOffset'],a['heldState']['secondHeaderOffset']]):
     name='ef8.held'+str(info['elementWidth'])
     values=[[name+'.map',0],8]
     for _ in range(2):values.extend([[name+'.node',0],[name+'.node',0],[name+'.node',info['nodeRequestedBytes']],[name+'.map',24]])
     for i,val in enumerate(values):b.append(dict(site=0x58af20,offset=offset+8*i,width=8,value=val,finalFactSummary=True))
    for w,pc in zip(a['heldState']['finalDirectRootStores'],[0x58afee,0x58b000]):b.append(dict(w,site=pc))
    sums[0x58af20]=dict(writes=b,evidence='ef8-allocation-contract/evidence/allocation-contract.json',finalFactSummary=True)
    sums[0x591bf9]=dict(writes=[],evidence='allocation-arithmetic/evidence/allocation-arithmetic-contract.json',pureArithmetic='unsigned width>511 ? 1 : 512/width; caller fixes width 12')
    return sums
