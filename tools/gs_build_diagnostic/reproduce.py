#!/usr/bin/env python3
"""Create and build inert BCL-only controls; no game input, network package or production mutation."""
import argparse, json, subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--dotnet',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
 sdk=a.dotnet.resolve();assert sdk.is_file(),'supply the existing trusted official SDK executable'
 out=a.output.resolve();out.relative_to((ROOT/'runtime').resolve())
 assert not out.exists() or not any(out.iterdir()),'output must be new or empty'
 out.mkdir(parents=True,exist_ok=True);cfg=out/'NuGet.Config';cfg.write_text('<configuration><packageSources><clear /></packageSources></configuration>\n')
 version=subprocess.run([str(sdk),'--version'],capture_output=True,text=True,check=True,timeout=20).stdout.strip()
 graphs={'two':{'Root':['Leaf'],'Leaf':[]},'seven':{'Root':['A','X'],'A':['B','Y'],'B':['C','Z'],'C':[],'X':[],'Y':[],'Z':[]}}
 results=[]
 for name,graph in graphs.items():
  d=out/name
  for project,refs in graph.items():
   q=d/project;q.mkdir(parents=True)
   links=''.join(f'<ProjectReference Include="../{x}/{x}.csproj" />' for x in refs)
   (q/(project+'.csproj')).write_text(f'<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net8.0</TargetFramework></PropertyGroup><ItemGroup>{links}</ItemGroup></Project>\n')
   (q/'Code.cs').write_text(f'public sealed class Diagnostic{project} {{}}\n')
  modes=[('parallel',[]),('serial',['-m:1'])]
  if name=='seven':modes.append(('restore_serial_only',['-p:RestoreBuildInParallel=false']))
  for mode,extra in modes:
   cmd=[str(sdk),'build',str(d/'Root/Root.csproj'),'-c','Release','--configfile',str(cfg),'--disable-build-servers','-p:UseSharedCompilation=false',*extra]
   run=subprocess.run(cmd,capture_output=True,text=True,timeout=120);log=(run.stdout+run.stderr).replace(str(ROOT),'<repo>')
   (d/(mode+'.txt')).write_text(log)
   results.append(dict(graph=name,projects=len(graph),mode=mode,exitCode=run.returncode,buildSucceeded='Build succeeded.' in log,zeroWarningSummary='0 Warning(s)' in log,zeroErrorSummary='0 Error(s)' in log))
 report=dict(sdkVersion=version,gameCodeUsed=False,originalGsExecuted=False,systemSettingsChanged=False,results=results,parallelOutcomeIsEnvironmentSpecific=True)
 (out/'result.json').write_text(json.dumps(report,indent=2)+'\n');print(json.dumps(report,indent=2))
 if any(x['exitCode']!=0 for x in results if x['mode']=='serial'):raise SystemExit('Serial control failed; inspect actual diagnostic rather than assuming prior outcome')
if __name__=='__main__':main()
