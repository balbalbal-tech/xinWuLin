#!/usr/bin/env python3
"""Compile the eight semantic mutants into separate directories, without editing installed sources.
First run reproduce.py; this command reuses that verified runner and command plan.
"""
from pathlib import Path
import argparse,fcntl,hashlib,json,os,shutil,subprocess,sys,difflib
D=Path(__file__).resolve().parent;ap=argparse.ArgumentParser(description=__doc__);ap.add_argument('--sdk',type=Path,required=True);ap.add_argument('--tree',type=Path,default=D.parents[1]);ap.add_argument('--out',type=Path,required=True);a=ap.parse_args();R=a.tree.resolve();O=a.out.resolve();SDK=a.sdk.resolve();review=D/'gs-byte-count-helper-review-20261013';fix=review/'oracle.jsonl.gz';freeze='0c93cb4454fdf778a817f32a69c40d5794716cd0683225c993b8509989ae0c10';dotnet=SDK/'dotnet';csc=SDK/'sdk/8.0.425/Roslyn/bincore/csc.dll'
sdkmeta=json.loads((D/'SDK_REFERENCES.json').read_text());assert hashlib.sha256(dotnet.read_bytes()).hexdigest()==sdkmeta['dotnetSha256'] and hashlib.sha256(csc.read_bytes()).hexdigest()==sdkmeta['compilerSha256']
for ref in sdkmeta['references']:
 data=(SDK/ref['sdkRelativePath']).read_bytes();assert len(data)==ref['bytes'] and hashlib.sha256(data).hexdigest()==ref['sha256']
S=R/'server/GS/ScalarPairAttributeHelpers/Recovered_ScalarPairAttributeHelpers.cs';T=R/'server/GS/AttributePackets/Recovered_ThreePairAttributeHelper.cs';original={S:S.read_text(),T:T.read_text()};manifest=json.loads((O/'command-plan.json').read_text());module=next(x for x in manifest['commands'] if x['name']=='GsByteCountHelpers.Candidate');rsp=O/'GsByteCountHelpers.Candidate.rsp';assert hashlib.sha256(rsp.read_bytes()).hexdigest()==module['responseFileSha256']
for row in module['sources']:assert hashlib.sha256(Path(row['path']).read_bytes()).hexdigest()==row['sha256']
def once(s,a,b):assert s.count(a)==1;return s.replace(a,b)
def order(s):
 high='            Recovered_WritePendingPair(checker, mapping.HighType, unchecked((ushort)(value >> 16)));';low='        Recovered_WritePendingPair(checker, unchecked((ushort)selector), unchecked((ushort)value));'
 return once(once(s,high,'            // MUTANT: high pair delayed until after cache.'),low,'        if (mapping.HighType != 0)\n'+high+'\n'+low)
count='checker[0x1bc] = unchecked((byte)(checker[0x1bc] + 1));'
mutants=[('count_dword_scalar',S,lambda s:once(s,count,'BinaryPrimitives.WriteInt32LittleEndian(checker[0x1bc..], checker[0x1bc] + 1);'),False),('count_dword_three',T,lambda s:once(s,count,'System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(checker[0x1bc..], checker[0x1bc] + 1);'),False),('double_loose',S,lambda s:once(s,'PendingCapacity - checker[0x1bc] <= 2','PendingCapacity - checker[0x1bc] <= 1'),False),('three_loose',T,lambda s:once(s,'PendingCapacity - checker[0x1bc] <= 3','PendingCapacity - checker[0x1bc] <= 2'),False),('sign_zeroextend',S,lambda s:once(s,'BinaryPrimitives.WriteInt64LittleEndian(checker[mapping.Offset..], unchecked((int)value));','BinaryPrimitives.WriteUInt64LittleEndian(checker[mapping.Offset..], value);'),False),('split_swapped',S,lambda s:once(s,'checker[mapping.Offset] = unchecked((byte)(value >> 8));\n                checker[mapping.Offset + 1] = unchecked((byte)value);','checker[mapping.Offset] = unchecked((byte)value);\n                checker[mapping.Offset + 1] = unchecked((byte)(value >> 8));'),False),('selector_low16',S,lambda s:s.replace('Recovered_AppendByteCount(selector, value, checker, selector switch','Recovered_AppendByteCount(selector, value, checker, (selector & 0xffff) switch'),False),('cache_before_high_pair',S,order,True)]
with (R/'.sdk-owner.lock').open('w') as lock:
 fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB);assert subprocess.run(['pgrep','-x','dotnet'],stdout=subprocess.DEVNULL).returncode==1
 env=dict(os.environ,DOTNET_ROOT=str(SDK),DOTNET_CLI_HOME=str(O/'dotnet-home'),DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1');results=[]
 for name,source,fn,same in mutants:
  m=O/'mutants'/name;m.mkdir(parents=True,exist_ok=True);new=fn(original[source]);assert new!=original[source];changed=m/source.name;changed.write_text(new)
  (m/'source.patch').write_text(''.join(difflib.unified_diff(original[source].splitlines(True),new.splitlines(True),fromfile=str(source),tofile=name)))
  response=rsp.read_text().replace(str(source),str(changed)).replace('/out:'+str(O/'GsByteCountHelpers.Candidate.dll'),'/out:'+str(m/'GsByteCountHelpers.Candidate.dll'));(m/'compile.rsp').write_text(response)
  for f in ['GsByteCountHelpers.dll','GsByteCountHelpers.runtimeconfig.json']:shutil.copyfile(O/f,m/f)
  with (m/'run.log').open('w') as log:
   def run(args,check=True):return subprocess.run([str(x) for x in args],stdout=log,stderr=subprocess.STDOUT,env=env,check=check)
   run([dotnet,'exec',csc,'/noconfig','@'+str(m/'compile.rsp')]);run([dotnet,m/'GsByteCountHelpers.dll','--actual-only',fix,m/'actual.jsonl.gz',freeze]);run([dotnet,m/'GsByteCountHelpers.dll','--dump-il',m/'il.json'])
   final=run([sys.executable,'-B',review/'verify_actual.py',m/'actual.jsonl.gz','--output',m/'final-check.json'],False);il=run([sys.executable,'-B',review/'verify_il.py',m/'il.json','--output',m/'il-check.json'],False)
   assert final.returncode==(0 if same else 1),(name,'dynamic result unexpected');assert not same or il.returncode==1,(name,'order-only IL not rejected')
   results.append({'mutant':name,'compiled':True,'finalStateVerifierExit':final.returncode,'ilVerifierExit':il.returncode,'finalStateEqualExpected':same,'sourceSha256':hashlib.sha256(new.encode()).hexdigest(),'assemblySha256':hashlib.sha256((m/'GsByteCountHelpers.Candidate.dll').read_bytes()).hexdigest()})
  print('KILLED',name)
 assert all(p.read_text()==text for p,text in original.items())
 (O/'mutants-result.json').write_text(json.dumps({'results':results,'installedSourcesUnchanged':True},indent=2)+'\n')
