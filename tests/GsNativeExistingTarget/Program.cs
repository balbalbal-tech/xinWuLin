using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkStep;
if(args.Length!=1)throw new ArgumentException("Exact existing navigation resource path required.");
int checks=0;void Check(bool yes,string name){if(!yes)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
bool Throws(Action action){try{action();return false;}catch(InvalidOperationException){return true;}}
var nav=MetricNavigation.Load(args[0],MobileMapDefinition.Resolve(8));
var input=new NewMobileAdmissionInput("native-target","17",1,"unpublished",1,100,100,600L*65536,1100L*65536);
using var pair=NewMobileRuntimeRegistry.NewCreateNativeTable5Pair(nav,input,NewSourceTable5TemplateCapability.FromOriginal(OriginalTable5Human.Dipi),84001,620,1100);
pair.Continue(AcceptedCoreFrame.From(new(true,10),0));var acquired=pair.Inspect();
Check(acquired.TargetEFC==acquired.PlayerUid&&acquired.TargetF00==(uint)acquired.PlayerIndex,"actual original acquisition produces target without fixture writes");
var valid=pair.Continue(AcceptedCoreFrame.From(new(true,20),0));var held=pair.InspectExistingTarget();
Check(valid.BoundaryPc==0xe092c7&&held.Last is{TargetPassedResolver:true}&&held.Last.ReturnedIndex==acquired.PlayerIndex&&held.Last.ResolvedUid==acquired.PlayerUid,
 "actual EFC UID is re-resolved through original F0 chain and same pool before stopping at unknown126f88");
Check(held.TargetEFC==acquired.PlayerUid&&held.TargetF00==(uint)acquired.PlayerIndex&&held.AcquireFrameF20==10&&held.AiStamp==10&&held.QueueCount==0&&held.SameFifo,
 "valid-target unknown timeout keeps actual target, timers and owned command FIFO unchanged");
// Preserve the ordinary runtime's fail-stop latch. A separate real lifetime
// exercises target loss before any unknown callback; never unfreeze pairA.
pair.Dispose();
using var loss=NewMobileRuntimeRegistry.NewCreateNativeTable5Pair(nav,input with{CharacterId="18"},NewSourceTable5TemplateCapability.FromOriginal(OriginalTable5Human.Dipi),84002,620,1100);
loss.Continue(AcceptedCoreFrame.From(new(true,10),0));acquired=loss.Inspect();held=loss.InspectExistingTarget();
var retired=loss.RetireUnpublishedSourcePlayer();var absent=loss.InspectExistingTarget();
Check(retired.Uid==acquired.PlayerUid&&retired.Index==acquired.PlayerIndex&&retired.UnlinkedBeforeRetirement&&retired.MembershipCountBeforeRetirement==0&&retired.PoolSlotIsEmpty&&retired.NoNodeLinks,
 "actual Player F0 unlink precedes canonical registry retirement and same NPC pool release");
Check(absent.PlayerRetired&&absent.NormalChainCount==1&&absent.Kind4ChainCount==0&&absent.CurrentLinksMatch&&absent.TargetEFC==acquired.PlayerUid&&Throws(()=>loss.RetireUnpublishedSourcePlayer()),
 "retirement leaves source-only chain with stale target untouched until actual next AI heartbeat");
var lost=loss.Continue(AcceptedCoreFrame.From(new(true,20),0));var cleared=loss.InspectExistingTarget();
Check(cleared.Last is{TargetPassedResolver:false,ReturnedIndex:0,TargetWasRetired:true}&&cleared.TargetEFC==0&&cleared.TargetF00==0&&cleared.FlagF24==1&&cleared.FieldF5C==0,
 "actual missing UID follows original invalid-target four-write clear branch");
var trace=lost.Prefix!.PrefixTrace.Select(x=>x.PC).ToArray();int[] expected=[Array.IndexOf(trace,0xe09665u),Array.IndexOf(trace,0xe09673u),Array.IndexOf(trace,0xe09681u),Array.IndexOf(trace,0xe0968fu),Array.IndexOf(trace,0x58b432u)];
Check(expected.All(x=>x>=0)&&expected.Zip(expected.Skip(1),(a,b)=>a<b).All(x=>x)&&cleared.AiStamp==20&&cleared.HeldViewEFC==0&&cleared.QueueCount==0&&cleared.SameFifo&&ReferenceEquals(held.SourceLifetime,cleared.SourceLifetime)&&ReferenceEquals(held.FifoLifetime,cleared.FifoLifetime),
 "source-ordered clear agrees with WalkState and original timer stamp without queue replacement or command3");
loss.Dispose();var release=loss.InspectRelease();
Check(release is{BothNodesDetached:true,RemainingChainNodes:0,PoolEmpty:true,Released:true}&&Throws(()=>loss.InspectExistingTarget()),"final retirement releases source-only chain without dangling player/root identities");
Console.WriteLine($"PASS {checks} actual existing-target checks; original126f88, recursive owners, movement/attack and command3 remain unsupported.");
