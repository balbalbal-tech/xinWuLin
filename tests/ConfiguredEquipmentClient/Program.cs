using System.Reflection;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.MobileBootstrap;
int checks=0;void Check(bool b,string s){if(!b)throw new Exception(s);checks++;}
void Reject(Action f,string s){try{f();}catch(InvalidDataException){checks++;return;}throw new Exception("accepted:"+s);}
uint owner=1;var hero=ObjGuid.Create(owner,11);
ItemInSlot Item(uint type,uint wire,uint slot)=>new(){Slot=slot,Item=new(){TypeId=type,Guid=wire,SerialNumber=wire,Owner=owner,Creator=owner,Count=1}};
HeroCreateBody Body(bool equipped)
{
 var body=new HeroCreateBody();body.Hero.Inventory.BagCapacity=64;
 foreach(uint type in new uint[]{1001,1005,1010})body.Hero.Inventory.Bag.Add(Item(type,MobileRootWeaponInventoryCatalog.KnownWire(owner,type,false),(uint)body.Hero.Inventory.Bag.Count));
 var configured=Item(900005,0x90000001u,equipped?10u:3u);
 if(equipped){body.Hero.Inventory.Equipment.Add(configured);body.Player.VisibleEquipment.Add(configured);}else body.Hero.Inventory.Bag.Add(configured);
 return body;
}
ConfiguredWeaponViewV2 View(int count=1)=>new(2,ConfiguredEquipmentManifest.Sha256,owner,1,1,Enumerable.Range(0,count).Select(i=>new ConfiguredWeaponItemV2("gs-0-3-10005-base-blade-v1",ConfiguredWeaponViewValidation.DefinitionHash("gs-0-3-10005-base-blade-v1"),900005,0x90000001u+(uint)i,0x90000001u+(uint)i,10+i,1,3+i,ConfiguredWeaponDefinitions.FindType(900005)!.Name,3,10005,30,1,100,0,0,0,1001,false)).ToArray());
MobileEquipmentState State(HeroCreateBody b,ConfiguredWeaponViewV2? view=null)=>new(hero,b,tumoDemo:true,luohanRoot:true,configuredEquipment:view??View());
Reject(()=>new MobileEquipmentState(hero,Body(false),tumoDemo:true,luohanRoot:true),"configured item without authoritative member view");
Reject(()=>State(Body(false),View() with{Character=owner+1}),"foreign owner view");
Reject(()=>State(Body(false),View(2)),"view missing actual member");
var bag=State(Body(false));Check(bag.Items.Count==4&&bag.Items.Last().Name.Contains("NEW"),"actual client NEW bag item");
var worn=State(Body(true));Check(worn.HasEquippedWeapon==true&&worn.Items.Single(x=>x.Storage==0).TypeId==900005,"actual client equipped view");
Check(!worn.MatchesConfiguredWeaponState(new(){Known=true,Approved=true,BagSlot=-1,Type=1001,WireGuid=MobileRootWeaponInventoryCatalog.KnownWire(owner,1001,false),Serial=MobileRootWeaponInventoryCatalog.KnownWire(owner,1001,false)}),"historical cast state cannot replace new equipped view");
Check(worn.MatchesConfiguredWeaponState(new(){Known=true,Approved=true,BagSlot=-1,Type=900005,WireGuid=0x90000001u,Serial=0x90000001u}),"current configured state accepted");
var snapshot=JsonSerializer.Serialize(worn.Items);var revision=worn.AppearanceRevision;
var stale=Item(1001,MobileRootWeaponInventoryCatalog.KnownWire(owner,1001,false),10);
Reject(()=>worn.CheckVisible(new[]{stale}),"stale legacy visible state");
Check(JsonSerializer.Serialize(worn.Items)==snapshot&&worn.AppearanceRevision==revision,"rejected stale legacy appearance never replaces current");
var unknown=Body(false);unknown.Hero.Inventory.Bag.Last().Item.TypeId=999999;Reject(()=>State(unknown),"unknown template");
var badWire=Body(false);badWire.Hero.Inventory.Bag.Last().Item.Guid=123;Reject(()=>State(badWire),"invalid new wire");
var duplicate=Body(false);duplicate.Hero.Inventory.Bag.Add(Item(900005,0x90000001u,4));Reject(()=>State(duplicate),"duplicate identity");
var sameType=Body(false);sameType.Hero.Inventory.Bag.Add(Item(900005,0x90000002u,4));Reject(()=>State(sameType),"unproven configured member not filtered out");Check(State(sameType,View(2)).Items.Count==5,"same template distinct legal instances");
Check(ConfiguredWeaponAuthentication.TryEvaluate(null,true,out var none)&&none is null,"old handshake optional");
Check(!ConfiguredWeaponAuthentication.TryEvaluate("bad",true,out _),"wrong digest rejected");
Check(!ConfiguredWeaponAuthentication.TryEvaluate(ConfiguredEquipmentManifest.Sha256,false,out _),"wrong mode rejected");
Check(ConfiguredWeaponAuthentication.TryEvaluate(ConfiguredEquipmentManifest.Sha256,true,out var accepted)&&accepted==ConfiguredEquipmentManifest.Sha256,"exact handshake accepted");
var asm=typeof(MobileEquipmentState).Assembly;
object? Call(string type,string method,object input)=>asm.GetType("Jianxia2.Client.Business."+type)!.GetMethod(method,BindingFlags.Static|BindingFlags.NonPublic)!.Invoke(null,new[]{input});
var appearance=Call("CombatTestEquipmentAppearance","FindByUnity",900005u)!;var aj=JsonSerializer.Serialize(appearance,appearance.GetType());
Check(aj.Contains("900005")&&aj.Contains("10005")&&aj.Contains("wea_knife_5"),"actual client NEW source identity reuses verified model");
var icon=Call("CombatTestItemIconCatalog","FindMobile",900005u)!;var legacyIcon=Call("CombatTestItemIconCatalog","FindMobile",1001u)!;
Check(icon.Equals(legacyIcon),"actual client explicit original icon alias");
Check(Call("CombatTestEquipmentAppearance","FindByUnity",999999u) is null,"unknown visual stays unsupported");
using(var pure=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,enableMultiCornerPath:true,enableBladeRootEndurance:true))
{
 const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
 object? Invoke(string name,object? value){try{return typeof(MobileBootstrapClient).GetMethod(name,flags)!.Invoke(pure,[value]);}catch(TargetInvocationException e)when(e.InnerException is not null){throw e.InnerException;}}
 object? Field(string name)=>typeof(MobileBootstrapClient).GetField(name,flags)!.GetValue(pure);
 Invoke("CommitConfiguredEquipmentAuthentication",true);typeof(MobileBootstrapClient).GetField("_selectingCharacter",flags)!.SetValue(pure,owner);
 Invoke("AcceptConfiguredEquipmentSelection",View());string before=JsonSerializer.Serialize(Field("_configuredEquipmentView"));
 Reject(()=>Invoke("PreflightConfiguredEquipmentAuthentication",new AuthResult{Success=true,ConfiguredEquipmentSha256=new string('0',64)}),"bad auth digest preflight");
 Check((bool)Field("_configuredEquipmentAccepted")!&&before==JsonSerializer.Serialize(Field("_configuredEquipmentView")),"bad auth preflight cannot mutate prior capability or view");
 Check(!(bool)Invoke("PreflightConfiguredEquipmentAuthentication",new AuthResult{Success=true})!&&(bool)Field("_configuredEquipmentAccepted")!,"valid legacy decision not committed early");
 Reject(()=>Invoke("AcceptConfiguredEquipmentSelection",View() with{Character=owner+1}),"late cross-character selection rejected");
 Reject(()=>Invoke("AcceptConfiguredEquipmentSelection",View() with{CapabilitySha256=new string('0',64)}),"bad selection digest rejected");
 Reject(()=>Invoke("AcceptConfiguredEquipmentSelection",View() with{Items=[View().Items[0] with{DefinitionSha256=new string('0',64)}]}),"bad source definition identity rejected");
 Check(before==JsonSerializer.Serialize(Field("_configuredEquipmentView"))&&(bool)Field("_configuredEquipmentAccepted")!,"invalid selection never partly replaces view or capability");
}

