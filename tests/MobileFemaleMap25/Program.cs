using System.Diagnostics;
using System.Reflection;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;

if(args.Length!=3)throw new ArgumentException("source-root maps-s-pak fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
Directory.CreateDirectory(output);int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){bool rejected=false;try{action();}catch(Exception e)when(e is ArgumentException or InvalidDataException){rejected=true;}Check(rejected,label);}
string navPath=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
var nav=NavigationMesh.Load(navPath);var metricNav=MetricNavigation.Load(navPath);
var projection=MobileBootstrapLaunch.ReadProjection(projectionPath);
var mobile=new MobileBootstrapOptions(projection,Audience:MobileBootstrapAudience.GodotFemaleMap25Admission);
BusinessServerOptions Options(string save,MobileBootstrapOptions? selected=null)=>new(business,save,args[1],0,AdventureNavigationPath:navPath,MobileBootstrap:selected??mobile);
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.FemaleProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",Path.Combine(output,"save"),"--adventure-navigation",navPath];
Check(MobileBootstrapLaunch.Parse(cli) is{Audience:MobileBootstrapAudience.GodotFemaleMap25Admission,MobileMapId:25},"explicit female CLI selects independent map25 audience");
Reject(()=>MobileBootstrapLaunch.Parse([..cli,"--mobile-map","8"]),"female CLI rejects map8");
foreach(var forbidden in new[]{mobile with{EnableMultiCornerPath=true},mobile with{EnableManualLevelUp=true},mobile with{EnableCombatPractice=true},mobile with{EnableWeaponSupply=true},mobile with{EnableOwnerHpAdmission=true},mobile with{MobileMapId=8}})
    Reject(()=>new BusinessServer(Options(Path.Combine(output,"forbidden"),forbidden)),"Host rejects nonbasic female option before save");
