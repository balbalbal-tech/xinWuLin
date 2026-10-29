using System.Text.Json;
var checks=new List<string>();
void Check(bool good,string name){if(!good)throw new Exception(name);checks.Add(name);Console.WriteLine("PASS "+name);}
string Row(long seq,long epoch=2,long rev=7,int opcode=63002,string direction="client-to-host",double x=4,double z=5)=>JsonSerializer.Serialize(new{sequence=seq,direction,opcode,fields=new{mapEpoch=epoch,revision=rev,targetX=x,targetZ=z}})+"\n";
void Refused(Action run,string name){bool refused=false;try{run();}catch(InvalidDataException){refused=true;}Check(refused,name);}
var exact=GroundMoveWireObservation.ReadComplete(Row(1),0,2,7);Check(exact.LastSequence==1&&exact.Move is {X:4,Z:5,Sequence:1},"unique_actual_request");
Check(GroundMoveWireObservation.ReadComplete("{partial",0,2,7).Move is null,"partial_only_ignored");
Check(GroundMoveWireObservation.ReadComplete(Row(1)+"{partial",0,2,7).Move==exact.Move,"partial_tail_preserves_complete_request");
Check(GroundMoveWireObservation.ReadComplete(Row(1,epoch:3),0,2,7).Move is null,"wrong_epoch_ignored");
Check(GroundMoveWireObservation.ReadComplete(Row(1,rev:8),0,2,7).Move is null,"wrong_revision_ignored");
Check(GroundMoveWireObservation.ReadComplete(Row(1,opcode:63003),0,2,7).Move is null,"wrong_opcode_ignored");
Check(GroundMoveWireObservation.ReadComplete(Row(1,direction:"host-to-client"),0,2,7).Move is null,"wrong_direction_ignored");
Check(GroundMoveWireObservation.ReadComplete(Row(1),1,2,7).Move is null,"old_sequence_excluded");
Refused(()=>GroundMoveWireObservation.ReadComplete(Row(1)+Row(2),0,2,7),"duplicate_request_rejected");
Refused(()=>GroundMoveWireObservation.ReadComplete(Row(2)+Row(1),0,2,7),"nonmonotonic_sequence_rejected");
Refused(()=>GroundMoveWireObservation.ReadComplete(new string('x',4*1024*1024+1),0,2,7),"reader_budget_enforced");
Check(GroundMoveWireObservation.AtEndpoint(4,5,exact.Move!),"exact_authority_endpoint");
Check(GroundMoveWireObservation.AtEndpoint(4.079,5,exact.Move!),"original_tolerance_inside");
Check(!GroundMoveWireObservation.AtEndpoint(4.081,5,exact.Move!),"outside_original_tolerance_rejected");
Check(!GroundMoveWireObservation.AtEndpoint(double.NaN,5,exact.Move!),"nonfinite_pose_rejected");
var mismatch=GroundMoveWireObservation.ReadComplete(Row(1,epoch:3)+Row(2),0,2,7);Check(mismatch.Move?.Sequence==2,"prior_other_scope_not_duplicate");
Console.WriteLine("RESULT 16 PASS;");
