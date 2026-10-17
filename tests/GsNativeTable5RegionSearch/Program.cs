using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.ActiveEnemySearch;
using Jianxia2.Server.GS.WalkStep;
if(args.Length!=1)throw new ArgumentException("Exact existing navigation resource path required for bounded Player allocation.");
int checks=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
bool Throws(Action action){try{action();return false;}catch(InvalidOperationException){return true;}catch(NotSupportedException){return true;}}
uint D(Recovered_NpcFreshConstruction root,int offset)
{
 var bytes=root.CopyCurrentRange(offset,4);uint value=0;
 for(int i=0;i<4;i++){if(!bytes[i].IsKnown||bytes[i].Value is null)throw new Exception("Unknown readback");value|=(uint)bytes[i].Value!.Value<<(8*i);}return value;
}
var nav=MetricNavigation.Load(args[0],MobileMapDefinition.Resolve(8));
var input=new NewMobileAdmissionInput("native-source","7",1,"unpublished",1,100,100,600L*65536,1100L*65536);
var template=NewSourceTable5TemplateCapability.FromOriginal(OriginalTable5Human.Dipi);
var pair=NewMobileRuntimeRegistry.NewCreateNativeTable5Pair(nav,input,template,83001,620,1100);
var before=pair.Inspect();
Check(before.SourceKind==0&&before.PlayerKind==5&&before.SourceIndex!=before.PlayerIndex&&before.SamePool,"actual source-created kind0/kind5 pair shares one exact NPC pool");
Check(before.SourceD6==20&&template.OriginalSearchD6==20,"original column40 producer applies20 to actual D6 only in new source search profile");
Check(before.ChainCount==2&&before.SourceMembershipCount==1&&before.PlayerMembershipCount==1&&before.CurrentLinksMatch&&
 before.SourceNodeIndex==before.SourceIndex&&before.PlayerNodeIndex==before.PlayerIndex,"embedded F0 nodes read actual +18 indexes and original +1c membership counts");
Check(before.NeighborIndexes.Length==8&&before.NeighborIndexes.All(x=>x==-1)&&before.SameFifo,"actual one-region source topology supplies all eight original neighbor slots and keeps FIFO identity");
var first=pair.Continue(AcceptedCoreFrame.From(new(true,10),0));var acquired=pair.Inspect();
Check(acquired.LastSearch is{Disposition:SearchDisposition.Selected,ManhattanDistance:20}&&acquired.LastSearch.ReturnedIndex==acquired.PlayerIndex&&
 acquired.LastPostfilter?.Disposition==PostfilterDisposition.EligibleForSourceWrites,"actual F0 First/Next and same-pool relookup feed original reducer and source postfilter");
Check(acquired.TargetEFC==acquired.PlayerUid&&acquired.TargetF00==(uint)acquired.PlayerIndex&&acquired.AcquireFrameF20==10&&acquired.FlagF24==0,
 "actual held owner commits source-ordered F20/EFC/F00/F24 acquisition writes");
var sourceRoot=(Recovered_NpcFreshConstruction)acquired.SourceLifetime;
Check(acquired.CurrentViewEFC==acquired.HeldViewEFC&&acquired.HeldViewEFC==acquired.PlayerUid&&D(sourceRoot,0xefc)==acquired.PlayerUid&&D(sourceRoot,0xf00)==(uint)acquired.PlayerIndex&&acquired.SameFifo,
 "current held view, authoritative WalkState and root bytes agree without stale EFC backing");
Check(acquired.AiStamp==10&&first.Prefix!.PrefixTrace.Any(x=>x.PC==0xe09a95)&&first.Prefix.PrefixTrace.Any(x=>x.PC==0x58b432),
 "real accepted heartbeat dispatch returns from common loop and writes actual AI timer stamp");
var next=pair.Continue(AcceptedCoreFrame.From(new(true,20),0));var stopped=pair.Inspect();
Check(next.BoundaryPc==0xe092c7&&stopped.TargetEFC==acquired.PlayerUid&&stopped.AiStamp==10&&sourceRoot.NewReadAppliedTable5Capability()==template,
 "next actual existing-target resolver stops at unknown original126f88 config before execution or command3");
Check(pair.RequestRegionMigration(1).BoundaryPc==0x6dd0de&&pair.RequestRegionMigration(-2).BoundaryPc==0x6dd0de&&pair.Inspect().ChainCount==2,
 "cross-region and temporary-world migration remain explicit unsupported without unlinking");
pair.Dispose();pair.Dispose();var release=pair.InspectRelease();
Check(release is{UnlinkedBeforePoolRelease:true,BothNodesDetached:true,RemainingChainNodes:0,PoolEmpty:true,Released:true}&&Throws(()=>pair.Inspect()),
 "release unlinks both actual F0 nodes before pool/root retirement and refuses later reads");
using var far=NewMobileRuntimeRegistry.NewCreateNativeTable5Pair(nav,input with{CharacterId="8"},template,83002,950,1100);
var noEnemy=far.Continue(AcceptedCoreFrame.From(new(true,10),0));var f=far.Inspect();
Check(f.LastSearch?.Disposition==SearchDisposition.NoEnemy&&noEnemy.BoundaryPc==0xe09b30&&f.TargetEFC==0&&f.TargetF00==0&&f.AiStamp==0,
 "out-of-vision actual source list returns no enemy and stops at unknown idle member without success stamp");
Console.WriteLine($"PASS {checks} actual native-region search checks; no field seeding, Host scan, business admission, cross-region migration or command3.");
