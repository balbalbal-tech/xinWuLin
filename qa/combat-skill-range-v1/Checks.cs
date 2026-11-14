using Jianxia2.Shared;using Jianxia2.Client.Business;using Jianxia2.BusinessHost;using Jianxia2.BusinessHost.CombatTest;
static class Checks {
 static void Need(bool b,string name){if(!b)throw new Exception(name);Console.WriteLine("PASS "+name);}
 static CombatTestSkillRangeReply Reply(CombatTestSkillRangeRequest q)=>new(){RequestId=q.RequestId,Accepted=true,Saved=true,CharacterId=q.CharacterId,Generation=q.Generation,SkillSession=q.SkillSession,Revision=q.Revision,ContentSha256=q.ContentSha256,CatalogSha256=q.CatalogSha256,RulesSha256=q.RulesSha256,SkillId=q.SkillId,Level=q.Level,TargetRange=2.5};
 static void Main(){
  var c=new CombatTestSkillRangeCache();Need(c.Begin(35,1,0)==null,"no scope sends nothing");
  var s=new CombatTestSkillRangeCache.Scope("owner",1,1,new('a',32),1,new('d',64),new('b',64),new('c',64));c.SetScope(s);
  var q=c.Begin(35,1,0)!;Need(q is not null&&c.Begin(35,1,0)==null,"single independent request");
  Need(!c.Observe(Reply(q!) with{RequestId=new('e',32)})&&c.Pending==q,"foreign response leaves pending");
  Need(c.Observe(Reply(q!))&&c.Read(35,1)?.Range==2.5&&!c.CanQuery(35,1),"exact reply cached once");
  c.SetScope(s with{Rules=new('f',64)});Need(c.Read(35,1)==null,"rule identity retires cached range");
  q=c.Begin(35,1,100)!;c.Tick(5099);Need(c.Pending is not null,"before timeout retains");c.Tick(5100);Need(c.Pending is null&&c.Read(35,1)?.Code=="timeout"&&!c.CanQuery(35,1),"timeout does not retry");
  c.SetScope(s);q=c.Begin(35,1,0)!;c.Observe(Reply(q) with{TargetRange=double.NaN});Need(c.Read(35,1)?.Range is null,"nonfinite rejected");
  c.SetScope(s with{Owner="next"});for(int i=1;i<=64;i++){c.Begin(i,1,0);c.Fail("unavailable");}Need(!c.CanQuery(65,1),"64 entry budget");
  var skill=new CombatTestSkillSnapshot{SkillId=35,Level=1,Executable=true,ExecutionKind="test-proxy-single-impact",UnavailableCode="",SourceClientSkillId=1,CooldownMs=1000};
  var data=CombatTestSkillSyncCodec.Encode(new[]{skill});var hash=CombatTestSkillSyncCodec.Hash(data);c.SetScope(s with{Hash=hash});q=c.Begin(35,1,0)!;
  var host=new BusinessServer();var peer=new BusinessServer.Peer{SkillSync=new(q.SkillSession,q.Revision,hash)};host.Setup(false,new[]{skill});Need(host.Query(q,peer)?.Code=="combat_test_range_disabled"&&host.Reads==0,"server opt-in off before parsing");
  host.Setup(true,new[]{skill});var original=peer.SkillSync;Need(host.Query(q,peer)?.TargetRange==2.5&&ReferenceEquals(original,peer.SkillSync)&&host.AuthChecks==2,"read handler preserves stream");
  Need(host.Query(q with{ContentSha256=new('e',64)},peer)?.Accepted==false,"stale stream rejected");host.Authorized=false;Need(host.Query(q,peer)?.Accepted==false,"authority rejection");
 }
}
