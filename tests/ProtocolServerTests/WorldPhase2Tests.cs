using Jianxia2.Shared;

static class WorldPhase2Tests
{
    public static async Task MultiMapIsolationAndPersistence()
    {
        var rules=Fixture.QuietRules with{PlayerAttack=1000,MonsterHp=20,MonsterAggroRange=0,Skills=[new(){Id="strike",Range=100,MpCost=0,CooldownMs=0}]};
        await using var f=new Fixture(rules);Phase2.SyntheticWorlds(f);await f.Start();
        var(a,ai)=await Phase2.Character(f,"world_a","游历甲");var(b,bi)=await Phase2.Character(f,"world_b","游历乙");
        var maps=(await a.Request(Op.MapList,new EmptyRequest())).Json<MapListResult>();Check.Equal(3,maps.Maps.Count,"Configured map catalog available");Check.Equal(10001u,maps.CurrentMapId,"Initial current map");Check.Equal(2,maps.Maps.Single(m=>m.MapId==10001).OnlinePlayers,"Map population count");
        var home=await a.Fresh();uint homeMonster=home.Monsters.Single().Id;Check.Success(await a.Action(Op.Cast,new CastRequest{TargetId=homeMonster}),"Create loot in home zone");home=await a.Fresh(x=>x.Loot.Count==1);uint homeLoot=home.Loot.Single().Id;
        Check.Error(await a.Action(Op.Travel,new TravelRequest{MapId=uint.MaxValue}),"map_unavailable","Unknown map rejected");Check.Error(await a.Action(Op.Travel,new TravelRequest{MapId=10003}),"level_required","Map minimum level enforced");var travellingTrade=await Phase2.Trade(a,b,bi,false);Check.Success(await a.Action(Op.Travel,new TravelRequest{MapId=10002}),"Travel to distinct map");var travelCancellation=(await b.Wait(p=>p.Opcode==SocialOp.TradeUpdate&&p.Json<TradeState>().TradeId==travellingTrade.TradeId&&p.Json<TradeState>().Status=="cancelled")).Json<TradeState>();Check.Equal("trade_zone_changed",travelCancellation.Reason,"Zone travel cancels accepted trade before transfer");var away=await a.Fresh(x=>x.MapId==10002);Check.Equal("world:10002",away.ZoneId,"Public zone identity follows map");Check.Equal("res://assets/maps/10002/map.json",away.MapAssetPath,"Destination source asset path supplied");Check.Equal(new Vec3(100,0,0),Phase2.Self(away).Position,"Travel validates destination navigation spawn");Check.Equal(ai,away.Players.Single().Id,"Destination contains only local-zone player");home=await b.Fresh(x=>x.Players.Count==1);Check.Equal(bi,home.Players.Single().Id,"Origin no longer contains departed player");Check.Equal(1,home.Loot.Count,"Origin loot remains in origin");Check.Equal(0,away.Loot.Count,"Origin loot not copied into destination");Check.True(away.Monsters.All(m=>m.Id!=homeMonster),"Monster IDs distinguish zones");
        Check.Error(await a.Action(Op.Cast,new CastRequest{TargetId=homeMonster}),"invalid_target","Cross-map monster attack rejected");Check.Error(await a.Action(Op.Pickup,new PickupRequest{LootId=homeLoot}),"loot_missing","Cross-map loot pickup rejected");Check.Error(await b.Action(Op.Cast,new CastRequest{TargetId=away.Monsters.Single().Id}),"invalid_target","Origin cannot attack destination monster");Check.Error(await b.Action(SocialOp.TradeInvite,new SocialTargetRequest{TargetCharacterId=ai}),"trade_different_zone","Cross-map trade invitation rejected");Check.Error(await a.Action(Op.Move,new MoveRequest{Target=new(0,0,0)}),"invalid_destination","Source-map coordinates invalid in destination bounds");Check.Error(await a.Action(Op.Travel,new TravelRequest{MapId=10001}),"travel_cooldown","Rapid travel rate limited");
        Check.Success(await b.Action(Op.ChatSend,new ChatRequest{Text="home-zone-only"}),"Home world chat");await Phase2.NoPacket(a,p=>p.Opcode==Op.ChatBroadcast&&p.Json<ChatLine>().Text=="home-zone-only","Public chat never crosses maps");Check.True((await a.Fresh()).Chat.All(x=>x.Text!="home-zone-only"),"Destination chat history isolated");
        Check.Success(await a.Action(Op.Move,new MoveRequest{Target=new(108,0,0)}),"Walk away from destination camp");await a.Fresh(x=>!Phase2.Self(x).Moving&&Phase2.Self(x).Position.X>=107.99f,3000);Check.Error(await a.Action(Op.Travel,new TravelRequest{MapId=10001}),"travel_requires_safe_zone","Travel outside camp rejected");
        var auth=(await a.Request(Op.AuthLogin,new AuthRequest{Username="world_a",Password=Fixture.Password})).Json<AuthResult>();Check.True(auth.Success,"Acquire resume ticket for travelled character");await a.Select(ai);await a.DisposeAsync();a=await f.Peer();var resume=(await a.Request(Op.AuthResume,new ResumeRequest{Token=auth.Token})).Json<AuthResult>();Check.True(resume.Success,"Cross-map disconnect ticket resumes account");away=await a.Select(ai);Check.Equal(10002u,away.MapId,"Resume retains destination map");Check.Near(108,Phase2.Self(away).Position.X,.01f,"Resume retains legal destination position");await a.DisposeAsync();await b.DisposeAsync();await f.Restart();await using var again=await Phase2.Login(f,"world_a",ai);away=await again.Fresh();Check.Equal(10002u,away.MapId,"New GameServer restores travelled map");Check.Near(108,Phase2.Self(away).Position.X,.01f,"New GameServer restores destination coordinates");maps=(await again.Request(Op.MapList,new EmptyRequest())).Json<MapListResult>();Check.Equal(10002u,maps.CurrentMapId,"Map list restores current map");
    }

