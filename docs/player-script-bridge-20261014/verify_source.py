"""Read-only bridge evidence verification. Never runs GS, scripts, VM or SDK."""
from pathlib import Path
import hashlib,json,subprocess
R=Path(__file__).resolve().parent;study=R/'study'
sha=lambda b:hashlib.sha256(b).hexdigest()
git=lambda b:hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
assert sha((study/'REPORT.md').read_bytes())=='cf06fa4d025918466eef0634430d06bc0513ab7699901460a7f355697b0f654d'
assert sha((study/'PINS.json').read_bytes())=='3c10183f72116e055ad913bfae4f05d9a8bacd16efb64ded68287197668080c2'
subprocess.run(['python3',str(study/'verify.py')],check=True)
deps=json.loads((R/'DEPENDENCIES.json').read_text());assert len(deps)==52
for x in deps:
 b=(R/'source'/x['path']).read_bytes();assert len(b)==x['bytes'] and sha(b)==x['sha256'] and git(b)==x['gitBlobSha1']
receipt=R/'fixed-main-receipt.json'
if receipt.exists():
 rows=json.loads(receipt.read_text())['files'];assert len(rows)==52
 assert {x['path'] for x in rows}=={x['path'] for x in deps}
 for x in rows:
  b=x['content'].encode();assert b==(R/'source'/x['path']).read_bytes() and git(b)==x['sha']
ranges=json.loads((study/'ASM_RANGES.json').read_text());strings=json.loads((study/'LITERAL_STRINGS.json').read_text())
assert len(ranges)==3 and sum(x['bytes'] for x in ranges)==658
assert len(strings)==7 and sum(x['bytes'] for x in strings)==225
report={'reportSha256':sha((study/'REPORT.md').read_bytes()),'pinsSha256':sha((study/'PINS.json').read_bytes()),'elfSha256':'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','ranges':ranges,'literalStrings':strings,'asmRanges':3,'asmBytes':658,'literalCount':7,'literalBytes':225,'completeFunctionBytes':658,'originalGsExecuted':False,'scriptsExecuted':False,'downstreamBodiesRecovered':False,'dependencyFiles':52,'officialReadbackVerified':receipt.exists()}
(R/'overlay/docs/player-script-bridge-20261014/SOURCE_PINS.json').write_text(json.dumps(report,indent=2)+'\n');print(json.dumps(report,indent=2))
