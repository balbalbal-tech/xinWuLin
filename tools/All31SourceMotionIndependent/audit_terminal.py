import json,sys,hashlib
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1];QA=ROOT/'new-world-all31-source-motion-runtime-qa-20261026';sys.path.insert(0,str(QA))
import replay_all31_motion_poses as numeric
import verify_all31_motion_facing as facing
import verify_all31_motion_lifecycle as lifecycle
import replay_all31_wire as wire

def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
 run=QA/'runs'/sys.argv[1];out=Path(__file__).parent;process=json.loads((run/'process-result.json').read_text());assert process['status'].startswith('PASS') and process['allOwnedProcessesStopped'] and process['frozenInputsUnchanged'];assert not process['oldSavesAccessed'] and not process['productBytesModified']
 assert len(process['hostRestarts'])==1;r=process['hostRestarts'][0];assert r['previousPid']!=r['newPid'] and r['samePrivateSaveDirectory'] and r['previousProcessExitedBeforeRestart']
 report=json.loads((run/'fresh/pointer-result.json').read_text());rows=[json.loads(x) for x in (run/'fresh/wire.jsonl').read_text().splitlines()];reopened=[json.loads(x) for x in (run/'reopened/wire.jsonl').read_text().splitlines()]
 results={'numeric':numeric.verify(report,rows),'facing':facing.verify(report,rows),'lifecycle':lifecycle.verify(report,rows),'reopened':wire.replay(reopened,reopened=True,workspace=ROOT,stage='full')};results['restartComparison']=wire.compare_reopen(results['numeric']['authority'],results['reopened'])
 timings=report['motionCooldownNegativeTiming'];assert len(timings)==1;t=timings[0];a=t['acceptedRequest'];b=t['negativeRequest'];negative=next(x for x in rows if x['opcode']==63030 and x['payload']['requestSequence']==b['payload']['requestSequence']);assert 0<(b['seconds']-a['seconds'])*1000<750 and negative['payload']['code']=='Rejected:cooldown' and negative['payload']['requestSequence']==b['payload']['requestSequence'];results['cooldownNegative']={'milliseconds':(b['seconds']-a['seconds'])*1000,'actualResult':negative}
 frozen=json.loads((QA/'runtime-pins.json').read_text())['frozenFiles']
 for path,digest in frozen.items():assert sha(ROOT/path)==digest,path
 inputs=[run/'process-result.json',QA/'runtime-pins.json',QA/'motion-oracle-pins.json']+[run/phase/name for phase in ['fresh','reopened'] for name in ['pointer-result.json','wire.jsonl']]
 results.update(status='PASS',run=sys.argv[1],frozenFilesRehashed=len(frozen),inputPins={str(p.relative_to(ROOT)):sha(p) for p in inputs},limits='Independent offline replay of actual root-run evidence, source numeric not GPU pixels. Full31 travel through NEW guides; source original portal tested separately. No manual-level/schema5 evidence in this source-motion mode.')
 (out/'results.json').write_text(json.dumps(results,indent=2)+'\n');print('PASS',results['numeric']['actualPoseSamples'],results['numeric']['numericTrackChecks'],len(frozen))
if __name__=='__main__':main()
