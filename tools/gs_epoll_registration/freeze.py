#!/usr/bin/env python3
import hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/epoll-registration';E=DOC/'evidence'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
 current=(E/'current-tests.txt').read_text();expected='PASS 8 scenarios / 310 assertions / 42 actual own-loopback candidates'
 assert current.count(expected)==2 and current.count('0 Warning(s)')==2 and current.count('0 Error(s)')==2
 regression=json.loads((E/'regression-results.json').read_text());assert len(regression)==24 and all(x['exitCode']==0 for x in regression)
 for f in ['before-regressions.txt','current-regressions.txt']:
  s=(E/f).read_text();assert s.count('0 Warning(s)')==8 and s.count('0 Error(s)')==8
 mutants=json.loads((E/'compiled-mutations.json').read_text());assert len(mutants['results'])==14 and all(x['compiled'] and x['nonzeroExit'] and x['exitCode']!=0 for x in mutants['results'])
 assert 'Ran 5 tests' in (E/'static-tests.txt').read_text() and '\nOK\n' in (E/'static-tests.txt').read_text()
 overlay=json.loads((DOC/'production-overlay.json').read_text())
 for r in overlay['files']:assert sha(ROOT/r['path'])==r['afterSha256']
 summary={'baselineCommit':'85582277781e5ed754638bcd5ddcc0b05816bb4e','newSuite':{'configurations':['Debug','Release'],'scenariosEach':8,'assertionsEach':310,'actualOwnLoopbackCandidatesEach':42},'historicalRuns':regression,'staticGroups':5,'sourceEvidenceNegativeCases':27,'successfulBaselineBuilds':18,'warnings':0,'errors':0,'compiledMutations':{'compiled':14,'nonzeroExits':14,'criterion':mutants['criterion']},'workerCleanServerBuild':False,'sharedProductionFiles':5,'newProductionFiles':2,'sharedTestsChanged':0,'originalExecuted':False,'limits':['Internal unpublished registration only; no complete formal accept or owning installed result','No production epoll_wait, event dispatch, callable transforms or Ready API','The independent Init core is not registration-gated; future formal composition must enforce the same actual body','Native close errors, fd0 acquisition, real identity exhaustion and abandoned-owner finalization were not runtime-observed','Counter boundary uses only a labelled arithmetic model; the real process sequence is never reset']}
 (E/'validation-summary.json').write_text(json.dumps(summary,indent=2)+'\n')
 files={p.relative_to(ROOT).as_posix() for p in ROOT.rglob('*') if p.is_file() and not any(x in p.relative_to(ROOT).parts for x in ['runtime','__pycache__','.git'])}
 whitelist='docs/gs-foundation/epoll-registration/whitelist.json';manifest='docs/gs-foundation/epoll-registration/PAYLOAD.sha256';files.update([whitelist,manifest])
 (ROOT/whitelist).write_text(json.dumps({'baselineCommit':summary['baselineCommit'],'files':sorted(files),'productionOverlay':'docs/gs-foundation/epoll-registration/production-overlay.json'},indent=2)+'\n')
 (ROOT/manifest).write_text(''.join(sha(ROOT/p)+'  '+p+'\n' for p in sorted(files-{manifest})))
 print(json.dumps({'files':len(files),'manifestSha256':sha(ROOT/manifest)},sort_keys=True))
if __name__=='__main__':main()
