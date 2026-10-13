#!/usr/bin/env python3
"""Fail-closed streaming hash and exact JSON comparator. No SDK/production run.
--integrity-only checks the four corpus streams plus local/source dependencies.
--fixtures-only limits dependency checks to this portable frozen oracle directory.
Default also re-derives expected one source-input case at a time.
"""
import argparse,gzip,hashlib,json,pathlib,itertools,sys
HERE=pathlib.Path(__file__).resolve().parent;ROOT=HERE.parent

def digest(path,unzip=False):
    h=hashlib.sha256();n=0
    opener=gzip.open if unzip else open
    with opener(path,'rb') as f:
        for b in iter(lambda:f.read(1024*1024),b''):h.update(b);n+=len(b)
    return n,h.hexdigest()

def check_file(root,r):
    p=root/r['path'];assert p.is_file(),f'missing {p}'
    size,sha=digest(p);assert (size,sha)==(r['bytes'],r['sha256']),f'file identity changed {p}'
    if 'raw_sha256' in r:
        size,sha=digest(p,True);assert (size,sha)==(r['raw_bytes'],r['raw_sha256']),f'raw identity changed {p}'

def rows(path):
    path=pathlib.Path(path);opener=gzip.open if path.suffix=='.gz' else open
    with opener(path,'rt',encoding='utf-8') as f:
        for n,line in enumerate(f,1):
            assert line.strip(),f'empty JSONL row {path}:{n}'
            yield json.loads(line)

def diff(a,b,path='$'):
    # JSON type-aware, to forbid True masquerading as1 and float as int.
    if type(a)!=type(b):return f'{path} type {type(a).__name__} != {type(b).__name__}'
    if isinstance(a,dict):
        if a.keys()!=b.keys():return f'{path} keys {list(a)} != {list(b)}'
        for k in a:
            d=diff(a[k],b[k],path+'.'+k)
            if d:return d
    elif isinstance(a,list):
        if len(a)!=len(b):return f'{path} length {len(a)} != {len(b)}'
        for i,(x,y) in enumerate(zip(a,b)):
            d=diff(x,y,f'{path}[{i}]')
            if d:return d
    elif a!=b:
        return f'{path} value {str(a)[:160]} != {str(b)[:160]}'
    return None

def compare(expected,actual):
    n=0;seen=set();sentinel=object()
    for a,b in itertools.zip_longest(rows(expected),rows(actual),fillvalue=sentinel):
        assert a is not sentinel and b is not sentinel,'row count mismatch'
        assert a['id'] not in seen,'duplicate id';seen.add(a['id'])
        d=diff(a,b);assert d is None,f'{a["id"]}: {d}';n+=1
    assert n>0,'empty actual/expected';return n

def invariants(inp,ex):
    assert inp['id']==ex['id']
    for op,step in zip(inp['operations'],ex['steps'],strict=True):
        if inp['class']=='normal-stable':assert step['error'] is None,(inp['id'],step['error'])
        for event in step['events']:
            state=event['state']
            assert all(len(bytes.fromhex(x))==448 for x in state['checkers'].values())
            assert set(state['checkers'])=={x['id'] for x in inp['checkers']}
            assert set(state['arenas'])=={x['id'] for x in inp['arenas']}
            for arena in inp['arenas']:assert len(state['arenas'][arena['id']])==len(arena['hex'])
            if event['event']=='direct130b20' and event['packet_hex'].startswith('88'):
                checker=bytes.fromhex(state['checkers'][step['checker']]);assert int.from_bytes(checker[0xa0:0xa4],'little')==7
                assert event['length']==13 and len(bytes.fromhex(event['packet_hex']))==13
            if event['event']=='aoi64844a':
                checker=bytes.fromhex(state['checkers'][step['checker']]);assert int.from_bytes(checker[0xa0:0xa4],'little')==1 and event['budget']==100
            if event['event'] in ('aoi64844a','direct130b20'):
                p=bytes.fromhex(event['packet_hex']);assert len(p)==event['length']
                if p[0]==0x34:assert len(p) in [13,17,21,25,29] and int.from_bytes(p[1:5],'little')==len(p)-1
    assert ex['after']==ex['steps'][-1]['after']

def main():
    ap=argparse.ArgumentParser();ap.add_argument('--integrity-only',action='store_true');ap.add_argument('--fixtures-only',action='store_true');ap.add_argument('--actual-source',type=pathlib.Path);ap.add_argument('--actual-instrumentation',type=pathlib.Path);args=ap.parse_args()
    freeze=json.loads((HERE/'FREEZE.json').read_text());assert freeze['status']=='FROZEN_SOURCE_FIRST_PRE_REVIEW'
    for r in freeze['files']:check_file(HERE,r)
    identity=json.loads((HERE/'SOURCE_IDENTITY.json').read_text())
    if not args.fixtures_only:
        for r in identity['dependencies']:check_file(ROOT,r)
    out={'integrity':'PASS','frozen_at_utc':freeze['frozen_at_utc'],'source_model_regeneration':'NOT_RUN'}
    if not args.integrity_only:
        from source_model import run
        n=0
        for group in ('source','instrumentation'):
            for inp,expected in zip(rows(HERE/f'{group}.inputs.jsonl.gz'),rows(HERE/f'{group}.expected.jsonl.gz'),strict=True):
                invariants(inp,expected);derived=run(inp);d=diff(expected,derived);assert d is None,f'{inp["id"]}: {d}';n+=1
        out.update(source_model_regeneration='PASS',cases=n)
    for group,p in [('source',args.actual_source),('instrumentation',args.actual_instrumentation)]:
        if p:out[group+'_actual_rows']=compare(HERE/f'{group}.expected.jsonl.gz',p)
    print(json.dumps(out,indent=2))
if __name__=='__main__':main()
