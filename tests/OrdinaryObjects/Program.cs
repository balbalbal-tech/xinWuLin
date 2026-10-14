using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;

internal static class Program
{
    static readonly ObjGuid Hero = ObjGuid.Create(1,11), Npc = ObjGuid.Create(2,10), Player = ObjGuid.Create(3,11);
    static int pass, fail;
    static int Main()
    {
        Test("independent BinaryWriter Player82 golden", () => {
            var r=new New_DecodedOrdinaryRegistry(Hero,2);var p=r.Receive82(IndependentPlayerPacket());var b=(PlayerCreateBody)p.Snapshot().Body;
            Check(b is not HeroCreateBody && b.Player.Name=="gold" && b.Player.CreateConfigId==123 && b.Values32[37]==-17 && b.Values64[79]==-19);
            Check(b.Locatable.Position==new Vector3f(4,0,5) && b.Locatable.LifeTimeMilliseconds==-1 && b.Unit.CharPrototypeId==9);
        });
        Test("real82 remote Player fields and ordinary schema", () => {
            var r = new New_DecodedOrdinaryRegistry(Hero,8); var p = r.Receive82(PlayerPacket("first"));
            Check(p.Kind == OrdinaryObjectKind.Player && p.ConfigureCount == 1 && p.PostInitCount == 1);
            var b = (PlayerCreateBody)p.Snapshot().Body;
            Check(b is not HeroCreateBody && b.Values32[37] == -17 && b.Values64[79] == -19 && b.Player.Name == "first");
            Check(b.Player.GuildTitle == -3 && b.Player.HasPlayerNavPath && b.Player.PlayerNavPath.Points.Count == 2 && b.Player.TitleNickname == "named");
            Check(b.Locatable.MasterName == "master" && b.Locatable.AttachNode == "bone" && b.Unit.IsInCombat);
        });
        Test("real82 existing Player refresh preserves creation identity", () => {
            var r = new New_DecodedOrdinaryRegistry(Hero,8); var p = r.Receive82(PlayerPacket("first")); var identity = p.CreationIdentity;
            var next = r.Receive82(PlayerPacket("next")); Check(ReferenceEquals(p,next) && ReferenceEquals(identity,next.CreationIdentity));
            Check(next.RefreshCount == 1 && next.ConfigureCount == 1 && next.PostInitCount == 1 && ((PlayerCreateBody)next.Snapshot().Body).Player.Name == "next");
        });
        Test("real82 existing Creature refresh preserves creation identity", () => {
            var r = new New_DecodedOrdinaryRegistry(Hero,8); var p = r.Receive82(CreaturePacket("first"));
            var next = r.Receive82(CreaturePacket("next")); Check(ReferenceEquals(p,next) && next.RefreshCount == 1 && r.Count == 1);
            Check(((CreatureCreateBody)next.Snapshot().Body).Creature.NameOverride == "next" && next.ConfigureCount == 1 && next.PostInitCount == 1);
        });
        Test("explicit capacity supports three ordinary entities", () => {
            var r = new New_DecodedOrdinaryRegistry(Hero,3); r.Receive82(CreaturePacket("a"));r.Receive82(PlayerPacket("b"));r.Receive82(CreaturePacket("c",ObjGuid.Create(4,10)));Check(r.Count==3);
        });
        Test("capacity full allows refresh but rejects new", () => {
            var r = new New_DecodedOrdinaryRegistry(Hero,1); var p=r.Receive82(CreaturePacket("a"));r.Receive82(CreaturePacket("b"));
            Throws<InvalidOperationException>(()=>r.Receive82(PlayerPacket("c")));Check(r.Count==1&&p.RefreshCount==1);
        });
        Test("real83 delete then same GUID creates distinct lifetime", () => {
            var r=new New_DecodedOrdinaryRegistry(Hero,1);var p=r.Receive82(PlayerPacket("a"));r.Receive83(MobileWorldCodec.EncodeRemoveObject(Player));
            Check(!p.Alive&&p.UnloadCount==1&&r.Count==0);var n=r.Receive82(PlayerPacket("b"));Check(!ReferenceEquals(p,n)&&!ReferenceEquals(p.CreationIdentity,n.CreationIdentity)&&n.RefreshCount==0);
        });
        Test("unknown and duplicate83 are no op",()=>{
            var r=new New_DecodedOrdinaryRegistry(Hero,1);r.Receive83(MobileWorldCodec.EncodeRemoveObject(Npc));var n=r.Receive82(CreaturePacket("a"));r.Receive83(MobileWorldCodec.EncodeRemoveObject(Npc));r.Receive83(MobileWorldCodec.EncodeRemoveObject(Npc));Check(n.UnloadCount==1&&r.Count==0);
        });
        Test("NEW retired scope cannot receive stale82 or83",()=>{
            var r=new New_DecodedOrdinaryRegistry(Hero,2);var n=r.Receive82(CreaturePacket("a"));r.Retire();r.Retire();
            Throws<InvalidOperationException>(()=>r.Receive82(CreaturePacket("b")));Throws<InvalidOperationException>(()=>r.Receive83(MobileWorldCodec.EncodeRemoveObject(Npc)));Check(!n.Alive&&r.Count==0);
        });
        Test("NEW scope replacement separates equal GUID",()=>{
            var a=new New_DecodedOrdinaryRegistry(Hero,1);var old=a.Receive82(PlayerPacket("a"));a.Retire();var b=new New_DecodedOrdinaryRegistry(Hero,1);var cur=b.Receive82(PlayerPacket("b"));
            Check(!ReferenceEquals(a.ScopeIdentity,b.ScopeIdentity)&&!ReferenceEquals(old,cur)&&cur.Alive);
        });
        Test("stale entry cannot configure replacement same GUID",()=>{
            var r=new New_DecodedOrdinaryRegistry(Hero,1);var old=r.Receive82(PlayerPacket("old"));r.Receive83(MobileWorldCodec.EncodeRemoveObject(Player));var next=r.Receive82(PlayerPacket("new"));
            Throws<InvalidOperationException>(()=>r.Configure(old));Check(next.ConfigureCount==1&&next.Alive);
        });
        Test("equal UID different server GUID is independent",()=>{
            var r=new New_DecodedOrdinaryRegistry(Hero,2);var a=r.Receive82(CreaturePacket("a",ObjGuid.Create(2,10,1)));var b=r.Receive82(CreaturePacket("b",ObjGuid.Create(2,10,2)));
            r.Receive83(MobileWorldCodec.EncodeRemoveObject(a.Guid));Check(!a.Alive&&b.Alive&&r.Count==1);
        });
        Test("unknown83 preserves other registered entities",()=>{
            var r=new New_DecodedOrdinaryRegistry(Hero,2);var a=r.Receive82(CreaturePacket("a"));var b=r.Receive82(PlayerPacket("b"));r.Receive83(MobileWorldCodec.EncodeRemoveObject(ObjGuid.Create(99,10)));Check(a.Alive&&b.Alive&&r.Count==2);
        });
        Test("NEW malformed refresh retains prior snapshot",()=>{
            var r=new New_DecodedOrdinaryRegistry(Hero,1);var n=r.Receive82(PlayerPacket("a"));var p=PlayerPacket("b");
            Throws<ProtocolException>(()=>r.Receive82(new(82,p.Payload[..^1])));Check(n.RefreshCount==0&&((PlayerCreateBody)n.Snapshot().Body).Player.Name=="a");
        });
        Test("NEW malformed create does not register",()=>{var r=new New_DecodedOrdinaryRegistry(Hero,1);var p=CreaturePacket("a");Throws<ProtocolException>(()=>r.Receive82(new(82,p.Payload[..^1])));Check(r.Count==0);});
        Test("NEW strict83 trailing bytes has no deletion effect",()=>{var r=new New_DecodedOrdinaryRegistry(Hero,1);var n=r.Receive82(CreaturePacket("a"));var p=MobileWorldCodec.EncodeRemoveObject(Npc);Throws<ProtocolException>(()=>r.Receive83(new(83,p.Payload.Concat(new byte[]{1}).ToArray())));Check(n.Alive&&r.Count==1);});
        Test("wire input and returned snapshot are independently owned",()=>{
            var r=new New_DecodedOrdinaryRegistry(Hero,1);var p=PlayerPacket("a");var n=r.Receive82(p);Array.Clear(p.Payload);var s=(PlayerCreateBody)n.Snapshot().Body;s.Player.Name="changed";s.Values32[37]=0;
            var again=(PlayerCreateBody)n.Snapshot().Body;Check(again.Player.Name=="a"&&again.Values32[37]==-17);
        });
        Test("Hero82 explicitly outside ordinary profile",()=>{var f=new Trace();Throws<NotSupportedException>(()=>new Recovered_OrdinaryObjectReceiver<Entity>(f,Hero).Receive82(Header(82,Hero)));Check(f.Events.Count==0);});
        Test("Hero83 explicitly outside ordinary profile",()=>{var f=new Trace();Throws<NotSupportedException>(()=>new Recovered_OrdinaryObjectReceiver<Entity>(f,Hero).Receive83(MobileWorldCodec.EncodeRemoveObject(Hero)));Check(f.Events.Count==0);});
        Test("unsupported TID explicitly rejected",()=>{var f=new Trace();Throws<NotSupportedException>(()=>new Recovered_OrdinaryObjectReceiver<Entity>(f,Hero).Receive82(Header(82,ObjGuid.Create(4,9))));Check(f.Events.Count==0);});
        Test("wrong opcode has no provider effect",()=>{var f=new Trace();Throws<ProtocolException>(()=>new Recovered_OrdinaryObjectReceiver<Entity>(f,Hero).Receive82(Header(83,Npc)));Check(f.Events.Count==0);});
        Test("truncated GUID has no provider effect",()=>{var f=new Trace();Throws<ProtocolException>(()=>new Recovered_OrdinaryObjectReceiver<Entity>(f,Hero).Receive82(new(82,new byte[7])));Check(f.Events.Count==0);});
        foreach(var (guid,kind) in new[]{(Npc,OrdinaryObjectKind.Creature),(Player,OrdinaryObjectKind.Player)})
        {
            Test("new lifecycle order "+kind,()=>{var f=new Trace();var n=new Recovered_OrdinaryObjectReceiver<Entity>(f,Hero).Receive82(Header(82,guid));Eq(f.Events,"find","create:"+kind,"register","configure","post");Check(n==f.Created&&f.BodyPosition==8);});
            Test("existing lifecycle only read "+kind,()=>{var f=new Trace{Existing=new Entity()};var n=new Recovered_OrdinaryObjectReceiver<Entity>(f,Hero).Receive82(Header(82,guid));Eq(f.Events,"find","read");Check(n==f.Existing&&n.ReadCount==1&&f.BodyPosition==8);});
        }
        Test("remove unregister before unload destroy",()=>{var f=new Trace{Existing=new Entity()};new Recovered_OrdinaryObjectReceiver<Entity>(f,Hero).Receive83(MobileWorldCodec.EncodeRemoveObject(Npc));Eq(f.Events,"find","unregister","alive","unload","destroy");});
        Test("remove dead game object skips unload destroy",()=>{var f=new Trace{Existing=new Entity(),Live=false};new Recovered_OrdinaryObjectReceiver<Entity>(f,Hero).Receive83(MobileWorldCodec.EncodeRemoveObject(Npc));Eq(f.Events,"find","unregister","alive");});
        Test("remove absent only lookup",()=>{var f=new Trace();new Recovered_OrdinaryObjectReceiver<Entity>(f,Hero).Receive83(MobileWorldCodec.EncodeRemoveObject(Npc));Eq(f.Events,"find");});
        for(int i=0;i<5;i++){int at=i;Test("new exception exact prefix "+at,()=>{
            var f=new Trace{ThrowAt=at};Throws<Sentinel>(()=>new Recovered_OrdinaryObjectReceiver<Entity>(f,Hero).Receive82(Header(82,Npc)));Check(f.Events.Count==at+1);
        });}
        for(int i=0;i<5;i++){int at=i;Test("remove exception exact prefix "+at,()=>{
            var f=new Trace{Existing=new Entity(),ThrowAt=at};Throws<Sentinel>(()=>new Recovered_OrdinaryObjectReceiver<Entity>(f,Hero).Receive83(MobileWorldCodec.EncodeRemoveObject(Npc)));Check(f.Events.Count==at+1);
        });}
        Test("existing read failure keeps provider partial effects no retry",()=>{var e=new Entity();var f=new Trace{Existing=e,ThrowAt=1};Throws<Sentinel>(()=>new Recovered_OrdinaryObjectReceiver<Entity>(f,Hero).Receive82(Header(82,Npc)));Eq(f.Events,"find","read");Check(e.ReadCount==1);});
        Test("NEW capacity must be explicit positive",()=>Throws<ArgumentOutOfRangeException>(()=>new New_DecodedOrdinaryRegistry(Hero,0)));
        Test("NEW runtime constructor guard",()=>Throws<ArgumentNullException>(()=>new Recovered_OrdinaryObjectReceiver<Entity>(null!,Hero)));
        Console.WriteLine($"RESULT ordinary objects {pass}/{pass+fail}");return fail==0?0:1;
    }
    // Independent explicit source grammar. Does not invoke the production encoder.
    static Packet IndependentPlayerPacket()
    {
        using var m=new MemoryStream();using var w=new BinaryWriter(m);
        w.Write(Player.Raw);for(int i=0;i<38;i++)w.Write(i==37?-17:0);for(int i=0;i<80;i++)w.Write(i==79?-19L:0L);
        w.Write(InstGuid.Create(7,25,1).Raw);foreach(float f in new[]{4f,0f,5f,0f,0f,1f})w.Write(f);
        w.Write(7u);w.Write(100u);w.Write(-1);w.Write(0UL);w.Write(0UL);
        w.Write(9u);w.Write(false);w.Write(false);w.Write(false);w.Write(false);w.Write((ushort)0);for(int i=0;i<3;i++)w.Write((ushort)0);
        w.Write((ushort)0);w.Write((ushort)4);w.Write(new byte[]{103,111,108,100});w.Write(123u);w.Write(0u);w.Write((ushort)0);w.Write((sbyte)0);w.Write((ushort)0);
        w.Write(false);w.Write((ushort)0);w.Write(false);w.Write(0UL);w.Write(0u);w.Write(false);return new(82,m.ToArray());
    }
    static Packet Header(ushort op,ObjGuid g){var w=new PacketWriter();w.Guid(g);return new(op,w.ToArray());}
    static Packet CreaturePacket(string name,ObjGuid? guid=null)=>MobileWorldCodec.EncodeCreateObject(new(guid??Npc,new CreatureCreateBody{Creature=new(){NameOverride=name,SpawnId=22},Locatable=new(){LifeTimeMilliseconds=-1}}),Hero);
    static Packet PlayerPacket(string name)
    {
        var b=new PlayerCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=InstGuid.Create(7,25,1),Position=new(1,0,2),Direction=new(0,0,1),ModelId=5,LifeTimeMilliseconds=-1,MasterGuid=Npc,MasterName="master",AttachGuid=Npc,AttachNode="bone"},Unit=new(){CharPrototypeId=12,IsInCombat=true},Player=new(){Name=name,Slogan="slogan",CreateConfigId=123,GuildId=8,GuildName="guild",GuildTitle=-3,GuildNickname="nick",HasPlayerNavPath=true,PlayerNavPath=new(){TargetPosition=new(2,0,3),KeepDistance=1,MovePathIndex=9,Points=[new(1,0,2),new(2,0,3)]},TitleUsesNickname=true,TitleNickname="named",EquippedTitleId=27}};
        b.Values32[37]=-17;b.Values64[79]=-19;return MobileWorldCodec.EncodeCreateObject(new(Player,b),Hero);
    }
    static void Test(string n,Action a){try{a();pass++;Console.WriteLine("PASS "+n);}catch(Exception e){fail++;Console.WriteLine("FAIL "+n+": "+e);}}
    static void Check(bool b){if(!b)throw new Exception("assertion");}
    static void Eq(List<string> actual,params string[] expected){Check(actual.SequenceEqual(expected));}
    static void Throws<T>(Action a) where T:Exception{try{a();}catch(T){return;}throw new Exception("expected "+typeof(T).Name);}
    sealed class Sentinel:Exception{}
    sealed class Entity{public int ReadCount;}
    sealed class Trace:IExternal_OrdinaryObjectRuntime<Entity>
    {
        public List<string> Events=new();public Entity? Existing,Created;public bool Live=true;public int ThrowAt=-1,BodyPosition;
        void E(string name){Events.Add(name);if(Events.Count-1==ThrowAt)throw new Sentinel();}
        public Entity? FindController(ObjGuid g){E("find");return Existing;}
        public void ReadFromCreatePacket(Entity e,PacketReader r){e.ReadCount++;BodyPosition=r.Position;E("read");}
        public Entity CreateAndLoad(ObjGuid g,OrdinaryObjectKind k,PacketReader r){BodyPosition=r.Position;E("create:"+k);return Created=new();}
        public void Register(Entity e)=>E("register");public void Configure(Entity e)=>E("configure");public void PostInit(Entity e)=>E("post");
        public void Unregister(Entity e)=>E("unregister");public bool HasLiveGameObject(Entity e){E("alive");return Live;}
        public void UnloadAssetBundle(Entity e)=>E("unload");public void DestroyImmediate(Entity e)=>E("destroy");
    }
}
