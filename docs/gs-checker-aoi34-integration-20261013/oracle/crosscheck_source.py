#!/usr/bin/env python3
"""Crosscheck ONLY frozen source expectations. Never reads implementation actuals."""
import copy,gzip,json,pathlib
from integration_spec import ROOT,source_aoi,run,old,Fault
H=pathlib.Path(__file__).resolve().parent

def readrows(p):
    with gzip.open(p,'rt') as f:return [json.loads(s) for s in f]

def main():
    base=ROOT/'gs-aoi-modifier-readiness-20261013'
    inputs=json.loads((base/'INPUTS.json').read_text())['cases']
    expected=json.loads((base/'EXPECTED_RAW_TRACES.json').read_text())['cases']
    matched=events=0
    error_map={'NEW_NON_NULL_MODIFIER34':'UnsupportedModifier','NEW_CONSTRUCTOR_OWNER_CHANGED':'InvalidGlobalFunctionIdentity','NEW_UNSUPPORTED_SOURCE_VIRTUAL_TARGET':'InvalidObjectKind'}
    for c,e in zip(inputs,expected,strict=True):
        assert c['id']==e['id'];ev=[]
        seq={(x['width']//8,int(x['address'],16)):[int(v,16) for v in x['values']] for x in c['readSequences']}
        def read(a,w):
            q=seq.get((w,a));v=q.pop(0) if q else int(c['memory'][f'read{w*8}'][hex(a)],16)
            ev.append({'kind':f'Read{w*8}','address':hex(a),'value':hex(v)});return v
        def send(sender,link,p,length):ev.append({'kind':'Send','sender':hex(sender),'link':link,'packetIdentity':'packet0','length':length,'packetHex':p.hex()})
        ent=c['entry'];p=bytearray.fromhex(ent['packetHex']) if ent['packetHex'] is not None else None;term='Return'
        try:source_aoi(read,send,int(ent['declaredGlobalFunctionIdentity'],16),int(ent['sourceNpc'],16),p,ent['length'],ent['budget'])
        except Fault as x:term=error_map[str(x)]
        assert ev==e['events'],(c['id'],'AOI event mismatch')
        assert term==e['termination'],c['id']
        assert (p.hex() if p is not None else None)==e['packetHexAfter']
        matched+=1;events+=len(ev)
    projected=0;prefixes=0
    for group in ['source','instrumentation']:
        for c in readrows(H/f'{group}.inputs.jsonl.gz'):
            integrated=run(c)
            # Old spec must not consume new AOI-internal tape indexes or nth-send injection.
            if c['class']!='normal-stable':continue
            before=old.run(c);p=copy.deepcopy(integrated)
            for s in p['steps']:
                out=[];inside=False
                for e in s['events']:
                    if e['event']=='aoi64844a':assert not inside;inside=True;out.append(e)
                    elif e['event']=='aoi_return':assert inside;inside=False
                    elif not inside:out.append(e)
                assert not inside;s['events']=out
            read_index=0
            for s in p['steps']:
                for e in s['events']:
                    if e['event']=='read':read_index+=1;e['read_index']=read_index
            assert p==before,(c['id'],'old composition projection mismatch');projected+=1
    report={'status':'PASS','frozen_aoi_source_cases':matched,'frozen_aoi_source_events':events,'normal_composition_projection_cases':projected,'new_production_or_actual_read':False,'sdk_used':False}
    (H/'SOURCE_CROSSCHECK.json').write_text(json.dumps(report,indent=2)+'\n');print(json.dumps(report,indent=2))
if __name__=='__main__':main()
