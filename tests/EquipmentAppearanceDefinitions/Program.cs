using Jianxia2.Client.Business;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
CombatTestCosmeticAliasCases.Run();
RuntimeConfigurationCases.Run(!args.Contains("--configuration-probe"));
int checks=0;
void Check(bool value,string reason){checks++;if(!value)throw new Exception(reason);}
void Reject(Action action,string reason){try{action();}catch(InvalidDataException){checks++;return;}throw new Exception("accepted:"+reason);}
ItemInSlot Wire(uint type,uint slot=10,uint count=1)=>new(){Slot=slot,Item=new(){TypeId=type,Count=count}};
// Independent frozen formal256 expectations, not loaded from the new configuration.
var expected=new (uint Type,int Detail,int Particular,uint Model,int Hand,string Resource,bool Female,bool TestLookup)[]{
(1001,3,53,3009,2,"wea_knife_5",false,true),(1010,8,86,4229,2,"wea_spear_10",false,true),
(2249,2,14219,4496,2,"wea_sword_16",false,true),(2171,3,2219,4629,2,"wea_knife_16",false,true),
(2177,8,3219,4490,2,"wea_rod_3",false,true),(1006,6,97,3008,2,"wea_spear_4",false,true),
(1008,4,108,4237,1,"wea_bow_3",false,true),(1009,5,29,4226,2,"wea_stick_4",false,true),
(1011,9,75,4223,2,"wea_pen_4",false,true),(1002,7,1,3011,3,"wea_knife2_3",false,true),
(1005,0,3,0,0,"",false,true),(1007,1,42,0,0,"",false,true),(1013,11,1,4218,3,"wea_claw_3",false,true),
(1015,14,10016,4542,3,"wea_sword_23",false,true),(1012,10,64,4233,1,"wea_piano_3",true,false),
(1014,12,10013,4217,2,"wea_flute_2",true,false),(1004,13,1,3012,2,"wea_shan_2",true,false)};
foreach(var e in expected){
var x=CombatTestEquipmentAppearance.FindByUnity(e.Type);Check(x is not null,"known:"+e.Type);var v=x!;
Check((v.Genre,v.Detail,v.Particular,v.UnityItem,v.Model,v.HandType,v.Resource)==(0,e.Detail,e.Particular,e.Type,e.Model,e.Hand,e.Resource),"definition");
Check(v.RequiresFemaleBody==e.Female,"female");Check(v.HasNoHandheldModel==(e.Hand==0),"no-model");
Check(v.SourceSockets.Count==(e.Hand==0?0:e.Hand==3?2:1),"sockets");
Check(CombatTestEquipmentAppearance.Registered(v with{}),"value-equality");Check(!CombatTestEquipmentAppearance.Registered(v with{Resource="wea_unverified"}),"forgery");
var ordinary=OrdinaryPlayerEquipmentAppearance.Select([Wire(e.Type)],true);
Check(ordinary.Weapon==v&&ordinary.UnmappedItems==0&&ordinary.Diagnostic.Contains("source_equipped_walk"),"ordinary");
var item=new CombatTestItemSnapshot{Genre=0,Detail=e.Detail,Particular=e.Particular,Name=v.Name,Quantity=1,AllowedEquipmentSlot=2,WeaponType=e.Detail,SourceCatalogSha256=CombatTestEquipmentAppearance.WeaponSourceSha256};
Check((CombatTestEquipmentAppearance.Find(item)==v)==e.TestLookup,"test-boundary");
Check(CombatTestEquipmentAppearance.Find(item with{SourceCatalogSha256=new string('0',64)}) is null,"source-fence");
Check(CombatTestEquipmentAppearance.Find(item with{Quantity=2}) is null,"quantity-fence");
Check(CombatTestEquipmentAppearance.Find(item with{AllowedEquipmentSlot=1}) is null,"slot-fence");
Check(CombatTestEquipmentAppearance.Find(item with{Name="wrong"}) is null,"name-fence");
Check(CombatTestEquipmentAppearance.Find(item with{WeaponType=99}) is null,"class-fence");
if(e.TestLookup){Check(CombatTestEquipmentAppearance.DisplayName(item).EndsWith(" [外观测试]")==(e.Type is 1001 or 1010),"legacy-label");
var description=CombatTestEquipmentAppearance.Description(item);
Check(e.Hand==0?description.StartsWith("原配置无手持模型"):description.StartsWith(e.Type is 1001 or 1010 or 1006 or 1008 or 1009 or 1011 or 1002 or 1013 or 1015?"NEW 外观测试武器":"原GS显示字段等价桥"),"legacy-description");}}
Check(CombatTestEquipmentAppearance.FindByUnity(999999) is null,"unknown-type");Check(CombatTestEquipmentAppearance.Find(null) is null,"null-snapshot");
Check(OrdinaryPlayerEquipmentAppearance.Select(null).Diagnostic=="base_appearance","null-base");
Check(OrdinaryPlayerEquipmentAppearance.Select([Wire(999999)]).UnmappedItems==1,"unknown-base");
Check(OrdinaryPlayerEquipmentAppearance.Select([Wire(1001,10,2)]).Weapon is null,"wire-quantity");
Check(OrdinaryPlayerEquipmentAppearance.Select([Wire(1001,3)]).Weapon is null,"wire-slot");
Check(OrdinaryPlayerEquipmentAppearance.Select([Wire(7595,2)]).UpperBody==CombatTestClothingAppearance.BlueWhale,"clothing");
Reject(()=>OrdinaryPlayerEquipmentAppearance.Select([Wire(1001),Wire(1010)]),"duplicate-slot");
Reject(()=>OrdinaryPlayerEquipmentAppearance.Select([Wire(1001,42)]),"out-of-range-slot");
Reject(()=>OrdinaryPlayerEquipmentAppearance.Select(Enumerable.Range(0,43).Select(i=>Wire(1001,(uint)i)).ToArray()),"count");
if(args.Contains("--configuration-probe")){var probe=OrdinaryPlayerEquipmentAppearance.Select([Wire(900001)]);
Check(probe.Weapon is{UnityItem:900001,Model:3009,Resource:"wea_knife_5"}&&probe.UnmappedItems==0,"config-only-presentation");
Check(CombatTestEquipmentAppearance.Registered(probe.Weapon!),"config-only-registered");}
else Check(CombatTestEquipmentAppearance.FindByUnity(900001) is null,"probe-not-shipped");
Console.WriteLine($"PASS equipment appearance definitions: {checks} checks; configurationProbe={args.Contains("--configuration-probe")}");
