using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
if(args.Length!=2)throw new ArgumentException("worktree synthetic-account-cleared-state");
string root=Path.GetFullPath(args[0]);
string H(string s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s))).ToLowerInvariant();
OnlineState Clone(OnlineState o)=>JsonSerializer.Deserialize<OnlineState>(JsonSerializer.Serialize(o,BusinessStore.Json),BusinessStore.Json)!;
var baseline=JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(args[1]),BusinessStore.Json)!;uint character=baseline.MobileMetricRecords.Single(x=>x.Value.RootMedicine?.Uses.Count==2).Key;
void Validate(OnlineState s){MobileRootMedicinePolicy.Validate(s);MobileTumoEquipmentPolicy.ValidatePlayer(s,character);}
OnlineState Prepare(){var s=Clone(baseline);var p=s.AdventurePlayers[character];var w=s.MobileTumoWeapons![character];long high=MobileRootWeaponExtensionPolicy.CommittedTimeHighWatermark(s,character);
 var request=new MobileRootWeaponGrantRequest(character,p.CharacterGeneration,H("independent8/9"),H("independent8/9request"),high+1,p.CreatedUtc.ToUnixTimeMilliseconds(),p.Revision,s.Gameplay.Actors[character].Revision,w.Revision,p.Revision,high);
 var grant=MobileRootWeaponExtensionPolicy.StageGrant(w,p.Inventory,request,MobileRootWeaponExtensionPolicy.CompleteIdentifiers(MobileWeaponSupplyPolicy.AllIdentifiers(s),MobileRootWeaponExtensionPolicy.AllMedicineGrantIdentities(s)),true,MobileRootMedicinePolicy.Items(s,character).Select(x=>x.SourceInstanceId));
 s.MobileTumoWeapons[character]=grant.Owner;p.Inventory=grant.Inventory;p.Revision=grant.PlayerRevision;var m=s.MobileMetricRecords[character];s.MobileMetricRecords[character]=m with{Resources=m.Resources with{Hp=1,Mp=0}};p.Hp=1;Validate(s);return s;}
long Now(OnlineState s)=>MobileRootWeaponExtensionPolicy.CommittedTimeHighWatermark(s,character)+1;
string session=new('a',32);int mapId=checked((int)MobileMetricStorePolicy.MapOf(baseline.MobileMetricRecords[character]).MobileMapId);
ConfiguredMedicineGrantV3 Grant(OnlineState s,string key="independentGrant")=>MobileRootMedicinePolicy.StageConfiguredSupply(s,character,s.AdventurePlayers[character].CharacterGeneration,H(key),H(key+"request"),Now(s),s.AdventurePlayers[character].Revision,MobileRootMedicinePolicy.Revision(s,character),session,mapId);

