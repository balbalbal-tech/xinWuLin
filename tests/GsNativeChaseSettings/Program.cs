using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkStep;
if(args.Length!=1)throw new ArgumentException("Exact existing navigation resource path required.");
int checks=0;void Check(bool yes,string name){if(!yes)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
var nav=MetricNavigation.Load(args[0],MobileMapDefinition.Resolve(8));
var input=new NewMobileAdmissionInput("native-chase","21",1,"unpublished",1,100,100,600L*65536,1100L*65536);
var settings=NewOriginalNpcAiSettings.FromOriginal();
Check(settings.ChaseTime126F88==15&&settings.GiveUpChaseTime126F90==10&&settings.EscapeTime126F94==3&&settings.BeFightTimes126F98==6&&ReferenceEquals(settings,NewOriginalNpcAiSettings.FromOriginal()),
 "exact original INI bytes produce four distinct canonical MoveRule fields");
using var before=NewMobileRuntimeRegistry.NewCreateNativeTable5PairWithOriginalSettings(nav,input,NewSourceTable5TemplateCapability.FromOriginal(OriginalTable5Human.Dipi),85001,620,1100,settings);
before.Continue(AcceptedCoreFrame.From(new(true,10),0));var acquired=before.Inspect();
Check(acquired.TargetEFC==acquired.PlayerUid&&acquired.AcquireFrameF20==10,"actual original search supplies F20 and target without fixture scalar writes");
var dispatch=before.Continue(AcceptedCoreFrame.From(new(true,279),0));var decision=before.InspectChaseSettings();var held=before.InspectExistingTarget();
Check(decision is{Frame:279,AcquireF20:10,Elapsed:269,Limit:270,AttackDue:true,PendingMember:{ObjectOffset:0x30,EncodedToken:0x59,ThisAdjustment:0,EntryPc:0xe09e1c}}&&dispatch.BoundaryPc==0xe09e6f,
 "last frame before expiry resolves actual member30 and stops before original skill selection");
if(decision is not{LastAttackF1C:{} attackStamp,AttackIntervalF18:{} attackInterval,AttackModifier2F:{} modifier})throw new Exception("Actual attack fields missing.");
Check(decision.AttackElapsed==unchecked((int)decision.Frame-attackStamp)&&decision.AttackThreshold==unchecked(attackInterval+unchecked(attackInterval*modifier)/100)&&held.TargetEFC==acquired.PlayerUid&&held.TargetF00==(uint)acquired.PlayerIndex&&held.HeldViewEFC==acquired.PlayerUid&&held.AiStamp==10&&held.QueueCount==0&&held.SameFifo,
 "actual F1C/F18/attribute2F arithmetic preserves target, timer and command FIFO at unknown callback");
before.Dispose();
// A separate actual lifetime reaches expiry before any unknown-prefix fail-stop latch.
using var expiry=NewMobileRuntimeRegistry.NewCreateNativeTable5PairWithOriginalSettings(nav,input with{CharacterId="22"},NewSourceTable5TemplateCapability.FromOriginal(OriginalTable5Human.Dipi),85002,620,1100,settings);
expiry.Continue(AcceptedCoreFrame.From(new(true,10),0));var original=expiry.InspectExistingTarget();
var elapsed=expiry.Continue(AcceptedCoreFrame.From(new(true,280),0));var cleared=expiry.InspectExistingTarget();var expired=expiry.InspectChaseSettings();
Check(expired is{Elapsed:270,Limit:270,TimeoutMember:{ObjectOffset:0x20,EncodedToken:0x49,ThisAdjustment:0,EntryPc:0xe09c58},AttackDue:null}&&cleared.TargetEFC==0&&cleared.TargetF00==0&&cleared.FlagF24==1&&cleared.FieldF5C==0,
 "exact equality expires using actual table5 token49 versus original token41 exception");
var trace=elapsed.Prefix!.PrefixTrace.Select(x=>x.PC).ToArray();int[] order=[Array.IndexOf(trace,0xe09665u),Array.IndexOf(trace,0xe09673u),Array.IndexOf(trace,0xe09681u),Array.IndexOf(trace,0xe0968fu),Array.IndexOf(trace,0x58b432u)];
Check(order.All(x=>x>=0)&&order.Zip(order.Skip(1),(a,b)=>a<b).All(x=>x)&&cleared.AiStamp==280&&cleared.HeldViewEFC==0&&cleared.QueueCount==0&&cleared.SameFifo&&ReferenceEquals(original.SourceLifetime,cleared.SourceLifetime)&&ReferenceEquals(original.FifoLifetime,cleared.FifoLifetime),
 "expiry performs original ordered writes then caller stamp on the same actual root and FIFO");
expiry.Dispose();Check(expiry.InspectRelease() is{BothNodesDetached:true,RemainingChainNodes:0,PoolEmpty:true,Released:true},"expiry pair release unlinks both nodes before actual pool retirement");
using var old=NewMobileRuntimeRegistry.NewCreateNativeTable5Pair(nav,input with{CharacterId="23"},NewSourceTable5TemplateCapability.FromOriginal(OriginalTable5Human.Dipi),85003,620,1100);
old.Continue(AcceptedCoreFrame.From(new(true,10),0));var legacy=old.Continue(AcceptedCoreFrame.From(new(true,280),0));
Check(legacy.BoundaryPc==0xe092c7&&old.InspectChaseSettings() is null&&old.InspectExistingTarget().TargetEFC!=0,
 "old explicit profile retains unknown126f88 boundary without automatic settings installation");
Console.WriteLine($"PASS {checks} actual original-settings checks; frame arithmetic only; native skill selection, movement and command3 remain unsupported.");
