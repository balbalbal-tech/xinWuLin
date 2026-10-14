"""Read-only complete-function evidence check. No SDK or original GS execution."""
from pathlib import Path
import hashlib,json,subprocess
R=Path(__file__).resolve().parent;study=R/'study'
sha=lambda b:hashlib.sha256(b).hexdigest()
git=lambda b:hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
assert sha((study/'REPORT.md').read_bytes())=='3ce6fd3cffad9eb03ac1dae2b11bc00cb94a8ae4e5746fd82eddcc1a146dc359'
assert sha((study/'PINS.json').read_bytes())=='185f8b516c81e63c3f2cf0e384cc4901d7c02f952b38f793b0910a73914294e9'
subprocess.run(['python3',str(study/'verify.py')],check=True)
for x in json.loads((R/'DEPENDENCIES.json').read_text()):
 b=(R/'source'/x['path']).read_bytes();assert len(b)==x['bytes'] and sha(b)==x['sha256'] and git(b)==x['gitBlobSha1']
receipt=R/'fixed-main-receipt.json'
if receipt.exists():
 rows=json.loads(receipt.read_text())['files'];assert len(rows)==46
 for x in rows:
  b=x['content'].encode();assert b==(R/'source'/x['path']).read_bytes() and git(b)==x['sha']
ranges=json.loads((study/'ASM_RANGES.json').read_text());assert len(ranges)==7 and sum(x['bytes'] for x in ranges)==1054
report={'reportSha256':sha((study/'REPORT.md').read_bytes()),'pinsSha256':sha((study/'PINS.json').read_bytes()),'elfSha256':'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','ranges':ranges,'completeFunctions':[{'start':'0x64f77a','endExclusive':'0x64f7de','bytes':100},{'start':'0x64926e','endExclusive':'0x6492ec','bytes':126}],'asmRanges':7,'asmBytes':1054,'completeFunctionBytes':226,'nativePayloadBytes':[6,13],'originalGsExecuted':False,'mobileTranslationEstablished':False,'dependencyFiles':46,'officialReadbackVerified':receipt.exists()}
(R/'overlay/docs/player-prechecker-notifications-20261014/SOURCE_PINS.json').write_text(json.dumps(report,indent=2)+'\n');print(json.dumps(report,indent=2))
