"""Read committed source only. Direct lexical references are not a semantic closure."""
import hashlib,json,subprocess
from pathlib import Path
root=Path(__file__).resolve().parents[2]
def git(*args): return subprocess.check_output(['git',*args],cwd=root)
files=git('ls-files','server-business/Online/*.cs','server-business/Online/**/*.cs').decode().splitlines()
refs=[]
for path in sorted(set(files)):
 data=git('show','HEAD:'+path)
 lines=data.decode('utf-8-sig').splitlines()
 occurrences=[{'line':i+1,'text':line.strip()} for i,line in enumerate(lines) if 'NewConfiguredWorldCatalog' in line]
 if occurrences: refs.append({'path':path,'sha256':hashlib.sha256(data).hexdigest(),'references':occurrences})
assert len(refs)==29
host=next(x for x in refs if x['path'].endswith('/New_ConfiguredWorldHost.cs'))
assert len(host['references'])>=4
boundaries={}
for path in ['server-business/Online/New_ConfiguredWorldHost.cs','server-business/Online/New_ConfiguredWorldEntry.cs','client/Business/New_ConfiguredWorldMain.cs','client/Business/New_ConfiguredWorldClientInputs.cs','shared/New_ConfiguredWorldIdentityGate.cs']:
 data=git('show','HEAD:'+path);boundaries[path]=hashlib.sha256(data).hexdigest()
print(json.dumps({'sourceCommit':git('rev-parse','HEAD').decode().strip(),'directCatalogReferenceFiles':len(refs),'references':refs,'boundaries':boundaries,'transitiveSemanticClosureVerified':False,'completeHostBuildRun':False,'clientFullMountRun':False},indent=2))
