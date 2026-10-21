using System.Reflection;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Business;
using C=Jianxia2.Shared.MobileAggregatedQiRecoveryContract;
using W=Jianxia2.Shared.MobileAggregatedQiRecoveryWireContract;
using Wire=Jianxia2.Shared.Packet;
int checks=0;
if(MobileBladeRootCombatContract.ActionCatalogVersion!=43)throw new InvalidOperationException("private43_reference_required");
void Check(bool b,string label){if(!b)throw new Exception("FAIL "+label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action a,string exact,string label){try{a();}catch(InvalidDataException e){Check(e.Message==exact,label+" exact="+exact);return;}throw new Exception("FAIL accepted "+label);}
string Hash(string s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s))).ToLowerInvariant();
string resourceHash(string audit)=>Hash(C.PolicyId+"|"+C.CanonicalRules+"|v4="+MobileAggregatedQiExtensionContract.PolicySha256+"|slow="+C.SlowRulesSha256+"|publication="+C.PendingPublicationSha256+"|ordinary-audit="+audit);
Check(C.PolicySha256==resourceHash(MobileLieyangSlowAuditContract.Sha256),"v5 policy exactly pins independent mandatory-audit rules");
Check(MobileLieyangSlowStorePolicy.Sha256==Hash(MobileLieyangSlowAuditContract.Sha256+"|v5="+C.PolicySha256),"store independently pins same audit and current v5 without cyclic initialization");
Check(C.PolicySha256!="817bbeedd03317782ff6cfd6893c259a3eaa3feaae3992105987e5c848e30289","unpublished r4-r5 policy deliberately not current r6");
Check(!C.IsViewValid(C.Inactive() with{PolicySha256="817bbeedd03317782ff6cfd6893c259a3eaa3feaae3992105987e5c848e30289"}),"old pre-fix view fail closed no claimed candidate compatibility");
string[] modes=[MobileBladeRootCombatContract.RuntimeMode,MobileBladeRootFieldContract.RuntimeMode,MobileBladeRootEnduranceContract.RuntimeMode];
string[] ids=[C.YangyanDefinitionId,C.LieyangDefinitionId,C.MeihuaDefinitionId,C.JingangDefinitionId];
foreach(var id in ids){var d=C.Find(id)!;var source=id switch{C.YangyanDefinitionId=>MobileAggregatedQiExtensionContract.Yangyan(),C.LieyangDefinitionId=>MobileAggregatedQiExtensionContract.Lieyang(),C.MeihuaDefinitionId=>MobileAggregatedQiExtensionContract.Meihua(),_=>MobileAggregatedQiExtensionContract.Jingang()};Check(d.ConfigurationDigest==Hash(C.PolicyId+"|"+C.PolicySha256+"|"+id+"|"+source.ConfigurationDigest),"exact current four-root hash closure "+d.SourceSkillId);Check(d.ConfigurationDigest!=Hash(C.PolicyId+"|"+resourceHash(new string('a',64))+"|"+id+"|"+source.ConfigurationDigest),"audit mutation changes root digest "+d.SourceSkillId);}
foreach(string mode in modes)
{
 bool endurance=mode==modes[2],field=mode==modes[1];
 var definitions=(endurance?BladeRootEnduranceDefinitions.All:BladeRootCombatDefinitions.All).ToArray();
 var owner=new OnlineState{MobileTumoWorld=new(){Policy=mode,Version=endurance?50:field?49:48,Sha256=endurance?MobileBladeRootCombatPolicy.EnduranceHash:field?MobileBladeRootCombatPolicy.FieldHash:MobileBladeRootCombatPolicy.Hash}};
 Check(definitions.Length==25&&definitions[^1].SourceSkillId==2367&&!definitions.Any(d=>d.SourceSkillId==110),"current43 exact25 Mingjing tail no foreign Liuhe "+mode);
 Check(W.MatchesCatalog(definitions,mode),"actual Host catalog exact pins "+mode);
 using var h=new Harness(mode);
 var state=new MobileTumoDemoState{PolicyId=W.StatePolicy(mode)!,ActionCatalogVersion=43,Definitions=definitions,Enabled=true,Saved=true,CharacterId=42,Generation=1,MovementSession=new string('a',32),MapId=8,StateSequence=1,PlayerRevision=1,Revision=0,ServerTimeMs=100,NextCastSequence=1,TargetUid=field?0u:28732u,TargetKnown=false,TargetCreationGeneration=0,Targets=field?[]:null,Status="ready",Available=true,Weapon=new(){Known=false,Approved=false,BagSlot=-2},DachengPassive=MobileDachengPassiveContract.Grant,Cooldowns=definitions.Select(d=>new MobileBladeCooldownState(d.DefinitionId,0)).ToArray(),CooldownClockValid=true,Gas=new(MobileLuohanRootContract.GasPolicyId,1,10,10,1),AggregatedQi=C.Inactive(),TargetHealth=endurance?MobileBladeRootEnduranceContract.TargetHealth:null};
 Check(W.MatchesState(state,mode),"matching current state shape and pins "+mode);
 h.Live(state);Check(true,"actual live2961 validation accepts exact catalog "+mode);
 h.Retire();Check(h.Drain(state),"actual retired2961 drain accepts exact catalog "+mode);
 foreach(string id in ids)
 {
  var d=definitions.Single(x=>x.DefinitionId==id);
  Check(d==W.Expected(mode,id)&&d==MobileAggregatedQiRecoveryDefinitions.Find(owner,id),"actual world provider and wire agree "+mode+"/"+d.SourceSkillId);
  if(endurance)Check(d.ConfigurationDigest==d.ConfigurationDigest.ToUpperInvariant(),"endurance wrapper preserves original uppercase byte identity "+d.SourceSkillId);
  var valid=h.Start(mode,d,endurance);
  Check(MobileBladeObserverContract.IsStartValid(valid)&&W.MatchesObserver(valid),"complete observer shape and exact pin "+mode+"/"+d.SourceSkillId);
  h.Observer(valid);Check(h.Client.BladeObserverEvents.Count==0,"exact observer pin passes but no current scope means no rendering "+d.SourceSkillId);
  string[] badHashes=[new string('f',64),definitions.First(x=>C.IsResourceDefinition(x.DefinitionId)&&x.DefinitionId!=id).ConfigurationDigest,W.Expected(endurance?modes[0]:modes[2],id)!.ConfigurationDigest];
  for(int n=0;n<badHashes.Length;n++)
  {
   var bad=d with{ConfigurationDigest=badHashes[n]};
   Check(C.MatchesDefinition(bad)&&!W.MatchesDefinition(bad,mode),"shape is not authority "+mode+"/"+d.SourceSkillId+"/"+n);
   var forged=state with{Definitions=definitions.Select(x=>x.DefinitionId==id?bad:x).ToArray()};
   Reject(()=>h.Live(forged),"aggregated_qi_recovery_live_definition_pin","actual live2961 rejects forged pin "+d.SourceSkillId+"/"+n);
   Check(!h.Drain(forged),"actual retired2961 rejects forged pin "+d.SourceSkillId+"/"+n);
   Reject(()=>h.Observer(valid with{Definition=bad}),"aggregated_qi_recovery_observer_definition_pin","actual observerStart rejects forged pin "+d.SourceSkillId+"/"+n);
   Check(h.Client.BladeObserverEvents.Count==0&&h.Client.TumoDemoEvents.Count==0,"three rejected entries emit no visual effects "+d.SourceSkillId+"/"+n);
  }
 }
 // Published107/2337/2367 exact-world gates must survive all three receiving entries.
 foreach(int source in new[]{107,2337,2367})
 {
  var d=definitions.Single(x=>x.SourceSkillId==source);
  var valid=h.Start(mode,d,endurance);
  Check(MobileBladeObserverContract.IsStartValid(valid),"published observer valid "+mode+"/"+source);
  h.Observer(valid);Check(h.Client.BladeObserverEvents.Count==0,"published observer without current scope never renders "+source);
  var opposite=(endurance?BladeRootCombatDefinitions.All:BladeRootEnduranceDefinitions.All).Single(x=>x.SourceSkillId==source);
  foreach(string hash in new[]{new string('f',64),opposite.ConfigurationDigest,definitions.Single(x=>x.SourceSkillId==(source==107?2337:107)).ConfigurationDigest})
  {
   var bad=d with{ConfigurationDigest=hash};var forged=state with{Definitions=definitions.Select(x=>x.DefinitionId==d.DefinitionId?bad:x).ToArray()};
   Reject(()=>h.Live(forged),"mobile_tumo_demo_state_domain","published live exact-world pin "+mode+"/"+source);
   Check(!h.Drain(forged),"published retired exact-world pin "+mode+"/"+source);
   Reject(()=>h.Observer(valid with{Definition=bad}),"blade_observer_start_shape","published observer exact-world pin "+mode+"/"+source);
  }
  Reject(()=>h.Observer(valid with{RuntimeMode="unknown"}),"blade_observer_start_shape","published observer unknown mode "+source);
 }
 // Synthetic actual receiver only, not real negotiated TCP. A valid43 catalogue
 // must not discard the independently negotiated45 state/sequence/retirement.
 using(var ch=new Harness(mode))
 {
  ch.ChanyuanAccepted(true);
  Reject(()=>ch.Live(state),"chanyuan_negotiated_state_missing","negotiated45 missing field still rejects "+mode);
  var learned=new MobileChanyuanLearningState{Sequence=1,EquipmentRevision=1,PlayerRevision=1,ActorRevision=1,Status="unlearned"};
  Check(MobileChanyuanLearningContract.ValidState(learned),"typed45 source shape exact");
  ch.Live(state with{Chanyuan=learned});Check(ch.Client.ChanyuanLearning.Value==learned,"valid43 state consumes independent45 view "+mode);
  Reject(()=>ch.Live(state with{StateSequence=2,Chanyuan=learned}),"chanyuan_state_sequence","new43 packet cannot reuse45 sequence "+mode);
  ch.RetireTumo();Check(ch.Client.ChanyuanLearning.Value is null&&!ch.Client.ChanyuanLearning.Pending,"actual Tumo retirement clears45 owned view "+mode);
 }
 using(var old=new Harness(mode))
 {
  foreach(int version in new[]{34,36,39,40,41,42})
  {var wrong=state with{ActionCatalogVersion=version};Reject(()=>old.Live(wrong),"aggregated_qi_recovery_live_definition_pin","old catalogue cannot enter current43 receiver "+version);old.Retire();Check(!old.Drain(wrong),"old catalogue cannot drain as current43 "+version);}
 }
 Check(!W.MatchesState(state,"unknown")&&W.Expected("unknown",ids[0]) is null,"unknown runtime never falls through to standard");
 var original=owner.MobileTumoWorld!;owner.MobileTumoWorld=original with{Sha256=new string('f',64)};Check(ids.All(id=>MobileAggregatedQiRecoveryDefinitions.Find(owner,id) is null),"Host rejects forged world marker not generic bool "+mode);owner.MobileTumoWorld=original with{Version=999};Check(ids.All(id=>MobileAggregatedQiRecoveryDefinitions.Find(owner,id) is null),"Host rejects unknown world version "+mode);owner.MobileTumoWorld=original with{Policy="unknown"};Check(ids.All(id=>MobileAggregatedQiRecoveryDefinitions.Find(owner,id) is null),"Host rejects unknown world policy "+mode);
 if(field){var bad=state with{Targets=[new(999999,1)]};Reject(()=>h.Live(bad),"aggregated_qi_recovery_live_definition_pin","field directory unknown target rejected live");Check(!h.Drain(bad),"field directory unknown target rejected retired");}
 var badObserver=h.Start(mode,definitions.Single(d=>d.DefinitionId==C.LieyangDefinitionId),endurance) with{RuntimeMode="unknown"};Reject(()=>h.Observer(badObserver),"aggregated_qi_recovery_observer_definition_pin","unknown observer runtime rejected");
 badObserver=badObserver with{RuntimeMode=mode,TargetUid=999999};Reject(()=>h.Observer(badObserver),"aggregated_qi_recovery_observer_definition_pin","unknown target rejected observer");
}
var defs=BladeRootCombatDefinitions.All.ToArray();
var view=new MobileTumoDemoView(true,defs,11931,"",0,true,true,true,true,"fixture",false,true,"ready",RootCombat:true,Gas:new(MobileLuohanRootContract.GasPolicyId,1,10,10,1),AggregatedQi:C.Inactive());
Check(view.AggregatedQiKnown&&view.ResourcesEnough&&view.CostText=="消耗聚气1"&&view.SupportText.Contains("85%持续3秒"),"actual K-view recognizes new Qi and NEW slow text MP0 not false insufficiency");
Check(!(view with{CurrentMp=100,AggregatedQi=C.Inactive() with{Activated=true,Current=0,Revision=1}}).ResourcesEnough,"MP100 cannot replace missing Qi1");
Check(!(view with{AggregatedQi=MobileAggregatedQiExtensionContract.Inactive()}).AggregatedQiKnown,"old v4 view not new recovery resource authority");
Console.WriteLine("RECOVERY43_SOURCE_LINKED_WIRE_PINS_PASS "+checks+"; actual receiver methods plus synthetic packets, no ordinary TCP or render claim");
sealed class Harness:IDisposable
{
 public MobileBootstrapClient Client{get;}
 readonly string mode;
 readonly TcpListener listener=new(IPAddress.Loopback,0);
 readonly TcpClient peer;
 object owner=null!;
 public Harness(string mode){this.mode=mode;Client=new(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootCombat:mode==MobileBladeRootCombatContract.RuntimeMode,enableBladeRootField:mode==MobileBladeRootFieldContract.RuntimeMode,enableBladeRootEndurance:mode==MobileBladeRootEnduranceContract.RuntimeMode);Field("<EnteredMap>k__BackingField",new PlayerEnterMap(ObjGuid.Create(42,11),InstGuid.Create(1,8,1),default,new(0,0,1)));Field("_bladeObserverAccepted",true);Field("_bladeObserverCompleteAccepted",true);
listener.Start();var incoming=listener.AcceptTcpClientAsync();if(!Client.Connection.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port).GetAwaiter().GetResult())throw new IOException("loopback connection");peer=incoming.GetAwaiter().GetResult();
var hero=ObjGuid.Create(42,11);var map=InstGuid.Create(1,8,1);Field("<Presentation>k__BackingField",new MobileBootstrapSnapshot(new MobileMapPresentation(Client.InstanceId,Client.ConnectionGeneration,Client.ScopeEpoch,hero,map,default),true,new MobileHeroPresentation(hero,map,default,1011,"fixture",1,100,100,0,false){Mp=100,MaxMp=110},new Dictionary<ObjGuid,MobileNpcPresentation>()));
var type=typeof(MobileBootstrapClient).GetNestedType("SelectedWorldOwner",BindingFlags.NonPublic)!;owner=Activator.CreateInstance(type,Client.InstanceId,Client.ConnectionGeneration,Client.AuthenticationGeneration,hero)!;
Field(mode==MobileBladeRootCombatContract.RuntimeMode?"_bladeRootCombatAccepted":mode==MobileBladeRootFieldContract.RuntimeMode?"_bladeRootFieldAccepted":"_bladeRootEnduranceAccepted",true);
}
 void Field(string name,object? value)=>typeof(MobileBootstrapClient).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(Client,value);
 object? Call(string name,params object?[] args){try{return typeof(MobileBootstrapClient).GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(Client,args);}catch(TargetInvocationException e)when(e.InnerException is not null){System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();throw;}}
 public void ChanyuanAccepted(bool accepted)=>Field("_chanyuanAccepted",accepted);
 public void RetireTumo()=>Call("RetireTumoDemo");
 public void Live(MobileTumoDemoState state){Field("<Phase>k__BackingField",MobileBootstrapPhase.InMap);Field("_worldOwner",owner);Call("ReceiveTumoDemoState",new Wire(MobileTumoDemoOp.State,WireJson.Encode(state)));}
 public void Retire(){Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);Field("<ScopeEpoch>k__BackingField",1L);var type=typeof(MobileBootstrapClient).GetNestedType("TumoRetiredPrefix",BindingFlags.NonPublic)!;var prefix=Activator.CreateInstance(type,Client.ConnectionGeneration,0L,ObjGuid.Create(42,11),8,null,1,new string('a',32),0u,0UL,default(ObjGuid),null)!;type.GetProperty("RootCombat")!.SetValue(prefix,true);type.GetProperty("RootField")!.SetValue(prefix,mode==MobileBladeRootFieldContract.RuntimeMode);type.GetProperty("RootEndurance")!.SetValue(prefix,mode==MobileBladeRootEnduranceContract.RuntimeMode);Field("_tumoRetiredPrefix",prefix);}
 public bool Drain(MobileTumoDemoState state){Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);Field("_worldOwner",null);return (bool)Call("TryDrainRetiredTumoPacket",new Wire(MobileTumoDemoOp.State,WireJson.Encode(state)))!;}
 public MobileBladeObserverStart Start(string runtime,MobileBladeActionDefinition d,bool endurance)=>new(){PolicyId=MobileBladeObserverContract.PolicyIdFor(d),PolicyVersion=MobileBladeObserverContract.VersionFor(d),PublicationId=new string('b',32),ObserverCharacterId=42,ObserverGeneration=1,ObserverMovementSession=new string('a',32),MapId=8,RuntimeMode=runtime,CasterUid=43,CasterCharacterGeneration=1,CasterCreationGeneration=1,TargetUid=28732,TargetCreationGeneration=1,TargetSessionEpoch=new string('c',32),CastSerial=1,CastInstance=((ulong)43<<32)|1,Definition=d,TargetHealth=endurance?MobileBladeRootEnduranceContract.TargetHealth:null,MaximumHp=endurance?1440:144};
 public void Observer(MobileBladeObserverStart start)=>Call("ReceiveBladeObserverControl",new Wire(MobileBladeObserverContract.Start,WireJson.Encode(start)));
 public void Dispose(){Client.Dispose();peer.Dispose();listener.Stop();}
}
