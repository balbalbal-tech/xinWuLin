#!/usr/bin/env python3
"""Freeze only after the bounded current/before checks have completed."""
import hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/async-resource-release';E=DOC/'evidence'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
 current=(E/'current-tests.txt').read_text(); expected='PASS 8 scenarios / 203 assertions / 21 actual own-loopback candidates'
 assert current.count(expected)==2 and current.count('0 Warning(s)')==2 and current.count('0 Error(s)')==2
 regression=json.loads((E/'regression-results.json').read_text()); assert len(regression)==12 and all(x['exitCode']==0 for x in regression)
 for f in ['before-regressions.txt','current-regressions.txt']:
  s=(E/f).read_text();assert s.count('0 Warning(s)')==6 and s.count('0 Error(s)')==6
 mutants=json.loads((E/'compiled-mutations.json').read_text());assert len(mutants['results'])==11 and all(x['compiled'] and x['nonzeroExit'] and x['exitCode']!=0 for x in mutants['results'])
 assert 'Ran 4 tests' in (E/'static-tests.txt').read_text() and '\nOK\n' in (E/'static-tests.txt').read_text()
 overlay=json.loads((DOC/'production-overlay.json').read_text())
 for r in overlay['files']:assert sha(ROOT/r['path'])==r['afterSha256']
 summary={'baselineCommit':'e802c991286db13c88443f6b392effce1bd0e1e5','newSuite':{'configurations':['Debug','Release'],'scenariosEach':8,'assertionsEach':203,'actualOwnLoopbackCandidatesEach':21},'historicalRuns':regression,'staticGroups':4,'sourceEvidenceNegativeCases':29,'successfulBaselineBuilds':14,'warnings':0,'errors':0,'compiledMutations':{'compiled':11,'nonzeroExits':11,'criterion':mutants['criterion']},'workerCleanServerBuild':False,'sharedProductionFiles':2,'newProductionFiles':2,'sharedTestsChanged':0,'originalExecuted':False,'limits':['Internal initial source reference1 to0 only; no AddRef or installed ownership handoff','No production formal accept, epoll ADD, event dispatch or callback execution','Initial historical snapshot lacked its pinned JSON fixture; recorded failure preceded behavior assertions and all final runs passed after restoring that exact fixture','Rare native close errors, fd0 and abandoned-owner finalization are not runtime observations']}
 (E/'validation-summary.json').write_text(json.dumps(summary,indent=2)+'\n')
 excluded={'runtime','__pycache__','.git'}
 files={p.relative_to(ROOT).as_posix() for p in ROOT.rglob('*') if p.is_file() and not any(x in p.relative_to(ROOT).parts for x in excluded)}
 whitelist='docs/gs-foundation/async-resource-release/whitelist.json';manifest='docs/gs-foundation/async-resource-release/PAYLOAD.sha256';files.update([whitelist,manifest])
 (ROOT/whitelist).write_text(json.dumps({'baselineCommit':summary['baselineCommit'],'files':sorted(files),'productionOverlay':'docs/gs-foundation/async-resource-release/production-overlay.json'},indent=2)+'\n')
 (ROOT/manifest).write_text(''.join(sha(ROOT/p)+'  '+p+'\n' for p in sorted(files-{manifest})))
 print(json.dumps({'files':len(files),'manifestSha256':sha(ROOT/manifest)},sort_keys=True))
if __name__=='__main__':main()
