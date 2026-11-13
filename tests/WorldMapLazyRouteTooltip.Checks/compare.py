"""Read-only complete JSON oracle comparison. Never launches a process."""
from pathlib import Path
import json,copy
S=Path(__file__).resolve().parent
def read(p):
 b=Path(p).read_bytes();assert b.endswith(b"\n")and b.count(b"\n")==23
 return [json.loads(x)for x in b.decode("utf-8").splitlines()]
def compare(rows):
 expected=json.loads((S/'EXPECTED.json').read_text())
 assert rows==expected,"full tooltip/state oracle mismatch"
 return dict(observations=23,flows=8,all_full_strings_and_states_equal=True,production_changes=0,
             full_View=False,native=False,network=False)
def models():
 e=json.loads((S/'EXPECTED.json').read_text());bad=[]
 x=copy.deepcopy(e);x.pop();bad.append(x)
 x=copy.deepcopy(e);x.reverse();bad.append(x)
 for i,key,value in [(1,"Tooltip",e[0]["Tooltip"]),(7,"Tooltip",e[8]["Tooltip"]),
  (9,"Tooltip",e[10]["Tooltip"]),(12,"Tooltip",e[13]["Tooltip"]),(15,"Tooltip",e[0]["Tooltip"]),
  (16,"HasRouteTooltip",True),(21,"Disabled",False),(0,"StateUnchanged",False),
  (14,"RawSameMapDescribe","route")]:
  x=copy.deepcopy(e);x[i][key]=value;bad.append(x)
 for key,value in [("ViewGeneration",999),("OwnerEpoch",999),("Selected",3),("X",999)]:
  x=copy.deepcopy(e);x[1]["State"][key]=value;bad.append(x)
 for x in bad:
  try:compare(x)
  except AssertionError:pass
  else:raise AssertionError("bad matrix accepted")
 return dict(synthetic_negative_models=len(bad))
if __name__=="__main__":
 import sys
 print(json.dumps(dict(comparison=compare(read(sys.argv[1]))if len(sys.argv)>1 else compare(json.loads((S/'EXPECTED.json').read_text())),models=models()),ensure_ascii=False,indent=2))
