#!/usr/bin/env python3
"""New source-tail projection around the pinned OLD source-only checker model.
No new production import, no managed compilation, no original GS execution.
"""
import copy,gzip,hashlib,importlib.util,json,pathlib
from build_oracle import h,s32,MASK,dump
HERE=pathlib.Path(__file__).resolve().parent
OLD=pathlib.Path('/tmp/jianxia-player-checker-tail-candidate-20261014/portable/repo/docs/gs-checker-composition-20261013/oracle-root')
MODEL=OLD/'gs-checker-composition-oracle-20261013/source_model.py'
spec=importlib.util.spec_from_file_location('frozen_old_composition_source_model',MODEL)
old=importlib.util.module_from_spec(spec);spec.loader.exec_module(old)
INPUT=MODEL.parent/'source.inputs.jsonl.gz'
original={r['id']:r for r in map(json.loads,gzip.open(INPUT,'rt'))}
PLAN=[('skip_slot8_pending3','slot8_drains_existing_pending3',1,1),
      ('checker_negative_link','outer_negative_link_-1',2,1),
      ('checker_missing_npc','outer_missing_npc_null_entry',2,1),
      ('checker_slot8_pending3','slot8_drains_existing_pending3',2,1),
      ('checker_nonempty_slot0','all10_six_cycles_pending0',2,1),
      ('shared_backing_three_then_explicit_reentry','slot8_drains_existing_pending3',3,4)]

def run(row):
    m=old.Composition(copy.deepcopy(row['baseFixture']))
    p=int.from_bytes(m.c[0x1a0:0x1a8],'little')
    def raw(a):return sum(m.m[a+i]<<(8*i) for i in range(4))
    def write(a,v):
        for i,b in enumerate(v.to_bytes(4,'little')):m.m[a+i]=b
    def snap():return {'counter':raw(p+0x8731c),'link':raw(p+0x2fc),'checkerBytesHex':m.c.hex()}
    visits=[]
    for vi in range(row['visitCount']):
        events=[];checker_return=None;checker_events=[];calls=0
        def event(kind,address,value=None):
            e={'event':kind,'address':h(address),'boundaryIndex':len(events),'outcome':'returned','state':snap()}
            if kind!='checker-call':e['width']=4
            if value is not None:e['value']=value
            events.append(e)
        def read_counter():
            value=raw(p+0x8731c);event('read32',p+0x8731c,value);return value
        continuation=None
        if s32(read_counter())>0:
            value=(read_counter()-1)&MASK
            write(p+0x8731c,value);event('write32',p+0x8731c,value)
            if read_counter()==0:
                write(p+0x2fc,MASK);event('write32',p+0x2fc,MASK);continuation='0x4dcea0'
        if continuation is None:
            start=len(m.events);checker_return=m.tick();calls=1
            checker_events=copy.deepcopy(m.events[start:]);event('checker-call',p+0x5cf0)
            continuation='0x4dc7f8'
        visits.append({'visitIndex':vi,'tailEvents':events,'tailContinuation':continuation,
            'counterAfter':raw(p+0x8731c),'linkAfter':raw(p+0x2fc),'checkerCalls':calls,
            'checkerReturn':checker_return,'checkerEvents':checker_events,'after':m.state()})
    return {'id':row['id'],'visits':visits,'after':m.state()}

rows=[];expected=[]
for name,source,count,n in PLAN:
    base=copy.deepcopy(original[source]);base['operations']=[copy.deepcopy(base['operations'][0])]
    base['id']='tail_source_'+name
    assert not base.get('read_tape') and base['operations'][0]['kind']=='tick'
    p=int.from_bytes(bytes.fromhex(base['checkers'][0]['hex'])[0x1a0:0x1a8],'little')
    occupied={int(x['address'],16)+i for x in base['memory'] for i in range(len(bytes.fromhex(x['hex'])))}
    assert all(p+0x8731c+i not in occupied for i in range(4))
    base['memory'].append({'address':h(p+0x8731c),'hex':count.to_bytes(4,'little').hex()})
    row={'id':name,'category':'explicit_entry_probe' if n>1 else 'composition_normal',
         'originalFixtureId':source,'playerAddress':h(p),'initialCounter':count,
         'visitCount':n,'baseFixture':base}
    result=run(row);rows.append(row);expected.append(result)
    if count==1:
        assert result['visits'][0]['checkerCalls']==0
        assert result['after']==old.Composition(copy.deepcopy(base)).state()
    if name=='checker_negative_link':assert result['visits'][0]['checkerReturn']=='NegativeLink'
    if name=='checker_missing_npc':assert result['visits'][0]['checkerReturn']=='MissingNpc'
    if name in ('checker_slot8_pending3','checker_nonempty_slot0'):
        assert result['visits'][0]['checkerReturn']=='Completed'
    if n>1:
        assert [v['checkerCalls'] for v in result['visits']]==[1,1,0,1]
        assert result['visits'][-1]['checkerReturn']=='NegativeLink'
        assert result['visits'][2]['after']==result['visits'][1]['after']==result['visits'][3]['after']
dump(HERE/'COMPOSITION_INPUTS.json',{'schema':'player-checker-tail-composition-v1','cases':rows})
dump(HERE/'COMPOSITION_EXPECTED.json',{'schema':'player-checker-tail-composition-v1','cases':expected})
deps=[]
for p in sorted(OLD.rglob('*')):
    if p.is_file() and p.suffix in ('.py','.json'):
        deps.append({'path':str(p.relative_to(OLD)),'sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
dump(HERE/'COMPOSITION_SOURCE_DEPENDENCIES.json',{
    'root':str(OLD),'oldModelSha256':hashlib.sha256(MODEL.read_bytes()).hexdigest(),
    'oldInputSha256':hashlib.sha256(INPUT.read_bytes()).hexdigest(),
    'dependencyClosureScope':'all source-only .py and .json in the pinned restored oracle-root; generated .pyc excluded',
    'files':deps,'newProductionRead':False,'sourceProjectionExecuted':True,'originalGsExecutedOrEmulated':False})
print(json.dumps({'cases':len(rows),'visits':sum(r['visitCount'] for r in rows),'dependencies':len(deps)}))
