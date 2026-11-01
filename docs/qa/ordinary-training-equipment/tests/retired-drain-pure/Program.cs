using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
var method=typeof(NewConfiguredWorldHost).GetMethod("RequireRetiredEquipmentRead",BindingFlags.NonPublic|BindingFlags.Static)??throw new Exception("equipment Host required");
var life=new NewOrdinaryPlayerLifeState(new("test-character",2,25,1000025,6,new string('a',32)),140,12,new string('b',64),3,3,100,100,"Alive","");
var after=new NewConfiguredWorldPosition(1,1000001,7,141,0,0);
var read=new NewTrainingEquipmentRequest(1,NewTrainingEquipmentProtocol.Mode,1,new("test-character",2,25,6,140,3),NewTrainingEquipmentOperation.Read,NewTrainingEquipmentAction.None,-1,"",Guid.Empty,0);
var checks=new List<string>();
void Check(NewTrainingEquipmentRequest r,bool expected,string label,NewConfiguredWorldPosition? current=null)
{
 bool accepted=false;try{accepted=(long)method.Invoke(null,new object[]{new Packet(NewTrainingEquipmentProtocol.Request,JsonSerializer.SerializeToUtf8Bytes(r,NewConfiguredWorldContract.Json)),life,current??after})! == 6;}catch(TargetInvocationException e)when(e.InnerException is InvalidDataException or JsonException){}
 if(accepted!=expected)throw new Exception(label);checks.Add(label);
}
Check(read,true,"exact retired Read");Check(read with{Owner=read.Owner with{WorldRevision=1}},true,"older old-owner revision Read");
foreach(var o in new[]{read.Owner with{CharacterId="other"},read.Owner with{Connection=3},read.Owner with{Map=1},read.Owner with{Epoch=7},read.Owner with{Epoch=5},read.Owner with{WorldRevision=141},read.Owner with{LifeSequence=4}})Check(read with{Owner=o},false,"wrong owner rejected");
Check(read,false,"bad transition epoch",after with{MapEpoch=8});Check(read,false,"bad transition revision",after with{Revision=142});
Check(read with{Operation=NewTrainingEquipmentOperation.Cancel},false,"Cancel never treated as retired Read");
foreach(var action in new[]{NewTrainingEquipmentAction.Claim,NewTrainingEquipmentAction.Equip,NewTrainingEquipmentAction.Unequip})foreach(var op in new[]{NewTrainingEquipmentOperation.Prepare,NewTrainingEquipmentOperation.Confirm})Check(read with{Operation=op,Action=action,ExpectedStoreRevision=12,ExpectedAggregateSha=new string('b',64),Ticket=op==NewTrainingEquipmentOperation.Confirm?Guid.NewGuid():Guid.Empty,NpcEntity=action==NewTrainingEquipmentAction.Claim?NewTrainingEquipmentProtocol.TrainingNpcEntity:0u},false,"mutation drain rejected "+action+op);
Check(read with{RequestId=0},false,"malformed Read denied");
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,count=checks.Count,checks,classification="synthetic pure compiled production retired-read predicate; not actual roster or 64 budget coverage"}));
