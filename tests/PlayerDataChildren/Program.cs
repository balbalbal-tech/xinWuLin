using System.Reflection;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.PlayerTaskStateBinding;
int checks=0;
void Check(bool b){if(!b)throw new Exception($"assert {checks+1}");checks++;}
void Reject(Action a){try{a();}catch(Exception e)when(e is InvalidOperationException or TargetInvocationException){checks++;return;}throw new Exception("accepted stale capability");}
// Actual production storage constructor, deliberately not attached to a live
// Registry: that registry has no wrapper-replacement operation in this batch.
var flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
Type registryType=typeof(NewMobileRuntimeRegistry);
Type t=registryType.GetNestedType("Player",BindingFlags.NonPublic)!;
Type slotType=registryType.GetNestedType("OwnedPlayerSlot",BindingFlags.NonPublic)!;
object slot=Activator.CreateInstance(slotType,true)!;
object old=t.GetConstructor(flags,null,new[]{typeof(int),typeof(bool),slotType},null)!.Invoke(new[]{(object)1,true,slot});
ulong address=(ulong)t.GetField("Address",flags)!.GetValue(old)!;
object? Call(object o,string n,params object?[] a)=>t.GetMethod(n,flags)!.Invoke(o,a);
object Child(object o,string n)=>t.GetProperty(n,flags)!.GetValue(o)!;
object View(string n,object o,params object?[] rest)=>Activator.CreateInstance(t.GetNestedType(n,BindingFlags.NonPublic)!,flags,null,new object?[]{o}.Concat(rest).ToArray(),null)!;
Call(old,"Put32",0x8731c,112u);Call(old,"Put32",0x6838,45u);
Call(old,"BindCheckerOwnerForNewAdmission");
Call(old,"BindSaveOwnerForNewAdmission",(Func<uint>)(()=>37));
Call(old,"RunLocalEventProducer4e7024");
Call(old,"InitializeEventSwitchStorage",new DefinitionFixture());
Call(old,"EventSwitch","fixture",1);
object eventCells=Child(old,"eventSwitches");
object task=Child(old,"taskStorage"),queue=Child(old,"localEvents"),node=Child(old,"saveEventNode");
var cells=(int[])Child(old,"missionCells");cells[4]=321;
var saved=View("SaveOwnerMemory",old,(Func<uint>)(()=>999));var mission=View("MissionMemory",old);
object registration=new();Call(old,"BindConnection",registration,0);
using var cfg=New_FixedPlayerTaskConfiguration.Load();int oldReads=0;
Call(old,"BindTaskReadBridge",cfg.Configuration,(Func<int,int>)(k=>{oldReads++;return 7;}),new[]{2012});
var oldBridge=t.GetField("taskReadBridge",flags)!.GetValue(old)!;
Check((int)Call(old,"InspectCurrentTaskValue",2012)! ==7);
var ctor=t.GetConstructor(flags,null,new[]{t},null)!;
Reject(()=>ctor.Invoke(new[]{old})); // connection must be explicitly unbound first
Call(old,"UnbindConnection",registration);
object fresh=ctor.Invoke(new[]{old});int readsAtDetach=oldReads;
Check(ReferenceEquals(Child(fresh,"eventSwitches"),eventCells));
Check((int)Call(fresh,"EventSwitch","fixture",0)! ==1);
Check(ReferenceEquals(Child(fresh,"taskStorage"),task));Check(ReferenceEquals(Child(fresh,"localEvents"),queue));
Check(ReferenceEquals(Child(fresh,"saveEventNode"),node));Check(ReferenceEquals(Child(fresh,"missionCells"),cells)&&cells[4]==321);
Check((ulong)Call(fresh,"Read",0x8731c,4)! ==112);Check((ulong)Call(fresh,"Read",0x6838,4)! ==45);
Check(((NewMobilePlayerLocalQueueInspection)Call(fresh,"InspectLocalQueue")!).Count==1);
Reject(()=>Call(old,"Read",0x8731c,4));Reject(()=>Call(old,"Put32",0x8731c,9u));
Reject(()=>saved.GetType().GetMethod("Read32")!.Invoke(saved,new object[]{address+0x47120}));
Reject(()=>mission.GetType().GetMethod("Read32")!.Invoke(mission,new object[]{address+0xf0000}));
Reject(()=>oldBridge.GetType().GetMethod("ReadCurrent")!.Invoke(oldBridge,new object[]{2012}));
Reject(()=>Call(fresh,"InspectCurrentTaskValue",2012));Check(oldReads==readsAtDetach);
Call(old,"RetireCanonical"); // revoked wrapper cannot destroy transferred children
Check(ReferenceEquals(Child(fresh,"taskStorage"),task)&&cells[4]==321);
Check(((NewMobilePlayerLocalQueueInspection)Call(fresh,"InspectLocalQueue")!).Count==1);
Call(fresh,"BindConnection",new object(),0);
Call(fresh,"BindTaskReadBridge",cfg.Configuration,(Func<int,int>)(_=>9),new[]{2012});
Check((int)Call(fresh,"InspectCurrentTaskValue",2012)! ==9&&oldReads==readsAtDetach);
Reject(()=>Call(fresh,"BindCheckerOwnerForNewAdmission"));
Call(fresh,"RetireCanonical");Reject(()=>Call(fresh,"Read",0x8731c,4));
Reject(()=>task.GetType().GetMethod("ObserveRelativeByte")!.Invoke(task,new object[]{0}));
Check(cells.All(x=>x==0));
Console.WriteLine($"PASS {checks} actual Player child-owner checks");

sealed class DefinitionFixture:INewPlayerEventSwitchDefinitions
{ public IReadOnlyList<NewPlayerEventSwitchDefinition> Inspect()=>new[]{new NewPlayerEventSwitchDefinition("fixture",1,1)}; }
