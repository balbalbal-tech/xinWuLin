"""Prepare four offline commands. No process is launched or supervised by this file."""
from pathlib import Path
import argparse,json,shlex
ROOT=Path(__file__).resolve().parent
def recipe(sdk,out):
 assert sdk.is_absolute()and out.is_absolute()
 assert out!=ROOT and ROOT not in out.parents and out not in ROOT.parents
 refs=sorted((sdk/"packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0").glob("*.dll"))
 dotnet=sdk/"dotnet";csc=sdk/"sdk/8.0.428/Roslyn/bincore/csc.dll"
 assert len(refs)==163 and dotnet.is_file()and csc.is_file()
 assert(sdk/"shared/Microsoft.NETCore.App/8.0.34").is_dir()
 def q(p):
  s=str(p);assert all(x not in s for x in ['"',"\n","\r"]);return '"'+s+'"'
 env={"PATH":str(sdk)+":/usr/bin:/bin","LANG":"C.UTF-8","LC_ALL":"C.UTF-8","TZ":"UTC","DOTNET_ROOT":str(sdk),
  "DOTNET_MULTILEVEL_LOOKUP":"0","DOTNET_NOLOGO":"1","DOTNET_SKIP_FIRST_TIME_EXPERIENCE":"1","DOTNET_CLI_TELEMETRY_OPTOUT":"1",
  "DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE":"1","DOTNET_CLI_USE_MSBUILD_SERVER":"0","MSBUILDDISABLENODEREUSE":"1",
  "DOTNET_EnableDiagnostics":"0","COMPlus_EnableDiagnostics":"0","DOTNET_GCHeapHardLimit":"20000000","DOTNET_PROCESSOR_COUNT":"1"}
 for k,v in {"HOME":"home","DOTNET_CLI_HOME":"dotnet-home","XDG_CONFIG_HOME":"xdg-config","XDG_DATA_HOME":"xdg-data","XDG_CACHE_HOME":"xdg-cache","XDG_RUNTIME_DIR":"xdg-runtime","TMPDIR":"tmp","TMP":"tmp","TEMP":"tmp","NUGET_PACKAGES":"packages","NUGET_HTTP_CACHE_PATH":"nuget-http"}.items():env[k]=str(out/v)
 files={};commands=[]
 for mode,unit in [("baseline","MapMissingPath.Before.Checks"),("candidate","MapMissingPath.Candidate.Checks")]:
  sources=[ROOT/"Program.cs",ROOT/"RecoveryFilter.cs",ROOT/mode/"ControlledThrows.cs"]
  lines=["/nologo","/nostdlib+","/target:exe","/langversion:12","/nullable:enable","/warnaserror+","/deterministic+","/debug:portable","/checksumalgorithm:SHA256","/out:"+q(out/(unit+".dll")),"/pdb:"+q(out/(unit+".pdb"))]
  lines+=["/reference:"+q(p)for p in refs]+["/embed:"+q(p)for p in sources]+[q(p)for p in sources]
  files[mode+".rsp"]="\n".join(lines)+"\n";files[unit+".runtimeconfig.json"]=(ROOT/"runtimeconfig.json").read_text()
  commands += [{"name":mode+"-csc","argv":[str(dotnet),str(csc),"-noconfig","@"+str(out/(mode+".rsp"))],"timeout_seconds":30},
   {"name":mode+"-run","argv":[str(dotnet),str(out/(unit+".dll")),mode],"timeout_seconds":15}]
 return dict(commands=commands,files=files,environment=env,whole_timeout_seconds=120)
def prepare(sdk,out):
 assert not out.exists(),"Choose a new output directory."
 from validate_recorded import verify
 verify()
 r=recipe(sdk,out);out.mkdir(parents=True)
 for k in ["HOME","DOTNET_CLI_HOME","XDG_CONFIG_HOME","XDG_DATA_HOME","XDG_CACHE_HOME","XDG_RUNTIME_DIR","TMPDIR","NUGET_PACKAGES","NUGET_HTTP_CACHE_PATH"]:Path(r["environment"][k]).mkdir(exist_ok=True)
 for n,s in r["files"].items():(out/n).write_text(s)
 (out/"COMMANDS.json").write_text(json.dumps(r["commands"],indent=2)+"\n")
 (out/"ENVIRONMENT.json").write_text(json.dumps(r["environment"],indent=2)+"\n")
 lines=[]
 for c in r["commands"]:
  argv=["env","-i"]+[k+"="+v for k,v in r["environment"].items()]+c["argv"]
  lines.append(shlex.join(argv)+" >"+shlex.quote(str(out/(c["name"]+".stdout.log")))+" 2>"+shlex.quote(str(out/(c["name"]+".stderr.log"))))
 (out/"RECIPE.txt").write_text(" &&\n".join(lines)+"\n")
 return {"status":"PREPARED_NOT_EXECUTED","commands":4,"limits":"No timeout, cleanup or OS quota enforcement is supplied by this generator."}
if __name__=="__main__":
 a=argparse.ArgumentParser(description=__doc__);a.add_argument("--sdk-root",type=Path,required=True);a.add_argument("--output",type=Path,required=True);a.add_argument("--prepare",action="store_true");args=a.parse_args()
 sdk=args.sdk_root.resolve();out=args.output.resolve()
 print(json.dumps(prepare(sdk,out)if args.prepare else recipe(sdk,out),indent=2))
