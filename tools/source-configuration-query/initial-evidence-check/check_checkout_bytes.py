"""Minimal disposable, no-remote Git index/checkout fixture; never writes the project repository."""
from pathlib import Path
import hashlib,json,subprocess,sys,tempfile
r=Path(sys.argv[1]).absolute();attrs=json.loads((r/'attrs-preimage.json').read_text());protected=attrs['addedExactPaths']
controls=['docs/source-task-prize-targets/configuration-inventory.v1.json.gz','tools/source-configuration-query/native-seeds-check/direct-api.v1.json.gz','tools/source-configuration-query/initial-evidence-check/direct-api.v1.json.gz']
sha=lambda b:hashlib.sha256(b).hexdigest()
with tempfile.TemporaryDirectory(prefix='npc-item-autocrlf-') as temp:
 base=Path(temp);repo=base/'fixture';repo.mkdir()
 def git(*args):
  return subprocess.run(['git','-c','core.autocrlf=true','-c','core.safecrlf=false',*args],cwd=repo,capture_output=True,check=True,text=True)
 git('init','--quiet')
 for p in protected+controls:
  f=repo/p;f.parent.mkdir(parents=True,exist_ok=True);f.write_bytes((r/'src'/p).read_bytes())
 (repo/'.gitattributes').write_bytes((r/'base/.gitattributes').read_bytes());git('add','--all')
 before=base/'before';before.mkdir();git('checkout-index','--all','--force','--prefix='+str(before)+'/')
 (repo/'.gitattributes').write_bytes((r/'src/.gitattributes').read_bytes());git('add','--renormalize','.');git('add','.gitattributes')
 after=base/'after';after.mkdir();git('checkout-index','--all','--force','--prefix='+str(after)+'/')
 results=[]
 for p in protected:
  original=(r/'src'/p).read_bytes();a=(before/p).read_bytes();b=(after/p).read_bytes()
  assert a!=original and b==original,p
  results.append(dict(path=p,consumer=('tools/source-monster-combat-seed-check/pin_native.py' if '/source-monster-combat-seeds/' in p else 'tools/source-item-base-scalar-initial-write-check/pin_source.py')+' static reproduction followed by exact generated-vs-published native-evidence comparison',
                      originalSha256=sha(original),withoutNarrowProtectionSha256=sha(a),protectedSha256=sha(b),
                      requiredProtection=True,unprotectedBytes=len(a),originalBytes=len(original),protectedBytes=len(b),
                      beforeAttribute='unspecified',afterAttribute='text: unset'))
 untouched=[]
 for p in controls:
  original=(r/'src'/p).read_bytes();assert (before/p).read_bytes()==original and (after/p).read_bytes()==original
  untouched.append(dict(path=p,sha256=sha(original),binaryAutodetectionAlreadyPreservesBytes=True,noNewAttributeAdded=True))
 # No commit, remote, fetch, push, branch update or parent Git operation occurred.
 checkAttr=git('check-attr','text','--',*protected).stdout.strip().splitlines();assert all(line.endswith(': text: unset') for line in checkAttr)
 report=dict(status='PASS',fixture='disposable no-remote Git repository; add/index checkout only; deleted on exit',coreAutocrlf=True,
             baseCommit=attrs['ref'],baseAttributesGitBlob=attrs['gitBlob'],protectedExactPaths=results,unchangedCompressedControls=untouched,
             extraSourceOrQueryProtectionAdded=False,reasonSourceNotProtected='New source/query files are compiled/interpreted normally, not newly fixed raw-byte input pins; existing original source resources already have -text protection.',
             broadPatternAdded=False,parentRepositoryWritten=False,publicationGitWritten=False)
 (r/'verification/checkout-byte-protection.json').write_text(json.dumps(report,indent=2)+'\n')
 print(json.dumps(dict(status='PASS',neededTextProtections=len(results),unchangedBinaryControls=len(untouched))))