Check(!Directory.Exists(Path.Combine(output,"forbidden")),"invalid options made no save directory");
var emptyOld=Path.Combine(output,"ordinary-empty");using(var old=new BusinessStore(emptyOld)){}
var oldBytes=File.ReadAllBytes(Path.Combine(emptyOld,"business-world.json"));
Reject(()=>new BusinessStore(emptyOld,freshMobileNavigation:metricNav,femaleProfileEnabled:true),"existing ordinary even-empty save cannot enroll female profile");
Check(oldBytes.SequenceEqual(File.ReadAllBytes(Path.Combine(emptyOld,"business-world.json"))),"rejected old save bytes unchanged");
string save=Path.Combine(output,"save");MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotFemaleMap25Admission);
Reject(()=>MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission),"launch save marker cannot reopen female as male");
string user="female"+Guid.NewGuid().ToString("N")[..10],password=Guid.NewGuid().ToString("N");uint character=0;MetricPoint stopped=default;
BusinessServer? current=null;NewMobileRuntimeRegistry? registry=null;NewMobileRuntimeHandle? handle=null;object? gate=null;
MetricState? Actual(){lock(gate!)return handle is null?null:registry!.CaptureMetric(handle).State;}
int Queued(){lock(gate!)return handle is null?-1:registry!.InspectMetricQueue(handle).PendingCount;}
void Wait(MobileBootstrapClient client,Func<bool> done,string label,bool advance=false,int seconds=30)
{
    long end=Environment.TickCount64+seconds*1000L,last=Stopwatch.GetTimestamp();
    while(true){long now=Stopwatch.GetTimestamp();double dt=Stopwatch.GetElapsedTime(last,now).TotalSeconds;last=now;
        client.Pump();if(advance)client.AdvanceRepeated(dt);
        if(client.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected)throw new Exception(label+":"+client.Phase+":"+client.Failure+":"+current?.MobileBootstrapDiagnostics);
        if(done())return;if(Environment.TickCount64>end)throw new Exception(label+":timeout:"+client.Phase+":"+current?.MobileBootstrapDiagnostics);Thread.Sleep(2);}
}
T Call<T>(MobileBootstrapClient client,ushort op,Versioned request)where T:Versioned
{
    string id=client.SendControl(op,request);T? result=null;
    Wait(client,()=>{while(client.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)result=(T)reply.Value;return result is not null;},"control "+op);return result!;
}
MobileBootstrapClient Client()=>new(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,femaleProfile:true);
void Enter(MobileBootstrapClient client)
{
    Check(Call<ActionResult>(client,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual female character selected");
    Wait(client,()=>client.Phase==MobileBootstrapPhase.Loading,"44 load");Check(client.CompleteMapLoad(client.ScopeEpoch),"actual45 map ready");
    Wait(client,()=>client.Presentation.Hero is not null&&client.RepeatedPath is not null,"82/56 female hero");
    client.RepeatedPath!.SetNavigation(nav);Wait(client,()=>client.RepeatedPath.CanClick&&client.MovementWritesCompleted,"57 ready");
}
current=new BusinessServer(Options(save));gate=typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(current)!;
current.BeforeMobilePlayerPublishForTest=(r,h)=>{registry=r;handle=h;};
try
{
    Check(MobileFemaleProfilePolicy.Valid(current.Store.State.MobileFemaleProfile),"new world marker committed before role creation");
    current.StartAsync().GetAwaiter().GetResult();
    using(var legacy=new TcpClient())
    using(var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(15)))
    {
        legacy.ConnectAsync("127.0.0.1",current.Port).GetAwaiter().GetResult();
        T Raw<T>(ushort op,Versioned request)where T:Versioned
        {
            var id=Guid.NewGuid().ToString("N");
            FrameCodec.WriteJsonAsync(legacy.GetStream(),op,(object)(request with{RequestId=id}),timeout.Token).GetAwaiter().GetResult();
            var packet=FrameCodec.ReadAsync(legacy.GetStream(),timeout.Token).GetAwaiter().GetResult()??throw new Exception("raw unexpected EOF");
            var value=packet.Json<T>();if(value.RequestId!=id)throw new Exception("raw correlation");return value;
        }
        int count=current.Store.State.Accounts.Count;
        var denied=Raw<AuthResult>(Op.AuthRegister,new AuthRequest{Username="oldfemale",Password=password});
        Check(!denied.Success&&denied.Error=="mobile_female_profile_capability_mismatch"&&current.Store.State.Accounts.Count==count,"old peer denied before registration without receiving female82");
        Check(Raw<AuthResult>(Op.AuthRegister,new AuthRequest{Username="rawfemale",Password=password,FemaleProfile=true}).Success,"explicit raw female capability authenticated");
        var wrong=Raw<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="错误男性创建",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=1});
        Check(!wrong.Accepted&&wrong.Code=="adventure_policy_mismatch"&&current.Store.State.Characters.Count==0,"Host refuses male identity in female world before creation");
    }
    using var client=Client();Check(client.ConnectAsync("127.0.0.1",current.Port).GetAwaiter().GetResult(),"female peer TCP connected");
    var auth=Call<AuthResult>(client,Op.AuthRegister,new AuthRequest{Username=user,Password=password});
    Check(auth.Success&&auth.RuntimeMode==MobileBootstrapLaunch.FemaleProfile&&auth.FemaleProfileAccepted&&client.FemaleProfileAccepted,"actual bilateral independent capability");
    var catalog=Call<AdventureCreationCatalog>(client,AdventureOp.CreationCatalogRequest,new EmptyRequest());
    Check(catalog.CanCreate&&catalog.PolicyId==AdventureInitialPolicy.FemaleId&&catalog.PolicyVersion==2&&catalog.PolicySha256==AdventureInitialPolicy.FemaleSha256&&catalog.Choices.Count==1&&catalog.Choices[0] is{AppearanceId:10212,Gender:"female"},"actual catalog exposes exact original business female policy only");
    string intent=Guid.NewGuid().ToString("N");
    var request=new AdventureCreateRequest{CreationId=intent,Name="女侠移动测试",AppearanceId=10212,Gender="female",PolicyId=catalog.PolicyId,PolicyVersion=catalog.PolicyVersion};
    var created=Call<AdventureCreateResult>(client,AdventureOp.Create,request);character=created.CharacterId;
    Check(created.Accepted&&created.Saved&&character>0,"fresh female role saved");
    var replay=Call<AdventureCreateResult>(client,AdventureOp.Create,request);
    Check(replay.Accepted&&replay.WasReplay&&replay.CharacterId==character&&current.Store.State.Characters.Count==1,"creation nonce replay preserves actual identity");
    var player=current.Store.State.AdventurePlayers[character];
    Check(player.AppearanceId==10212&&player.Gender=="female"&&AdventureInitialPolicy.SourceSex(player.Gender)==2&&player.PolicyId==AdventureInitialPolicy.FemaleId&&player.PolicySha256==AdventureInitialPolicy.FemaleSha256,"persisted original female creation identity remains unchanged");
    Check(!MobileRuntimePolicy.BaseEligible(current.Store.State,character,true)&&MobileFemaleProfilePolicy.Eligible(current.Store.State,character)&&current.Store.State.MobileMetricRecords[character].GrowthPolicy is null,"male admission remains false and female has no Growth policy");
    Check(player.Inventory.Items.Count==0&&player.Inventory.Equipment.Count==0&&current.Store.State.MobileEquipmentPreviews.Count==0&&current.Store.State.MobileWeaponSupplies is null&&current.Store.State.Gameplay.Actors[character].Skills.Count==0,"no old six equipment, supply receipt or learned skill");
    Enter(client);
    var hero=client.Presentation.Hero!;
    Check(hero.AppearanceId==10212&&hero.Gender=="female"&&hero.ModelPath.EndsWith("player_unity_10212.gltf",StringComparison.Ordinal)&&client.Objects[client.HeroGuid].Body is HeroCreateBody{Player.CreateConfigId:10212},"real own82 and immutable presentation carry female10212");
    Check(hero.Hp==100&&hero.MaxHp==100&&hero.Mp==100&&hero.MaxMp==100&&hero.Ap==100&&hero.MaxAp==100&&client.Presentation.Npcs.Count==0,"NEW100 HP MP AP and no static NPC projection");
    using(var other=Client())
    {
        Check(other.ConnectAsync("127.0.0.1",current.Port).GetAwaiter().GetResult(),"second connection for capacity check");
        Check(Call<AuthResult>(other,Op.AuthRegister,new AuthRequest{Username="other"+Guid.NewGuid().ToString("N")[..8],Password=password}).Success,"second account authenticated");
        var second=Call<AdventureCreateResult>(other,AdventureOp.Create,request with{CreationId=Guid.NewGuid().ToString("N"),Name="女侠容量检查"});
        Check(second.Accepted,"second stored role created without second runtime");
        var refused=Call<ActionResult>(other,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=second.CharacterId});
        Check(!refused.Success&&refused.Error==MobileSelectionAdmission.CapacityReached&&current.MobilePlayerLinkCount==1,"single-player capacity unchanged");
    }
    var start=Actual()!.Position;
    var near=new[]{new MetricPoint(start.X+1,start.Z),new MetricPoint(start.X-1,start.Z),new MetricPoint(start.X,start.Z+1),new MetricPoint(start.X,start.Z-1)}.First(p=>metricNav.ContainsSegment(start,p));
    Check(client.RequestRepeatedPath(new((float)near.X,0,(float)near.Z)),"actual female movement47 queued on real map25");
    Wait(client,()=>client.RepeatedPath is{Motion.Moving:false}&&client.MovementWritesCompleted&&Actual() is{Moving:false}&&Queued()==0,"female movement then49",advance:true);
    stopped=Actual()!.Position;
    Check(MetricPoint.Distance(start,stopped)>.25&&Queued()==0,"real held owner moved and terminal FIFO drained");
    var record=current.Store.State.MobileMetricRecords[character];
    Check(MobileMetricStorePolicy.Point(record)==stopped&&MobileMetricStorePolicy.Mirror(stopped)==current.Store.State.AdventurePlayers[character].Position,"metric authority and business mirror saved together");
    var oldPath=client.RepeatedPath!;Check(Call<ActionResult>(client,Op.CharacterLeave,new EmptyRequest()).Success&&oldPath.IsRetired,"leave retires old female path lease");
}
finally{current.DisposeAsync().AsTask().GetAwaiter().GetResult();}
string world=Path.Combine(save,"business-world.json");byte[] before=File.ReadAllBytes(world);
Reject(()=>new BusinessStore(save,freshMobileNavigation:metricNav),"female stored world requires explicit profile at cold open");
Check(before.SequenceEqual(File.ReadAllBytes(world)),"wrong-cap cold open does not rewrite world");
current=new BusinessServer(Options(save));gate=typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(current)!;handle=null;registry=null;
current.BeforeMobilePlayerPublishForTest=(r,h)=>{registry=r;handle=h;};
try
{
    Check(MobileMetricStorePolicy.Point(current.Store.State.MobileMetricRecords[character])==stopped,"cold load retains exact saved metric bits");
    current.StartAsync().GetAwaiter().GetResult();using var client=Client();
    Check(client.ConnectAsync("127.0.0.1",current.Port).GetAwaiter().GetResult(),"cold female TCP connected");
    var auth=Call<AuthResult>(client,Op.AuthLogin,new AuthRequest{Username=user,Password=password});
    Check(auth.Success&&auth.FemaleProfileAccepted,"cold login retains independent profile");Enter(client);
    Check(Actual()!.Position==stopped&&client.Presentation.Hero is{AppearanceId:10212,Gender:"female",Hp:100,MaxHp:100},"cold actual creation restores female identity and authoritative position");
    File.WriteAllText(Path.Combine(output,"observed-female-profile.json"),JsonSerializer.Serialize(new{checks,character,stopped,hero=client.Presentation.Hero,marker=current.Store.State.MobileFemaleProfile}));
}
finally{current.DisposeAsync().AsTask().GetAwaiter().GetResult();}
Console.WriteLine($"PASS {checks} female map25 profile/store/actual TCP checks; no combat, cross-map, equipment or GUI validation");
