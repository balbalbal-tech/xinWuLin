#!/usr/bin/env python3
"""Freeze only source, text evidence and the four-file production overlay."""
import difflib,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/accept-batch';E=DOC/'evidence'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
 baseline=json.loads((DOC/'baseline.json').read_text());tested=json.loads((E/'new-suite-tested-source.json').read_text())
 for row in tested['files']:assert sha(ROOT/row['path'])==row['sha256'],'final tested source changed: '+row['path']
 for row in json.loads((E/'initial-production-hashes.json').read_text()):assert sha(ROOT/row['path'])==row['sha256'],'production changed after initial pass'
 for config in ['debug','release']:
  assert 'PASS 8 scenarios / 169 assertions / 42 actual own-loopback clients' in (E/f'final-{config}-tests.txt').read_text()
  text=(E/f'final-{config}-build.txt').read_text();assert 'Build succeeded.' in text and '0 Warning(s)' in text and '0 Error(s)' in text
 regressions=[]
 for profile in ['before','current']:
  rows=json.loads((E/f'{profile}-regression-results.json').read_text());assert len(rows)==8 and all(x['buildExit']==x['runExit']==0 for x in rows);regressions+=rows
  text=(E/f'{profile}-regressions.txt').read_text();assert text.count('0 Warning(s)')==4 and text.count('0 Error(s)')==4
 mutants=json.loads((E/'compiled-mutations.json').read_text());assert len(mutants['rows'])==12 and all(x['compiled'] and x['runExit']!=0 for x in mutants['rows'])
 assert mutants['reviewedResult'],'mutation terminal results require explicit review'
 static=json.loads((E/'static-results.json').read_text());assert static['scope']['sourceGroups']==6 and static['scope']['staticNegatives']==6 and static['source']['ranges']==28
 bases={row['path']:row for row in baseline['dependencies']};overlay=[];patch=[]
 for p in sorted((ROOT/'server/GS').rglob('*')):
  if not p.is_file() or p.suffix not in ['.cs','.csproj']:continue
  rel=p.relative_to(ROOT).as_posix();prior=bases.get(rel)
  if prior and sha(p)==prior['sha256']:continue
  overlay.append({'path':rel,'kind':'shared' if prior else 'new','beforeSha256':prior['sha256'] if prior else None,'afterSha256':sha(p),'bytes':p.stat().st_size})
  before=(DOC/'before'/rel).read_text() if prior else ''
  patch.extend(difflib.unified_diff(before.splitlines(keepends=True),p.read_text().splitlines(keepends=True),fromfile='a/'+rel if prior else '/dev/null',tofile='b/'+rel,n=3))
 assert len(overlay)==4 and sum(x['kind']=='shared' for x in overlay)==2
 assert {x['path'] for x in overlay if x['kind']=='shared'}==set(baseline['permittedProductionEdits'])
 (DOC/'production-overlay.json').write_text(json.dumps({'files':overlay,'projectReferenceChanges':[],'compileRemoveChanges':[],'newTestAssembly':'GsFoundation.AcceptBatch.Tests','friendMetadata':'One exact IVT in each of the two new module files; old friend metadata unchanged'},indent=2)+'\n')
 (E/'production.patch').write_text(''.join(patch))
 summary={'finalNewSuite':{c:{'scenarios':8,'assertions':169,'actualOwnLoopbackClients':42} for c in ['Debug','Release']},'initialNewSuite':{'eachConfiguration':'8 scenarios /161 assertions /40 actual own-loopback clients','subsequentChange':'Test-only real helper failure plus Release exception cross-case; no production delta or compilation fix'},'historicalRuns':regressions,'requiredBuilds':10,'requiredRuns':18,'additionalInitialBuildsAndRuns':2,'warnings':0,'errors':0,'compiledMutants':{'compiled':12,'nonzeroExits':12,'qualification':mutants['qualification'],'reviewedResult':mutants['reviewedResult']},'static':static,'productionShared':2,'productionNew':2,'oldTestsChanged':0,'beforeFiles':34,'projectReferenceChanges':[],'compileRemoveChanges':[],'workerCleanServerBuild':False,'originalExecuted':False,'limitations':['Fresh count0, NEW capacity1..32; no arbitrary existing output prefix ABI','No event reader/combined provider/session admission/receive/cipher execution/authentication','Original source40 semantic name unknown; actual startup writes0; no fabricated native pointer','Native Init0 and rare EINTR/fatal errno/close error were not newly runtime forced','No failed peer wire-byte count without an actual read','No finalizer/reaper; explicit owning cleanup remains required','Captured source rows and current owning wrapper slots are separate observations']}
 (E/'validation-summary.json').write_text(json.dumps(summary,indent=2)+'\n')
 files={p.relative_to(ROOT).as_posix() for p in ROOT.rglob('*') if p.is_file() and not any(x in p.relative_to(ROOT).parts for x in ['runtime','__pycache__','.git'])}
 whitelist='docs/gs-foundation/accept-batch/whitelist.json';manifest='docs/gs-foundation/accept-batch/PAYLOAD.sha256';files.update([whitelist,manifest])
 unchanged={row['path'] for row in baseline['dependencies'] if row['path'] not in baseline['permittedProductionEdits']};unchanged.add('tools/gs_network/verify_elf.py')
 (ROOT/whitelist).write_text(json.dumps({'files':sorted(files),'payloadFiles':sorted(files-unchanged),'unchangedDependencies':sorted(unchanged),'productionOverlay':'docs/gs-foundation/accept-batch/production-overlay.json'},indent=2)+'\n')
 (ROOT/manifest).write_text(''.join(sha(ROOT/p)+'  '+p+'\n' for p in sorted(files-{manifest})))
 print(json.dumps({'files':len(files),'payloadFiles':len(files-unchanged),'unchangedDependencies':len(unchanged),'bytes':sum((ROOT/p).stat().st_size for p in files),'manifestSha256':sha(ROOT/manifest)},sort_keys=True))
if __name__=='__main__':main()