using(var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,enableMultiCornerPath:true,enableBladeRootEndurance:true))
{
 const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
 var t=typeof(MobileBootstrapClient);var pending=(Dictionary<string,ushort>)t.GetField("_pending",flags)!.GetValue(client)!;
 t.GetField("_configuredEquipmentAccepted",flags)!.SetValue(client,true);t.GetField("_selectingCharacter",flags)!.SetValue(client,owner);
 t.GetProperty("Phase")!.SetValue(client,MobileBootstrapPhase.Selecting);pending.Add("current-select",Op.CharacterSelect);
 var good=new ActionResult{RequestId="current-select",RequestOpcode=Op.CharacterSelect,Success=true,ConfiguredEquipment=View()};
 (bool Decoded,bool Stale) Decode(ActionResult value)
 {
  object?[] values=[new Jianxia2.Shared.Packet(Op.Result,WireJson.Encode(value)),null,false];
  try{return ((bool)t.GetMethod("TryDecodeConfiguredEquipmentSelection",flags)!.Invoke(client,values)!,(bool)values[2]!);}
  catch(TargetInvocationException e)when(e.InnerException is not null){throw e.InnerException;}
 }
 Check(Decode(good)==(true,false)&&pending.Count==1&&t.GetField("_configuredEquipmentView",flags)!.GetValue(client) is null,"current selection preflight is pure");
 Reject(()=>Decode(good with{ConfiguredEquipment=View() with{Character=owner+1}}),"wrong active character");
 Reject(()=>Decode(good with{ConfiguredEquipment=View() with{CapabilitySha256=new string('0',64)}}),"active bad capability digest");
 Reject(()=>Decode(good with{ConfiguredEquipment=View() with{Items=[View().Items[0],View().Items[0]]}}),"duplicate member active selection");
 Check(Decode(good with{RequestId="late-select",ConfiguredEquipment=View() with{Character=owner+1}})==(true,true),"late cross identity dropped before commit");
 t.GetProperty("Phase")!.SetValue(client,MobileBootstrapPhase.InMap);Check(Decode(good)==(true,true),"selection replay in map ignored");
 t.GetProperty("Phase")!.SetValue(client,MobileBootstrapPhase.Selecting);t.GetField("_configuredEquipmentAccepted",flags)!.SetValue(client,false);Check(Decode(good)==(true,true),"unnegotiated extension not accepted");
 Check(pending.Count==1&&t.GetField("_configuredEquipmentView",flags)!.GetValue(client) is null,"all decoder rejects leave pending and view intact");
}
Console.WriteLine($"PASS actual compiled client inventory/display/capability: {checks}; no GUI rendering claim");
