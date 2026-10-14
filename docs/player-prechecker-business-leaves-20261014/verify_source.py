"""Read-only finite business wrapper evidence validation; never executes GS."""
from pathlib import Path
import hashlib,json,subprocess
R=Path(__file__).resolve().parent;study=R/'study'
sha=lambda b:hashlib.sha256(b).hexdigest()
git=lambda b:hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
assert sha((study/'REPORT.md').read_bytes())=='150b53a05b5a05279b7b59acd99896737a19143904a3c01abcbf7b2b4f91a894'
assert sha((study/'PINS.json').read_bytes())=='c06cc627c8132d8c91f7d5819449becd6ea30d44581e411503c5b923dbb62cd6'
subprocess.run(['python3',str(study/'verify.py')],check=True)
for x in json.loads((R/'DEPENDENCIES.json').read_text()):
 b=(R/'source'/x['path']).read_bytes();assert len(b)==x['bytes'] and sha(b)==x['sha256'] and git(b)==x['gitBlobSha1']
receipt=R/'fixed-main-receipt.json'
if receipt.exists():
 rows=json.loads(receipt.read_text())['files'];assert len(rows)==50
 for x in rows:
  b=x['content'].encode();assert b==(R/'source'/x['path']).read_bytes() and git(b)==x['sha']
ranges=json.loads((study/'ASM_RANGES.json').read_text());strings=json.loads((study/'LITERAL_STRINGS.json').read_text())
assert len(ranges)==6 and sum(x['bytes'] for x in ranges)==624
assert len(strings)==4 and sum(x['bytes'] for x in strings)==76
report={'reportSha256':sha((study/'REPORT.md').read_bytes()),'pinsSha256':sha((study/'PINS.json').read_bytes()),'elfSha256':'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','ranges':ranges,'literalStrings':strings,'asmRanges':6,'asmBytes':624,'literalCount':4,'literalBytes':76,'completeFunctionBytes':497,'originalGsExecuted':False,'downstreamBodiesRecovered':False,'dependencyFiles':50,'officialReadbackVerified':receipt.exists()}
(R/'overlay/docs/player-prechecker-business-leaves-20261014/SOURCE_PINS.json').write_text(json.dumps(report,indent=2)+'\n');print(json.dumps(report,indent=2))
