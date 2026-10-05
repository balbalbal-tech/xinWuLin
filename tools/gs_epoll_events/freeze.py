#!/usr/bin/env python3
"""Freeze the exact source-only payload after actual required evidence exists."""
import difflib,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/epoll-events';E=DOC/'evidence'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
 baseline=json.loads((DOC/'baseline.json').read_text());tested=json.loads((E/'new-suite-tested-source.json').read_text())
 for row in tested['files']:assert sha(ROOT/row['path'])==row['sha256'],'tested source changed '+row['path']
 for config in ['debug','release']:
  assert 'PASS 11 scenarios / 291 assertions / 28 actual own-loopback clients' in (E/f'initial-{config}-tests.txt').read_text()
  text=(E/f'initial-{config}-build.txt').read_text();assert 'Build succeeded.' in text and '0 Warning(s)' in text and '0 Error(s)' in text
 regressions=[]
 for profile in ['before','current']:
  rows=json.loads((E/f'{profile}-regression-results.json').read_text());assert len(rows)==12 and all(x['buildExit']==x['runExit']==0 for x in rows);regressions+=rows
  text=(E/f'{profile}-regressions.txt').read_text();assert text.count('0 Warning(s)')==8 and text.count('0 Error(s)')==8
 mutants=json.loads((E/'compiled-mutations.json').read_text());assert len(mutants['rows'])==12 and all(x['compiled'] and x['runExit']!=0 for x in mutants['rows'])
 assert mutants['reviewedResult'],'actual mutation failures require review'
 control=json.loads((E/'mutation-control-result.json').read_text());assert control['buildExit']==control['runExit']==0 and control['summary']=='PASS 11 scenarios / 291 assertions / 28 actual own-loopback clients'
 text=(E/'mutation-control-build.txt').read_text();assert 'Build succeeded.' in text and '0 Warning(s)' in text and '0 Error(s)' in text
 static=json.loads((E/'static-results.json').read_text());assert static['scope']['sourceGroups']==8 and static['scope']['staticNegatives']==8 and static['source']['ranges']==31
 bases={r['path']:r for r in baseline['dependencies']};overlay=[];patch=[]
 for p in sorted((ROOT/'server/GS').rglob('*')):
  if not p.is_file() or p.suffix not in ['.cs','.csproj']:continue
  rel=p.relative_to(ROOT).as_posix();prior=bases.get(rel)
  if prior and sha(p)==prior['sha256']:continue
  overlay.append({'path':rel,'kind':'shared' if prior else 'new','beforeSha256':prior['sha256'] if prior else None,'afterSha256':sha(p),'bytes':p.stat().st_size})
  old=(DOC/'before'/rel).read_text() if prior else ''
  patch.extend(difflib.unified_diff(old.splitlines(keepends=True),p.read_text().splitlines(keepends=True),fromfile='a/'+rel if prior else '/dev/null',tofile='b/'+rel,n=3))
 assert len(overlay)==7 and sum(x['kind']=='shared' for x in overlay)==5
 assert {x['path'] for x in overlay if x['kind']=='shared'}==set(baseline['permittedProductionEdits'])
 delta=json.loads((E/'old-test-delta.json').read_text());assert sha(ROOT/delta['path'])==delta['afterSha256']
 (DOC/'production-overlay.json').write_text(json.dumps({'files':overlay,'projectReferenceChanges':[],'compileRemoveChanges':[],'newTestAssembly':'GsFoundation.EpollEvents.Tests','oldTestDelta':{'path':delta['path'],'beforeSha256':delta['beforeSha256'],'afterSha256':delta['afterSha256'],'exactTextEvidence':'docs/gs-foundation/epoll-events/evidence/old-test-delta.json'}},indent=2)+'\n')
 (E/'production.patch').write_text(''.join(patch))
 correction=json.loads((E/'review-correction.json').read_text())
 summary={'newSuite':{c:{'scenarios':11,'assertions':291,'actualOwnLoopbackClients':28,'naturalDescriptorReuseObserved':True} for c in ['Debug','Release']},'historicalRuns':regressions,'successfulBaselineBuilds':18,'successfulBaselineRuns':26,'additionalSourceOnlyMutationControl':control,'warnings':0,'errors':0,'sourceChangedAfterFirstActualBuild':False,'precompileReviewCorrection':correction,'compiledMutants':{'compiled':12,'nonzeroExits':12,'qualification':mutants['qualification'],'reviewedResult':mutants['reviewedResult']},'static':static,'productionShared':5,'productionNew':2,'oldTestDeltas':1,'beforeFiles':40,'projectReferenceChanges':[],'compileRemoveChanges':[],'workerCleanServerBuild':False,'originalExecuted':False,'limitations':['Internal fresh-output count0/NEW logical1..32 domain only','No combined4abb42 or application/Recv/cipher/authentication entry','Native negative wait/EINTR not runtime forced; its branch remains static','Managed local next/nextKnown allocation is not original C++ EH or production retention through the test probe','Synchronous creating-thread Dispose required; no finalizer/reaper','Raw metadata is not a source reference or cleanup authority; source body pointer bits/padding remain unclaimed']}
 (E/'validation-summary.json').write_text(json.dumps(summary,indent=2)+'\n')
 files={p.relative_to(ROOT).as_posix() for p in ROOT.rglob('*') if p.is_file() and not any(x in p.relative_to(ROOT).parts for x in ['runtime','__pycache__','.git'])}
 whitelist='docs/gs-foundation/epoll-events/whitelist.json';manifest='docs/gs-foundation/epoll-events/PAYLOAD.sha256';files.update([whitelist,manifest])
 changed=set(baseline['permittedProductionEdits'])|{delta['path']}
 unchanged={r['path'] for r in baseline['dependencies'] if r['path'] not in changed};unchanged.add('tools/gs_network/verify_elf.py')
 (ROOT/whitelist).write_text(json.dumps({'files':sorted(files),'payloadFiles':sorted(files-unchanged),'unchangedDependencies':sorted(unchanged),'productionOverlay':'docs/gs-foundation/epoll-events/production-overlay.json'},indent=2)+'\n')
 (ROOT/manifest).write_text(''.join(sha(ROOT/p)+'  '+p+'\n' for p in sorted(files-{manifest})))
 print(json.dumps({'files':len(files),'payloadFiles':len(files-unchanged),'unchangedDependencies':len(unchanged),'bytes':sum((ROOT/p).stat().st_size for p in files),'manifestSha256':sha(ROOT/manifest)},sort_keys=True))
if __name__=='__main__':main()
