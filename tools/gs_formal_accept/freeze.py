#!/usr/bin/env python3
"""Freeze source-only delivery after the exact required evidence exists."""
import difflib,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/formal-accept';E=DOC/'evidence'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
 baseline=json.loads((DOC/'baseline.json').read_text());tested=json.loads((E/'new-suite-tested-source.json').read_text())
 for row in tested['files']:assert sha(ROOT/row['path'])==row['sha256'],'tested source changed'
 expected='PASS 12 scenarios / 460 assertions / 136 actual own-loopback clients'
 for config in ['debug','release']:
  assert expected in (E/f'first-{config}-tests.txt').read_text()
  text=(E/f'first-{config}-build.txt').read_text();assert '0 Warning(s)' in text and '0 Error(s)' in text and 'Build succeeded.' in text
 regression=[]
 for profile in ['before','current']:
  rows=json.loads((E/f'{profile}-regression-results.json').read_text());assert len(rows)==16 and all(x['buildExit']==x['runExit']==0 for x in rows);regression+=rows
  text=(E/f'{profile}-regressions.txt').read_text();assert text.count('0 Warning(s)')==12 and text.count('0 Error(s)')==12
 mutants=json.loads((E/'compiled-mutations.json').read_text());assert len(mutants['rows'])==14 and all(x['compiled'] and x['runExit']!=0 for x in mutants['rows'])
 static=json.loads((E/'static-results.json').read_text());assert static['staticGroups']==7 and static['staticNegativeCases']==6
 bases={row['path']:row for row in baseline['dependencies']};overlay=[];patch=[]
 for p in sorted((ROOT/'server/GS').rglob('*')):
  if not p.is_file() or p.suffix not in ['.cs','.csproj']:continue
  rel=p.relative_to(ROOT).as_posix();prior=bases.get(rel)
  if prior and sha(p)==prior['sha256']:continue
  overlay.append({'path':rel,'kind':'shared' if prior else 'new','beforeSha256':prior['sha256'] if prior else None,'afterSha256':sha(p)})
  before=(DOC/'before'/rel).read_text() if prior else ''
  patch.extend(difflib.unified_diff(before.splitlines(keepends=True),p.read_text().splitlines(keepends=True),fromfile='a/'+rel if prior else '/dev/null',tofile='b/'+rel,n=3))
 assert len(overlay)==8 and sum(x['kind']=='shared' for x in overlay)==5
 assert {x['path'] for x in overlay if x['kind']=='shared'}==set(baseline['production_shared_before'])
 (DOC/'production-overlay.json').write_text(json.dumps({'files':overlay,'projectReferenceChanges':[],'compileRemoveChanges':[],'newTestAssembly':'GsFoundation.FormalAccept.Tests'},indent=2)+'\n')
 (E/'production.patch').write_text(''.join(patch))
 summary={'newSuite':{'Debug':{'scenarios':12,'assertions':460,'actualOwnLoopbackClients':136},'Release':{'scenarios':12,'assertions':460,'actualOwnLoopbackClients':136}},'historicalRuns':regression,'successfulBaselineBuilds':26,'finalWarnings':0,'finalErrors':0,'initialBuildFailure':'One test-only nullable dereference, corrected without production change; preserved separately','compiledMutants':{'compiled':14,'nonzeroExits':14,'qualification':mutants['qualification'],'reviewedResult':mutants['reviewedResult']},'static':static,'productionShared':5,'productionNew':3,'oldTestsChanged':0,'dependencies':40,'workerCleanServerBuild':False,'originalExecuted':False,'limits':['Native Init0 not runtime forced; actual resource steps/NEW failures are tested','Rare EINTR/fatal accept and native close errors remain labelled model/static/component evidence','No installed event reader, batch accept, cipher execution, authentication or Ready API','No new finalizer/reaper; lost wrapper before Dispose remains retained outside pending retry','Candidate process baseline fd counts differ between before/current; only each process before/after equality is asserted']}
 (E/'validation-summary.json').write_text(json.dumps(summary,indent=2)+'\n')
 files={p.relative_to(ROOT).as_posix() for p in ROOT.rglob('*') if p.is_file() and not any(x in p.relative_to(ROOT).parts for x in ['runtime','__pycache__','.git'])}
 whitelist='docs/gs-foundation/formal-accept/whitelist.json';manifest='docs/gs-foundation/formal-accept/PAYLOAD.sha256';files.update([whitelist,manifest])
 unchanged={row['path'] for row in baseline['dependencies'] if row['path'] not in baseline['production_shared_before']};unchanged.add('tools/gs_network/verify_elf.py')
 (ROOT/whitelist).write_text(json.dumps({'files':sorted(files),'payloadFiles':sorted(files-unchanged),'unchangedDependencies':sorted(unchanged),'productionOverlay':'docs/gs-foundation/formal-accept/production-overlay.json'},indent=2)+'\n')
 (ROOT/manifest).write_text(''.join(sha(ROOT/p)+'  '+p+'\n' for p in sorted(files-{manifest})))
 print(json.dumps({'files':len(files),'payloadFiles':len(files-unchanged),'unchangedDependencies':len(unchanged),'manifestSha256':sha(ROOT/manifest)},sort_keys=True))
if __name__=='__main__':main()
