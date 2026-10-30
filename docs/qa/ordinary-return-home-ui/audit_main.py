"""Read-only actual Main return-presentation audit; no engine or state injection.
Require both authoritative and displayed source-space inward progress. A run clip
from queued outbound chase alone is not return evidence. This is not a replacement
for Host/native geometry or Store same-root audits.
"""
import argparse, hashlib, json, math
from pathlib import Path

def audit(path):
    raw=path.read_bytes(); data=json.loads(raw)
    assert data['passed'], 'actual Main did not pass'
    samples=[e for e in data['events'] if e['kind']=='return-actual-presentation-sample']
    assert len(samples)>2, 'missing actual presentation samples'
    qualifying=[]; previous=None; identities=set()
    for event in samples:
        s=event['value']; pose=s['pose']; hp=s['hp']; display=s.get('display'); actor=s['actor']
        identities.add((pose['EntityId'],pose['Generation'],pose['LifeId'],s['actorId']))
        assert pose['EntityId']==hp['EntityId'] and pose['Generation']==hp['Generation'] and pose['LifeId']==hp['LifeId'], 'mixed health/pose life'
        assert hp['Hp']>0 and not actor['Dead'], 'dead target cannot evidence living return'
        if display:
            home=s['sourceHome']; pos=display['Position']
            distance=math.hypot(pos['X']-home['X'],pos['Z']-home['Z'])
            # Independently recompute planar source-to-render mapping and yaw,
            # rather than trusting the probe's boolean flags. Ground-derived Y
            # is intentionally not treated as authoritative network Y.
            planar_aligned=math.hypot(actor['X']-pos['X'],actor['Z']+pos['Z'])<.0001
            facing_aligned=abs(math.remainder(actor['SourceHeadingDegrees']-display['Heading'],360))<.001 and abs(math.remainder(actor['facingYaw']+display['Heading']*math.pi/180,2*math.pi))<.0001
            assert not s['aligned'] or planar_aligned, 'claimed alignment disagrees with actual rendered X/-Z'
            assert not s['heading'] or facing_aligned, 'claimed heading disagrees with actual yaw'

            if previous and s['outside'] and s['inward'] and display['Moving'] and actor['clip']=='run' and s['aligned'] and s['heading']:
                old,old_distance=previous
                # Both latest admitted endpoint AND actually displayed point move
                # inward after leaving leash; merely replaying old chase fails.
                if distance<old_distance-1e-5 and s['distance']<old['value']['distance']-1e-5:
                    qualifying.append({'at':event['at'],'previousAt':old['at'],'poseRevision':s['poseRevision'],'displayHomeBefore':old_distance,'displayHomeAfter':distance,'authoritativeHomeAfter':s['distance']})
            previous=(event,distance)
    assert len(identities)==1, 'actor/life replacement observed, separate lifecycle case required'
    assert qualifying, 'no inward actual replay evidence distinct from outbound chase'
    last=samples[-1]['value']; view=last.get('display')
    assert view and not view['Moving'] and view['Pending']==0 and not view['WaitingBaseline'], 'final replay not drained'
    assert last['actor']['clip']=='idle' and last['actor']['Visible'], 'no final visible source idle'
    assert last['requests']==0, 'zero-Attack branch issued Attack'
    events={e['kind']:e for e in data['events']}
    begin=events['return-observation-start-before-real-escape']['value']; final=events['pilot-terminal']['value']
    assert final['Position']['Revision']>begin['Position']['Revision'], 'real escape ground move not admitted'
    return {'passed':True,'input':str(path),'inputSha256':hashlib.sha256(raw).hexdigest(),'samples':len(samples),'sameActorLife':True,'inwardActualReplayWitnesses':qualifying,'independentPlanarAndYawRecomputed':True,'finalIdleAndDrained':True,'ordinaryGroundRevisionAdvanced':True,'boundary':'Actual read-only presentation mapping only. No claim of GPU pixels, injected lifecycle rejection, native route correctness, or server intent inferred solely from Moving.'}

if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('main_result',type=Path);p.add_argument('--out',type=Path);a=p.parse_args()
    result=audit(a.main_result);text=json.dumps(result,indent=2)+'\n'
    if a.out:a.out.write_text(text)
    else:print(text,end='')
