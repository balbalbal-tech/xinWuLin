using System.Text.Json;
using GsAiStaticRecovery.Compiled;
int checks=0,nativeCalls=0;var passed=new List<string>();
void Eq<T>(T actual,T expected,string label){checks++;if(!EqualityComparer<T>.Default.Equals(actual,expected))throw new Exception($"{label}: {actual} != {expected}");}
void Seq(IEnumerable<string> actual,params string[] expected)=>Eq(string.Join("|",actual),string.Join("|",expected),"ordered trace");
(ScriptedNative N,ActiveAttack2Core C,Actor A,Actor B) Rig()
{
    var n=new ScriptedNative();return(n,new(n),new("A",n.Trace),new("B",n.Trace));
}
void Done(string name,ScriptedNative n){n.Done();nativeCalls+=n.Consumed;passed.Add(name);}
void Slots(Actor a,int id=701,int level=2,params int[] weights)
{
    if(weights.Length==0)weights=new[]{1,0,0,0};
    for(int i=0;i<4;i++){a.Set(0xf4c+4*i,weights[i]);a.Set(0xf2c+4*i,id+i);a.Set(0xf3c+4*i,level+i);}
}
void Resolver(ScriptedNative n,Actor b)
{n.E("RegionUid:0:0:77",2);n.E("Pool:2",b);n.E("Action:B:5",0);n.E("Action:B:6",0);n.E("Flags:B:80000",0);n.E("Predicate:B",0);}
void ValidPrefix(ScriptedNative n,Actor a,Actor b,int repeatedAction5=0)
{
    a.Set(0xefc,77);a.Set16(0xd6,2);a.Set(0xf20,49);
    n.E("ActorV10:A",1);Resolver(n,b);n.E("Pool:2",b);n.E("Attr:B:c0",0);n.E("Predicate:A",0);
    n.E("Flags:A:4000",0);n.E("G:1c",50);n.E("G:126f88",10);n.E("Action:B:5",repeatedAction5);
}
void ApproachInside(ScriptedNative n,Actor a,Point32 other=default)
{
    n.E("Position:A",new Point32(0,0));n.E("Position:B",other);n.E("Flags:A:4000",1);n.E("Range:A",100);
}
void SelectionPrefix(ScriptedNative n,Actor a,int distance=1,int range=100,bool sameId=true)
{
    Slots(a);n.E("Rand",0);n.E("Flags:A:4000",0);n.E("CurrentId:A",sameId?701:700);
    if(sameId)n.E("CurrentLevel:A",2);else n.E("SetCurrent:A:701:2",0);
    n.E("Index:B",2);n.E("Index:A",1);n.E("Distance:1:2",distance);n.E("Range:A",range);
}

