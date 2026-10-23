"""Invoke the real C# input boundary; never substitute a Python planner.
Arguments: test DLL, preparation envelope, maps package, navigation, policy JSON,
then a new local directory. The successful real-source test is run separately.
"""
import json
import pathlib
import subprocess
import sys

if len(sys.argv) != 7:
    raise SystemExit(__doc__)
dll, prep, pak, nav, policy, output = map(lambda x: pathlib.Path(x).resolve(), sys.argv[1:])
output.mkdir(exist_ok=False)
original = json.loads(policy.read_text())
cases = []
for name, mutation in [
    ("old-kind6", {"acceptedSourceKinds": [6]}),
    ("mixed-kinds", {"acceptedSourceKinds": [3, 6]}),
    ("duplicate-kind", {"acceptedSourceKinds": [3, 3]}),
    ("null-kinds", {"acceptedSourceKinds": None}),
    ("unknown-field", {"grantHarvest": True}),
    ("wrong-profile", {"profile": "original-kind3"}),
    ("internal-hp-not-explicit", {"internalHp": 5}),
]:
    obj = dict(original)
    obj.update(mutation)
    cases.append((name, json.dumps(obj).encode()))
missing = dict(original)
del missing["internalHp"]
cases.append(("missing-field", json.dumps(missing).encode()))
cases.append(("duplicate-field", (json.dumps(original)[:-1] + ',"internalHp":1}').encode()))
cases.append(("policy-budget", b" " * 4097))
for name, payload in cases:
    p = output / (name + ".json")
    p.write_bytes(payload)
    target = output / (name + "-result")
    run = subprocess.run(["dotnet", str(dll), str(prep), str(pak), str(nav), str(p), str(target)], capture_output=True)
    if run.returncode == 0 or target.exists():
        raise AssertionError(name + ": accepted or created output")
print(json.dumps({"passed": True, "realCliNegativeCases": len(cases), "noOutputDirectoriesCreated": True}))