string index=Path.Combine(ConfiguredMedicineCatalog.DirectoryPath,"configured-supply.v3.json");byte[] original=File.ReadAllBytes(index);
try{
 var node=System.Text.Json.Nodes.JsonNode.Parse(original)!;node["Enabled"]=true;File.WriteAllText(index,node.ToJsonString());
 var state=Prepare();var grant=Grant(state);Validate(state);ColdSlotProbe.Run(state,character,grant);
 foreach(var spec in new[]{("server-business/Online/bin/Debug/net8.0/Jianxia2.Shared","shared/MobileRootMedicineV3Protocol.cs"),("client/.godot/mono/temp/bin/Debug/Jianxia2.Client","client/Networking/MobileBootstrap/MobileBootstrapClient.RootMedicine.cs")})
 {
  var actual=spec.Item2.StartsWith("shared/")?typeof(MobileRootMedicineV3Contract).Assembly:typeof(MobileBootstrapClient).Assembly;
  if(!SHA256.HashData(File.ReadAllBytes(actual.Location)).SequenceEqual(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,spec.Item1+".dll")))) )throw new Exception("loaded DLL differs from final candidate");
  using var pefile=File.OpenRead(actual.Location);using var pe=new PEReader(pefile);var entry=pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView);var cv=pe.ReadCodeViewDebugDirectoryData(entry);
  using var stream=File.OpenRead(Path.Combine(root,spec.Item1+".pdb"));using var provider=MetadataReaderProvider.FromPortablePdbStream(stream);var reader=provider.GetMetadataReader();var identity=reader.DebugMetadataHeader!.Id.ToArray();if(new Guid(identity.AsSpan(0,16))!=cv.Guid||BitConverter.ToUInt32(identity,16)!=entry.Stamp)throw new Exception("PE/PDB identity mismatch");
  var doc=reader.Documents.Select(h=>reader.GetDocument(h)).Single(d=>reader.GetString(d.Name).Replace('\\','/').EndsWith('/'+spec.Item2));
  if(!reader.GetBlobBytes(doc.Hash).SequenceEqual(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,spec.Item2)))))throw new Exception("PDB/source mismatch");
  Console.WriteLine("PASS final actual DLL/PDB source checksum "+spec.Item2);
 }
 Console.WriteLine("FINALPASS actual Client DLL cold slot union: forged both orders rejected, valid both orders accepted, exact compiled source verified");
}finally{File.WriteAllBytes(index,original);}
internal static class ColdSlotProbe
{
 internal static void Run(OnlineState state,uint id,ConfiguredMedicineGrantV3 grant)
 {
  var items=MobileRootMedicinePolicy.Items(state,id);uint slot=items.First(i=>i.SourceInstanceId is>=4 and<=7).Slot;
  var duplicate=grant.Item with{Slot=slot};var forged=grant with{Item=duplicate};var metric=state.MobileMetricRecords[id];
  var view=new MobileRootMedicineState{CharacterId=id,Generation=grant.Generation,MovementSession=grant.MovementSession,MapId=grant.MapId,PolicyId=MobileRootMedicineV3Contract.PolicyId,PolicyVersion=3,
   ExecutionPhase="configured",ExecutionOwnerVersion=3,ExecutionEpoch=grant.RevisionAfter,ConfiguredGrant=forged,ExecutionDefinitions=MobileRootMedicinePolicy.Definitions3(state,id),
   StateSequence=1,Revision=MobileRootMedicinePolicy.Revision(state,id),PlayerRevision=state.AdventurePlayers[id].Revision,PositionRevision=state.Gameplay.Actors[id].Revision,Granted=true,Saved=true,
   Hp=metric.Resources.Hp,MaxHp=105,Mp=metric.Resources.Mp,MaxMp=110,HpUsed=MobileRootMedicinePolicy.HpUsed(state,id),MpUsed=MobileRootMedicinePolicy.MpUsed(state,id),
   Items=items.Select(i=>i.SourceInstanceId==grant.Item.SourceInstanceId?duplicate:i).ToArray()};
  bool contractAccepted=MobileRootMedicineV3Contract.StateValid(view);Console.WriteLine("COLD-SLOT contract accepted legacy/dynamic duplicate slot="+contractAccepted);
  bool dynamicFirst=Probe(true),legacyFirst=Probe(false);
  Console.WriteLine("COLD-SLOT actualClient dynamic-first accepted="+dynamicFirst+" legacy-first accepted="+legacyFirst);
  if(contractAccepted||dynamicFirst||legacyFirst)throw new Exception("FAIL forged cold fifth medicine shares legacy slot but is admitted when dynamic item precedes legacy inventory");
  view=view with{ConfiguredGrant=grant,Items=items};
  if(!Probe(true)||!Probe(false))throw new Exception("valid cold medicine order refused");
  bool Probe(bool first)
  {
   using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,enableMultiCornerPath:true,enableBladeRootEndurance:true);
   const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;var type=typeof(MobileBootstrapClient);type.GetField("_selectingCharacter",flags)!.SetValue(client,id);type.GetField("_rootMedicineVersion",flags)!.SetValue(client,3);type.GetField("_rootMedicineAccepted",flags)!.SetValue(client,true);
   var order=first?view.Items.OrderByDescending(i=>i.SourceInstanceId).ToArray():view.Items.OrderBy(i=>i.SourceInstanceId).ToArray();var body=new HeroCreateBody();
   body.Hero.Inventory.Bag=order.Select(i=>new ItemInSlot{Slot=i.Slot,Item=new(){Guid=i.WireGuid,SerialNumber=i.SerialNumber,TypeId=i.DisplayTypeId,Count=i.Count,Owner=id,Creator=id,Status=0}}).ToList();
   try{type.GetMethod("ExtractRootMedicineInventory",flags)!.Invoke(client,[new ObjGuid(id),body]);var actual=(Dictionary<long,MobileRootMedicineItem>)type.GetMethod("RootMedicineWireFor",flags)!.Invoke(client,[view])!;return actual.Values.OrderBy(i=>i.SourceInstanceId).SequenceEqual(view.Items.OrderBy(i=>i.SourceInstanceId));}
   catch(TargetInvocationException e)when(e.InnerException is InvalidDataException){return false;}
  }
 }
}
