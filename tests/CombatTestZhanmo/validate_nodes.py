import hashlib,json,math
from pathlib import Path

def _pairs(rows):
    out={}
    for key,value in rows:
        if key in out: raise ValueError('duplicate_key')
        out[key]=value
    return out
def _bad(value): raise ValueError('nonfinite_constant')
def strict(raw):
    if not isinstance(raw,bytes) or not 1<=len(raw)<=8*1024*1024: raise ValueError('byte_bound')
    return json.loads(raw.decode('utf-8','strict'),object_pairs_hook=_pairs,parse_constant=_bad)
def _n(x): return type(x) in (int,float) and math.isfinite(x)
def _v(x,n): return isinstance(x,list) and len(x)==n and all(_n(v) for v in x)
def validate(raw,contract):
    r=strict(raw)
    if r.get('schema')!='zhanmo-source-nodes-v1' or r.get('passed') is not True or r.get('error') is not None: raise ValueError('failed_result')
    if type(r.get('checks')) is not int or r['checks']!=85 or r.get('assertions')!=contract['orderedLabels']: raise ValueError('ordered_checks')
    for k,v in contract['scope'].items():
        if type(r.get(k)) is not bool or r[k] is not v: raise ValueError('scope:'+k)
    observations=r.get('observations')
    if not isinstance(observations,list) or not 85<=len(observations)<=256: raise ValueError('observations')
    if any(type(row.get('frame')) is not int or row['frame']<0 for row in observations): raise ValueError('frame_type')
    if [row['frame'] for row in observations]!=sorted(row['frame'] for row in observations): raise ValueError('frame_order')
    for prefix,body,clip in [('male',1011,'act_j2_m1'),('female',10212,'act_j2_w1')]:
        def phase(name):
            rows=[x['data'] for x in observations if x.get('phase')==prefix+'_'+name]
            if len(rows)!=1 or not isinstance(rows[0],dict): raise ValueError('missing_phase:'+prefix+'_'+name)
            return rows[0]
        s=phase('started');e=phase('early');c=phase('cast_point');t=phase('tail');x=phase('exit')
        if s.get('body')!=body or s.get('model')!=f'res://assets/characters/player_unity_{body}.gltf' or s.get('clip')!=clip or s.get('tracks')!=123 or s.get('vertices')!=90 or s.get('indices')!=348: raise ValueError('original_body_geometry')
        if s.get('soundCount')!=1 or s.get('soundPlaying') is not True or s.get('streamType')!='AudioStreamOggVorbis' or not _n(s.get('streamLength')) or not 0<s['streamLength']<60: raise ValueError('original_sound')
        if not _n(e.get('age')) or not .20<=e['age']<.666 or e.get('callbacks')!=0 or not _v(e.get('first'),4) or not _v(e.get('middle'),4) or e['first']==e['middle'] or not _v(e.get('startWorld'),3) or not _v(e.get('endWorld'),3): raise ValueError('early_natural_pose')
        if not _n(c.get('castAge')) or not .666<=c['castAge']<1.2 or c.get('callbacks')!=1 or c.get('CastDue') is not True: raise ValueError('cast_time')
        if not _n(t.get('animationEnd')) or not 1<=t['animationEnd']<=1.000001 or not _n(t.get('trailAge')) or not 1<=t['trailAge']<2 or t.get('animationFinished') is not True or t.get('trailFinished') is not True or t.get('activeNodes')!=0 or t.get('callbacks')!=1 or t.get('retirements')!=0 or t.get('clip')!='idle': raise ValueError('source_tail')
        if x.get('Active') is not False or x.get('SoundPlaying') is not False or x.get('ActiveNodeCount')!=0 or x.get('callbacks')!=1 or x.get('retirements')!=1: raise ValueError('exit_retirement')
    native=[x.get('data') for x in observations if x.get('phase')=='trail_native_complete']
    if len(native)!=1 or native[0]!={'checks':9,'actualActor':True,'controlledPoseDeltas':True}: raise ValueError('actual_trail_lifecycle')
    assertion_rows=[x.get('data') for x in observations if x.get('phase')=='before_assertion']
    if [x.get('label') for x in assertion_rows]!=contract['orderedLabels'] or any(x.get('value') is not True for x in assertion_rows): raise ValueError('raw_assertions')
    return {'passed':True,'checks':85,'actualWire':False,'actualPixels':False,'actualAudibility':False,'resultSha256':hashlib.sha256(raw).hexdigest()}

if __name__=='__main__':
    import argparse
    p=argparse.ArgumentParser();p.add_argument('result');p.add_argument('contract');a=p.parse_args()
    with open(a.result,'rb') as f:raw=f.read(8*1024*1024+1)
    with open(a.contract,'rb') as f:contract=strict(f.read(8*1024*1024+1))
    print(json.dumps(validate(raw,contract),sort_keys=True))
