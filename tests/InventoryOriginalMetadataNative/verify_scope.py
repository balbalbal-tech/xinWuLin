from pathlib import Path
import json,hashlib
r=Path('/workspace/scratch/82170c2f696a');p=r/'inventory-source-metadata-native-validation-20261110';prep=r/'inventory-source-metadata-native-preparation-20261110'
for f,h in json.loads((p/'prepared-inputs.json').read_text()).items():assert hashlib.sha256(Path(f).read_bytes()).hexdigest()==h,f
project=(p/'MetadataNative.csproj').read_text();assert 'EnableDefaultCompileItems>false' in project and 'refresh-validation' not in project
view=(r/'inventory-training-root-readout-preparation-20261110/View.candidate.cs.txt').read_text();detail=(r/'inventory-source-requirements-preparation-20261110/Details.candidate.cs.txt').read_text()
assert 'ConfigureTrainingReadRefresh' not in view and '重新读取背包与训练登记' not in detail
assert 'NewInventoryOriginalSlotProjection.Describe(key)' in detail and 'NewInventoryOriginalRequirementsProjection.Describe(key)' in detail
assert len(json.loads((p/'resource-closure.json').read_text()))==19
print('METADATA_SCOPE25_ONLY; readout View + slot/requirement Details; no refresh candidate; explicit25 compile sources')
