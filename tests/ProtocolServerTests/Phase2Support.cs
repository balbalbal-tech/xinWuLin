using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared;
using Jianxia2.Server;

static class Phase2
{
    public static PlayerState Self(WorldSnapshot s)=>s.Players.Single(p=>p.Id==s.SelfId);
    public static async Task<SocialState> Social(TcpPeer p)=>(await p.Request(SocialOp.StateRequest,new EmptyRequest())).Json<SocialState>();
    public static async Task<(TcpPeer Peer,uint Id)> Character(Fixture f,string account,string name)
    {var p=await f.Peer();await p.Register(account);uint id=await p.Create(name);await p.Select(id);return(p,id);}
    public static async Task<TcpPeer> Login(Fixture f,string account,uint id)
    {var p=await f.Peer();Check.True((await p.Request(Op.AuthLogin,new AuthRequest{Username=account,Password=Fixture.Password})).Json<AuthResult>().Success,"Fixture password login");await p.Select(id);return p;}
    public static async Task<TradeState> Trade(TcpPeer from,TcpPeer to,uint recipient,bool waitRate=true)
    {
        if(waitRate)await Task.Delay(1050);
        Check.Success(await from.Action(SocialOp.TradeInvite,new SocialTargetRequest{TargetCharacterId=recipient}),"Invite trade");
        var t=(await Social(to)).Trade!;Check.True(t!=null&&t.Status=="invited","Trade requires explicit recipient acceptance");
        Check.Success(await to.Action(SocialOp.TradeRespond,new SocialInvitationResponse{InvitationId=t!.TradeId,Accept=true}),"Recipient accepts trade");return (await Social(to)).Trade!;
    }
    public static async Task Party(TcpPeer leader,TcpPeer recipient,uint target,bool waitRate=true)
    {
        if(waitRate)await Task.Delay(1050);
        Check.Success(await leader.Action(SocialOp.PartyInvite,new SocialTargetRequest{TargetCharacterId=target}),"Invite party member");
        var invitation=(await Social(recipient)).PartyInvitations.Single(x=>x.ToCharacterId==target);
        Check.Success(await recipient.Action(SocialOp.PartyRespond,new SocialInvitationResponse{InvitationId=invitation.InvitationId,Accept=true}),"Recipient accepts party");
    }
    public static async Task NoPacket(TcpPeer peer,Func<Packet,bool> predicate,string reason,int milliseconds=220)
    {await Check.Throws<TimeoutException>(async()=>await peer.Wait(predicate,milliseconds),reason);}
    public static JsonObject CharacterData(JsonObject state,uint id)=>state["characters"]![id.ToString()]!.AsObject();
    public static string Bag(PlayerState p)=>JsonSerializer.Serialize(p.Inventory.OrderBy(i=>i.InstanceId),WireJson.Options);
    public static string TargetRoot()
    {for(DirectoryInfo? d=new(AppContext.BaseDirectory);d!=null;d=d.Parent)if(File.Exists(Path.Combine(d.FullName,"client/assets/maps/catalog.json")))return d.FullName;throw new Exception("Target map catalog unavailable");}
    public static void SyntheticWorlds(Fixture f,int minimumThird=5)
    {
        string root=Path.Combine(f.Root,"maps");Directory.CreateDirectory(root);
        var maps=new List<object>();uint[] ids=[10001,10002,10003];
        foreach(uint id in ids)
        {
            string folder=Path.Combine(root,id.ToString());Directory.CreateDirectory(folder);
            float offset=id==10002?100:0;
            var nav=new{vertices=new float[]{offset-40,-30,offset+40,-30,offset+40,30,offset-40,30},indices=new[]{0,1,2,0,2,3}};
            File.WriteAllBytes(Path.Combine(folder,"map.json"),WireJson.Encode(new{navigation=nav}));
            maps.Add(new{id,status="converted",path=$"res://assets/maps/{id}/map.json",displayName="QA Map "+id,navigation=new{bounds=new[]{offset-40,-30,offset+40,30},spawn=new[]{offset,0}}});
        }
        string catalog=Path.Combine(root,"catalog.json"),world=Path.Combine(f.Root,"world_rules.json");
        File.WriteAllBytes(catalog,WireJson.Encode(new{maps}));
        File.WriteAllBytes(world,WireJson.Encode(new WorldRulesDocument{Zones=ids.Select(id=>new ZoneRule{MapId=id,MinimumLevel=id==10003?minimumThird:1,MonsterLevel=1,MonsterCount=1,AddBoss=false}).ToList()}));
        f.ConfigureOptions=o=>o with{CatalogPath=catalog,WorldRulesPath=world};
    }
    // Explicit pre-transaction fixture construction, only while GameServer is stopped.
    // No fixture helper is used to make a transaction succeed or repair its observed outcome.
    public static void FullBag(JsonObject state,uint id,int quantity=100)
    {
        var c=CharacterData(state,id);var inventory=c["inventory"]!.AsArray();var template=inventory.First(i=>i!["definitionId"]!.GetValue<string>()=="iron_blade")!.DeepClone();
        uint next=state["nextItemId"]!.GetValue<uint>();while(inventory.Count<quantity){var item=template.DeepClone();item["instanceId"]=next++;item["equipped"]=false;inventory.Add(item);}state["nextItemId"]=next;
    }
}
