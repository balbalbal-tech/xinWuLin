#!/usr/bin/env python3
"""Build/run only our own C# in separate runtime copies; expect semantic mutants to fail."""
import argparse,json,resource,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
FILES=['server/GS/OwnedByteString/GsFoundation.OwnedByteString.csproj','server/GS/OwnedByteString/New_ByteStringProfile.cs','server/GS/OwnedByteString/New_OwnedByteString.cs','tests/GsFoundation.OwnedByteString/GsFoundation.OwnedByteString.Tests.csproj','tests/GsFoundation.OwnedByteString/Program.cs','docs/gs-foundation/owned-byte-string/evidence/adapter-contract.json']
OWNED='server/GS/OwnedByteString/New_OwnedByteString.cs';PROFILE='server/GS/OwnedByteString/New_ByteStringProfile.cs';PROJECT='tests/GsFoundation.OwnedByteString/GsFoundation.OwnedByteString.Tests.csproj';DLL='runtime/gs-foundation/owned-byte-string/bin/tests/Release/net8.0/GsFoundation.OwnedByteString.Tests.dll'
MUTANTS=[
 ('skip_assignment_allocation',OWNED,'byte[] candidate = PrepareEmptyBacking(_testFaults);','byte[] candidate = prior;','equal empty value still executes new backing commit'),
 ('commit_before_preparation',OWNED,'byte[] candidate = PrepareEmptyBacking(_testFaults);','_managedCommitVersion = nextVersion;\n        byte[] candidate = PrepareEmptyBacking(_testFaults);','actual distinct commits'),
 ('assignment_returns_fresh_object',OWNED,'return this;','return New_DefaultAt4d90aa();','returns same object'),
 ('snapshot_aliases_owned_storage',OWNED,'=> (byte[])RequireAlive().Clone();','=> RequireAlive();','snapshot mutation isolated'),
 ('revive_disposed_object',OWNED,'_backing ?? throw new ObjectDisposedException(nameof(New_OwnedByteString))','_backing ??= new byte[1]','length after disposal'),
 ('fabricate_native_capacity',PROFILE,'public static ulong? NativeCapacity => null;','public static ulong? NativeCapacity => 0;','native dimensions unknown'),
 ('shared_default_backing',OWNED,'byte[] candidate = new byte[1];','byte[] candidate = SharedMutantBuffer;','distinct object and owned storage'),
]
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--dotnet',required=True,type=Path);p.add_argument('--output',required=True,type=Path);p.add_argument('--report',type=Path);a=p.parse_args()
 out=a.output.resolve();out.relative_to((ROOT/'runtime').resolve())
 if out.exists():raise ValueError('fresh output directory required; no automatic deletion')
 out.mkdir(parents=True);resource.setrlimit(resource.RLIMIT_CORE,(0,0));reports=[]
 for name,path,old,new,diagnostic in MUTANTS:
  dest=out/name
  for rel in FILES:
   target=dest/rel;target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(ROOT/rel,target)
  target=dest/path;source=target.read_text()
  if source.count(old)!=1:raise ValueError('mutation anchor not unique: '+name)
  source=source.replace(old,new)
  if name=='shared_default_backing':source=source.replace('private byte[]? _backing;','private static readonly byte[] SharedMutantBuffer = new byte[1];\n    private byte[]? _backing;')
  target.write_text(source)
  build=subprocess.run([str(a.dotnet), 'build',str(dest/PROJECT),'-c','Release','-m:1'],text=True,capture_output=True)
  if build.returncode:raise ValueError('mutant did not compile: '+name+'\n'+build.stdout+build.stderr)
  run=subprocess.run([str(a.dotnet),str(dest/DLL)],text=True,capture_output=True)
  if run.returncode==0 or diagnostic not in run.stdout+run.stderr:raise ValueError('mutant not rejected by expected semantic assertion: '+name+'\n'+run.stdout+run.stderr)
  reports.append(dict(name=name,buildExitCode=build.returncode,testExitCode=run.returncode,expectedFailedAssertion=diagnostic));print('PASS rejected:',name,'build=',build.returncode,'test=',run.returncode)
 report=dict(schemaVersion=1,authority='NEW_MANAGED_TEST_MUTATIONS_ONLY',mutants=reports,originalCodeExecuted=False)
 if a.report:a.report.write_text(json.dumps(report,indent=2)+'\n')
 print(f'PASS: {len(reports)} compiled behavior mutants rejected; original source files unchanged')
if __name__=='__main__':main()
