from pathlib import Path
import hashlib,subprocess,sys
extractor,policy,directory=map(Path,sys.argv[1:]);directory.mkdir(parents=True,exist_ok=False)
original=policy.read_text();checks=0

def check(text,expected_success,label,wrong_hash=False):
 global checks
 source=directory/(label+'.cs');target=directory/(label+'.generated.cs');source.write_text(text)
 sha='0'*64 if wrong_hash else hashlib.sha256(source.read_bytes()).hexdigest()
 run=subprocess.run([sys.executable,str(extractor),str(source),str(target),sha],text=True,capture_output=True)
 assert (run.returncode==0)==expected_success,(label,run.stdout,run.stderr)
 assert target.exists()==expected_success,label
 checks+=1;print('PASS',label)
identity=next(x for x in original.splitlines() if x.startswith('    internal const string Id = '))
numbers=next(x for x in original.splitlines() if x.startswith('    internal const int MaximumWeight = '))
check(original,True,'actual-policy-literals')
check(original,False,'wrong-policy-sha',True)
check(original.replace(identity,''),False,'missing-id')
check(original.replace(identity,identity+'\n'+identity),False,'duplicate-id')
check(original.replace(identity,'    internal const string Id = OtherPolicy.Id;'),False,'nonliteral-id')
check(original.replace(numbers,numbers.replace('100000','100000 + 1',1)),False,'nonliteral-weight')
check(original.replace(numbers,numbers+'\npublic const int MaximumWeight = 100000;'),False,'alternate-duplicate-weight')
print('EXACT_POLICY_CONSTANT_BRIDGE_PASS checks='+str(checks)+'; no gameplay Policy behavior covered')
