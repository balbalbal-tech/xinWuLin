from pathlib import Path
import json,hashlib
p=Path(__file__).resolve().parent;d=json.loads((p/'extraction-pins.json').read_text())
s=(p/'MainHarness.cs').read_text();start=s.index(' private string TrainingInventoryAcquisitionGuide()');brace=s.index('{',start);depth=0
for end in range(brace,len(s)):
 if s[end]=='{':depth+=1
 elif s[end]=='}':
  depth-=1
  if depth==0:break
assert hashlib.sha256(s[start:end+1].encode()).hexdigest()==d['main_method']
v=(p/'ViewHarness.cs').read_text();line=next(x for x in v.splitlines()if x.startswith('  string acquisition='));assert hashlib.sha256(line.encode()).hexdigest()==d['view_append']
print('EXACT_MAIN_GETTER_AND_VIEW_APPEND_OK')
