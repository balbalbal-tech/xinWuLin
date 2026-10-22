using Jianxia2.Client.Business;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Shared;
int checks=0;
void Check(bool value,string label) { if(!value)throw new Exception(label); checks++; Console.WriteLine("PASS "+label); }
void Reject(Action action,string code) { try { action(); } catch(InvalidOperationException e) when(e.Message==code) { Check(true,"rejected "+code);return; }throw new Exception("did not reject "+code); }
(BusinessMain Ui,MobileBootstrapClient Owner,MobileBootstrapViewBinding Binding) Fixture(uint map=25,bool source=true)
{
 var owner=new MobileBootstrapClient { EnableSourceWorld=source, Presentation=new(){Map=new(1001,map)},RemotePlayerScope=new(1001,map) };
 var binding=new MobileBootstrapViewBinding(owner.InstanceId,owner.ConnectionGeneration,owner.ScopeEpoch,1001,map,1);
 var ui=new BusinessMain();ui.Setup(owner,binding);return(ui,owner,binding);
}
foreach(uint map in new uint[]{25,8})
{
 Check(MobileMapDefinition.Resolve(map,true).AllowsOrdinaryCreature,"actual portal map ordinary flag "+map);
 var old=Fixture(map);old.Ui.LegacyGeometry(old.Binding);
 Check(old.Owner.Connection.Ready45==0 && old.Ui.View.AttachedCount==0,"original exact geometry method blocks45 and remote "+map);
 Reject(()=>old.Ui.View.ReconcileRemotePlayers(old.Owner.RemotePlayerScope!),"ordinary_scope_not_attached");
 var f=Fixture(map);f.Ui.Geometry(f.Binding);
 Check(f.Owner.Phase==MobileBootstrapPhase.AwaitingEnter && f.Owner.Connection.Ready45==1,"geometry sends actual45 method before roster "+map);
 Check(f.Ui.View.Remote is {} && f.Ui.View.Ordinary is null && f.Ui.View.AttachedCount==1,"source attaches remote only before commit "+map);
 var remote=f.Ui.View.Remote!;
 f.Ui.View.ReconcileRemotePlayers(f.Owner.RemotePlayerScope!);Check(true,"remote reconcile safe immediately after geometry "+map);
 for(int i=0;i<8;i++) {f.Ui.Geometry(f.Binding);Check(f.Ui.TickAttachment(f.Binding),"pending source tick "+map+"/"+i);}
 Check(f.Owner.Connection.Ready45==1 && ReferenceEquals(remote,f.Ui.View.Remote) && f.Ui.View.AttachedCount==1,"duplicate geometry does not duplicate45 or adapter "+map);
 Check(f.Owner.OrdinaryScope is null && f.Ui.View.Ordinary is null,"missing or unaccepted commit cannot authorize ordinary "+map);
 f.Owner.Phase=MobileBootstrapPhase.InMap;
 var committed=new New_OrdinaryRenderScope(1001,map,map==25?0:303);f.Owner.OrdinaryScope=committed;
 Check(f.Ui.TickAttachment(f.Binding),"late source scope attaches "+map);
 Check(ReferenceEquals(f.Ui.View.Ordinary!.Scope,committed) && f.Ui.View.AttachedCount==2,"actual exact scope, including empty25 "+map);
 var ordinary=f.Ui.View.Ordinary!;
 f.Ui.View.ReconcileOrdinaryObjects(committed);Check(true,"ordinary reconcile after committed attach "+map);
 for(int i=0;i<5;i++)f.Ui.TickAttachment(f.Binding);
 Check(f.Owner.Connection.Ready45==1 && ReferenceEquals(ordinary,f.Ui.View.Ordinary) && ReferenceEquals(remote,f.Ui.View.Remote),"postcommit ticks idempotent "+map);
 f.Owner.OrdinaryScope=new(1001,map);
 Check(!ordinary!.OwnerCurrent(),"changed scope revokes prior adapter closure "+map);
 Reject(()=>f.Ui.TickAttachment(f.Binding),"ordinary_adapter_already_attached");
 f.Owner.OrdinaryScope=committed;f.Owner.AuthenticationGeneration++;
 Check(!ordinary.OwnerCurrent() && !remote.OwnerCurrent(),"authentication replacement invalidates both closures "+map);
 f.Ui.ClearForTest();
 Check(ordinary.Retired && remote.Retired && !ordinary.Valid && !remote.Valid && f.Ui.View.AttachedCount==0,"actual view detach retires/removes both "+map);
 f.Ui.Geometry(f.Binding);Check(f.Owner.Connection.Ready45==1,"late geometry after login return cannot emit45 "+map);
}
foreach(string field in new[]{"facade","connection","scope","hero","instance","view"})
{
 var f=Fixture();var stale=field switch {
 "facade"=>f.Binding with{FacadeId=Guid.NewGuid()},"connection"=>f.Binding with{ConnectionGeneration=2},
 "scope"=>f.Binding with{ScopeEpoch=2},"hero"=>f.Binding with{HeroGuid=2002},"instance"=>f.Binding with{InstanceGuid=8},_=>f.Binding with{ViewEpoch=2}};
 f.Ui.Geometry(stale);Check(f.Owner.Connection.Ready45==0 && f.Ui.View.AttachedCount==0,"stale callback rejected "+field);
}
foreach(string intent in new[]{"exit","leave","logout"})
{
 var f=Fixture();f.Ui.SetIntent(intent);f.Ui.Geometry(f.Binding);
 Check(f.Owner.Connection.Ready45==0 && f.Ui.View.AttachedCount==0,"intent retires pending geometry "+intent);
}
foreach(var phase in new[]{MobileBootstrapPhase.Leaving,MobileBootstrapPhase.Failed,MobileBootstrapPhase.Disconnected,MobileBootstrapPhase.AwaitingLoad})
{
 var f=Fixture();f.Owner.Phase=phase;f.Ui.Geometry(f.Binding);
 Check(f.Owner.Connection.Ready45==0 && f.Ui.View.AttachedCount==0,"non-current phase rejected "+phase);
}
{
 var f=Fixture();f.Owner.Connection.Connected=false;f.Ui.Geometry(f.Binding);
 Check(f.Owner.Connection.Ready45==0 && f.Ui.View.AttachedCount==0,"disconnected callback rejected");
}
{
 var f=Fixture();var replacement=Fixture();f.Ui.ReplaceOwner(replacement.Owner);f.Ui.Geometry(f.Binding);
 Check(f.Owner.Connection.Ready45==0 && replacement.Owner.Connection.Ready45==0 && f.Ui.View.AttachedCount==0,"same numeric generations on replacement facade rejected");
}
{
 var f=Fixture();f.Ui.Geometry(f.Binding);var prior=f.Ui.View.Remote!;
 f.Owner.Phase=MobileBootstrapPhase.AwaitingLoad;
 Check(!prior.OwnerCurrent(),"portal departure revokes old closure before new geometry");
 f.Ui.ClearForTest();f.Owner.ScopeEpoch++;f.Owner.Phase=MobileBootstrapPhase.Loading;f.Owner.Presentation.Map=new(1001,8);f.Owner.RemotePlayerScope=new(1001,8);
 var next=f.Binding with {ScopeEpoch=f.Owner.ScopeEpoch,InstanceGuid=8,ViewEpoch=2};f.Ui.Setup(f.Owner,next);
 f.Ui.Geometry(f.Binding);Check(f.Owner.Connection.Ready45==1 && f.Ui.View.AttachedCount==0,"old map callback cannot attach newmap");
 f.Ui.Geometry(next);Check(f.Owner.Connection.Ready45==2 && !ReferenceEquals(prior,f.Ui.View.Remote),"portal gets one new remote/ready");
 f.Owner.Phase=MobileBootstrapPhase.InMap;f.Owner.OrdinaryScope=new(1001,8,303);f.Ui.TickAttachment(next);
 Check(f.Ui.View.Ordinary?.Scope.Instance==8 && prior.Retired,"late map8 commit uses new adapter only");
}
foreach(uint map in new uint[]{25,8})
{
 var f=Fixture(map,false);f.Ui.Geometry(f.Binding);
 Check(f.Owner.Connection.Ready45==0 && f.Ui.View.AttachedCount==0,"legacy missing scope still waits "+map);
 f.Owner.OrdinaryScope=new(1001,map);f.Ui.Geometry(f.Binding);
 Check(f.Owner.Connection.Ready45==1 && f.Ui.View.AttachedCount==2,"legacy existing scope geometry unchanged "+map);
}
{
 var f=Fixture();f.Owner.OrdinaryScope=new(1001,25);f.Owner.OrdinaryScope.Registry.Active=false;f.Ui.Geometry(f.Binding);
 Check(f.Owner.Connection.Ready45==0 && f.Ui.View.AttachedCount==0,"retired ordinary cannot partially attach remote orReady");
}
{
 var f=Fixture();f.Owner.RemotePlayerScope!.Registry.Active=false;f.Ui.Geometry(f.Binding);
 Check(f.Owner.Connection.Ready45==0 && f.Ui.View.AttachedCount==0,"retired remote cannotReady");
}
{
 var f=Fixture();f.Owner.HasOrdinaryNpcPresentation=false;f.Owner.EnableSourceWorld=false;f.Owner.RemotePlayerScope=null;f.Ui.Geometry(f.Binding);
 Check(f.Owner.Connection.Ready45==1 && f.Ui.View.AttachedCount==0,"old no ordinary profile unchanged");
}
Check(BusinessMain.Diagnostic(new InvalidOperationException("ordinary_scope_not_attached"))=="ordinary_scope_not_attached","allowlisted failure diagnostic retained");
Check(BusinessMain.Diagnostic(new InvalidOperationException("private credential payload must not appear"))=="unclassified_message_withheld","arbitrary exception text withheld");
Console.WriteLine($"PASS {checks} production-linked attachment lifecycle assertions. Thin facade/engine boundaries; NOT GUI, assets, wire or full Client proof.");
