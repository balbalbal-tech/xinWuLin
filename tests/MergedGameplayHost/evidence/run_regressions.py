from pathlib import Path
import json,subprocess,sys
root=Path(__file__).resolve().parents[3]
evidence=root/"tests/MergedGameplayHost/evidence/regression-r1"
evidence.mkdir()
tools=json.loads((root.parent/"analysis-inputs/player-onboarding-20261006/ADVENTURE_TOOLS.json").read_text())
def run(label,command):
 p=subprocess.run([sys.executable,str(root/"tests/MergedGameplayHost/run_checkpoint.py"),str(evidence),label,*map(str,command)],cwd=root,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,text=True)
 print(p.stdout.splitlines()[0] if p.stdout else label,flush=True)
 if p.returncode:print(p.stdout,flush=True);raise SystemExit(p.returncode)
for suite in ["CityTour","ActiveSkillHost","CombatSkillHost","FemaleClientWire","CombatSkillClientWire","StarterStoryClientWire","AdventureClientWire"]:
 project=next((root/"tests"/suite).glob("*.csproj"))
 run(suite+"-build",["dotnet","build",project,"-m:1","--disable-build-servers","-p:UseSharedCompilation=false","--nologo"])
 dll=(project.parent/"bin/Debug/net8.0"/("Jianxia2.BusinessHost.Tests.dll" if suite in {"CityTour","ActiveSkillHost","CombatSkillHost"} else project.stem+".dll"))
 args=[root,evidence/(suite+"-report.json")] if suite=="CityTour" else [root,tools["maps"],evidence/(suite+"-report")] if suite.endswith("Host") else [evidence/(suite+"-report.json")]
 run(suite+"-run",["dotnet",dll,*args])
run("default-entry",[sys.executable,root/"tests/ServerBuildBoundaries/verify.py","entry"])
