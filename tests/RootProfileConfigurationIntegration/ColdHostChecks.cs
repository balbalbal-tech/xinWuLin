using Jianxia2.Shared;
using Jianxia2.Client.Networking.MobileBootstrap;
using System.Text.Json;
using Jianxia2.BusinessHost;
internal static class ColdHostChecks
{
 internal static void Run(string root,string maps,string save,string expected)
 {
  string path=Path.Combine(save,"business-world.json");byte[] original=File.ReadAllBytes(path);var state=JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)!;
  uint id=state.MobileTumoWeapons!.Single(x=>x.Value.ConfiguredEquipmentV2 is not null).Key;var clock=new TestClock();clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(MobileRootWeaponExtensionPolicy.CommittedTimeHighWatermark(state,id)+10000));
  var host=FixturePreparation.Host(root,maps,save,clock);
  try
  {
   BusinessStore.Validate(host.Store.State);var s=host.Store.State;var o=s.MobileTumoWeapons![id];var medicine=s.MobileMetricRecords[id].RootMedicine!;
   if(FixturePreparation.Hash(s)!=expected||MobileBladeRootCombatPolicy.CatalogVersion(s)!=45||s.MobileTumoWorld!.Version!=53||o.Version!=4||o.ConfiguredEquipmentV2!.Version!=2||medicine.Version!=2||medicine.Uses.Count!=2||medicine.ExecutionV2!.Uses.Count!=1||o.RootWeaponExtension is null||!ConfiguredWeaponPolicy.IsEquipped(s,id)||s.ConfiguredWeaponNextWireV2!=0x90000002u||s.AdventurePlayers[id].Inventory.NextInstanceId!=11)throw new InvalidDataException("cold_cross_profile_mismatch");
   Console.WriteLine("PASS distinct-process actual Host preserves catalog45 world53 equipment4 ledger2 medicine2 legacy8/9 counters and full canonical state");
  }
  finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
  if(!original.SequenceEqual(File.ReadAllBytes(path)))throw new InvalidDataException("cold_host_rewrote_save");
  Console.WriteLine("PASS distinct-process cold Host leaves saved bytes unchanged");
 }

 internal static void RunFailedRecovery(string root,string maps,string failedSave,string output)
 {
  if(Directory.Exists(output))throw new IOException("fresh_failure_recovery_output_required");
  string input=Path.Combine(failedSave,"business-world.json");byte[] original=File.ReadAllBytes(input);
  var s=JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)!;BusinessStore.Validate(s);
  uint id=s.MobileTumoCasts!.Single(p=>p.Value.Casts.LastOrDefault() is{Status:"pending",RootImpact:not null}).Key;
  var pending=s.MobileTumoCasts![id].Casts[^1];string impact=JsonSerializer.Serialize(pending.RootImpact,BusinessStore.Json);
  string combat=JsonSerializer.Serialize(s.MobileBladeRootCombats![id],BusinessStore.Json);int before=s.MobileMetricRecords[id].Resources.Mp;
  int count=s.MobileTumoCasts![id].Casts.Count;
  string password=Guid.NewGuid().ToString("N"),username=s.Characters[id].Account;var credentials=PasswordCredentials.Create(password);
  s.Accounts[username].Salt=credentials.Salt;s.Accounts[username].PasswordHash=credentials.Hash;
  string save=Path.Combine(output,"save");Directory.CreateDirectory(save);File.WriteAllBytes(Path.Combine(save,"business-world.json"),JsonSerializer.SerializeToUtf8Bytes(s,BusinessStore.Json));
  File.Copy(Path.Combine(failedSave,"mobile-bootstrap-save.json"),Path.Combine(save,"mobile-bootstrap-save.json"));
  var clock=new TestClock();clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(Math.Max(pending.RootImpact!.ResolvedMs,MobileRootWeaponExtensionPolicy.CommittedTimeHighWatermark(s,id))+10000));long ms=0;
  var host=FixturePreparation.Host(root,maps,save,clock);
  using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,enableMultiCornerPath:true,enableBladeRootEndurance:true,monotonicMilliseconds:()=>ms);
  host.StartAsync().GetAwaiter().GetResult();
  using var wire=new BladeRootWireProbe(host.Port);
  void Until(Func<bool> done)
  {
   long until=Environment.TickCount64+30000;
   while(true){clock.Advance(5);ms+=5;host.PollMobileBootstrapOnce();client.Pump();if(done())return;
    if(client.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected||Environment.TickCount64>until)throw new InvalidDataException("failed_recovery_tcp_incomplete");Thread.Sleep(1);}
  }
  T Call<T>(ushort op,Versioned request)where T:Versioned
  {string rid=client.SendControl(op,request);T? result=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==rid)result=(T)r.Value;return result is not null;});return result!;}
  try
  {
   if(!client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult()||!Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success||!Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success)throw new InvalidDataException("failed_recovery_tcp_login");
   Until(()=>client.Phase==MobileBootstrapPhase.Loading);if(!client.CompleteMapLoad(client.ScopeEpoch))throw new InvalidDataException("failed_recovery_map45");
   Until(()=>client.Phase==MobileBootstrapPhase.InMap&&host.Store.State.MobileTumoCasts![id].Casts[^1].Status=="cancelled"&&client.Presentation.CurrentMp==before);
   var after=host.Store.State;var ended=after.MobileTumoCasts![id].Casts[^1];BusinessStore.Validate(after);
   if(ended.Reason!="interrupted_scope_or_cold_load"||after.MobileTumoCasts[id].Casts.Count!=count||after.MobileMetricRecords[id].Resources.Mp!=before||JsonSerializer.Serialize(ended.RootImpact,BusinessStore.Json)!=impact||JsonSerializer.Serialize(after.MobileBladeRootCombats![id],BusinessStore.Json)!=combat||wire.Observations.Any(x=>x.Upload&&x.Packet.Opcode==187||!x.Upload&&x.Packet.Opcode==176)||host.CaptureOrdinaryCreature(8,28732).ResourceState.Hp!=1440)throw new InvalidDataException("failed_recovery_repeated_debit_or_impact");
   Console.WriteLine("PASS isolated failed-snapshot clone real TCP reconnect cancels pending without new187,176, debit, impact, or RNG draw; new world target starts1440");
   Console.WriteLine(JsonSerializer.Serialize(new{Result="PASS_failed_recovery",PersistedMp=before,Status=ended.Status,Reason=ended.Reason,HistoricalDamage=ended.RootImpact!.Trace.Damage,HistoricalHpAfter=ended.RootImpact.Trace.HpAfter,World=after.MobileTumoWorld!.Version,Catalog=MobileBladeRootCombatPolicy.CatalogVersion(after)}));
  }
  finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
  if(!original.SequenceEqual(File.ReadAllBytes(input)))throw new InvalidDataException("original_failure_snapshot_changed");
  Console.WriteLine("PASS original failure snapshot retained byte-identical; recovery output is private and separate from fresh success run");
 }
}
