using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;

int checks=0;
void Check(bool condition,string label){if(!condition)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
bool Heading(New_OrdinaryObject entry,float value)=>entry.PathHeadingDegrees is {} h&&Math.Abs(h-value)<.001f;
var hero=ObjGuid.Create(77,11);var npc=ObjGuid.Create(24849,10);var remote=ObjGuid.Create(88,11);
var inst=InstGuid.Create(1,25,1);
Packet Npc(UnitMove move){var b=new CreatureCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=inst,Position=default,Direction=new(1,0,0)},Unit=new(){CharPrototypeId=1116,Move=move}};b.Values32[9]=BitConverter.SingleToInt32Bits(4);b.Values32[10]=BitConverter.SingleToInt32Bits(90);return MobileWorldCodec.EncodeCreateObject(new(npc,b),hero);}
void Face(New_DecodedOrdinaryRegistry r,ObjGuid id,Vector3f direction)=>r.ReceiveObjectFace(MobileWorldCodec.EncodeObjectFace(new(id,direction)));
var npcs=new New_DecodedOrdinaryRegistry(hero,1,allowPath:true);
var n=npcs.Receive82(Npc(new(){IsMoving=true,FacePosition=new(0,float.MaxValue,0),TargetPosition=new(.2f,0,0),MovePathIndex=7,Points=[new(.2f,0,0)]}));
var creation=n.CreationIdentity;
Face(npcs,npc,new(0,0,-1));npcs.AdvanceStopCorrections(.1f);
Check(!n.PathMoving&&n.PathCount==8&&Heading(n,90)&&n.Snapshot().Body.Locatable.Position==new Vector3f(.2f,0,0),"last actual arrival frame restores net heading and commits endpoint");
Face(npcs,npc,new(0,0,-1));npcs.AdvanceStopCorrections(.1f);npcs.AdvanceStopCorrections(.2f);
Check(Heading(n,180)&&n.PathDriven&&n.PathCount==8&&ReferenceEquals(creation,n.CreationIdentity),"63 survives idle frames with retained completed NPC path");
Check(n.Snapshot().Body.Locatable.Direction==new Vector3f(1,0,0),"idle63 leaves network direction untouched");
npcs.Receive82(Npc(new(){IsTurning=true,TargetDirection=new(0,0,1)}));
Face(npcs,npc,new(0,0,-1));npcs.AdvanceStopCorrections(.5f);
Check(n.PathMoving&&Heading(n,45),"moving=false turning=true tail still advances");
npcs.AdvanceStopCorrections(.5f);Check(!n.PathMoving&&Heading(n,0),"last turn frame applies final direction");
Face(npcs,npc,new(0,0,-1));npcs.AdvanceStopCorrections(.1f);Check(Heading(n,180),"completed turn does not overwrite later63");

var players=new New_DecodedOrdinaryRegistry(hero,1,allowPath:true,remotePlayer:true);
var pb=new PlayerCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=inst,Direction=new(1,0,0)},Unit=new(){CharPrototypeId=900},Player=new(){Name="remote",CreateConfigId=1011}};pb.Values32[9]=BitConverter.SingleToInt32Bits(4);
var p=players.Receive82(MobileWorldCodec.EncodeCreateObject(new(remote,pb),hero));
players.ApplyStopCorrection(remote,new(1,0,0),new(1,0,0));Face(players,remote,new(0,0,-1));players.AdvanceStopCorrections(.1f);
Check(Heading(p,90)&&p.StopCorrectionActive&&Math.Abs(p.Snapshot().Body.Locatable.Position.X-.4f)<.00001f,"active Smooth frame restores net heading without changing correction movement");
players.ReceivePlayerTurn(MobileWorldCodec.EncodePlayerTurn(new(remote,0,-90)));players.AdvanceStopCorrections(.2f);
Check(Heading(p,90)&&!p.StopCorrectionActive&&p.Snapshot().Body.Locatable.Position==new Vector3f(1,0,0),"final Smooth frame restores direction after51");
Face(players,remote,new(0,0,-1));players.AdvanceStopCorrections(.1f);Check(Heading(p,180),"63 survives after Smooth mode ends");
players.ReceivePlayerTurn(MobileWorldCodec.EncodePlayerTurn(new(remote,0,-90)));players.AdvanceStopCorrections(.1f);Check(Heading(p,-90),"idle51 survives without any active movement callback");
npcs.ApplyStopCorrection(npc,new(1,0,0),new(1,0,0));Face(npcs,npc,new(0,0,-1));npcs.AdvanceStopCorrections(.1f);
Check(Heading(n,90)&&n.StopCorrectionActive,"NPC Smooth remains independently active after PathMove gate");
Console.WriteLine($"PASS {checks} heading frame checks");
