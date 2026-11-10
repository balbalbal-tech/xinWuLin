from pathlib import Path
import json,hashlib
p=Path(__file__).resolve().parent;m=json.loads((p/'unknown-entry-extraction.json').read_text());s=Path(m['source']).read_text();part=s[s.index(' private void OpenTrainingEquipmentFromInventory()'):s.index(' private void OpenTrainingEquipment(long?')];extracted=(p/'UnknownEntryMain.cs').read_text().split('// BEGIN VERBATIM ENTRY\n',1)[1].split('// END VERBATIM ENTRY',1)[0]
assert extracted==part and hashlib.sha256(part.encode()).hexdigest()==m['method_sha256']
print('EXACT_MAIN_UNKNOWN_ENTRY_METHOD_OK; owner getters/destination are explicit spies')
