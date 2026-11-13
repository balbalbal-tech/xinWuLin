"""Preparation only. Writes new response/config/env/command files; starts no process."""
from pathlib import Path
import argparse,hashlib,json,shlex
import verify_evidence
R=Path(__file__).resolve().parent
def prepare(sdk,out):
 verify_evidence.verify(R)
 sdk=sdk.resolve();out=out.resolve()
 assert not out.exists(),"fresh output directory required"
 tool=json.loads((R/"TOOLCHAIN.json").read_text())
 for x in tool["files"]:
  b=(sdk/x["path"]).read_bytes()
  assert len(b)==x["bytes"] and hashlib.sha256(b).hexdigest()==x["sha256"],x["path"]
 refs=sorted((sdk/"packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0").glob("*.dll"))
 assert [p.name for p in refs]==tool["BCL_names"] and len(refs)==163
 binding=json.loads((R/"SOURCE-BINDINGS.json").read_text())
 sources=[R/x for x in binding["compile_sources"]]
 assert len(sources)==10 and all(x.is_file() for x in sources)
 out.mkdir()
 for name in ["bin","home","cli-home","tmp","xdg/config","xdg/data","xdg/cache","xdg/runtime"]:(out/name).mkdir(parents=True,exist_ok=True)
 env=dict(tool["environment_constants"])
 for k,name in tool["environment_paths"].items():env[k]=str(out/name)
 env.update(DOTNET_ROOT=str(sdk),DOTNET_ROOT_X64=str(sdk))
 for name in tool["environment_paths"].values():(out/name).mkdir(parents=True,exist_ok=True)
 dll=out/"bin/JournalFilterResetChecks.dll";pdb=dll.with_suffix(".pdb")
 lines=["/nostdlib+","/target:exe","/deterministic+","/nullable:enable","/warnaserror+","/langversion:12.0","/debug:portable","/optimize-","/checksumalgorithm:SHA256","/embed",
        '/out:"'+str(dll)+'"','/pdb:"'+str(pdb)+'"','/pathmap:"'+str(R)+'=/src/journal-filter-reset"']
 lines+=['/reference:"'+str(x)+'"' for x in refs]
 lines+=['"'+str(x)+'"' for x in sources]
 (out/"compile.rsp").write_text("\n".join(lines)+"\n")
 (dll.with_suffix(".runtimeconfig.json")).write_text(json.dumps({"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"8.0.34"},"rollForward":"Disable"}},indent=2)+"\n")
 (out/"ENVIRONMENT.json").write_text(json.dumps(env,indent=2,sort_keys=True)+"\n")
 commands=[[str(sdk/"dotnet"),str(sdk/"sdk/8.0.428/Roslyn/bincore/csc.dll"),"/noconfig","@"+str(out/"compile.rsp")],[str(sdk/"dotnet"),str(dll)]]
 (out/"COMMANDS.json").write_text(json.dumps({"status":"PREPARED_NOT_EXECUTED","commands":commands,"environment":env,"required_supervision":"Use independent reviewed process-group supervision: csc30s/run15s/whole90s; 8MiB logs. This preparer is not a runner."},indent=2)+"\n")
 prefix=["env","-i"]+[k+"="+v for k,v in sorted(env.items())]
 (out/"COMMANDS.txt").write_text("\n".join(shlex.join(prefix+x) for x in commands)+"\n")
 assert not dll.exists() and not pdb.exists() and not (out/"MANAGED-RECEIPT.json").exists()
 return {"status":"PREPARED_ONLY_NO_SDK_STARTED","sources":10,"BCL_refs":163,"output":str(out)}
if __name__=="__main__":
 p=argparse.ArgumentParser();p.add_argument("--sdk",type=Path,required=True);p.add_argument("--out",type=Path,required=True);a=p.parse_args()
 print(json.dumps(prepare(a.sdk,a.out),indent=2))
