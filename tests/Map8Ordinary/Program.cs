using Jianxia2.Client.QA;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
int checks=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
CreatureCreateBody West(){var b=OrdinaryRepeatedFixture.Npc();b.Locatable.Position=new(14.93239975f,0,10.26000023f);b.Locatable.Direction=new(0,0,-1);b.Locatable.ModelId=4300;b.Unit.CharPrototypeId=1797;b.Creature.SpawnId=45132;b.Creature.NameOverride="明教接引人司行方";b.Values32[24]=0;return b;}
SingleThread.Run(async()=>{
 foreach(var item in new[]{(25u,false),(8u,false),(8u,true)}){
 var (map,cross)=item;OrdinaryRepeatedFixture.Instance=InstGuid.Create(1,checked((ushort)map),1);
 await using var f=await OrdinaryRepeatedFixture.Open(cross:cross);await f.Authenticate();await f.Loading();var c=f.Client;
 bool allowed=map==25||cross;Check(c.Presentation.Map!.Definition.AllowsOrdinaryCreature==allowed,"one capability definition "+item);
 var b=new MobileBootstrapViewBinding(c.InstanceId,c.ConnectionGeneration,c.ScopeEpoch,OrdinaryRepeatedFixture.HeroGuid,OrdinaryRepeatedFixture.Instance);var h=new CallbackHarness(c,b);
 h.Invoke(b with{ScopeEpoch=b.ScopeEpoch-1});Check(c.Phase==MobileBootstrapPhase.Loading,"stale callback rejected "+item);
 if(allowed){var scope=c.OrdinaryScope;typeof(MobileBootstrapClient).GetProperty("OrdinaryScope")!.SetValue(c,null);h.Invoke(b);Check(c.Phase==MobileBootstrapPhase.Loading,"missing required scope blocks45 "+item);typeof(MobileBootstrapClient).GetProperty("OrdinaryScope")!.SetValue(c,scope);}
 h.Invoke(b);Check(c.Phase==MobileBootstrapPhase.AwaitingEnter&&(await f.Read()).Opcode==45&&h.AttachCount==(allowed?1:0),"actual callback correct attach then45 "+item);
 h.Invoke(b);Check(!c.CompleteMapLoad(c.ScopeEpoch),"duplicate45 suppressed "+item);await f.EnterHero();
 if(map==8&&cross){
 var scope=c.OrdinaryScope!;var npc=ObjGuid.Create(45132,10);
 await f.SendWorld(MobileWorldCodec.EncodeCreateObject(new(npc,West()),OrdinaryRepeatedFixture.HeroGuid));await f.WaitIncoming();c.Pump();
 var e=scope.Registry.FindController(npc)!;var projection=scope.Project(e);Check(c.Phase==MobileBootstrapPhase.InMap&&projection.Asset==OrdinaryAssetContract.Creature1797&&projection.HeadingDegrees==180&&projection.Name=="明教接引人司行方","real west finite asset projection");
 foreach(string bad in new[]{"model","weapon","direction","spawn"}){var body=West();if(bad=="model")body.Locatable.ModelId=4075;if(bad=="weapon")body.Values32[24]=3035;if(bad=="direction")body.Locatable.Direction=new(-1,0,0);if(bad=="spawn")body.Creature.SpawnId=24849;try{scope.Receive(MobileWorldCodec.EncodeCreateObject(new(npc,body),OrdinaryRepeatedFixture.HeroGuid));throw new Exception("bad accepted "+bad);}catch(InvalidDataException){Check(ReferenceEquals(e,scope.Registry.FindController(npc))&&scope.Project(e)==projection,"invalid asset leaves creation "+bad);}}
 await f.SendWorld(MobileWorldCodec.EncodeRemoveObject(npc));await f.WaitIncoming();c.Pump();Check(!e.Alive&&scope.Registry.Count==0&&c.RemoveCount==1,"83 removes west actual creation");
 await f.SendWorld(MobileWorldCodec.EncodeCreateObject(new(npc,West()),OrdinaryRepeatedFixture.HeroGuid));await f.WaitIncoming();c.Pump();var replacement=scope.Registry.FindController(npc)!;Check(!ReferenceEquals(e.CreationIdentity,replacement.CreationIdentity)&&scope.Registry.Count==1,"sameGUID82 creates fresh west identity");
 await f.SendWorld(MobileWorldCodec.EncodeLeaveMap(new(OrdinaryRepeatedFixture.HeroGuid,OrdinaryRepeatedFixture.Instance)));await f.WaitIncoming();c.Pump();Check(scope.Registry.Active,"43 preserves west scope");
 await f.SendWorld(MobileWorldCodec.EncodeRemoveObject(npc));await f.WaitIncoming();c.Pump();Check(!replacement.Alive&&scope.Registry.Count==0&&c.RemoveCount==2,"43 following83 removes west retained scope");

 OrdinaryRepeatedFixture.Instance=InstGuid.Create(1,25,1);await f.SendWorld(MobileWorldCodec.EncodeLoadMap(new(OrdinaryRepeatedFixture.HeroGuid,OrdinaryRepeatedFixture.Instance,new(20,0,30,0))));await f.WaitIncoming();c.Pump();Check(!scope.Registry.Active&&c.OrdinaryScope!.ExpectedCreatureGuid==ObjGuid.Create(24849,10),"44 retires west selects east contract");
 }
 }
});Console.WriteLine($"PASS {checks} synthetic TCP/callback checks; ready-view stub, no engine resource render");
