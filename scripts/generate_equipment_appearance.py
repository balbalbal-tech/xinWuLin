#!/usr/bin/env python3
"""Validate runtime equipment presentation definitions, never inventory admission."""
import argparse, hashlib, json, pathlib, re
BEGIN='    // BEGIN GENERATED EQUIPMENT APPEARANCE'
END='    // END GENERATED EQUIPMENT APPEARANCE'
DATA='client/Business/Data/EquipmentAppearance.v1.json'
OUTPUT='client/Business/CombatTestEquipmentAppearance.cs'
FLAGS=('requiresFemaleBody','combatTestLookup','displayTestSuffix','newDisplayLabel')
FIELDS={'symbol','genre','detail','particular','name','unityItem','model','handType','resource',*FLAGS}
RESERVED={'Definition','Definitions','ByUnity','ByGs','Find','FindByUnity','Registered','RequiresFemaleBody','TestSuffix','NewDisplayLabel','DisplayName','Description','DefinitionSha256','WeaponSourceSha256'}
def reject(reason): raise ValueError('equipment_'+reason)
def no_duplicates(pairs):
    result={}
    for k,v in pairs:
        if k in result: reject('duplicate_json_key')
        result[k]=v
    return result

def load_definitions(raw):
    data=json.loads(raw,object_pairs_hook=no_duplicates)
    if not isinstance(data,dict) or set(data)!={'schemaVersion','source','weapons'} or type(data['schemaVersion']) is not int or data['schemaVersion']!=1: reject('schema')
    s=data['source']
    if not isinstance(s,dict) or set(s)!={'baselineCommit','weaponSourceSha256','attribution'}: reject('source_fields')
    if not isinstance(s['weaponSourceSha256'],str) or not re.fullmatch('[0-9a-f]{64}',s['weaponSourceSha256']): reject('source_sha')
    if not isinstance(s['baselineCommit'],str) or not re.fullmatch('[0-9a-f]{40}',s['baselineCommit']) or not isinstance(s['attribution'],str) or not s['attribution'].strip(): reject('source_provenance')
    rows=data['weapons']
    if not isinstance(rows,list) or not 1<=len(rows)<=4096: reject('rows')
    symbols=set();unity=set();gs=set()
    for r in rows:
        if not isinstance(r,dict) or set(r)!=FIELDS: reject('fields')
        if not isinstance(r['symbol'],str) or not re.fullmatch('[A-Z][A-Za-z0-9]*',r['symbol']) or r['symbol'] in RESERVED: reject('symbol')
        for k in ('genre','detail','particular','unityItem','model','handType'):
            if type(r[k]) is not int or not 0<=r[k]<=2147483647: reject('integer_'+k)
        if r['genre']!=0 or r['detail']>14 or r['particular']==0 or r['unityItem']==0: reject('identity')
        if not isinstance(r['name'],str) or not r['name'] or any(ord(c)<32 for c in r['name']): reject('name')
        if any(type(r[k]) is not bool for k in FLAGS): reject('flags')
        if not isinstance(r['resource'],str): reject('resource')
        if r['handType']==0:
            if r['model']!=0 or r['resource']!='': reject('no_model_contract')
        elif r['handType'] not in (1,2,3) or r['model']==0 or not re.fullmatch('wea_[a-z0-9_]+',r['resource']): reject('model_contract')
        key=(r['genre'],r['detail'],r['particular'])
        if r['symbol'] in symbols or r['unityItem'] in unity or key in gs: reject('duplicate_identity')
        symbols.add(r['symbol']);unity.add(r['unityItem']);gs.add(key)
    return data

def update(root,check=False):
    data=load_definitions((root/DATA).read_bytes())
    source=(root/OUTPUT).read_text(encoding='utf-8')
    required=set(re.findall(r'Required\("([A-Z][A-Za-z0-9]*)"\)',source))
    if not required or not required.issubset({r['symbol'] for r in data['weapons']}):reject('legacy_symbols_missing')
    if 'GetManifestResourceStream(ResourceName)' not in source:reject('runtime_loader_missing')
    print('Equipment appearance JSON validated; runtime loader consumes it. No C# generated.')
if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--root',type=pathlib.Path,default=pathlib.Path(__file__).resolve().parents[1]);p.add_argument('--check',action='store_true');a=p.parse_args();update(a.root,a.check)
