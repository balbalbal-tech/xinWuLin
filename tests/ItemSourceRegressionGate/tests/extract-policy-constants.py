"""Extract actual dependency declarations. This does NOT test Policy gameplay behavior."""
from pathlib import Path
import hashlib,json,re,sys
source=Path(sys.argv[1]);output=Path(sys.argv[2]);raw=source.read_bytes()
if len(sys.argv)!=4 or hashlib.sha256(raw).hexdigest()!=sys.argv[3]:raise SystemExit("refuse production Policy SHA mismatch")
text=raw.decode("utf-8")
if len(re.findall(r"\bconst\s+string\s+Id\b",text))!=1 or len(re.findall(r"\bconst\s+int\s+MaximumWeight\b",text))!=1:raise SystemExit("refuse missing or duplicate Policy declaration")
identity=re.findall(r'^    internal const string Id = "[^"\r\n]+";$',text,re.M)
numbers=re.findall(r'^    internal const int MaximumWeight = [0-9]+, PotionStock = [0-9]+, PotionCooldownMs = [0-9]+, MaximumLedgerEntries = [0-9]+;$',text,re.M)
if len(identity)!=1 or len(numbers)!=1:raise SystemExit('refuse changed production Policy constant schema; review required')
output.parent.mkdir(parents=True,exist_ok=True)
output.write_text('// Mechanically extracted actual Policy constants for Models initialization only. No Policy behavior tested.\nnamespace Jianxia2.BusinessHost.CombatTestItems;\ninternal static class CombatTestItemPolicy\n{\n'+identity[0]+'\n'+numbers[0]+'\n}\n')
print(json.dumps(dict(source=str(source),sourceSha256=hashlib.sha256(source.read_bytes()).hexdigest(),generatedSha256=hashlib.sha256(output.read_bytes()).hexdigest(),scope='constants-only-not-policy-behavior')))
