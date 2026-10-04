#!/usr/bin/env python3
import argparse,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def main():
 p=argparse.ArgumentParser();p.add_argument('--output',required=True,type=Path);a=p.parse_args();dest=a.output.resolve();dest.relative_to((ROOT/'runtime').resolve())
 if dest.exists():raise ValueError('fresh output required; no deletion')
 files=['server/GS/Configuration/'+x for x in ['KIniFile.cs','KTabFile.cs','Recovered_ByteContract.cs','Recovered.GsConfiguration.csproj']]+['tests/GsFoundation.IniMomentumGetters/'+x for x in ['Program.cs','GsFoundation.IniMomentumGetters.Tests.csproj']]
 source=files[0];original=(ROOT/source).read_text();results=[]
 mutations=[
 ('missing invents zero prior','if (result.Status != 1) return 0;','if (result.Status != 1) { first=0; return 0; }'),
 ('wrong capacity','Recovered_GetString(section, key, null, 64)','Recovered_GetString(section, key, null, 32)'),
 ('last comma replaces first',"bytes.IndexOf((byte)',')","bytes.LastIndexOf((byte)',')"),
 ('second write missing','second = Recovered_ParsePairIntegerAtF57f06','_ = Recovered_ParsePairIntegerAtF57f06'),
 ('first write missing','first = Recovered_ParsePairIntegerAtF57f06','_ = Recovered_ParsePairIntegerAtF57f06'),
 ('no comma falsely successful','return comma >= 0 ? 1 : 0;','return 1;'),
 ('high bytes silently accepted','if (value >= 128) throw','if (value > 255) throw'),
 ('overflow silently succeeds','throw new ArgumentException(rejectionContext + ": signed-32 atoi domain exceeded.", error);','_ = error; return 0;'),
 ('eager first validation erases partial semantics','if (comma >= 0)\n            second =','if (comma >= 0) _ = Recovered_ParsePairIntegerAtF57f06(bytes[..comma], "NEW prevalidation");\n        if (comma >= 0)\n            second ='),
 ('section existence inverted','_sections.ContainsKey(SectionHash(section)) ? 1 : 0','_sections.ContainsKey(SectionHash(section)) ? 0 : 1')]
 for index,(name,before,after) in enumerate(mutations):
  if original.count(before)!=1:raise ValueError('mutation unique match '+name)
  root=dest/f'{index+1:02d}'
  for rel in files:q=root/rel;q.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(ROOT/rel,q)
  (root/source).write_text(original.replace(before,after));dotnet=os.environ['DOTNET']
  build=subprocess.run([dotnet,'build',files[-1],'-c','Release','-m:1'],cwd=root,capture_output=True,text=True);(root/'build.txt').write_text(build.stdout+build.stderr)
  if build.returncode:raise ValueError('mutant failed compilation: '+name)
  run=subprocess.run([dotnet,'runtime/gs-foundation/ini-momentum-getters/bin/tests/Release/net8.0/GsFoundation.IniMomentumGetters.Tests.dll'],cwd=root,capture_output=True,text=True);(root/'test.txt').write_text(run.stdout+run.stderr)
  if run.returncode==0 or 'Unhandled exception. System.Exception:' not in run.stderr:raise ValueError('mutant not killed by behavioral assertion '+name)
  results.append(dict(name=name,buildExit=build.returncode,testExit=run.returncode,diagnostic=run.stderr.splitlines()[0]));print('PASS:',name,run.returncode,flush=True)
 (dest/'results.json').write_text(json.dumps(results,indent=2)+'\n');print('PASS: 10 compiled behavioral mutants rejected')
if __name__=='__main__':main()
