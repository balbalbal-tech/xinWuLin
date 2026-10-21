from pathlib import Path
import hashlib,json,sys,subprocess
from safe_transform import safe_bytes,changes
raw=Path(sys.argv[1]).resolve();dest=Path(sys.argv[2]).resolve();dest.mkdir(parents=True,exist_ok=False)
# Only known result names. Private save trees and authentication/learning traces are never selected.
allowed={'summary.json','minimum-chain-summary.json','health-observations.jsonl','health-observation-boundary.json','owner-wire.jsonl','observer-wire.jsonl','wire.jsonl','pre-cold-wire.jsonl','cold-wire.jsonl','pending-cold-wire.jsonl','failure-wire.jsonl','failure.txt'}
files=[]
def sha(b):return hashlib.sha256(b).hexdigest()
for p in sorted(raw.rglob('*')):
 if not p.is_file():continue
 rel=p.relative_to(raw)
 if len(rel.parts)==1:take=p.suffix in {'.log','.exit'} or p.name in {'INPUTS_BEFORE.json','INPUTS_AFTER.json'}
 else:take=len(rel.parts)==2 and rel.parts[0]=='case' and p.name in allowed
 if not take:continue
 b=p.read_bytes();a=safe_bytes(str(rel),b);q=dest/rel;q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(a)
 files.append({'path':str(rel),'originalSha256':sha(b),'derivedSha256':sha(a),'bytes':len(a)})
(dest/'DERIVED_MANIFEST.json').write_text(json.dumps({'representation':'SAFE_DERIVED_NOT_ORIGINAL_RAW','files':files,'transformations':changes,'limits':['Original inputs/raw unchanged.','No saves, credentials, learning2432/2433/2434 or original2961 payloads exported.','2961 is recursive key-redacted DERIVED_JSON, original frame/payload hashes retained.','Portable source locations are not claimed previously run.']},indent=2)+'\n')
subprocess.run([sys.executable,str(Path(__file__).with_name('verify_safe.py')),str(dest)],check=True)
