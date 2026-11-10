from pathlib import Path
import json,hashlib
p=Path(__file__).resolve().parent
m=json.loads((p/'main-extraction.json').read_text())
a=Path(m['training_source']).read_text();a=a[a.index(' private bool CanReturnTrainingEquipmentToInventory('):a.index(' private void RetireTrainingEquipmentSession()')]
b=Path(m['inventory_source']).read_text();b=b[b.index(' private void OpenInventory()'):b.index(' private async Task RefreshInventoryRequest()')]
e=(p/'MainRouteExtract.cs').read_text()
assert e.split('// BEGIN VERBATIM TRAINING MAIN\n',1)[1].split('// END VERBATIM TRAINING MAIN',1)[0]==a
assert e.split('// BEGIN VERBATIM INVENTORY MAIN\n',1)[1].split('// END VERBATIM INVENTORY MAIN',1)[0]==b
assert hashlib.sha256(a.encode()).hexdigest()==m['training_span_sha256']
assert hashlib.sha256(b.encode()).hexdigest()==m['inventory_span_sha256']
print('FOUR_MAIN_METHODS_VERBATIM_SHA_OK; periphery spies, not full Main')
