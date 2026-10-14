#!/usr/bin/env python3
"""Strict standalone/composition comparator. Never imported by actual executable."""
import json,pathlib,sys
def unique(root,label):
    assert isinstance(root,dict) and set(root)=={'schema','cases'}, label+' root shape'
    rows=root['cases'];assert isinstance(rows,list) and rows,label+' empty or non-list cases'
    ids=[r['id'] for r in rows];assert len(ids)==len(set(ids)),label+' duplicate ids'
    return {r['id']:r for r in rows}
def diff(a,b,path='$'):
    if type(a)!=type(b):return f'{path}: types {type(a).__name__} != {type(b).__name__}'
    if isinstance(a,dict):
        if set(a)!=set(b):return f'{path}: keys {sorted(a)} != {sorted(b)}'
        for k in a:
            d=diff(a[k],b[k],path+'.'+k)
            if d:return d
    elif isinstance(a,list):
        if len(a)!=len(b):return f'{path}: lengths {len(a)} != {len(b)}'
        for i,(x,y) in enumerate(zip(a,b)):
            d=diff(x,y,f'{path}[{i}]')
            if d:return d
    elif a!=b:return f'{path}: values {a!r} != {b!r}'
    return None
def compare(expected,actual):
    e=unique(expected,'expected');a=unique(actual,'actual')
    assert expected['schema']==actual['schema'],'schema mismatch'
    assert e.keys()==a.keys(),'missing/extra case IDs'
    for k in e:
        mismatch=diff(e[k],a[k],k)
        assert mismatch is None,mismatch
    return {'status':'PASS','cases':len(e),'schema':expected['schema']}
if __name__=='__main__':
    try:
        assert len(sys.argv)==3,'usage compare.py EXPECTED.json ACTUAL.json'
        result=compare(json.loads(pathlib.Path(sys.argv[1]).read_text()),json.loads(pathlib.Path(sys.argv[2]).read_text()))
        print(json.dumps(result))
    except Exception as ex:
        print(json.dumps({'status':'FAIL','error':str(ex)}));sys.exit(1)
