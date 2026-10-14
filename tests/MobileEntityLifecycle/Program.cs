using System.Text.Json;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;
SingleThread.Run(async () =>
{
var passed=new List<string>();
void Check(bool value,string name){if(!value)throw new InvalidOperationException(name);passed.Add(name);}
MobilePacket Hero(string name="协议核验"){var b=Fixture.Hero();b.Player.Name=name;return MobileWorldCodec.EncodeCreateObject(new(Fixture.HeroGuid,b),Fixture.HeroGuid);}
var npcGuid=ObjGuid.Create(24849,10);
MobilePacket Npc()=>MobileWorldCodec.EncodeCreateObject(new(npcGuid,Fixture.Npc()),Fixture.HeroGuid);
async Task Enter(Fixture f){await f.Authenticate();await f.Loading();Check(f.Client.CompleteMapLoad(f.Client.ScopeEpoch),"ready accepted");Check((await f.Read()).Opcode==45,"one binary ready");await f.EnterHero();}
// Force several real socket frames to wait in the actual production receive
// queue, then pump exactly once. No reflection or direct HandleWorld call.
async Task Deliver(Fixture f,params MobilePacket[] packets){foreach(var p in packets)await f.SendWorld(p);using var deadline=new CancellationTokenSource(TimeSpan.FromSeconds(5));while(f.Client.Connection.Incoming.Count<packets.Length){deadline.Token.ThrowIfCancellationRequested();await Task.Delay(1,deadline.Token);}f.Client.Pump();}
void Failed(Fixture f,string why){Check(f.Client.Phase==MobileBootstrapPhase.Failed&&f.Client.Failure==why,"exact fail-closed "+why);Check(f.Client.Objects.Count==0&&f.Client.Presentation.Map is null&&f.Client.Presentation.Hero is null&&f.Client.Presentation.Npcs.Count==0&&f.Client.OnePath is null&&f.Client.RepeatedPath is null,"failure retires all world/movement ownership");}
foreach(bool hero in new[]{false,true}){
 await using var f=await Fixture.Open();await Enter(f);if(!hero)await Deliver(f,Npc());var before=f.Client.Presentation;long creates=f.Client.CreateCount;
 await Deliver(f,hero?Hero("duplicate different name"):Npc());Failed(f,"mobile_duplicate_create");Check(f.Client.CreateCount==creates,"duplicate82 not counted as a creation");Check(before.Hero is not null&&before.Npcs.Count==(hero?0:1),"retired immutable snapshot is unchanged");
}
await using(var f=await Fixture.Open()){
 await Enter(f);await Deliver(f,Npc());var c=f.Client;var before=c.Presentation;long removed=c.RemoveCount;
 foreach(var unknown in new[]{ObjGuid.Create(999,10),ObjGuid.Create(24849,10,1),ObjGuid.Create(77,10),ObjGuid.Create(77,11,1)}){
  await Deliver(f,MobileWorldCodec.EncodeRemoveObject(unknown));Check(ReferenceEquals(before,c.Presentation)&&c.RemoveCount==removed&&c.Objects.Count==2,"unknown83 full64 identity no-op "+unknown.Raw);
 }
 await Deliver(f,MobileWorldCodec.EncodeRemoveObject(npcGuid),MobileWorldCodec.EncodeRemoveObject(npcGuid));Check(c.RemoveCount==removed+1&&c.Presentation.Hero is not null&&c.Objects.Count==1,"duplicate83 idempotent");Check(before.Npcs.Count==1,"old snapshot retains removed NPC");
 await Deliver(f,Npc());Check(c.Objects.Count==2&&c.Presentation.Npcs.Count==1,"NPC83 then82 supported");
}
// Critical collapsed lifecycle: equality of immutable values does not establish
// that the old actor/loading task belongs to this admitted creation instance.
await using(var f=await Fixture.Open()){
 await Enter(f);await Deliver(f,Npc());var old=f.Client.Presentation;var oldNpc=old.Npcs[npcGuid];var oldHero=old.Hero!;
 await Deliver(f,MobileWorldCodec.EncodeRemoveObject(npcGuid),Npc());var current=f.Client.Presentation;
 Check(oldNpc==current.Npcs[npcGuid]&&!ReferenceEquals(oldNpc,current.Npcs[npcGuid]),"coalesced identical NPC has new creation identity");
 Check(!current.ContainsCreation(npcGuid,oldNpc)&&current.ContainsCreation(npcGuid,current.Npcs[npcGuid]),"old rendered/pending NPC must retire despite identical values");
 Check(current.ContainsCreation(Fixture.HeroGuid,oldHero),"unaffected hero retains its creation identity");
 await Deliver(f,MobileWorldCodec.EncodeRemoveObject(Fixture.HeroGuid),Hero("重建侠客"));current=f.Client.Presentation;
 Check(f.Client.Phase==MobileBootstrapPhase.InMap&&current.Hero?.Name=="重建侠客"&&f.Client.Objects.Count==2,"static Hero83 then82 supported with refreshed fields");
 Check(!current.ContainsCreation(Fixture.HeroGuid,oldHero)&&current.ContainsCreation(Fixture.HeroGuid,current.Hero!),"old rendered/pending Hero cannot survive sameGUID reconstruction");
 var sameValueHero=current.Hero!;await Deliver(f,MobileWorldCodec.EncodeRemoveObject(Fixture.HeroGuid),Hero("重建侠客"));current=f.Client.Presentation;
 Check(sameValueHero==current.Hero&&!current.ContainsCreation(Fixture.HeroGuid,sameValueHero),"byte-identical Hero reconstruction still replaces creation");
 Check(!MobileBootstrapSnapshot.Empty.ContainsCreation(Fixture.HeroGuid,current.Hero!),"retired snapshot admits no actor");
 Check(!current.ContainsCreation(ObjGuid.Create(77,11,1),current.Hero!),"creation check preserves full GUID");
}
foreach(int movement in new[]{1,2}){
 await using var f=await Fixture.Open(movement);await Enter(f);Check(movement==1?f.Client.OnePath is not null:f.Client.RepeatedPath is not null,"movement owner allocated for profile "+movement);
 await Deliver(f,MobileWorldCodec.EncodeRemoveObject(Fixture.HeroGuid));Check(f.Client.Phase==MobileBootstrapPhase.InMap&&f.Client.OnePath is null&&f.Client.RepeatedPath is null&&f.Client.Presentation.Hero is null,"Hero83 retires movement owner "+movement);
 Check(!f.Client.RequestOnePath(Fixture.Position)&&!f.Client.RequestRepeatedPath(Fixture.Position),"deleted Hero cannot originate movement "+movement);
 await Deliver(f,Hero());Failed(f,"mobile_one_path_hero_recreation");
}
await using(var f=await Fixture.Open()){
 await f.Authenticate();await f.Loading();await Deliver(f,Hero());Failed(f,"mobile_create_before_enter");
}
await using(var f=await Fixture.Open()){
 await Enter(f);var b=Fixture.Npc();b.Locatable.InstanceGuidConsumedDiscarded=InstGuid.Create(2,25,1);await Deliver(f,MobileWorldCodec.EncodeCreateObject(new(npcGuid,b),Fixture.HeroGuid));Failed(f,"mobile_object_instance_scope");
}
await using(var f=await Fixture.Open()){
 await Enter(f);var b=new PlayerCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=Fixture.Instance}};await Deliver(f,MobileWorldCodec.EncodeCreateObject(new(ObjGuid.Create(88,11),b),Fixture.HeroGuid));Failed(f,"mobile_dynamic_player_membership_unsupported");
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks=passed.Count,passed,scope="production client and TCP receive/pump with synthetic peer; creation identity policy used by view; no production host/Lua/GS or Godot rendering claim"}));

});
