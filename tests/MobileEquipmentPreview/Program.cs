using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
if(args.Length!=3)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string nav=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
MobileBootstrapLaunch.PrepareSaveDirectory(output,MobileBootstrapAudience.GodotEquipmentPreviewAdmission);
var clock=new TestClock();
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),output,args[1],0,AdventureNavigationPath:nav,
    MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentPreviewAdmission)),clock);
var clients=new List<MobileBootstrapClient>();int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception("ASSERT:"+label);checks++;}
void Until(Func<bool> done,string label)
{
    long end=Environment.TickCount64+8000;
    while(true){clock.Advance(56);host.PollMobileBootstrapOnce();foreach(var c in clients)c.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+string.Join(";",clients.Select(c=>$"{c.Phase}/{c.Failure}")));Thread.Yield();}
}
T Call<T>(MobileBootstrapClient c,ushort opcode,Versioned request)where T:Versioned
{
    string id=c.SendControl(opcode,request);T? reply=null;
    Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)reply=(T)r.Value;return reply is not null;},"control");return reply!;
}
MobileBootstrapClient Connect(string account,string password,bool register)
{
    var c=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentPreview:true,monotonicMilliseconds:()=>0);clients.Add(c);
    Check(c.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"connect");
    Check(Call<AuthResult>(c,register?Op.AuthRegister:Op.AuthLogin,new AuthRequest{Username=account,Password=password}).Success,"authentication");return c;
}
uint Create(MobileBootstrapClient c,string name)
{
    var r=Call<AdventureCreateResult>(c,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
    Check(r.Accepted&&r.Saved,"create");return r.CharacterId;
}
void Select(MobileBootstrapClient c,uint id)
{
    Check(Call<ActionResult>(c,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success,"select");
    Until(()=>c.Phase==MobileBootstrapPhase.Loading,"44");Check(c.CompleteMapLoad(c.ScopeEpoch),"45");
    Until(()=>c.Phase==MobileBootstrapPhase.InMap&&c.RepeatedPath is not null,"Hero82");
}
PlayerCreateBody? Remote(MobileBootstrapClient c,uint id)=>c.RemotePlayerScope?.Registry.FindController(ObjGuid.Create(id,11))?.Snapshot().Body as PlayerCreateBody;
void Change(MobileBootstrapClient c,ushort op,uint source,uint target=uint.MaxValue)
{
    var state=c.EquipmentState??throw new InvalidOperationException("equipment state missing");
    var item=state.Items.Single(i=>i.Storage==(op==98?1:0)&&i.Slot==source);
    Check(c.RequestEquipment(state,item),"actual shared UI request");
}
await host.StartAsync();
try
{
    var a=Connect("preview_a","preview-password-a",true);Create(a,"UnusedA");uint aid=Create(a,"PreviewA");
    var b=Connect("preview_b","preview-password-b",true);Create(b,"UnusedB");uint bid=Create(b,"PreviewB");
    Check(aid==2&&bid==4,"public IDs differ from runtime slots");Select(a,aid);Select(b,bid);
    Until(()=>Remote(a,bid) is not null&&Remote(b,aid) is not null,"mutual82");
    Check(host.Store.State.MobileEquipmentPreviews[aid].Items.Count==6,"six persistent items");
    Change(a,98,0);Until(()=>a.EquipmentState is {Busy:false}&&Remote(b,aid)?.Player.VisibleEquipment.Any(e=>e.Slot==10&&e.Item.TypeId==1001)==true,"weapon417");
    Check(host.Store.State.MobileEquipmentPreviews[aid].Equipment[10]==7,"real owned item equipped");
    Change(a,98,5);Until(()=>a.EquipmentState is {Busy:false}&&Remote(b,aid)?.Player.VisibleEquipment.Count==2,"armor417");
    Check(Remote(b,aid)!.Player.VisibleEquipment.Single(e=>e.Slot==2).Item.TypeId==7595,"actual armor type");
    Change(a,98,2);Until(()=>a.EquipmentState is {Busy:false}&&Remote(b,aid)?.Player.VisibleEquipment.Any(e=>e.Slot==10&&e.Item.TypeId==2249)==true,"replacement417");
    Check(host.Store.State.MobileEquipmentPreviews[aid].Bag[2]==7,"old weapon returned by swap");
    Change(a,100,10);Until(()=>a.EquipmentState is {Busy:false}&&Remote(b,aid)?.Player.VisibleEquipment.Count==1,"unequip417");
    Check(!host.Store.State.MobileEquipmentPreviews[aid].Equipment.ContainsKey(10),"weapon cleared");
    Check(Call<ActionResult>(b,Op.CharacterLeave,new EmptyRequest()).Success,"observer leave");Select(b,bid);
    Until(()=>Remote(b,aid) is not null,"fresh observer82");
    Check(Remote(b,aid)!.Player.VisibleEquipment.Single().Item.TypeId==7595,"repeated82 current armor");
    using(var durable=System.Text.Json.JsonDocument.Parse(File.ReadAllBytes(Path.Combine(output,"business-world.json"))))
    {
        var equipment=durable.RootElement.GetProperty("MobileEquipmentPreviews").GetProperty(aid.ToString()).GetProperty("Equipment");
        Check(equipment.EnumerateObject().Count()==1&&equipment.GetProperty("2").GetUInt32()==12,"durable actual armor and unequip");
    }
    Console.WriteLine($"PASS {checks} actual two-account preview checks; full UI/rendering not exercised here");
}
finally {foreach(var c in clients)c.Dispose();await host.DisposeAsync();}