    public static async Task RealCatalogAndSnapshotCapacity()
    {
        string target=Phase2.TargetRoot();var rules=WireJson.Decode<GameRules>(File.ReadAllBytes(Path.Combine(target,"server/data/game_rules.json"))) with{MaxPlayers=16,MonsterAggroRange=0};
        await using(var real=new Fixture(rules))
        {
            real.ConfigureOptions=o=>o with{CatalogPath=Path.Combine(target,"client/assets/maps/catalog.json"),WorldRulesPath=Path.Combine(target,"server/data/world_rules.json")};await real.Start();await using var p=await real.Peer();await p.Register("catalog_qa");var catalog=(await p.Request(Op.MapList,new EmptyRequest())).Json<MapListResult>();Check.Equal(29,catalog.Maps.Count,"All 29 converted source maps loaded");Check.True(catalog.Maps.Select(x=>x.MapId).Distinct().Count()==29&&catalog.Maps.All(x=>x.Available&&x.AssetPath.StartsWith("res://assets/maps/")),"Real map identity and asset availability");
        }
        await using var f=new Fixture(Fixture.QuietRules with{MaxPlayers=16});await f.Start();var accounts=new List<(string Name,uint Id)>();
        for(int i=0;i<16;i++){await using var p=await f.Peer();string name="capacity_"+i;await p.Register(name);uint id=await p.Create("容量角色"+i);accounts.Add((name,id));}
        await f.Restart(state=>{foreach(var entry in accounts){Phase2.FullBag(state,entry.Id);Phase2.CharacterData(state,entry.Id)["gold"]=123456+entry.Id;}});
        var peers=new List<TcpPeer>();try
        {
            foreach(var entry in accounts)peers.Add(await Phase2.Login(f,entry.Name,entry.Id));
            foreach(var peer in peers)
            {
                var s=await peer.Fresh(x=>x.OnlinePlayerCount==16);Check.True(!peer.Ended,"Full-capacity owner remains connected");Check.Equal(16,s.OnlinePlayerCount,"Population count survives visibility pruning");Check.Equal(100,Phase2.Self(s).Inventory.Count,"Owner's full inventory remains intact");Check.True(WireJson.Encode(s).Length<=FrameCodec.MaxPayload,"Full inventory snapshot stays within u16 frame limit");Check.True(s.Players.Where(x=>x.Id!=s.SelfId).All(x=>x.Gold==0&&x.Experience==0&&x.Quests.Count==0&&x.Skills.Count==0&&x.Inventory.All(i=>i.Equipped&&i.InstanceId==0&&i.SellPrice==0)),"Remote player bag, gold, quest and skill privacy");Check.True(s.Players.Count<=s.Rules.VisiblePlayerLimit&&s.VisibilityLimited,"Visible-player limit explicitly advertised");
            }
            long tick=peers[0].Latest!.Tick;await Task.Delay(200);Check.True((await peers[0].Fresh()).Tick>tick,"Large full-room snapshots do not stop world ticks");
        }
        finally{foreach(var peer in peers)await peer.DisposeAsync();}
    }
}
