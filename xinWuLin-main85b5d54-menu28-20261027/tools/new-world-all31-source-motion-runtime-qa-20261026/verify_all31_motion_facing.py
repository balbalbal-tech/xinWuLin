"""Actual Facing-node convergence from independently inverted parent transform."""
import math
from source_pose_math import need,finite
from replay_all31_motion_poses import correlate

def dot(a,b):return sum(x*y for x,y in zip(a,b))
def cross(a,b):return [a[1]*b[2]-a[2]*b[1],a[2]*b[0]-a[0]*b[2],a[0]*b[1]-a[1]*b[0]]
def angle(x):return (x+math.pi)%(2*math.pi)-math.pi

def verify(report,wire_rows):
 commits,ordered,complete,_=correlate(list(wire_rows));need(len(ordered)==13,'thirteen_committed_facing');observations=report.get('motionFacingObservations',[]);need(len(observations)==13,'thirteen_actual_facing_observations');seen=set();out=[]
 for o in observations:
  key=(o['session'],o['request']);need(key in commits and key not in seen,'facing_unique_committed_request');seen.add(key);c=commits[key];r=c['result'];req=c['request'];need(o['entity']==req['entityId'],'facing_target_source');need(o['cancelledLateReceipt']==(key==ordered[9]),'facing_cancelled_tenth_only')
  full=complete[(key[0],r['mapId'],r['mapEpoch'],r['combatInstanceId'],r['combatRevision'])];need(o['beforeWireSeq']<c['seq'] and o['afterWireSeq']>=max(c['seq'],full[0]),'facing_actual_before_after_receipt')
  basis=o['parentBasis'];need(isinstance(basis,list) and len(basis)==3 and all(finite(v,3) for v in basis),'parent_basis');need(all(finite(o[k],3) for k in ('parentOrigin','targetGlobal','targetLocal','heroLocal','facingBefore','facingAfter')),'actual_facing_vectors')
  a,b,c=basis;det=dot(a,cross(b,c));need(abs(det)>1e-9,'invertible_actual_parent_basis');v=[x-y for x,y in zip(o['targetGlobal'],o['parentOrigin'])];local=[dot(v,cross(b,c))/det,dot(v,cross(c,a))/det,dot(v,cross(a,b))/det]
  need(max(abs(x-y) for x,y in zip(local,o['targetLocal']))<=2e-4,'actual_to_local_inverse')
  d=[x-y for x,y in zip(local,o['heroLocal'])];need(dot(d,d)>.001,'FacePoint_nonzero_displacement');desired=math.atan2(-d[0],-d[2]);need(type(o['desiredHeading']) in (int,float) and math.isfinite(o['desiredHeading']) and abs(angle(desired-o['desiredHeading']))<=2e-5,'independent_heading_atan2')
  before=abs(angle(o['facingBefore'][1]-desired));after=abs(angle(o['facingAfter'][1]-desired));need(o['actualFacingNodePath'].endswith('/SourceProjectionPose/Facing'),'actual_facing_node_path')
  need(abs(before-o['beforeAngularError'])<=2e-5 and abs(after-o['afterAngularError'])<=2e-5,'angular_error_not_metadata_only')
  if not o['cancelledLateReceipt']:need(after<=before+1e-5 and (before<.02 or after<before-.0001),'actual_heading_must_converge')
  out.append({'request':key[1],'entity':o['entity'],'beforeError':before,'afterError':after,'cancelled':o['cancelledLateReceipt']})
 need(seen==set(ordered),'complete_facing_coverage');return {'passed':True,'actualNodeObservations':13,'normalConvergence':12,'cancelledReceiptNoNewHeadingRequired':1,'observations':out,'basisConvention':'columns','rootPositionAuditSeparate':True}
