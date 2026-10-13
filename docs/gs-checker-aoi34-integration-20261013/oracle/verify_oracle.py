#!/usr/bin/env python3
"""Fail-closed source integrity/regeneration and optional exact ACTUAL comparison.
No SDK or production execution. Default root may be overridden for relocation.
"""
import argparse,gzip,hashlib,itertools,json,os,pathlib
H=pathlib.Path(__file__).resolve().parent

def digest(p,unzip=False):
    h=hashlib.sha256();n=0
    with (gzip.open if unzip else open)(p,'rb') as f:
        for b in iter(lambda:f.read(1024*1024),b''):h.update(b);n+=len(b)
    return n,h.hexdigest()

def check(root,r):
    p=root/r['path'];assert p.is_file(),f'missing {p}'
    assert digest(p)==(r['bytes'],r['sha256']),f'identity changed {p}'
    if 'raw_sha256' in r:assert digest(p,True)==(r['raw_bytes'],r['raw_sha256']),f'raw identity changed {p}'

def rows(p):
    p=pathlib.Path(p)
    with (gzip.open if p.suffix=='.gz' else open)(p,'rt',encoding='utf-8') as f:
        for n,line in enumerate(f,1):
            assert line.strip(),f'empty row {p}:{n}'
            yield json.loads(line)

def diff(a,b,path='$'):
    if type(a)!=type(b):return f'{path}: type {type(a).__name__} != {type(b).__name__}'
    if isinstance(a,dict):
        if a.keys()!=b.keys():return f'{path}: keys differ'
        for k in a:
            d=diff(a[k],b[k],path+'.'+k)
            if d:return d
    elif isinstance(a,list):
        if len(a)!=len(b):return f'{path}: length {len(a)} != {len(b)}'
        for i,(x,y) in enumerate(zip(a,b)):
            d=diff(x,y,f'{path}[{i}]')
            if d:return d
    elif a!=b:return f'{path}: {str(a)[:120]} != {str(b)[:120]}'
    return None

def compare(expected,actual):
    marker=object();seen=set();n=0
    for a,b in itertools.zip_longest(rows(expected),rows(actual),fillvalue=marker):
        assert a is not marker and b is not marker,'row count mismatch'
        assert a['id'] not in seen,'duplicate expected id';seen.add(a['id'])
        d=diff(a,b);assert d is None,f'{a["id"]}: {d}';n+=1
    assert n>0,'empty expected/actual';return n

def invariants(c,e):
    assert c['id']==e['id'];ri=0
    for op,s in zip(c['operations'],e['steps'],strict=True):
        if c['class']!='new-boundary-probe':assert s['error'] is None
        active=None
        for x in s['events']:
            st=x['state'];assert all(len(bytes.fromhex(v))==448 for v in st['checkers'].values())
            assert set(st['checkers'])=={q['id'] for q in c['checkers']}
            assert set(st['arenas'])=={q['id'] for q in c['arenas']}
            b=bytes.fromhex(st['checkers'][s['checker']]);slot=int.from_bytes(b[0xa0:0xa4],'little')
            if x['event']=='read':ri+=1;assert x['read_index']==ri
            if x['event']=='aoi64844a':
                assert active is None and slot==1 and x['budget']==100
                assert b[0x1bc] in range(1,6);active=x
            elif x['event']=='aoi_return':
                assert active is not None and slot==1
                assert (x['packet_hex'],x['length'],st)==(active['packet_hex'],active['length'],active['state']);active=None
            elif x['event']=='direct130b20':
                p=bytes.fromhex(x['packet_hex']);assert len(p)==x['length']
                if p[0]==0x88:assert slot==7 and x['length']==13 and active is None
                else:
                    assert p[0]==0x34 and len(p) in [13,17,21,25,29]
                    assert int.from_bytes(p[1:5],'little')==len(p)-1
                    if active is not None:
                        assert slot==1 and x['same_aoi_backing'] is True
                        assert (x['packet_hex'],x['length'],st)==(active['packet_hex'],active['length'],active['state'])
                    else:assert slot!=1 and 'same_aoi_backing' not in x
        if active is not None:assert s['error'] is not None
        if s['return']=='Completed':assert bytes.fromhex(s['after']['checkers'][s['checker']])[0x1bc]==0
        if s['error'] and any(x['event']=='aoi64844a' for x in s['events']):
            b=bytes.fromhex(s['after']['checkers'][s['checker']]);assert int.from_bytes(b[0xa0:0xa4],'little')==1 and b[0x1bc]>0
    assert e['after']==e['steps'][-1]['after']

def main():
    ap=argparse.ArgumentParser();ap.add_argument('--root',type=pathlib.Path,default=None);ap.add_argument('--portable',action='store_true');ap.add_argument('--integrity-only',action='store_true');ap.add_argument('--fixtures-only',action='store_true');ap.add_argument('--actual-source');ap.add_argument('--actual-instrumentation');a=ap.parse_args()
    freeze=json.loads((H/'FREEZE.json').read_text());assert freeze['status']=='FROZEN_SOURCE_FIRST_PRE_ACTUAL'
    for r in freeze['files']:check(H,r)
    source=json.loads((H/'SOURCE_IDENTITY.json').read_text())
    portable=a.portable or a.root is None
    root=(H/'source-root') if portable else a.root
    dependencies=json.loads((H/'PORTABLE_SOURCES.json').read_text())['files'] if portable else source['dependencies']
    if not a.fixtures_only:
        for r in dependencies:check(root,r)
    result={'integrity':'PASS','dependency_scope':'portable_source_models' if portable else 'full_static_and_api_evidence','regeneration':'NOT_RUN','new_actual_read':False}
    if not a.integrity_only and not a.fixtures_only:
        os.environ['GS_SOURCE_ROOT']=str(root)
        from integration_spec import run
        n=0
        for group in ('source','instrumentation'):
            for c,e in zip(rows(H/f'{group}.inputs.jsonl.gz'),rows(H/f'{group}.expected.jsonl.gz'),strict=True):
                invariants(c,e);d=diff(e,run(c));assert d is None,f'{c["id"]}: {d}';n+=1
        result.update(regeneration='PASS',cases=n)
    for group,p in [('source',a.actual_source),('instrumentation',a.actual_instrumentation)]:
        if p:result[group+'_actual_rows']=compare(H/f'{group}.expected.jsonl.gz',p);result['new_actual_read']=True
    print(json.dumps(result,indent=2))
if __name__=='__main__':main()
