using System.Text.Json;
using System.Security.Cryptography;
using System.Text;
using GsAiStaticRecovery.CommandValidation;
using GsAiStaticRecovery.Position;
int checks=0,ops=0;var rows=new List<object>();
void Eq<T>(T actual,T expected,string why){checks++;if(!EqualityComparer<T>.Default.Equals(actual,expected))throw new Exception($"{why}: {actual}!={expected}");}
// Expected path labels are manual source-branch decisions, NOT outputs from core.
var specs=new List<Spec>
{
 new("unused-p1-p4-minmax",1,"default"){Payload1=int.MinValue,Payload4=int.MaxValue},
 new("unused-p1-p4-maxmin",1,"default"){Payload1=int.MaxValue,Payload4=int.MinValue},
 new("action5-command2-reject",0,"first-action"){FirstAction=5,Command=2},
 new("action5-command9-needs-second-read",1,"early-command"){FirstAction=5,Command=9},
 new("command9-second-action6-still-reject",0,"second-action"){FirstAction=5,SecondAction=6,Command=9},
 new("fresh-second-action6",0,"second-action"){SecondAction=6},
 new("command8-early-accept",1,"early-command"){Command=8},
 new("command9-early-accept",1,"early-command"){Command=9},
 new("masked14-no-flags-reject",0,"masked"){Command=14,Byte1360=1},
 new("masked15-related-null-reject",0,"masked"){Command=15,Byte1360=-128,MaskFlags=0x200,MaskRelated=0},
 new("masked28-notify-before-reject",0,"masked"){Command=28,Byte1360=-1,MaskFlags=0x200,MaskRelated=1},
 new("command29-unsigned-bound-skip",1,"default"){Command=29,Byte1360=1},
 new("negative-command-unsigned-bound-skip",1,"default"){Command=-1,Byte1360=1},
 new("nonmask13-skip",1,"default"){Command=13,Byte1360=1},
 new("byte-zero-skips-mask28",1,"default"){Command=28},
 new("related1000-reject",0,"related-mask"){CommonFlags=0x200,CommonRelated=1,RelatedFlags=0x1000},
 new("related-null-continues",1,"default"){CommonFlags=0x200},
 new("related-other-mask-continues",1,"default"){CommonFlags=0x200,CommonRelated=1,RelatedFlags=0x2000},
 new("a8shift2-command2-reject",0,"a8-mode2"){Command=2,A8Mode2=128},
 new("a8shift2-exception18-fresh-reads",1,"default"){Command=18,A8Mode2=191},
 new("a8negative-signed-shift",1,"default"){A8Mode2=-128},
 new("c1bit8-command3-reject",0,"c1-mask"){Command=3,C1=8},
 new("c1bit8-exception24",1,"default"){Command=24,C1=8},
 new("fresh-a8shift1-reject-no-fourth-attribute",0,"a8-mode1"){A8Mode1=64},
 new("fresh-a8shift3-reject",0,"a8-mode3"){A8Mode3=192},
 new("action20-command2-reject",0,"action20"){Command=2,Action20=20},
 new("action20-command21-continues",1,"default"){Command=21,Action20=20},
 new("action23-command2-accept-no-kind-read",1,"action23"){Command=2,Action23=23},
 new("action23-command23-accept",1,"action23"){Command=23,Action23=23},
 new("action23-command3-reject",0,"action23"){Command=3,Action23=23},
 new("unknown-intmax-common-gates-then-accept",1,"default"){Command=int.MaxValue},
 new("command6-action-nonzero-reject-no-queue",0,"queue-action"){Command=6,QueueAction=1},
 new("command6-positive-count-reject",0,"queue-count"){Command=6,Count=1},
 new("command7-zero-count-accept",1,"queue-count"){Command=7,Count=0},
 new("command7-negative-count-accept",1,"queue-count"){Command=7,Count=-128},
 new("move-kind3-reject",0,"move-kind3"){Command=2,KindFirst=3},
 new("move-type14-action15-reject",0,"move-action15"){Command=2,ActualType=14,MoveAction15=15},
 new("move-type14-fresh-action14-reject",0,"move-action14"){Command=2,ActualType=14,MoveAction14=14},
 new("move-type14-fresh-action16-reject",0,"move-action16"){Command=2,ActualType=14,MoveAction16=16},
 new("move-type14-three-nonmatching-actions",1,"move-done"){Command=2,ActualType=14},
 new("move-a8bit2-shortcircuits-flags",0,"move-attribute"){Command=2,MoveAttribute=2},
 new("move-flags400000-reject",0,"move-flags"){Command=2,MoveFlags=0x400000},
 new("move-current-id-is-signed",1,"move-done"){Command=2,ActualId=short.MinValue},
 new("move-kind5-negative-world-reject",0,"move-world-negative"){Command=2,KindSecond=5,WorldFirst=-1},
 new("move-kind5-world-mismatch",0,"move-world"){Command=2,KindSecond=5,WorldActual=9},
 new("move-kind5-low16-world-match",1,"move-world"){Command=2,KindSecond=5,Payload3=unchecked((int)0xffff0007),WorldActual=7},
 new("move-world-fresh-index-after-root",1,"move-world"){Command=2,KindSecond=5,WorldSecond=-1,WorldActual=7,Domain="changed-index-address-projection-not-raw-memory-validity"},
 new("skill-attribute-check-selected20-reject",0,"skill-selected20"){Command=3,SkillAttribute=2,SelectedType=20},
 new("skill-flags-check-selected20-reject",0,"skill-selected20"){Command=3,SkillFlags=0x400000,SelectedType=20},
 new("skill-actual14-check-selected20-reject",0,"skill-selected20"){Command=3,ActualType=14,SelectedType=20},
 new("skill-other-type-accept",1,"skill-done"){Command=3},
 new("skill-first-selected-type-not-cached",1,"skill-done"){Command=3,ActualType=14,SelectedType=50,TargetType=0,FinalType=0},
 new("skill-target-index-zero-reject",0,"skill-index"){Command=3,TargetType=14,TargetIndex=0},
 new("skill-target-index-negative-reject",0,"skill-index"){Command=3,TargetType=14,TargetIndex=-1},
 new("skill-pool-bound-equality-reject",0,"skill-pool-capacity"){Command=3,TargetType=14,PoolCapacity=1},
 new("skill-pool-null-target-reject",0,"skill-pool-null"){Command=3,TargetType=14},
 new("skill-template14-reject",0,"skill-template"){Command=3,TargetType=14,TemplateByte=14},
 new("skill-navigation-zero-reject",0,"skill-navigation"){Command=3,TargetType=14,Navigation=0},
 new("skill-navigation-negative-nonzero-continues",1,"skill-done"){Command=3,TargetType=14,Navigation=-7},
 new("skill-direction-wrap-before-shift",1,"skill-done"){Command=3,TargetType=14,DirectionX=int.MaxValue,DirectionY=int.MinValue},
 new("skill-position-negative-region-zero-output",1,"skill-done"){Command=3,TargetType=14,PositionRegion=-1},
 new("skill-type50-related-null-reject",0,"skill50-null"){Command=3,FinalType=50},
 new("skill-type50-negative-index-no-invoke",0,"skill50-negative"){Command=3,FinalType=50,NotifyIndexFirst=-1},
 new("skill-type50-invoke-send-still-reject",0,"skill50-send"){Command=3,FinalType=50},
 new("skill-type50-fresh-negative-index-still-send",0,"skill50-send"){Command=3,FinalType=50,NotifyIndexSecond=-9},
 new("skill-payload-low16-and-uid-unsigned",1,"skill-done"){Command=3,TargetType=14,Payload3=-1,Payload2=-1},
};
// Each table member in both common exception sets is exercised with fresh later reads.
foreach(int c in new[]{5,11,10})specs.Add(new("a8shift2-exception-"+c,1,"default"){Command=c,A8Mode2=128});
foreach(int c in new[]{18,25,5,11,10})specs.Add(new("c1bit8-exception-"+c,1,"default"){Command=c,C1=8});
foreach(int c in new[]{17,26})specs.Add(new("remaining-mask-bit-"+c,0,"masked"){Command=c,Byte1360=1});
foreach(var spec in specs)
{
 var s=new Script();var a=new Actor(s,"A");Plan.Build(s,spec);var roots=new Roots(s);var native=new Native(s);
 int result=new ValidationCore(roots,native,native,roots).Gate5ACCE2(a,spec.Command,spec.Payload1,spec.Payload2,spec.Payload3,spec.Payload4);
 Eq(result,spec.Expected,spec.Name+" result");Eq(s.Remaining,0,spec.Name+" all exact observations consumed");ops+=s.Trace.Count;
 string hash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join('\n',s.Trace)))).ToLowerInvariant();
 rows.Add(new{name=spec.Name,domain=spec.Domain,expected=result,operations=s.Trace.Count,traceSha256=hash,trace=s.Trace});
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",scenarios=rows.Count,checks,strictBoundaryOperations=ops,cases=rows,originalExecuted=false,originalEmulated=false,unknownNativeCallsScripted=true,actualMovementOrSkillExecutionAsserted=false,productionAdapterProvided=false},new JsonSerializerOptions{WriteIndented=true}));
sealed record Spec(string Name,int Expected,string Path)
{
 public int Command=0,FirstAction,SecondAction;public sbyte Byte1360;public int MaskFlags,MaskRelated,CommonFlags,CommonRelated,RelatedFlags;
 public int A8Mode2,C1,A8Mode1,A8Mode3,Action20,Action23,QueueAction;public sbyte Count;
 public int KindFirst,KindSecond,ActualType,MoveAction15,MoveAction14,MoveAction16,MoveAttribute,MoveFlags,WorldFirst=1,WorldSecond=1,WorldActual=7;
 public short ActualId=-2;public int Payload1=123456,Payload2=123,Payload3=7,Payload4=-654321;
 public int SkillAttribute,SkillFlags,SelectedType,TargetType,FinalType,TargetIndex=1,PoolCapacity=2;public byte TemplateByte;
 public int PositionRegion=0,Navigation=1,DirectionX=64,DirectionY=-64,NotifyIndexFirst=0,NotifyIndexSecond=1;
 public string Domain="valid-access-observation-projection-with-scripted-unknown-native-results";
}
