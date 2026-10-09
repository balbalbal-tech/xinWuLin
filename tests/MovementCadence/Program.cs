using System.Text.Json;
using System.Reflection;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
OnlineState Seed()
{
    var state = new OnlineState { NextCharacterId = 2 };
    state.Characters[1] = new(1, "movement-test", "步行回归", AdventureInitialPolicy.ProvenanceKind,
        AdventureInitialPolicy.Provenance, []);
    state.AdventurePlayers[1] = AdventureInitialPolicy.NewPlayer(1, DateTimeOffset.UnixEpoch, 1011, "male");
    state.Accounts["movement-test"] = new() { Username = "movement-test", Salt = Convert.ToBase64String(new byte[16]), PasswordHash = Convert.ToBase64String(new byte[32]) };
    string nonce = new('a', 64);
    state.AdventureCreations[AdventureInitialPolicy.CreationKey("movement-test", nonce)] = new()
    {
        Account = "movement-test", NonceSha256 = nonce, RequestSha256 = AdventureInitialPolicy.RequestDigest("步行回归", 1011, "male"),
        Name = "步行回归", CharacterId = 1, CharacterGeneration = 1, AppearanceId = 1011, Gender = "male",
        PolicyId = AdventureInitialPolicy.Id, PolicySha256 = AdventureInitialPolicy.Sha256, CreatedUtc = DateTimeOffset.UnixEpoch
    };
    var position = state.AdventurePlayers[1].Position;
    state.Gameplay.Actors[1] = new()
    {
        Id = 1, Generation = 1, Revision = 1, Map = position.Map, X = position.ScriptX, Y = position.ScriptY,
        Level = 1, Potential = 0, Skills = [], Economy = new() { Cash = 0, ForgetTask1941 = 0, Skill3Recipes = [] },
        Travel = new() { FightState = 0, PartyId = null, InteractionDomain = "owned-npc-only" }
    };
    return state;
}
string root=Path.GetFullPath(args[0]);var nav=AdventureNavigation.Load(Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"));int checks=0;void Check(bool b,string name){checks++;if(!b)throw new Exception(name);}HashSet<uint> online=[1];
AdventureMoveRequest Request(AdventureMovementState b,long sequence=1,string key="li-feng-shou") {var target=AdventureNavigation.Npcs.Single(n=>n.Key==key).Position;return new(){RequestId=Guid.NewGuid().ToString("N"),CharacterId=1,CharacterGeneration=b.CharacterGeneration,Session=b.Session,PolicyId=b.PolicyId,PolicyVersion=b.PolicyVersion,Sequence=sequence,TargetX=target.X,TargetZ=target.Z};}
double Distance(AdventurePosition a,AdventurePosition b)=>AdventureNavigation.Distance(AdventureNavigation.Project(a),AdventureNavigation.Project(b));
object Session(AdventureMovementService svc){var sessions=(System.Collections.IDictionary)typeof(AdventureMovementService).GetField("_sessions",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(svc)!;return sessions[(uint)1]!;}
double Credit(AdventureMovementService svc){var session=Session(svc);return (double)session.GetType().GetField("PendingMoveSeconds",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(session)!;}
foreach(double ms in new[]{99.9,100,101,200}){
 var c=new Clock();var s=Seed();int saves=0;var svc=new AdventureMovementService(s,nav,()=>saves++,_=>null,c);var b=svc.Bind(1,10);Check(svc.Move(1,10,Request(b)).Accepted,"start");double total=0;
 for(int i=0;i<40;i++){var old=s.AdventurePlayers[1].Position;c.Advance(ms);svc.Tick(online);double step=Distance(old,s.AdventurePlayers[1].Position);total+=step;Check(step<=.400001,"per_call_cap");Check(total<=c.Seconds*4+.0001,"tolerance_no_time_minted");Check(Credit(svc)>=0&&Credit(svc)<=.100001,"bounded_credit_after_consumption");var once=s.AdventurePlayers[1].Position;int savesOnce=saves;for(int j=0;j<10;j++)svc.Tick(online);Check(s.AdventurePlayers[1].Position==once&&saves==savesOnce,"same_timestamp_no_catchup");Check(svc.State(1,10)!.Moving,"early_phase_is_not_clock_reversal");}
 if(ms==100||ms==101)Check(saves==40,"nominal_no_lost_callbacks");
}
// Nonzero time spent inside Tick used to make the next checkpoint gate reject.
{
 var c=new Clock{ReadCostTicks=1000};var s=Seed();int saves=0;var svc=new AdventureMovementService(s,nav,()=>saves++,_=>null,c);var b=svc.Bind(1,10);Check(svc.Move(1,10,Request(b)).Accepted,"readcost_start");
 for(int i=1;i<=50;i++){c.SetMilliseconds(i*100);svc.Tick(online);}Check(saves==50,"healthy_checkpoint_timestamp_does_not_gate_motion");
}
// Actual jitter about a fixed period does not permanently move the phase.
{
 var c=new Clock();var s=Seed();int saves=0;var svc=new AdventureMovementService(s,nav,()=>saves++,_=>null,c);var b=svc.Bind(1,10);Check(svc.Move(1,10,Request(b)).Accepted,"jitter_start");
 for(int i=1;i<=60;i++){c.SetMilliseconds(i*100+new[]{0d,.8,-.8,.4,-.4}[i%5]);svc.Tick(online);}Check(saves==60,"sub_ms_jitter_no_gate_loss");
}
{
 var c=new Clock();var s=Seed();bool fail=false;int saves=0;var svc=new AdventureMovementService(s,nav,()=>{saves++;if(fail)throw new IOException("injected");},_=>null,c);var b=svc.Bind(1,10);Check(svc.Move(1,10,Request(b)).Accepted,"longstall_start");var old=s.AdventurePlayers[1].Position;c.Advance(30000);svc.Tick(online);Check(Distance(old,s.AdventurePlayers[1].Position)<=.400001,"longstall_one_step");Check(Credit(svc)<=.100001,"longstall_debt_bounded");
 Check(svc.Move(1,10,Request(b,2,"wang-ye-wei")).Accepted,"new_destination");Check(Credit(svc)==0,"destination_discards_credit");c.Advance(200);svc.Tick(online);Check(Credit(svc)>.09,"credit_exists_before_stop");
 var stop=new AdventureStopRequest{RequestId=Guid.NewGuid().ToString("N"),CharacterId=1,CharacterGeneration=b.CharacterGeneration,Session=b.Session,PolicyId=b.PolicyId,PolicyVersion=b.PolicyVersion,Sequence=3};Check(svc.Stop(1,10,stop).Accepted,"stop");Check(Credit(svc)==0,"stop_discards_credit");old=s.AdventurePlayers[1].Position;c.Advance(30000);svc.Tick(online);Check(old==s.AdventurePlayers[1].Position,"stopped_does_not_resume");
 Check(svc.Move(1,10,Request(b,4)).Accepted,"failedsave_start");fail=true;c.Advance(200);svc.Tick(online);old=s.AdventurePlayers[1].Position;long revision=s.AdventurePlayers[1].Revision;Check(!svc.IsSaved&&!svc.State(1,10)!.Moving&&Credit(svc)==0,"failedsave_freezes_and_discards_credit");int attempts=saves;for(int i=0;i<20;i++){c.Advance(1);svc.Checkpoint();}Check(saves==attempts,"retry_throttled");fail=false;c.Advance(100);svc.Tick(online);Check(svc.IsSaved&&old==s.AdventurePlayers[1].Position&&revision==s.AdventurePlayers[1].Revision&&!svc.State(1,10)!.Moving,"retry_saves_exact_prefix_no_replay");
 Check(svc.Move(1,10,Request(b,5)).Accepted,"authority_change_start");c.Advance(200);svc.Tick(online);s.AdventurePlayers[1].Revision++;c.Advance(100);svc.Tick(online);Check(Credit(svc)==0&&!svc.State(1,10)!.Moving,"authority_change_clears_credit");svc.Unbind(1,10);var b2=svc.Bind(1,11);Check(Credit(svc)==0&&b2.Session!=b.Session,"relogin_discards_credit");
}
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,scope="production scheduler negative and timing cases"}));
sealed class Clock:TimeProvider{private long stamp;public long ReadCostTicks;public override long TimestampFrequency=>TimeSpan.TicksPerSecond;public override long GetTimestamp(){long now=stamp;stamp+=ReadCostTicks;return now;}public double Seconds=>stamp/(double)TimeSpan.TicksPerSecond;public void Advance(double ms)=>stamp+=(long)Math.Round(ms*TimeSpan.TicksPerMillisecond);public void SetMilliseconds(double ms)=>stamp=(long)Math.Round(ms*TimeSpan.TicksPerMillisecond);}
