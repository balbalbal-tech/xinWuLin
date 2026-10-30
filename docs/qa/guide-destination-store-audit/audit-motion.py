from pathlib import Path
import json
B=Path('recovery-2350/client/main-guide1206-goal-run3');O=Path('recovery-2350/store/guide-destination-owner-audit');d=json.loads((B/'main-result.json').read_text());assert d['passed'];events=d['events'];by=lambda kind:[e for e in events if e['kind']==kind]
motion=by('guide-goal-intent-motion');assert len(motion)==4
for e,gid,cmd,rev in zip(motion[:3],(1,2,3),(1,3,5),(220,222,224)):
 v=e['value'];assert v['GoalId']==gid and v['GoalPending'] and v['GoalEnd']=='None' and v['motionCommand']==cmd and v['motionWorldRevision']==rev and v['plannedStart']['Revision']==rev-1 and v['Position']['MapEpoch']==11 and v['motionPhase']=='Active'
end=motion[-1]['value'];assert end['GoalId'] is None and not end['GoalPending'] and end['GoalEnd']=='Arrived' and end['motionCommand']==5 and end['motionWorldRevision']==224 and end['motionPhase']=='Arrived';assert end['Position']['X']==end['sourceTarget']['X'] and end['Position']['Z']==end['sourceTarget']['Z']
replace=by('guide-goal-user-replacement-press');assert len(replace)==2
for e,rev in zip(replace,(220,222)):
 v=e['value'];assert v['atPress']==v['Position'] and v['commandRevision']==rev and not v['GoalPending'] and v['GoalEnd']=='Cancelled'
assert replace[-1]['value']['pendingAtPress'] and replace[-1]['value']['priorId']==2
ready=by('guide1206-ready-no-reward')[0];submit=by('guide1206-original-submit920')[0];repeat=by('guide1206-repeat-inspect-no-reward')[0]
assert ready['at']<submit['at']<repeat['at'];assert ready['value']['RootExperience']==ready['value']['GenericExperience']==270
assert submit['value']==repeat['value'] and submit['value']['RootExperience']==submit['value']['GenericExperience']==920 and submit['value']['Phase']=='Completed'
assert len(by('guide1206-pointer-no-move'))==2
result={'passed':True,'run':str(B),'goals':[{'intent':1,'motionCommand':1,'worldRevision':220},{'intent':2,'motionCommand':3,'worldRevision':222},{'intent':3,'motionCommand':5,'worldRevision':224}],'groundReplacementRevisions':[220,222],'sameInputFrameRetiresSecondGoal':True,'finalExactArrivedAt':motion[-1]['at'],'explicitNpcReady270At':ready['at'],'explicitNpcSubmit920At':submit['at'],'repeatInspectSameReceipt920At':repeat['at'],'scope':'Observed original goal IDs/commands 1,3,5; no old goal restart before exact cmd5 Arrived. Root audit separately validates one source visit and one650 receipt. No claim of raw packet capture or synthetic client Ready.'}
(O/'MOTION_AUDIT.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result))
