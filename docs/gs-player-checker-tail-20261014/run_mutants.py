#!/usr/bin/env python3
"""Each behavioral kill requires a real successful build AND successful harness run."""
from pathlib import Path
import argparse,fcntl,hashlib,importlib.util,json,os,shutil,subprocess
P=Path(__file__).resolve().parent
import sys
sys.dont_write_bytecode = True
from output_safety import guard
ap=argparse.ArgumentParser();ap.add_argument('--root',type=Path,required=True);ap.add_argument('--sdk',type=Path,required=True);ap.add_argument('--out',type=Path,required=True);ap.add_argument('--lock-root',type=Path,required=True);a=ap.parse_args()
R=a.root.resolve();S=a.sdk.resolve();O=guard(R,a.out,P,[S]);O.mkdir(parents=True,exist_ok=True);(O/"RESULT.json").write_text(json.dumps({"status":"RUNNING","entry":'run_mutants.py'})+"\n");F=P/'independent'
assert P == R/"docs/gs-player-checker-tail-20261014", "formal script and source must share repository root"
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
source=(R/'server/GS/PlayerCheckerTail/Recovered_PlayerCheckerTail.cs').read_text()
assert hashlib.sha256(source.encode()).hexdigest()=='6ac7390d3f1426678e2eb66cab27ff5a401d4e4600c62c3675382c925e37a17f'
spec=importlib.util.spec_from_file_location('frozen_mutant_compare',F/'compare.py');compare=importlib.util.module_from_spec(spec);spec.loader.exec_module(compare)
expected={x['id']:x for x in json.loads((F/'EXPECTED.json').read_text())['cases']}
call='checkerCall.CallChecker52f74e(checked(player + CheckerOffset));'
link='memory.Write32(checked(player + LinkOffset), uint.MaxValue);'
second='uint second = memory.Read32(checked(player + CounterOffset));'
third='uint third = memory.Read32(checked(player + CounterOffset));'
def rep(old,new):
 assert source.count(old)==1,old
 return source.replace(old,new)