// Mandatory interfaces do not silently satisfy an unknown call.
{
 var(n,c,a,b)=Rig();bool rejected=false;try{c.TickE09052(a);}catch(InvalidOperationException){rejected=true;}
 Eq(rejected,true,"unscripted dependency rejects");passed.Add("missing-native-implementation-fails-closed");
}
foreach(uint elapsed in new uint[]{0,1,10})
{
 var(n,c,a,b)=Rig();var h=new Holder(n.Trace){Stamp=100,Interval=10};n.E("Frame",100+elapsed);
 Eq(c.Schedule58B392(h),0,"schedule strict <=");Seq(n.Trace,"N:Frame","HR:0","HR:1c");Done("schedule-not-due-"+elapsed,n);
}
foreach(int mode in new[]{0,1,2})
{
 var(n,c,a,b)=Rig();var h=new Holder(n.Trace){Stamp=uint.MaxValue,Interval=0,Current=mode==0?null:"AI3",Owner=mode==2?a:null};
 n.E("Frame",0u);if(mode==2)n.E("Dispatch:AI3:AI3:A",0,()=>h.Stamp=900);n.E("Frame",7u);
 Eq(c.Schedule58B392(h),1,"due even missing callback");Eq(h.Stamp,7u,"second fresh clock after callback");
 var want=new List<string>{"N:Frame","HR:0","HR:1c","HP:A8"};
 if(mode>0)want.Add("HP:B8");if(mode==2)want.AddRange(new[]{"HP:A8","HP:B8","HP:A8","N:Dispatch:AI3:AI3:A"});
 want.AddRange(new[]{"N:Frame","HW:0:7"});Seq(n.Trace,want.ToArray());Done("schedule-due-mode-"+mode,n);
}
{
 var(n,c,a,b)=Rig();n.E("ActorV10:A",0);Eq(c.TickE09052(a),1,"actor v10 false still return1");Seq(n.Trace,"N:ActorV10:A");Done("actor-v10-reject",n);
}
foreach(int now in new[]{181,182})
{
 var(n,c,a,b)=Rig();a.Set(0xf64,1);a.Set(0xefc,77);a.Set(0xf00,2);a.Set(0xf5c,9);a.Set(0xf08,1);
 n.E("ActorV10:A",1);n.E("G:1c",now);n.E("G:126f94",10);
 if(now==182)n.E("Restore:A");else{a.Set(0xefc,0);}
 Eq(c.TickE09052(a),1,"baseline timing");
 if(now==182){Eq(a.Peek(0xf64),0,"timer cleared");Seq(n.Trace.Where(s=>s.StartsWith("W:")),"W:A:f64:0","W:A:efc:0","W:A:f00:0","W:A:f24:1","W:A:f5c:0");}
 else{Eq(a.Peek(0xf64),1,"equal deadline retained");Eq(a.Peek(0xf08),0,"pending field cleared");}
 Done("baseline-strict-boundary-"+now,n);
}
{
 var(n,c,a,b)=Rig();a.Set(0xf08,7);a.Set(0xf04,9);n.E("ActorV10:A",1);Eq(c.TickE09052(a),1,"pending clear branch");
 Seq(n.Trace.Where(s=>s.StartsWith("W:")),"W:A:f08:0","W:A:f04:0");Done("pending-f08-no-search",n);
}
{
 var(n,c,a,b)=Rig();Eq(c.ResolveExistingTargetE0B0FA(a),0,"zero uid no lookup");Done("resolver-zero-uid",n);
}
for(int reject=0;reject<5;reject++)
{
 var(n,c,a,b)=Rig();a.Set(0xefc,77);n.E("RegionUid:0:0:77",2);n.E("Pool:2",reject==0?null:b);
 string[] keys={"Action:B:5","Action:B:6","Flags:B:80000","Predicate:B"};
 for(int j=1;j<=reject;j++)n.E(keys[j-1],j==reject?1:0);
 Eq(c.ResolveExistingTargetE0B0FA(a),0,"resolver short circuit");Done("resolver-rejection-"+reject,n);
}
{
 var(n,c,a,b)=Rig();a.Set(0xefc,77);n.E("ActorV10:A",1);n.E("RegionUid:0:0:77",-7);n.E("Pool:-7",b);
 n.E("Action:B:5",0);n.E("Action:B:6",0);n.E("Flags:B:80000",0);n.E("Predicate:B",0);
 Eq(c.TickE09052(a),1,"negative resolved index rejected by caller");Eq(a.Peek(0xefc),0,"target cleared");Done("negative-index-not-relooked-up",n);
}
{
 var(n,c,a,b)=Rig();a.Set(0xefc,77);a.Set16(0xd6,1);b.Set16(0xd6,1);n.E("ActorV10:A",1);Resolver(n,b);n.E("Pool:2",b);
 n.E("Attr:B:c0",1);n.E("Flag138:A",0);n.E("Flags:A:4000",0);
 Eq(c.TickE09052(a),1,"level/flag gate rejects");Eq(a.Peek(0xf24),1,"clear marker");Done("existing-target-equality-gate",n);
}
{
 var(n,c,a,b)=Rig();a.Set(0xefc,77);a.Set16(0xd6,2);n.E("ActorV10:A",1);Resolver(n,b);n.E("Pool:2",b);n.E("Attr:B:c0",0);n.E("Predicate:A",1);
 Eq(c.TickE09052(a),1,"actor predicate rejects");Eq(a.Peek(0xefc),0,"uid reset");Done("actor-recursive-predicate-reject",n);
}
{
 var(n,c,a,b)=Rig();a.Set(0xefc,77);a.Set16(0xd6,2);a.Set(0xf20,1);n.E("ActorV10:A",1);Resolver(n,b);n.E("Pool:2",b);
 n.E("Attr:B:c0",0);n.E("Predicate:A",0);n.E("Flags:A:4000",0);n.E("G:1c",181);n.E("G:126f88",10);
 Eq(c.TickE09052(a),1,"idle expiry equality rejects for token49");Eq(a.Peek(0xefc),0,"no token41 exemption");Done("class3-expiry-equality",n);
}
{
 var(n,c,a,b)=Rig();ValidPrefix(n,a,b);n.E("Flags:B:8",1);Eq(c.TickE09052(a),1,"flag8 reject");Eq(a.Peek(0xefc),0,"flag8 clears");Done("existing-target-final-flag8",n);
}
foreach(uint elapsed in new uint[]{9,10})
{
 var(n,c,a,b)=Rig();ValidPrefix(n,a,b);a.Set(0xf18,10);n.E("Flags:B:8",0);n.E("Frame",elapsed);n.E("Attr:A:2f",0);ApproachInside(n,a);
 Eq(c.TickE09052(a),1,"action interval strict");Eq(a.Peek(0xf1c),0,"no attack stamps");Done("action-interval-not-due-"+elapsed,n);
}
{
 var(n,c,a,b)=Rig();ValidPrefix(n,a,b);a.ScriptReads[0xf18]=new(new[]{4,7});n.E("Flags:B:8",0);n.E("Frame",11u);n.E("Attr:A:2f",100,()=>a.Set(0xf18,999));ApproachInside(n,a);
 Eq(c.TickE09052(a),1,"two F18 reads cached before attribute callback");Eq(a.ScriptReads[0xf18].Count,0,"both reads consumed");Done("double-f18-read-before-attribute",n);
}
{
 var(n,c,a,b)=Rig();ValidPrefix(n,a,b,1);n.E("Flags:A:4000",0);ApproachInside(n,a);Eq(c.TickE09052(a),1,"reread action5 invokes wrapper before interval");
 Done("target-action-mutated-between-two-checks",n);
}
{
 var(n,c,a,b)=Rig();ValidPrefix(n,a,b);n.E("Flags:B:8",0);n.E("Frame",1u);n.E("Attr:A:2f",0);n.E("Flags:A:4000",0);ApproachInside(n,a);
 Eq(c.TickE09052(a),1,"empty selection falls through approach");Done("action-due-zero-skill-approach",n);
}
{
 var(n,c,a,b)=Rig();ValidPrefix(n,a,b);n.E("Flags:B:8",0);n.E("Frame",1u);n.E("Attr:A:2f",0);SelectionPrefix(n,a);
 n.E("Skill:701:2:0:-1",null);n.E("G:1c",101);n.E("G:1c",102);n.E("G:1c",103);
 Eq(c.TickE09052(a),1,"null skill still successful decision");Eq(a.Peek(0xf20),101,"stamp1");Eq(a.Peek(0xf1c),102,"stamp2");Eq(a.Peek(0xf60),103,"stamp3");
 Seq(n.Trace.Where(s=>s.StartsWith("W:")),"W:A:f68:0","W:A:f20:101","W:A:f1c:102","W:A:f60:103");Done("null-selected-skill-resets-three-fresh-stamps",n);
}
foreach(int mode in new[]{0,1,2,3})
{
 var(n,c,a,b)=Rig();a.Set(0xf10,100);n.E("ActorV10:A",1);n.E("Search:A:100",mode==0?null:b);
 if(mode>0)n.E("Flags:B:80000",mode==1?1:0);
 if(mode>1){n.E("Index:B",2);n.E("Pool:2",mode==2?null:b);}
 if(mode==3){n.E("Index:A",1);n.E("Distance:1:2",100);}
 if(mode<2)n.E("Rand",1); // search-level rejection invokes idle, not runner-up search
 Eq(c.TickE09052(a),1,"acquisition rejection");Eq(a.Peek(0xefc),0,"not acquired");Done("proactive-reject-"+mode,n);
}
{
 var(n,c,a,b)=Rig();a.Set(0xf10,100);n.E("ActorV10:A",1);n.E("Search:A:100",b);n.E("Flags:B:80000",0);n.E("Index:B",2);n.E("Pool:2",b);
 n.E("Index:A",1);n.E("Distance:1:2",99);n.E("Flag138:A",1);n.E("G:1c",123);n.E("Uid:B",99u);
 Eq(c.TickE09052(a),1,"acquire only");Seq(n.Trace.Where(s=>s.StartsWith("W:")),"W:A:f20:123","W:A:efc:99","W:A:f00:2","W:A:f24:0");Done("acquisition-no-same-tick-attack",n);
}
foreach(int total in new[]{0,-1,int.MinValue})
{
 var(n,c,a,b)=Rig();Slots(a,701,2,total,0,0,0);Eq(c.SelectFourSlots58B442(a),new SkillChoice(-1,0,0),"nonpositive sum");Done("nonpositive-weight-total-"+total,n);
}
{
 var(n,c,a,b)=Rig();Slots(a,701,2,0,2,2,0);for(int i=0;i<4;i++)n.E("Rand",3);
 Eq(c.SelectFourSlots58B442(a),new SkillChoice(1,702,3),"four fresh draws and first max tie fallback");Done("four-slot-max-fallback-tie",n);
}
{
 var(n,c,a,b)=Rig();Slots(a,701,2,0,2,0,0);n.E("Rand",0);n.E("Rand",0);Eq(c.SelectFourSlots58B442(a).Slot,1,"zero-weight still draws");Done("zero-slot-consumes-rng",n);
}
foreach(int distance in new[]{99,100,101})
{
 var(n,c,a,b)=Rig();SelectionPrefix(n,a,distance,100,false);if(distance<100)n.E("Skill:701:2:0:-1",null);
 Eq(c.SelectAndRequestE09E1C(a,b),distance<100?1:0,"strict range after failed TrySet");Done("selection-range-failed-set-"+distance,n);
}
foreach(int type in new[]{3,25,0,7})foreach(int selfMask in new[]{0,2})
{
 var(n,c,a,b)=Rig();SelectionPrefix(n,a);var skill=new Skill();n.E("Skill:701:2:0:-1",skill);n.E("SkillV10:S:4",type);
 if(type==0)n.E("Action:A:7",1);
 if(type==7){n.E("SkillV18:S:1:2",selfMask);n.E(selfMask==2?"Uid:A":"Uid:B",selfMask==2?11u:99u);n.E($"Command:A:3:-1:{(selfMask==2?11:99)}:131773:0:0:0:0");}
 Eq(c.SelectAndRequestE09E1C(a,b),1,"filtered type returns1 and command request has no assumed success");Done($"skill-type-{type}-mask-{selfMask}",n);
}
{
 var(n,c,a,b)=Rig();SelectionPrefix(n,a);n.E("Skill:701:2:0:-1",new Skill());n.E("SkillV10:S:4",0);n.E("Action:A:7",0);n.E("SkillV18:S:1:2",0);n.E("Uid:B",99u);n.E("Command:A:3:-1:99:131773:0:0:0:0");
 Eq(c.TryAttackThenApproachE0B1E8(a,b),0,"successful selection wrapper returns0 not1");Done("dead-target-wrapper-success-return-zero",n);
}
foreach(int max in new[]{0,-1})
{
 var(n,c,a,b)=Rig();n.E("Flags:A:4000",1);n.E("Attr:A:2",10);n.E("Attr:A:1",max);Eq(c.SelectAndRequestE09E1C(a,b),0,"boss max guard");Done("boss-nonpositive-max-"+max,n);
}
foreach(int max in new[]{100,20000})
{
 var(n,c,a,b)=Rig();a.Set(0x1840,8);int ratio=max==100?50:0;n.E("Flags:A:4000",1);n.E("Attr:A:2",50);n.E("Attr:A:1",max);n.E("Template:A",199);
 n.E($"Boss:199:{ratio}:8:A:f6c:0:0",new ScriptedNative.BossReply(1,701,2,new byte[]{65,0}));n.E("Strlen:65",1UL);n.E("Text:A:7:65:1:0:0:0");n.E("Owned:A:701",0);n.E("Register:A:701:2:1:0",0);
 n.E("CurrentId:A",701);n.E("CurrentLevel:A",2);n.E("Index:B",2);n.E("Index:A",1);n.E("Distance:1:2",1);n.E("Range:A",100);n.E("Skill:701:2:0:-1",null);
 Eq(c.SelectAndRequestE09E1C(a,b),1,"boss call order, no fabricated override implementation");Eq(a.Peek(0xf82)&255,ratio,"ratio byte");Done("boss-opaque-callback-path-"+max,n);
}
{
 var(n,c,a,b)=Rig();Eq(c.ApproachOrEscapeE0B4D0(null,b),0,"null approach");Eq(c.TryAttackThenApproachE0B1E8(a,null),0,"null wrapper");Done("null-boundaries",n);
}
foreach(int x in new[]{82,83})
{
 var(n,c,a,b)=Rig();a.Set(0x70,5);ApproachInside(n,a,new Point32(x,0));
 if(x==83){n.E("Approach:0,0:83,0:66",new Point32(17,18));n.E("Command:A:2:17:18:5:0:0:0:0");}
 Eq(c.ApproachOrEscapeE0B4D0(a,b),1,"rectangle strict boundary and success without command");Done("approach-rectangle-"+x,n);
}
foreach(int now in new[]{180,181})foreach(int count in new[]{4,5})
{
 var(n,c,a,b)=Rig();a.Set(0xf68,count);n.E("Position:A",new Point32());n.E("Position:B",new Point32());n.E("Flags:A:4000",0);n.E("G:1c",now);n.E("G:126f90",10);
 bool switching=now>180&&count>=5;if(now>180)n.E("G:126f98",5);
 if(switching){n.E("Switch:A:9");n.E("G:1c",200);}else n.E("Range:A",100);
 Eq(c.ApproachOrEscapeE0B4D0(a,b),1,"escape compound boundary");Eq(a.Peek(0xf64),switching?200:0,"fresh post-switch stamp");
 if(switching)Seq(n.Trace.Where(s=>s.StartsWith("W:")||s=="N:Switch:A:9"),"W:A:f68:0","W:A:f60:0","W:A:f20:0","N:Switch:A:9","W:A:f64:200");
 Done($"escape-timer-{now}-counter-{count}",n);
}
{
 var(n,c,a,b)=Rig();n.E("Rand",1);Eq(c.IdleWanderE0AA56(a),0,"idle random gate");Done("wander-not-selected",n);
}
{
 var(n,c,a,b)=Rig();a.Set(0x70,7);n.E("Rand",16);n.E("Position:A",new Point32(100,200));n.E("Lcg:512",0u);n.E("Lcg:512",511u);n.E("Command:A:2:-156:455:7:0:0:0:0");
 Eq(c.IdleWanderE0AA56(a),1,"wander request return");Done("wander-lcg-axis-order",n);
}
{
 var(n,c,a,b)=Rig();Eq(c.RandomSquare6412B4(new(1,2),0),new Point32(1,2),"zero square no draw");n.E("Lcg:4294967293",0u);n.E("Lcg:4294967293",0u);
 Eq(c.RandomSquare6412B4(new(0,0),-3),new Point32(2,2),"negative width signed SAR/unsigned LCG bound");Done("square-zero-and-negative-width",n);
}
// Additional operand/read-order and short-circuit branches.
{
 var(n,c,a,b)=Rig();Slots(a,701,2,1,0,0,0);a.ScriptReads[0xf4c]=new(new[]{1,2,7,0});for(int i=0;i<4;i++)n.E("Rand",0);
 Eq(c.SelectFourSlots58B442(a).Slot,0,"separate compare/update/selection weight reads");Eq(a.ScriptReads[0xf4c].Count,0,"all original slot0 reads preserved");Done("slot-weight-read-sequence",n);
}
{
 var(n,c,a,b)=Rig();Slots(a,701,2,0,2,0,0);n.E("Rand",0,()=>a.Set(0xf50,0));for(int i=1;i<4;i++)n.E("Rand",0);
 Eq(c.SelectFourSlots58B442(a),new SkillChoice(0,701,2),"future weight read after previous RNG callback; total stays captured");Done("weight-mutation-across-rand-boundary",n);
}
foreach(int predicate in new[]{0,1})
{
 var(n,c,a,b)=Rig();a.Set(0xefc,77);a.Set16(0xd6,1);b.Set16(0xd6,1);n.E("ActorV10:A",1);Resolver(n,b);n.E("Pool:2",b);n.E("Attr:B:c0",1);n.E("Flag138:A",predicate);
 if(predicate==0)n.E("Flags:A:4000",1);n.E("Predicate:A",0);n.E("Flags:A:4000",1);n.E("Action:B:5",0);n.E("Flags:B:8",1);
 Eq(c.TickE09052(a),1,"flag gates bypass expiry but keep repeated4000 call");Done("existing-flag-shortcircuit-"+predicate,n);
}
foreach(int level in new short[]{1,2,3})
{
 var(n,c,a,b)=Rig();a.Set(0xf10,100);a.Set16(0xd6,(short)level);b.Set16(0xd6,2);n.E("ActorV10:A",1);n.E("Search:A:100",b);n.E("Flags:B:80000",0);n.E("Index:B",2);n.E("Pool:2",b);
 n.E("Index:A",1);n.E("Distance:1:2",99);n.E("Flag138:A",0);n.E("Attr:B:c0",2);
 if(level>2){n.E("G:1c",123);n.E("Uid:B",99u);}
 Eq(c.TickE09052(a),1,"acquire signed level gate");Eq(a.Peek(0xefc),level>2?99:0,"level equality rejected");Done("acquire-level-"+level,n);
}
foreach(int ownedLevel in new[]{2,3})
{
 var(n,c,a,b)=Rig();n.E("Flags:A:4000",1);n.E("Attr:A:2",1);n.E("Attr:A:1",100);n.E("Template:A",199);
 n.E("Boss:199:1:0:A:f6c:0:0",new ScriptedNative.BossReply(1,701,2,Array.Empty<byte>()));n.E("Owned:A:701",1);n.E("OwnedValue:A:701:1",ownedLevel);
 if(ownedLevel!=2)n.E("Register:A:701:2:1:0",0);
 n.E("CurrentId:A",701);n.E("CurrentLevel:A",1);n.E("SetCurrent:A:701:2",0);n.E("Index:B",2);n.E("Index:A",1);n.E("Distance:1:2",1);n.E("Range:A",0);
 Eq(c.SelectAndRequestE09E1C(a,b),0,"boss ownership level exact and current-level mismatch");Done("boss-owned-level-"+ownedLevel,n);
}
{
 var(n,c,a,b)=Rig();Slots(a,701,0);n.E("Rand",0);n.E("Flags:A:4000",0);n.E("CurrentId:A",701);n.E("CurrentLevel:A",0);n.E("Index:B",2);n.E("Index:A",1);n.E("Distance:1:2",-1);n.E("Range:A",0);n.E("Skill:701:0:0:-1",null);
 Eq(c.SelectAndRequestE09E1C(a,b),1,"no invented positive-level or nonnegative-distance filter");Done("zero-level-negative-distance-not-repaired",n);
}
{
 var(n,c,a,b)=Rig();a.Set(0xf64,int.MaxValue);a.Set(0xf08,1);n.E("ActorV10:A",1);n.E("G:1c",int.MinValue);n.E("G:126f94",0);n.E("Restore:A");
 Eq(c.TickE09052(a),1,"signed elapsed wraps to1");Eq(a.Peek(0xf64),0,"wrap timer restores");Done("baseline-signed-wrap",n);
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",scenarios=passed.Count,checks,strictNativeCalls=nativeCalls,scenarioNames=passed,originalBinaryExecuted=false,originalLuaExecuted=false,productionAdapterProvided=false,scope="injected pure recovered-control-flow traces; scripted callee results are hypothetical, not original execution"}));
