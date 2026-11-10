from pathlib import Path
import json,hashlib,xml.etree.ElementTree as ET
p=Path(__file__).resolve().parent;r=p.parents[1]
def sha(f):return hashlib.sha256(f.read_bytes()).hexdigest()
for name,value in json.loads((p/'input-pins.json').read_text()).items():assert sha(r/name)==value,name
closure=json.loads((p/'source-closure.json').read_text());expected=[str((r/n).resolve()) for n in closure['production']+closure['candidate']]+[str((p/n).resolve()) for n in closure['fixture']]
cs=ET.parse(p/'OrdinaryDamageNumberComposition.csproj');actual=[str((p/e.attrib['Include']).resolve()) for e in cs.findall('.//Compile')]
assert cs.find('.//EnableDefaultCompileItems').text=='false';assert len(actual)==len(set(actual))==38 and set(actual)==set(expected)
old=(r/'client/Business/New_ConfiguredWorldMain.PlayerHealth.cs').read_text();start=old.index(' private void RetirePlayerGameplayForDeath()');end=old.index(' private void AcceptPlayerHealth(',start);body=old[start:end]
assert hashlib.sha256(body.encode()).hexdigest()==(p/'death-method.sha256').read_text().strip()
assert (p/'Candidates/New_ConfiguredWorldMain.PlayerHealth.cs').read_text()==old[:start]+old[end:]
assert (p/'Candidates/New_ConfiguredWorldMain.DeathRetirement.cs').read_text()=='using Godot;\nnamespace Jianxia2.Client.Business;\npublic partial class NewConfiguredWorldMain\n{\n'+body+'}\n'
assert not (r/'client/Business/New_ConfiguredWorldMain.DeathRetirement.cs').exists()
for item in json.loads((p/'font-pins.json').read_text()):assert sha(r/item['source'])==sha(r/item['copy'])==item['sha256']
print('VERIFIED38 explicit Compile inputs; death method602bytes unchanged and only moved in isolated candidate; two ordinary-copy font identities; no production application')
