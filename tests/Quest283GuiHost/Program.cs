using Jianxia2.BusinessHost;
using Jianxia2.Shared;
using System.Security.Cryptography;
using System.Text.Json;

if(OperatingSystem.IsWindows())throw new PlatformNotSupportedException("private_fixture_unix_only");
if(args.Length!=6)throw new ArgumentException("ROOT MAPS PRIVATE_INPUT_SAVE PRIVATE_FRESH_SAVE OUTPUT PORT");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),input=Path.GetFullPath(args[2]),save=Path.GetFullPath(args[3]),output=Path.GetFullPath(args[4]);
if(!save.StartsWith("/tmp/",StringComparison.Ordinal)||Directory.Exists(save)||File.Exists(save))throw new InvalidOperationException("fresh_private_tmp_save_required");
Directory.CreateDirectory(save,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);Directory.CreateDirectory(output);
byte[] original=File.ReadAllBytes(input);File.WriteAllBytes(Path.Combine(save,"business-world.json"),original);File.SetUnixFileMode(Path.Combine(save,"business-world.json"),UnixFileMode.UserRead|UnixFileMode.UserWrite);
string R(string component)=>Path.Combine(root,"server-business/Online",component,"Resources");
var clock=new LiveClock();
await using var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,maps,int.Parse(args[5]),
 AdventureNavigationPath:Path.Combine(R("Adventure"),"quanzhou-navigation.json.gz"),StarterStoryRoot:R("StarterStory"),StarterStoryEnabled:true,CityTourRoot:R("CityTour"),
 StarterTrainingRoot:R("StarterTraining"),StarterTownRoot:R("StarterTown"),StarterTownTeacherGuardPolicy:"new-local-teacher-anti-enthrallment0-v1",NoviceHuntingRoot:R("NoviceHunting"),OrdinaryCraftingRoot:R("OrdinaryCrafting"),
 OrdinaryGrowthRoot:Path.Combine(root,"server-business/ModernLua/data/player-growth"),OrdinaryGrowthExperienceRoot:Path.Combine(root,"server-business/Online/WantedCombat/ExperienceSources"),ActiveSkillQaEnabled:true,OrdinaryCombatEnabled:true,OrdinaryStorageEnabled:true,
 FactionTravelEnabled:true,ShaolinNavigationPath:Path.Combine(R("FactionTravel"),"shaolin-navigation.json.gz"),Quest283Enabled:true),clock);
// Real Host owns gameplay. Normal clocks are unchanged. Named negative
// controls hold an existing frame or expire a ticket after canonical publication;
// neither manufactures a reply, reward, position or operation receipt.
var counts=new Dictionary<ushort,int>();var outgoing=new Dictionary<ushort,int>();var inboundQuest=new List<object>();object gate=new();string hold="";
void Trace(){string trace=Path.Combine(output,"trace.json");File.WriteAllText(trace+".tmp",JsonSerializer.Serialize(new{counts,outgoing,inboundQuest}));File.Move(trace+".tmp",trace,true);}
host.BeforeHandle=packet=>
{
 lock(gate)
 {
  counts[packet.Opcode]=counts.GetValueOrDefault(packet.Opcode)+1;
  if(packet.Opcode is Quest283Op.StateRequest or Quest283Op.Open or Quest283Op.Commit)
  {
   using var body=JsonDocument.Parse(packet.Payload);var b=body.RootElement;
   string rpc=b.GetProperty("requestId").GetString()??"",operation=packet.Opcode==Quest283Op.Commit?b.GetProperty("operationId").GetString()??"":"";
   if(rpc.Length==32&&rpc.All(Uri.IsHexDigit)&&(operation.Length==0||operation.Length==32&&operation.All(Uri.IsHexDigit))&&inboundQuest.Count<512)
    inboundQuest.Add(new{opcode=packet.Opcode,requestId=rpc,operationId=operation});
   string expireArm=Path.Combine(output,"arm-postpublication-expiry");
   if(packet.Opcode==Quest283Op.Commit&&operation.Length==32&&operation.All(Uri.IsHexDigit)&&File.Exists(expireArm))
   {
    File.Delete(expireArm);
    clock.BeforeUtcRead=()=>
    {
     if(host.Store.WholeTransitionUnpublished)return;
     var published=host.Store.State.AdventurePlayers.Values.SelectMany(p=>new[]{p.Quest283?.Acceptance,p.Quest283?.Completion})
        .FirstOrDefault(q=>q?.Data.Request.RequestId==operation);
     if(published is null)return;
     clock.BeforeUtcRead=null;clock.ExpireTicket();
     File.WriteAllText(Path.Combine(output,"postpublication-expiry-proof.json"),JsonSerializer.Serialize(new{
       operationId=operation,receiptSha256=published.Sha256,wholeTransitionUnpublished=false,
       mechanism="QA clock +2h1ms strictly after real canonical publication; no state setter or fabricated reply"}));
    };
   }
  }
  string arm=Path.Combine(output,"arm-quest-state");
  if(packet.Opcode==Quest283Op.StateRequest&&File.Exists(arm)){hold=File.ReadAllText(arm);File.Delete(arm);}
  Trace();
 }
};
host.BeforeOutboundWriteForTest=async(op,cancel)=>
{
 string name;
 lock(gate){outgoing[op]=outgoing.GetValueOrDefault(op)+1;Trace();if(op!=Quest283Op.Reply)return;name=hold;hold="";}
 if(name.Length==0)return;
 File.WriteAllText(Path.Combine(output,"paused-"+name),"actual producer frame held before socket write");
 while(!File.Exists(Path.Combine(output,"release-"+name)))await Task.Delay(10,cancel);
};
await host.StartAsync();File.WriteAllText(Path.Combine(output,"host-ready.json"),JsonSerializer.Serialize(new{port=host.Port,quest283Registered=true,questEnabledExplicitly=true,inputSha256=Convert.ToHexString(SHA256.HashData(original)).ToLowerInvariant(),authority="production Host/TCP; no synthetic State or coordinate setters; genuine checkpoint copied privately"}));
while(!File.Exists(Path.Combine(output,"stop.request")))await Task.Delay(100);
await host.DisposeAsync(); // Join actual peers/schedulers before reading bounded QA facts.
var observed=host.Store.State.AdventurePlayers.Select(pair=>
{
 var p=pair.Value;var a=host.Store.State.Gameplay.Actors[pair.Key];var q=p.Quest283;
 return new{playerRevision=p.Revision,actorRevision=a.Revision,map=p.Position.Map,p.Sect,p.Experience,task3359=p.Tasks[3359],
  phase=q is null?"unaccepted":q.Completion is null?"accepted":"completed",
  acceptanceOperationId=q?.Acceptance.Data.Request.RequestId,completionOperationId=q?.Completion?.Data.Request.RequestId,
  acceptanceReceiptSha256=q?.Acceptance.Sha256,completionReceiptSha256=q?.Completion?.Sha256,
  learned=host.Store.State.ActiveSkills.TryGetValue(pair.Key,out var skills)?skills.Learned.Keys.Order().ToArray():Array.Empty<int>()};
}).ToArray();
File.WriteAllText(Path.Combine(output,"host-final-facts.json"),JsonSerializer.Serialize(new{source="bounded read-only facts after Host shutdown; no credentials/save body",observed,durableSha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(save,"business-world.json")))).ToLowerInvariant()}));
if(!File.ReadAllBytes(input).SequenceEqual(original))throw new InvalidOperationException("original_checkpoint_changed");
File.WriteAllText(Path.Combine(output,"host-source-input-unchanged"),"true\n");
