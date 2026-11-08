using System.Text;
using Jianxia2.Shared.ConfiguredWorld;
int checks=0;void Check(bool b,string n){if(!b)throw new Exception(n);Console.WriteLine($"PASS {++checks} {n}");}
void Reject(Action action,string n){try{action();}catch(InvalidDataException){Check(true,n);return;}throw new Exception("accepted_"+n);}
string hash=new('a',64),instance=new('b',64),receipt=new('c',64),character=new('d',32);
var item=new NewCombinedEquipmentView(4,hash,instance,1,"bag:0",receipt);
var reply=new NewCombinedEquipmentReply(1,NewCombinedEquipmentProtocol.Mode,1,NewCombinedReplyCode.Committed,Guid.Empty,0,item);
var request=new NewCombinedEquipmentRequest(1,NewCombinedEquipmentProtocol.Mode,1,NewCombinedOperation.Prepare,NewCombinedAction.Equip,4,hash,instance,1,Guid.Empty);
var join=new NewCombinedSelectionJoinReply(1,NewCombinedEquipmentProtocol.Mode,NewCombinedJoinCode.Accepted,hash,new(character,1,25,1,1,4,hash,item));
byte[] valid=NewCombinedEquipmentProtocol.EncodeReply(reply),validJoin=NewCombinedEquipmentProtocol.EncodeJoinReply(join),validRequest=NewCombinedEquipmentProtocol.Encode(request);
Check(NewCombinedEquipmentProtocol.DecodeReply(valid)==reply,"confirmed_generation1_roundtrip");
Check(NewCombinedEquipmentProtocol.DecodeJoinReply(validJoin)==join,"join_generation1_roundtrip");
Check(NewCombinedEquipmentProtocol.Decode(validRequest)==request,"request_generation1_roundtrip");
foreach(int generation in new[]{-1,0,2,int.MaxValue})
{
 var changed=item with{Generation=generation};
 Reject(()=>NewCombinedEquipmentProtocol.EncodeReply(reply with{State=changed}),"unsupported_reply_generation_"+generation);
 Reject(()=>NewCombinedEquipmentProtocol.EncodeJoinReply(join with{State=join.State! with{Equipment=changed}}),"unsupported_join_generation_"+generation);
 Reject(()=>NewCombinedEquipmentProtocol.Encode(request with{Generation=generation}),"unsupported_request_generation_"+generation);
 byte[] Wire(byte[] original)=>Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(original).Replace("\"generation\":1","\"generation\":"+generation));
 Reject(()=>NewCombinedEquipmentProtocol.DecodeReply(Wire(valid)),"raw_reply_generation_"+generation);
 Reject(()=>NewCombinedEquipmentProtocol.DecodeJoinReply(Wire(validJoin)),"raw_join_generation_"+generation);
 Reject(()=>NewCombinedEquipmentProtocol.Decode(Wire(validRequest)),"raw_request_generation_"+generation);
}
foreach(string location in new[]{"worn:0","worn:4","worn:02","bag:1","bag:00",""})
 Reject(()=>NewCombinedEquipmentProtocol.EncodeReply(reply with{State=item with{Location=location}}),"unsupported_owned_location_"+location);
foreach(string id in new[]{new string('b',63),new string('b',65),new string('B',64),"1",""})
 Reject(()=>NewCombinedEquipmentProtocol.EncodeReply(reply with{State=item with{InstanceId=id}}),"opaque_instance_shape");
var upper=item with{InstanceId=new string('f',64),Location="worn:2"};
Check(NewCombinedEquipmentProtocol.DecodeReply(NewCombinedEquipmentProtocol.EncodeReply(reply with{State=upper})).State==upper,"full_width_hex_identity_preserved");
Check(NewCombinedEquipmentProtocol.DecodeJoinReply(NewCombinedEquipmentProtocol.EncodeJoinReply(join with{State=join.State! with{Equipment=null}})).State!.Equipment is null,"empty_unclaimed_join_remains_valid");
var claim=request with{Action=NewCombinedAction.Claim,InstanceId="",Generation=0};
Check(NewCombinedEquipmentProtocol.Decode(NewCombinedEquipmentProtocol.Encode(claim))==claim,"claim_never_supplies_generation_or_instance");
Console.WriteLine($"COMBINED_INSTANCE_SCOPE {checks} PASS; closed current source generation only, no item issuance");