mutants=[
 ('unsigned_first_test',rep('if (unchecked((int)first) > 0)','if (first > 0u)'),'normal_p0_c80000000_l00000000'),
 ('collapsed_second_read',rep(second,'uint second = first;'),'tape_fresh_second_increase'),
 ('omitted_third_read',rep(third,'uint third = decremented;'),'tape_third_nonzero_after_zero_store'),
 ('skip_positive_post_decrement',rep('if (third == 0)','if (third > 0) return New_PlayerCheckerContinuation.EnclosingEpilogue4dcea0;\n            if (third == 0)'),'normal_p0_c00000002_l00000007'),
 ('decrement_nonpositive',rep('if (unchecked((int)first) > 0)','if (true)'),'normal_p0_c00000000_l00000000'),
 ('omit_link_write',rep(link,'// MUTANT omitted source link write'),'normal_p0_c00000001_l00000007'),
 ('reorder_link_write',rep(third,link+'\n            '+third).replace(link+' // 0x4dc7d7','// MUTANT moved link write before third read'),'normal_p0_c00000001_l00000007'),
 ('checker_on_zero',rep(link,link+'\n                '+call),'normal_p0_c00000001_l00000007'),
 ('wrong_checker_offset',rep('checked(player + CheckerOffset)); // 0x4dc7ea/7f3','checked(player + CheckerOffset + 8)); // MUTANT wrong opaque address'),'normal_p0_c00000000_l00000000'),
 ('checker_twice',rep(call,call+'\n        '+call),'normal_p0_c00000000_l00000000'),
 ('clear_pending_on_skip',rep(link,link+'\n                memory.Write32(checked(player + CheckerOffset + 0x1bcUL), 0);'),'normal_p0_c00000001_l00000007'),
 ('hidden_dedup',source.replace('public const ulong CounterOffset', 'private static readonly HashSet<ulong> Seen = new();\n    public const ulong CounterOffset').replace('uint first = memory.Read32', 'if (!Seen.Add(player)) return New_PlayerCheckerContinuation.AfterChecker4dc7f8;\n        uint first = memory.Read32'),'normal_three_explicit_entries'),
 ('rollback_after_callback_fault',rep(call,'try { '+call+' }\n        catch { memory.Write32(checked(player + CounterOffset), first); throw; }'),'checker_effect_throw')
]
results=[]
with (a.lock_root/'.sdk-owner.lock').open('a') as owner:
 fcntl.flock(owner,fcntl.LOCK_EX|fcntl.LOCK_NB);assert subprocess.run(['pgrep','-x','dotnet'],capture_output=True).returncode!=0,'another dotnet process'
 env=dict(os.environ,DOTNET_ROOT=str(S),DOTNET_CLI_HOME=str(O/'dotnet-home'),DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='true',MSBuildEnableWorkloadResolver='false',MSBUILDDISABLENODEREUSE='1',PYTHONDONTWRITEBYTECODE='1')
 for name,changed,designated in mutants:
  assert changed!=source and designated in expected
  M=O/name;(M/'module').mkdir(parents=True,exist_ok=True);(M/'harness').mkdir(exist_ok=True)
  (M/'module/Recovered_PlayerCheckerTail.cs').write_text(changed)
  shutil.copyfile(R/'server/GS/PlayerCheckerTail/GsFoundation.PlayerCheckerTail.csproj',M/'module/GsFoundation.PlayerCheckerTail.csproj')
  shutil.copyfile(R/'tests/GsPlayerCheckerTail/Program.cs',M/'harness/Program.cs')
  project=M/'harness/GsPlayerCheckerTail.csproj';project.write_text((R/'tests/GsPlayerCheckerTail/GsPlayerCheckerTail.csproj').read_text().replace('../../server/GS/PlayerCheckerTail/','../module/'))
  commands=[]
  def run(label,args,exitcode=0):
   q=subprocess.run(list(map(str,args)),cwd=M,env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT);(M/(label+'.log')).write_text(q.stdout);commands.append({'label':label,'command':list(map(str,args)),'exitCode':q.returncode});assert q.returncode==exitcode,(name,label,q.stdout[-5000:]);return q
  run('restore',[S/'dotnet','restore',project,'--configfile',P/'offline.NuGet.Config','--disable-parallel','-p:NuGetAudit=false','-p:BuildInParallel=false','-p:MSBuildEnableWorkloadResolver=false','-m:1'])
  run('build',[S/'dotnet','build',project,'--configuration','Release','--no-restore','-p:UseSharedCompilation=false','-p:BuildInParallel=false','-p:MSBuildEnableWorkloadResolver=false','-m:1'])
  actual=M/'actual.json'
  run('run',[S/'dotnet',M/'harness/bin/Release/net8.0/GsPlayerCheckerTail.dll',F/'INPUTS.json',actual,sha(F/'INPUTS.json')])
  run('compare',['python3',P/'compare_exact.py',F/'EXPECTED.json',actual],1)
  rows={x['id']:x for x in json.loads(actual.read_text())['cases']};assert len(rows)==len(expected)
  difference=compare.diff(expected[designated],rows[designated],designated);assert difference is not None,(name,'designated assertion survived')
  receipt={'name':name,'status':'BEHAVIORALLY_KILLED','designatedCase':designated,'designatedMismatch':difference,'compiled':True,'harnessExitCode':0,'actualCases':len(rows),'mutantSourceSha256':sha(M/'module/Recovered_PlayerCheckerTail.cs'),'mutantPeSha256':sha(M/'module/bin/Release/net8.0/GsFoundation.PlayerCheckerTail.dll'),'actualSha256':sha(actual),'commands':commands}
  (M/'RECEIPT.json').write_text(json.dumps(receipt,indent=2)+'\n');results.append(receipt);(O/'RESULT.json').write_text(json.dumps({'status':'PASS' if len(results)==len(mutants) else 'RUNNING','behavioralKills':len(results),'total':len(mutants),'mutants':results},indent=2)+'\n');print(name,'BEHAVIORALLY_KILLED',flush=True)
assert len(results)==13
