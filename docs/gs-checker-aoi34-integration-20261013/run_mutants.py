#!/usr/bin/env python3
"""Compile ten real production mutants; each must run successfully then differ semantically.
The candidate harness only receives one frozen-input case. Expected is read afterwards
by the comparator, never forwarded to compilation, production or the harness.
"""
import argparse,fcntl,gzip,hashlib,importlib.util,json,os,pathlib,shutil,subprocess,sys
P=pathlib.Path(__file__).resolve().parent
A='server/GS/Aoi34Fanout/Recovered_Aoi34Fanout.cs'
D='server/GS/CheckerDrain/Recovered_CheckerDrain.cs'
C='server/GS/CheckerComposition/Recovered_CheckerComposition.cs'
def replace(text,old,new,count=1):
 assert text.count(old)>=count,('missing mutation anchor',old);return text.replace(old,new,count)
def mutant(name,text):
 if name=='bypass_real_aoi':return replace(text,'=> fanout.Recovered_FanoutConstructedNpc64844a(netCommandIdentity, npcIdentity, packet, length, budget);','{ }')
 if name=='wrong_advanced_slot_route':return replace(text,'nextSlot == 1 ? CheckerDrainRoute.Aoi','nextSlot == 0 ? CheckerDrainRoute.Aoi')
 if name=='clone_each_recipient':return replace(text,'sender.DirectSender130b20(capturedSender, sendLink, packet, length)','sender.DirectSender130b20(capturedSender, sendLink, packet.ToArray(), length)',2)
 if name=='reset_budget_each_region':return replace(text,'        ulong node = Recovered_Next4f230c(New_Address(region, 0xc8));','        remaining = 100;\n        ulong node = Recovered_Next4f230c(New_Address(region, 0xc8));')
 if name=='reset_budget_second_list':return replace(text,'        node = Recovered_Next4f230c(New_Address(region, 0xf8));','        remaining = 100;\n        node = Recovered_Next4f230c(New_Address(region, 0xf8));')
 if name=='filtered_body_free_budget':return replace(text,'            --remaining;','            if (eligible || receiverNpc == sourceNpc) --remaining;')
 if name=='skip_heads_at_zero_budget':return replace(text,'        ulong node = Recovered_Next4f230c(New_Address(region, 0xc8));','        if (remaining <= 0) return;\n        ulong node = Recovered_Next4f230c(New_Address(region, 0xc8));')
 if name=='miss_recipient_link_reread':
  text=replace(text,'int sendLink = unchecked((int)memory.Read32(New_Address(player, 0x2fc)));','int sendLink = link;')
  return replace(text,'int sendLink = unchecked((int)memory.Read32(New_Address(recipient, 0x150)));','int sendLink = link;')
 if name=='clear_pending_in_finally':return replace(text,'            dispatch34(npc, count, route, checker.Slice(PendingPairsOffset, 4 * count));','            try { dispatch34(npc, count, route, checker.Slice(PendingPairsOffset, 4 * count)); }\n            finally { checker[PendingCountOffset] = 0; }')
 if name=='defer_immediate88':
  text=replace(text,'    private readonly Memory<byte> checker;','    private readonly Memory<byte> checker;\n    private readonly List<Action> delayed = new();')
  text=replace(text,'new RawSlot7Route(memory, boundaries);','new RawSlot7Route(memory, boundaries, delayed);')
  text=replace(text,'public CheckerTickOutcome RunOnce() => drain.Recovered_RunOnce(checker.Span);','public CheckerTickOutcome RunOnce() { var result = drain.Recovered_RunOnce(checker.Span); foreach (var send in delayed) send(); delayed.Clear(); return result; }')
  text=replace(text,'        public RawSlot7Route(IRecovered_CheckerRawMemory memory, IExternal_CheckerRoutingBoundaries boundaries)\n            => (this.memory, this.boundaries) = (memory, boundaries);','        private readonly List<Action> delayed;\n        public RawSlot7Route(IRecovered_CheckerRawMemory memory, IExternal_CheckerRoutingBoundaries boundaries, List<Action> delayed)\n            => (this.memory, this.boundaries, this.delayed) = (memory, boundaries, delayed);')
  return replace(text,'return (int link, ReadOnlySpan<byte> packet) =>\n                boundaries.DirectSender130b20(capturedSender, link, packet, packet.Length);','return (int link, ReadOnlySpan<byte> packet) => { byte[] bytes = packet.ToArray(); delayed.Add(() => boundaries.DirectSender130b20(capturedSender, link, bytes, bytes.Length)); return 0; };')
 raise AssertionError(name)
