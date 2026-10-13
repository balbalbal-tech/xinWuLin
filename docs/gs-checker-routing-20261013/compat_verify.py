#!/usr/bin/env python3
"""Current portable archival recheck after strict segmented prerequisite validation; no SDK execution."""
from pathlib import Path
import argparse,json,shutil,subprocess,sys,tempfile
sys.dont_write_bytecode=True
from compat_prepare import prepare,require,sha
D=Path(__file__).resolve().parent
ap=argparse.ArgumentParser();ap.add_argument('--repo',type=Path,default=D.parents[1]);ap.add_argument('--sdk',type=Path);ap.add_argument('--out',type=Path,required=True);a=ap.parse_args();R=a.repo.resolve()
require(R==D.parents[1],'current verifier requires its own same-repository root')
paths,out,fixtures,verified=prepare(R,a.out)
# Fresh private archival namespace permits the original immutable 39-item verifier
# to consume its original exact logical gzip. Every byte comes from this repo.
view=Path(tempfile.mkdtemp(prefix='archival-repository-',dir=out))
for row in json.loads((D/'DEPENDENCIES.json').read_text())['files']:
 dst=view/row['path'];dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(paths[row['path']],dst)
for rel in ['server/GS/CheckerRouting','tests/GsCheckerRouting']:shutil.copytree(R/rel,view/rel)
cmd=[sys.executable,str(D/'verify_package.py'),'--repo',str(view),'--output',str(out/'ARCHIVAL_RECHECK.json')]
if a.sdk:cmd+=['--sdk',str(a.sdk.resolve())]
subprocess.run(cmd,check=True)
result={'result':'PASS','scope':'Same-repository 42 current file identities, both original slot0 gzip/decoded identities, all 39 original logical prerequisites, and unchanged historical archival verifier. No SDK or candidate execution.','current_prerequisites':len(json.loads((D/'COMPAT_DEPENDENCIES.json').read_text())['files']),'logical_original_prerequisites':39,'slot0_transport':verified,'historical_result':json.loads((out/'ARCHIVAL_RECHECK.json').read_text()),'current_verifier_sha256':sha(Path(__file__))}
(out/'COMPAT_VERIFICATION.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,indent=2))
