"""Static source-derived unsafe-index witness and independent post-fix interval proof.
This is a Python arithmetic model, not executing/emulating Unity or original GS.
"""
from pathlib import Path
import json,hashlib
P=Path(__file__).parent;C=Path('/tmp/jianxia-mobile-movement-codec-candidate-20261014');MAX=(1<<32)-1
p=C/'artifacts/debug-decoded.json.arithmetic.json';probe=json.loads(p.read_text());assert probe['type1']=='System.UInt32' and probe['value1']==0 and probe['type2']=='System.Int64' and probe['value2']==1<<32 and probe['uncheckedValue']==0 and probe['checkedThrowsOverflow']
assert p.read_bytes()==(C/'artifacts/release-decoded.json.arithmetic.json').read_bytes()
# SmoothMoveComponent lines168,171,178,188. First/current=max, one point.
start=current=MAX;count=1;idx=(current-start)&MAX;last=((1+current)&MAX)>=count+start
assert idx==0 and not last
# netPos equals the point: magnitude==0 means line178 does not early-return.
next_idx=(current-start+1)&MAX;assert next_idx==1 and next_idx>=count
witness={'firstIndex':start,'currentIndex':current,'pointCount':count,'netPositionEqualsCurrentPoint':True,'firstArrayIndex':idx,'literalOnePlusIndex':0,'rightSideCountPlusStart':count+start,'lastPointBranchTaken':last,'nextArrayIndex':next_idx,'outOfRange':True}
def safe(first,n):return 0<n<=0x7fffffff and first+n<=MAX
def contains(first,n,i):return safe(first,n) and i>=first and i-first<n
cases=[]
for first in [0,1,MAX-4096,MAX-2,MAX-1,MAX]:
 for count in [0,1,2,4096,0x7fffffff,0x80000000,MAX]:
  for index in sorted({0,first,MAX,min(MAX,first+1),min(MAX,first+count)}):
   accepted=contains(first,count,index)
   if accepted:
    assert index<MAX and 0<=index-first<count<=0x7fffffff
    assert 1+index<=MAX
    if not (1+index>=count+first):assert index-first+1<count
   cases.append({'first':first,'count':count,'index':index,'accepted':accepted})
code=(C/'shared/MobileMovementProtocol/MovementDeliveryGuard.cs').read_text()
for token in ['PointCount > 0','PointCount <= int.MaxValue','(ulong)FirstIndex + PointCount <= uint.MaxValue','!SafeStart(m.Path)','!SafeStart(unitStart.Path)','invalid-object-kind']:assert token in code
result={'pass':True,'originalSourceWitness':witness,'sourceAnchor':'SmoothMoveComponent.cs168/171/178/188; PathMoveComponent.cs398-418','actualManagedArithmeticReceiptSha256':hashlib.sha256(p.read_bytes()).hexdigest(),'newGuardBoundaryCases':len(cases),'intervalInvariant':'Every accepted index is below uint.MaxValue and both current/possible-next local array indices fit the claimed installed window.','guardSha256':hashlib.sha256(code.encode()).hexdigest(),'scope':'NEW conservative caller safety; wire uint remains unchanged; no original runtime execution'}
(P/'GUARD_BOUNDARY_REVIEW.json').write_text(json.dumps(result,indent=2)+'\n');(P/'GUARD_BOUNDARY_CASES.json').write_text(json.dumps(cases,indent=2)+'\n');print(json.dumps(result))
