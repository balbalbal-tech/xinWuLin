using Jianxia2.Client.QA;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
int n=0;void Check(bool b,string s){if(!b)throw new Exception(s);n++;Console.WriteLine("PASS "+s);}
async Task Deliver(OrdinaryRepeatedFixture f,Packet p){await f.SendWorld(p);await f.WaitIncoming();f.Client.Pump();}
async Task Ready(OrdinaryRepeatedFixture f){var c=f.Client;Check(c.CompleteMapLoad(c.ScopeEpoch)&&(await f.Read()).Opcode==45,"current geometry45");await f.EnterHero();}
SingleThread.Run(async()=>{
 foreach(bool cross in new[]{false,true}){
 OrdinaryRepeatedFixture.Instance=InstGuid.Create(1,25,1);await using var f=await OrdinaryRepeatedFixture.Open(cross:cross);await f.Authenticate();await f.Loading();await Ready(f);var c=f.Client;var oldScope=c.OrdinaryScope!;var oldMovement=c.RepeatedPath!;var epoch=c.ScopeEpoch;
 await Deliver(f,MobileWorldCodec.EncodeLeaveMap(new(OrdinaryRepeatedFixture.HeroGuid,OrdinaryRepeatedFixture.Instance)));Check(c.Phase==MobileBootstrapPhase.AwaitingLoad&&oldScope.Registry.Active&&oldMovement.IsRetired,"43 keeps objects retires motion");
 OrdinaryRepeatedFixture.Instance=InstGuid.Create(1,8,1);await Deliver(f,MobileWorldCodec.EncodeLoadMap(new(OrdinaryRepeatedFixture.HeroGuid,OrdinaryRepeatedFixture.Instance,new(20,0,30,0))));
 if(!cross){Check(c.Phase==MobileBootstrapPhase.Failed&&c.Failure=="mobile_transition_instance_unsupported","old profile still forbids crossmap");continue;}
 Check(c.Phase==MobileBootstrapPhase.Loading&&c.ScopeEpoch==epoch+1&&!oldScope.Registry.Active&&c.OrdinaryScope is null,"new profile44 map8 retires scope");Check(!c.CompleteMapLoad(epoch),"old geometry cannot acknowledge new map");await Ready(f);Check(c.Presentation.Map!.ResourceMapId==10008&&c.RepeatedPath!=oldMovement,"map8 newHero motion and descriptor");
 var westMotion=c.RepeatedPath!;OrdinaryRepeatedFixture.Instance=InstGuid.Create(1,25,1);await Deliver(f,MobileWorldCodec.EncodeLoadMap(new(OrdinaryRepeatedFixture.HeroGuid,OrdinaryRepeatedFixture.Instance,new(20,0,30,0))));Check(c.Phase==MobileBootstrapPhase.Loading&&westMotion.IsRetired&&c.OrdinaryScope is not null,"direct44 reverse map creates fresh ordinary scope");await Ready(f);Check(c.Presentation.Map!.ResourceMapId==10025,"reverse25 entered");f.ClosePeer();await f.Until(()=>c.Phase==MobileBootstrapPhase.Disconnected);Check(c.OrdinaryScope is null,"EOF retires reverse scope");
 }
 foreach(string bad in new[]{"hero","uid","type"}){
 OrdinaryRepeatedFixture.Instance=InstGuid.Create(1,25,1);await using var f=await OrdinaryRepeatedFixture.Open(cross:true);await f.Authenticate();await f.Loading();await Ready(f);
 var target=bad=="uid"?InstGuid.Create(2,8,1):bad=="type"?InstGuid.Create(1,8,2):InstGuid.Create(1,8,1);
 await Deliver(f,MobileWorldCodec.EncodeLoadMap(new(bad=="hero"?ObjGuid.Create(999,11):OrdinaryRepeatedFixture.HeroGuid,target,new(20,0,30,0))));Check(f.Client.Phase==MobileBootstrapPhase.Failed,"crossmap rejects wrong "+bad);
 }
 try{_ = new MobileBootstrapClient(true,enableOrdinaryCreature:true,enableCrossMap:true);throw new Exception("invalid capability admitted");}catch(ArgumentException){Check(true,"crossmap requires repeated optin");}
});Console.WriteLine($"PASS {n} targeted checks; synthetic TCP, no actual geometry/server transition claim");
