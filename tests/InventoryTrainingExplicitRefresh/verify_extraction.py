from pathlib import Path
import json,hashlib
p=Path(__file__).resolve().parent
whole=(p/'MainHarness.cs').read_text()
for signature,h in json.loads((p/'extraction-pins.json').read_text()).items():
 start=whole.index(' '+signature);brace=whole.index('{',start);depth=0
 for end in range(brace,len(whole)):
  if whole[end]=='{':depth+=1
  elif whole[end]=='}':
   depth-=1
   if depth==0:break
 assert hashlib.sha256(whole[start:end+1].encode()).hexdigest()==h,signature
print('FOUR_VERBATIM_MAIN_METHODS_OK')
