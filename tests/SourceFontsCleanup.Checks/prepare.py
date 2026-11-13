#!/usr/bin/env python3
"""Prepare exact-source compiler responses and a command plan. NEVER execute them."""
from pathlib import Path
import argparse,hashlib,json
ROOT=Path(__file__).resolve().parent
def need(x,m):
 if not x: raise ValueError(m)
def pin(p):
 b=p.read_bytes();return {"bytes":len(b),"sha256":hashlib.sha256(b).hexdigest()}
def main():
 p=argparse.ArgumentParser(description=__doc__)
 p.add_argument("--repo",type=Path,required=True);p.add_argument("--sdk",type=Path,required=True)
 p.add_argument("--godotsharp",type=Path,required=True);p.add_argument("--out",type=Path)
 p.add_argument("--check-only",action="store_true");a=p.parse_args()
 repo=a.repo.resolve();sdk=a.sdk.resolve();godot=a.godotsharp.resolve()
 b=json.loads((ROOT/"source-binding.json").read_text());tc=json.loads((ROOT/"toolchain.json").read_text())
 sources={"candidate":repo/"client/UI/SourceFonts.cs","asset_validator":repo/"client/World/AssetFile.cs",
          "baseline":ROOT/"before/SourceFonts.cs","fixture_api":ROOT/"FixtureApi.cs","program":ROOT/"Program.cs","global_usings":ROOT/"GlobalUsings.cs"}
 expected={e["role"]:e for e in b["included_sources"]}|{"asset_validator":b["asset_validator"]}
 for role,src in sources.items():
  need(pin(src)=={k:expected[role][k] for k in ("bytes","sha256")},"source identity:"+role)
 for e in tc["sdk_files"]:
  need(pin(sdk/e["relative"])=={k:e[k] for k in ("bytes","sha256")},"tool identity:"+e["relative"])
 need(pin(godot)=={k:tc["godotsharp"][k] for k in ("bytes","sha256")},"GodotSharp identity")
 if a.check_only:
  print(json.dumps({"status":"INPUTS_CHECKED_ONLY","sources":len(sources),"sdk_files":len(tc["sdk_files"]),"executed":False}));return
 need(a.out is not None,"--out required without --check-only");out=a.out.resolve()
 need(not out.exists(),"output directory must be new")
 refs=[sdk/e["relative"] for e in tc["sdk_files"] if e["relative"].startswith("packs/")]
 dotnet=sdk/"dotnet";csc=sdk/"sdk/8.0.428/Roslyn/bincore/csc.dll"
 def quoted(path):
  s=str(path);need(not any(c in s for c in ('"',"\r","\n")),"unsupported response path")
  return '"'+s+'"'
 prepared={}
 flags=["-nologo","-nostdlib+","-nullable:enable","-langversion:12.0","-deterministic+","-debug:portable","-optimize+","-warnaserror+","-fullpaths"]
 for name,source in (("OfficialApi","candidate"),("Baseline","baseline"),("Candidate","candidate")):
  api=name=="OfficialApi"
  lines=flags+["-target:"+("library" if api else "exe"),"-out:"+quoted(out/(name+".dll")),"-pdb:"+quoted(out/(name+".pdb"))]
  lines+=["-r:"+quoted(x) for x in refs]
  if api:lines+=["-r:"+quoted(godot)]
  lines += [quoted(sources[k]) for k in [source,"asset_validator","global_usings"]+([] if api else ["fixture_api","program"])]
  prepared[name+".rsp"]="\n".join(lines)+"\n"
 for name in ("Baseline","Candidate"):
  prepared[name+".runtimeconfig.json"]=json.dumps({"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"8.0.34"},"rollForward":"Disable"}},indent=2)+"\n"
 commands=[]
 for name,mode,cap in [("OfficialApi",None,45),("Baseline","baseline",30),("Candidate","candidate",30)]:
  commands.append({"kind":"compile","argv":[str(dotnet),str(csc),"-noconfig","@"+str(out/(name+".rsp"))],"timeout_seconds":cap})
  if mode:commands.append({"kind":"managed-fixture","argv":[str(dotnet),str(out/(name+".dll")),mode,str(out/(mode+"-result.json"))],"timeout_seconds":15})
 plan={"state":"PREPARED_NOT_EXECUTED","cwd":str(out),"commands":commands,"whole_timeout_seconds":150,"log_cap_bytes_per_stage":8388608,"runtime":"8.0.34",
       "environment_requirements":{"DOTNET_ROOT":str(sdk),"DOTNET_MULTILEVEL_LOOKUP":"0","DOTNET_ROLL_FORWARD":"Disable","DOTNET_GCHeapHardLimit":"20000000","DOTNET_PROCESSOR_COUNT":"1","DOTNET_EnableDiagnostics":"0"},
       "execution_requirements":["Use an independent bounded runner with replacement environment and isolated HOME/TMP/NuGet paths.","Capture each stdout/stderr and real terminal result; reap each process group before continuing.","Do not execute OfficialApi.dll; it is only a GodotSharp API compile check.","New output hashes must be recorded; different preparation paths can change portable PDB and PE bytes."],
       "source_inputs":{k:{"path":str(v),**pin(v)} for k,v in sources.items()},"native_executed":False}
 prepared["rebuild-plan.json"]=json.dumps(plan,indent=2)+"\n"
 out.mkdir()
 for name,content in prepared.items():(out/name).write_text(content,encoding="utf-8")
 print(json.dumps({"status":"PREPARED_ONLY","files":len(prepared),"executed":False}))
if __name__=="__main__":main()
