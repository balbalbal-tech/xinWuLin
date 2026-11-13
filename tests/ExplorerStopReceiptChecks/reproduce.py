"""Prepare an offline recipe only. This file never launches a process."""
from pathlib import Path
import argparse,json,shlex
ROOT=Path(__file__).resolve().parent
SDK_VERSION="8.0.428";RUNTIME_VERSION="8.0.34"
def build_recipe(sdk,out,refs):
 sdk=Path(sdk);out=Path(out)
 assert len(refs)==163 and len(set(map(str,refs)))==163
 dotnet=sdk/"dotnet";csc=sdk/"sdk"/SDK_VERSION/"Roslyn/bincore/csc.dll"
 commands=[];files={}
 def quote(p):
  value=str(p);assert '"'not in value and "\n"not in value and "\r"not in value
  return '"'+value+'"'
 for mode,unit in [("baseline","StopReceipt.Before.Checks"),("candidate","StopReceipt.Candidate.Checks")]:
  sources=[ROOT/"GlobalUsings.cs",ROOT/"ControlledDeclarations.cs",ROOT/"NewConfiguredWorldStopProtocol.cs",ROOT/"NewConfiguredPortalFeedback.cs",ROOT/"Program.cs",ROOT/mode/"ControlledStopReceipt.cs"]
  lines=["/nologo","/nostdlib+","/target:exe","/langversion:12","/nullable:enable","/warnaserror+","/deterministic+","/debug:portable","/checksumalgorithm:SHA256","/out:"+quote(out/(unit+".dll")),"/pdb:"+quote(out/(unit+".pdb"))]
  lines+=["/reference:"+quote(p)for p in refs]
  lines+=["/embed:"+quote(p)for p in sources]+[quote(p)for p in sources]
  files[mode+".rsp"]="\n".join(lines)+"\n"
  files[unit+".runtimeconfig.json"]=(ROOT/"runtimeconfig.json").read_text()
  commands += [dict(name=mode+"-csc",argv=[str(dotnet),str(csc),"-noconfig","@"+str(out/(mode+".rsp"))],timeout_seconds=30),dict(name=mode+"-run",argv=[str(dotnet),str(out/(unit+".dll")),mode],timeout_seconds=15)]
 return dict(commands=commands,files=files,whole_timeout_seconds=120)
def isolated_env(sdk,out):
 env={"PATH":str(sdk)+":/usr/bin:/bin","LANG":"C.UTF-8","LC_ALL":"C.UTF-8","TZ":"UTC","DOTNET_ROOT":str(sdk),"DOTNET_MULTILEVEL_LOOKUP":"0","DOTNET_NOLOGO":"1","DOTNET_SKIP_FIRST_TIME_EXPERIENCE":"1","DOTNET_CLI_TELEMETRY_OPTOUT":"1","DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE":"1","DOTNET_CLI_USE_MSBUILD_SERVER":"0","MSBUILDDISABLENODEREUSE":"1","DOTNET_EnableDiagnostics":"0","COMPlus_EnableDiagnostics":"0","DOTNET_GCHeapHardLimit":"20000000","DOTNET_PROCESSOR_COUNT":"1"}
 for k,v in {"HOME":"home","DOTNET_CLI_HOME":"dotnet-home","XDG_CONFIG_HOME":"xdg-config","XDG_DATA_HOME":"xdg-data","XDG_CACHE_HOME":"xdg-cache","XDG_RUNTIME_DIR":"xdg-runtime","TMPDIR":"tmp","TMP":"tmp","TEMP":"tmp","NUGET_PACKAGES":"packages","NUGET_HTTP_CACHE_PATH":"nuget-http"}.items():env[k]=str(out/v)
 return env
def prepare(recipe,sdk,out):
 assert not out.exists(),"Use a new output directory."
 assert out!=ROOT and ROOT not in out.parents and out not in ROOT.parents
 from validate_recorded import verify
 verify(ROOT)
 env=isolated_env(sdk,out)
 out.mkdir(parents=True)
 for k in ["HOME","DOTNET_CLI_HOME","XDG_CONFIG_HOME","XDG_DATA_HOME","XDG_CACHE_HOME","XDG_RUNTIME_DIR","TMPDIR","NUGET_PACKAGES","NUGET_HTTP_CACHE_PATH"]:Path(env[k]).mkdir(exist_ok=True)
 for name,text in recipe["files"].items():(out/name).write_text(text)
 (out/"COMMANDS.json").write_text(json.dumps(recipe["commands"],indent=2)+"\n")
 (out/"ENVIRONMENT.json").write_text(json.dumps(env,indent=2)+"\n")
 lines=[]
 for c in recipe["commands"]:
  cmd=["env","-i"]+[k+"="+v for k,v in env.items()]+c["argv"]
  lines.append(shlex.join(cmd)+" >"+shlex.quote(str(out/(c["name"]+".stdout.log")))+" 2>"+shlex.quote(str(out/(c["name"]+".stderr.log"))))
 # This is text for the operator, not a shell invocation. Stop the chain on failure.
 (out/"RECIPE.txt").write_text(" &&\n".join(lines)+"\n")
 return dict(status="RECIPE_PREPARED_NOT_EXECUTED",commands=recipe["commands"],output=str(out),limits="No process, timeout, cleanup or OS quota enforcement is supplied by this generator.")
if __name__=="__main__":
 a=argparse.ArgumentParser(description=__doc__);a.add_argument("--sdk-root",type=Path,required=True);a.add_argument("--output",type=Path,required=True);a.add_argument("--prepare",action="store_true");args=a.parse_args()
 sdk=args.sdk_root.resolve();out=args.output.resolve()
 refs=sorted((sdk/"packs/Microsoft.NETCore.App.Ref"/RUNTIME_VERSION/"ref/net8.0").glob("*.dll"))
 assert (sdk/"dotnet").is_file()and(sdk/"sdk"/SDK_VERSION/"Roslyn/bincore/csc.dll").is_file()
 assert(sdk/"shared/Microsoft.NETCore.App"/RUNTIME_VERSION).is_dir(),"matching runtime missing"
 recipe=build_recipe(sdk,out,refs)
 print(json.dumps(prepare(recipe,sdk,out)if args.prepare else recipe,indent=2))
