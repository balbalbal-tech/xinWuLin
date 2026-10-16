using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;

if(args.Length!=3)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),save=Path.GetFullPath(args[2]);
if(Directory.Exists(save))throw new IOException("fresh output required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string navigation=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();long milliseconds=0;int checks=0;
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,
    enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>milliseconds);
await using var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
    AdventureNavigationPath:navigation,MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,
        MobileNavigationPath:west,EnableBoundedPortalLifetimeTransfer:true)),clock);
void Check(bool v,string name){if(!v)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
void Until(Func<bool> done,string name)
{
    long end=Environment.TickCount64+8000;
    while(true){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();if(done())return;
        if(Environment.TickCount64>end)throw new TimeoutException(name+":"+client.Phase+":"+client.Failure);Thread.Yield();}
}
T Call<T>(ushort op,Versioned request)where T:Versioned
{
    string id=client.SendControl(op,request);T? reply=null;
    Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)reply=(T)r.Value;return reply is not null;},"control"+op);
    return reply!;
}
void Ready()
{
    Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(client.CompleteMapLoad(client.ScopeEpoch),"actual45");
    Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null,"actual42/56");
}
// Cache APIs below are the production query/receiver, not a test-created snapshot.
Check(client.LifeSkills.State==MobileLifeSkillLoadState.Unknown,"new cache unknown");
Check(!client.TryRequestLifeSkills(out _),"no selected owner cannot query");
await host.StartAsync();using var proxy=new QueryDelayProxy(host.Port);
Check(await client.ConnectAsync("127.0.0.1",proxy.Port),"actual TCP through delay proxy");
Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="life"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")}).Success,"actual account");
var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="技能空甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
Check(created.Accepted&&created.Saved,"actual fresh role saved");
Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,"actual selected role");Ready();
Check(client.LifeSkills.State==MobileLifeSkillLoadState.Unknown,"selection does not manufacture loaded empty");
Check(client.TryRequestLifeSkills(out ulong first)&&first!=0,"actual603 admitted");
Check(client.LifeSkills.State==MobileLifeSkillLoadState.Loading,"pending distinct from empty loaded");
Check(!client.TryRequestLifeSkills(out _),"duplicate query rejected");
Until(()=>client.LifeSkills.State==MobileLifeSkillLoadState.Loaded,"603 actual41");
Check(proxy.LastQuery is {QueryType:4} && proxy.LastQuery.Sequence==first&&proxy.LastQueryBytes==12,"actual603 full type4 U32 plus U64 payload");
Check(client.LifeSkills.Records.Count==0&&client.LifeSkills.Error==0,"actual saved complete Skills empty success");
Check(client.LifeSkills.CharacterId==created.CharacterId,"cache belongs to actual selected role");
Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual leave");
Check(client.LifeSkills.State==MobileLifeSkillLoadState.Unknown,"leave retires loaded cache");
Check(!client.TryRequestLifeSkills(out _),"retired character cannot query");
Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,"actual reselect");Ready();
Check(client.LifeSkills.State==MobileLifeSkillLoadState.Unknown,"reselect starts unloaded");
proxy.WithholdQuery=true;
Check(client.TryRequestLifeSkills(out ulong delayed)&&delayed>first,"second actual query monotonic SN");
Until(()=>proxy.Withheld==1,"actual603 withheld at transport");
milliseconds+=5001;client.Pump();
Check(client.LifeSkills.State==MobileLifeSkillLoadState.Error&&client.LifeSkills.Error!=0,"live connection timeout reports error rather than empty loaded");
Check(client.Phase==MobileBootstrapPhase.InMap,"query failure does not fabricate disconnect");
client.Disconnect();
Check(client.LifeSkills.State==MobileLifeSkillLoadState.Unknown,"disconnect retires failed cache");
Check(client.LifeSkills.Records.Count==0,"retired cache contains no records");
Console.WriteLine($"FINALPASS {checks} real Host603/facade lifecycle checks; empty authority only");
