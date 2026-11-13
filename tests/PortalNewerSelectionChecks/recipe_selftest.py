"""Recipe construction models only. No directory creation or compiler/process execution."""
from pathlib import Path
import reproduce
s=Path("/example sdk");o=Path("/example output")
refs=[s/("ref/"+str(i)+".dll")for i in range(163)]
p=reproduce.build_recipe(s,o,refs)
assert len(p["commands"])==4 and p["whole_timeout_seconds"]==120
assert [c["timeout_seconds"]for c in p["commands"]]==[30,15,30,15]
assert [c["name"]for c in p["commands"]]==["baseline-csc","baseline-run","candidate-csc","candidate-run"]
for mode,unit in [("baseline","PortalNewerSelection.Before.Checks"),("candidate","PortalNewerSelection.Candidate.Checks")]:
 rsp=p["files"][mode+".rsp"].splitlines()
 assert len([x for x in rsp if x.startswith("/reference:")])==163
 assert len([x for x in rsp if x.startswith("/embed:")])==5
 assert '/out:"'+str(o/(unit+".dll"))+'"'in rsp
 assert all(x.startswith('/reference:"')and x.endswith('"')for x in rsp if x.startswith("/reference:"))
 assert str(reproduce.ROOT/mode/"ControlledPortalSelection.cs")in "\n".join(rsp)
 assert p["files"][unit+".runtimeconfig.json"]==(reproduce.ROOT/"runtimeconfig.json").read_text()
negative=0
for bad in [refs[:-1],refs+[refs[-1]],refs[:-1]+[refs[0]]]:
 try:reproduce.build_recipe(s,o,bad)
 except AssertionError:negative+=1
 else:raise AssertionError("bad reference inventory accepted")
for badout in [Path('/bad"output'),Path("/bad\noutput")]:
 try:reproduce.build_recipe(s,badout,refs)
 except AssertionError:negative+=1
 else:raise AssertionError("unsafe response path accepted")
assert negative==5
print('{"status":"RECIPE_CONSTRUCTION_MODELS_ONLY","steps":4,"negative_models":5,"SDK_executed":false}')