SPECS=[('bypass_real_aoi',A,'source','all10_three_cycles_real_aoi'),('wrong_advanced_slot_route',D,'source','all10_three_cycles_real_aoi'),('clone_each_recipient',A,'source','aoi_self_identity_and_secondary_gates'),('reset_budget_each_region',A,'source','budget100_filtered_body_prefix_later_heads'),('reset_budget_second_list',A,'source','budget100_filtered_body_prefix_later_heads'),('filtered_body_free_budget',A,'source','budget100_filtered_body_prefix_later_heads'),('skip_heads_at_zero_budget',A,'source','budget100_filtered_body_prefix_later_heads'),('miss_recipient_link_reread',A,'source','aoi_self_identity_and_secondary_gates'),('clear_pending_in_finally',D,'instrumentation','NEW_nonnull_modifier_retains_sent_prefix'),('defer_immediate88',C,'source','slot7_direct88_then_self34_then_aoi')]
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def rows(p):
 with gzip.open(p,'rt') as f:
  for line in f:yield json.loads(line)
def main():
 ap=argparse.ArgumentParser();ap.add_argument('--root',required=True,type=pathlib.Path);ap.add_argument('--sdk',required=True,type=pathlib.Path);ap.add_argument('--out',required=True,type=pathlib.Path);ap.add_argument('--lock-root',required=True,type=pathlib.Path);a=ap.parse_args();R=a.root.resolve();S=a.sdk.resolve();O=a.out.resolve();O.mkdir(parents=True,exist_ok=True);F=P/'oracle'
 subprocess.run([sys.executable,str(F/'verify_oracle.py'),'--portable'],check=True)
 manifest=json.loads((P/'DEPENDENCIES.json').read_text())
 for x in manifest['files']:assert sha(R/x['path'])==x['sha256'],x['path']
 spec=importlib.util.spec_from_file_location('oracle_compare',F/'verify_oracle.py');v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
 env=dict(os.environ,DOTNET_ROOT=str(S),DOTNET_CLI_HOME=str(O/'dotnet-home'),DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',MSBuildEnableWorkloadResolver='false',MSBUILDDISABLENODEREUSE='1',PYTHONDONTWRITEBYTECODE='1')
 results=[]
 with (a.lock_root/'.sdk-owner.lock').open('a') as owner:
  fcntl.flock(owner,fcntl.LOCK_EX|fcntl.LOCK_NB);assert subprocess.run(['pgrep','-x','dotnet'],capture_output=True).returncode!=0
  for name,path,group,case in SPECS:
   W=O/name;W.mkdir(parents=True,exist_ok=True)
   for x in manifest['files']:
    p=W/x['path'];p.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(R/x['path'],p)
   p=W/path;p.write_text(mutant(name,p.read_text()));changed=sha(p);assert changed!=sha(R/path)
   config=W/'offline.NuGet.Config';config.write_text('<configuration><packageSources><clear /></packageSources></configuration>\n')
   inp=W/'input.jsonl.gz';fixture=next(x for x in rows(F/(group+'.inputs.jsonl.gz')) if x['id']==case)
   with gzip.open(inp,'wt') as f:f.write(json.dumps(fixture,separators=(',',':'))+'\n')
   project=W/'tests/GsCheckerAoi34Integration/GsCheckerAoi34Integration.csproj';dot=S/'dotnet';actual=W/'actual.jsonl.gz';cmds=[]
   def run(label,args):
    args=list(map(str,args));r=subprocess.run(args,cwd=W,env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT);(W/(label+'.log')).write_text(r.stdout);cmds.append({'label':label,'exit_code':r.returncode});assert r.returncode==0,(name,label,r.stdout[-4000:])
   run('restore',[dot,'restore',project,'--configfile',config,'--disable-parallel','-p:NuGetAudit=false','-p:MSBuildEnableWorkloadResolver=false','-m:1'])
   run('build',[dot,'build',project,'--configuration','Release','--no-restore','-p:UseSharedCompilation=false','-p:BuildInParallel=false','-p:MSBuildEnableWorkloadResolver=false','-m:1'])
   exe=W/'tests/GsCheckerAoi34Integration/bin/Release/net8.0/GsCheckerAoi34Integration.dll';run('actual',[dot,exe,inp,actual,sha(inp)])
   # Only after successful actual generation does the independent comparator read expected.
   expected=next(x for x in rows(F/(group+'.expected.jsonl.gz')) if x['id']==case);got=list(rows(actual));assert len(got)==1
   delta=v.diff(expected,got[0]);assert delta is not None,('SURVIVED',name)
   results.append({'mutant':name,'case':case,'source':path,'original_sha256':sha(R/path),'mutant_sha256':changed,'commands':cmds,'semantic_mismatch':delta,'killed':True});print(name,'KILLED',delta,flush=True)
 (O/'RESULT.json').write_text(json.dumps({'result':'PASS','mutants':results},indent=2)+'\n')
if __name__=='__main__':main()
