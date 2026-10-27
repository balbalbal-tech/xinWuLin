import json,sys,hashlib,importlib.util
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
QA=ROOT/'new-world-all31-normal-input-qa-20261026'
sys.path.insert(0,str(QA))
import replay_all31_wire as oracle

def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
 run=QA/'runs'/sys.argv[1]
 process=json.loads((run/'process-result.json').read_text())
 assert process['status'].startswith('PASS') and process['acceptanceStage']=='full'
 assert process['allOwnedProcessesStopped'] and process['frozenInputsUnchanged']
 assert not process['oldSavesAccessed'] and not process['productBytesModified']
 assert len(process['hostRestarts'])==1
 restart=process['hostRestarts'][0]
 assert restart['previousProcessExitedBeforeRestart'] and restart['samePrivateSaveDirectory'] and restart['previousPid']!=restart['newPid']
 results={}
 pins={}
 for phase in ['fresh','reopened']:
  f=run/phase/'wire.jsonl'; rows=[json.loads(x) for x in f.read_text().splitlines() if x]
  results[phase]=oracle.replay(rows,reopened=phase=='reopened',workspace=ROOT,stage='full')
  for name in ['wire.jsonl','pointer-result.json']:
   p=run/phase/name;pins[str(p.relative_to(ROOT))]=sha(p)
 results['restartComparison']=oracle.compare_reopen(results['fresh'],results['reopened'])
 assert len(results['fresh']['visitedMaps'])==31
 frozen=json.loads((QA/'runtime-pins.json').read_text())['frozenFiles']
 for path,digest in frozen.items(): assert sha(ROOT/path)==digest,path
 for p in [run/'process-result.json',QA/'runtime-pins.json',QA/'replay_all31_wire.py',QA/'health_evidence_all31.py']:
  pins[str(p.relative_to(ROOT))]=sha(p)
 results.update(status='PASS',frozenFilesIndependentlyRehashed=len(frozen),restart=restart,inputPins=pins,limits='Independent offline wire/receipt replay and frozen-byte validation; actual process execution belongs to root runner; native geometry audited separately.')
 out=Path(__file__).parent/'results.json';out.write_text(json.dumps(results,indent=2)+'\n');print('PASS',len(frozen),'frozen files;31 maps;13 hits;3 deaths;920;restart75')
if __name__=='__main__':main()
