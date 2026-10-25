"""Disposable no-remote index checkout only; no project Git writes or commits.
Usage: check_checkout_bytes.py PACKET_ROOT; verifies the six exact byte-consumed native evidence paths.
"""
from pathlib import Path
import hashlib,json,subprocess,sys,tempfile
r=Path(sys.argv[1]).absolute();src=r/'src';protected=json.loads((r/'protected-paths.json').read_text());control='tools/source-configuration-query/script-initial-hash-check/direct-api.v1.json.gz';sha=lambda b:hashlib.sha256(b).hexdigest()
with tempfile.TemporaryDirectory(prefix='npc-script-autocrlf-')as t:
 base=Path(t);repo=base/'fixture';repo.mkdir()
 def git(*args):return subprocess.run(['git','-c','core.autocrlf=true','-c','core.safecrlf=false',*args],cwd=repo,capture_output=True,text=True,check=True)
 git('init','--quiet')
 for p in protected+[control]:
  f=repo/p;f.parent.mkdir(parents=True,exist_ok=True);f.write_bytes((src/p).read_bytes())
 (repo/'.gitattributes').write_bytes((r/'base/.gitattributes').read_bytes());git('add','--all');before=base/'before';before.mkdir();git('checkout-index','--all','--force','--prefix='+str(before)+'/')
 (repo/'.gitattributes').write_bytes((src/'.gitattributes').read_bytes());git('add','--renormalize','.');git('add','.gitattributes');after=base/'after';after.mkdir();git('checkout-index','--all','--force','--prefix='+str(after)+'/')
 results=[]
 for p in protected:
  original=(src/p).read_bytes();a=(before/p).read_bytes();b=(after/p).read_bytes();assert a!=original and b==original,p
  results.append(dict(path=p,consumer='tools/source-monster-script-initial-hash-check/pin_native.py static regeneration followed by exact generated-versus-published byte comparison',originalSha256=sha(original),unprotectedCheckoutSha256=sha(a),protectedCheckoutSha256=sha(b),requiresNarrowTextProtection=True))
 assert (before/control).read_bytes()==(src/control).read_bytes()==(after/control).read_bytes()
 attributes=git('check-attr','text','--',*protected).stdout.splitlines();assert all(a.endswith(': text: unset')for a in attributes)
 report=dict(status='PASS',fixture='disposable no-remote Git index checkout, deleted on exit; no commit or publication repository mutation',coreAutocrlf=True,protectedExactPaths=results,compressedControl=dict(path=control,sha256=sha((src/control).read_bytes()),binaryAutodetectionPreservesBytes=True),broaderPatternAdded=False,sourceOrQueryProtectionsAdded=False,parentGitWritten=False)
 (r/'verification/checkout-byte-protection.json').write_text(json.dumps(report,indent=2)+'\n');print(json.dumps(dict(status='PASS',protectedExactPaths=len(results),compressedControls=1)))
