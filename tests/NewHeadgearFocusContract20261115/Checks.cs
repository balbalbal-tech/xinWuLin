using System.Text;
using System.Text.Json.Nodes;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
internal static class ContractChecks
{
 static void Check(bool yes,string code){if(!yes)throw new Exception(code);}
 static Packet Wire<T>(ushort op,T x)=>new(op,WireJson.Encode(x));
 static Packet Text(ushort op,string x)=>new(op,Encoding.UTF8.GetBytes(x));
 public static void Main()
 {
  const string id="0123456789abcdef0123456789abcdef";
  var identity=new OrdinaryHeadgearFocusIdentity(OrdinaryHeadgearFocusDefinitions.Policy,1,OrdinaryHeadgearFocusDefinitions.DefinitionSha256);
  var catalog=new AdventureCreationCatalog{RequestId=id,Enabled=true,CanCreate=true,PolicyId=AdventureEnvelope.CreationPolicy,PolicyVersion=1,PolicySha256="f1b166b0586a3c910ac5fc8caaecc9ec1a0e27a651681c00eb0d0979e8d20e2f",MaximumCharacters=4,OwnedCharacters=0,Choices=[new(1011,"male","男侠客")]};
  Check(AdventureEnvelope.TryCatalog(Wire(AdventureOp.CreationCatalog,catalog),out var old)&&old.HeadgearFocusOffer is null,"legacy catalog no offer");
  var offered=catalog with{HeadgearFocusOffer=identity};
  Check(AdventureEnvelope.TryCatalog(Wire(AdventureOp.CreationCatalog,offered),out var accepted)&&accepted.HeadgearFocusOffer==identity,"actual Shared offer -> actual Envelope");
  var json=JsonNode.Parse(WireJson.Encode(offered))!.AsObject();json["headgearFocusOffer"]=null;
  Check(!AdventureEnvelope.TryCatalog(Text(AdventureOp.CreationCatalog,json.ToJsonString()),out _),"explicit null offer");
  json=JsonNode.Parse(WireJson.Encode(offered))!.AsObject();json["headgearFocusOffer"]!.AsObject().Remove("definitionSha256");
  Check(!AdventureEnvelope.TryCatalog(Text(AdventureOp.CreationCatalog,json.ToJsonString()),out _),"missing offer field");
  var duplicate=Encoding.UTF8.GetString(WireJson.Encode(offered)).Replace("\"version\":1,\"definitionSha256\"","\"version\":1,\"version\":1,\"definitionSha256\"");
  Check(!AdventureEnvelope.TryCatalog(Text(AdventureOp.CreationCatalog,duplicate),out _),"duplicate offer field");
  var view=new OrdinaryHeadgearFocusView(1,1,4,7,identity,12,1,false,null,null,true,"");
  var read=new OrdinaryHeadgearFocusWireState{RequestId=id,State=view};
  Check(new BusinessMain().ProbeRead(Wire(OrdinaryHeadgearFocusOp.State,read),id),"actual Shared read -> actual handler");
  Check(!new BusinessMain().ProbeRead(Wire(OrdinaryHeadgearFocusOp.State,read with{State=view with{CharacterId=2}}),id),"wrong read owner");
  json=JsonNode.Parse(WireJson.Encode(read))!.AsObject();json["state"]!.AsObject().Remove("actorRevision");
  Check(!new BusinessMain().ProbeRead(Text(OrdinaryHeadgearFocusOp.State,json.ToJsonString()),id),"missing required read field");
  var current=view with{ActorRevision=10,PlayerRevision=13,LastOperationId=new string('b',32),LastReceiptSha256=new string('c',64)};
  var main=new BusinessMain();var command=main.ProbePrepare(view);var reply=new OrdinaryHeadgearFocusWireReply{RequestId=id,Reply=new(command,OrdinaryHeadgearFocusOutcome.Committed,"",new string('a',64),current)};
  Check(main.ProbeReply(Wire(OrdinaryHeadgearFocusOp.Reply,reply),id),"real handler settles exact older ACK despite current LastOperation");
  main=new();command=main.ProbePrepare(view);reply=reply with{Reply=reply.Reply with{Request=command,State=current with{CharacterId=2}}};
  Check(!main.ProbeReply(Wire(OrdinaryHeadgearFocusOp.Reply,reply),id),"wrong reply owner cannot settle");
  main=new();command=main.ProbePrepare(view);reply=reply with{Reply=reply.Reply with{Request=command,State=current}};json=JsonNode.Parse(WireJson.Encode(reply))!.AsObject();json["reply"]!.AsObject().Remove("acknowledgedReceiptSha256");
  Check(!main.ProbeReply(Text(OrdinaryHeadgearFocusOp.Reply,json.ToJsonString()),id),"missing required acknowledgement cannot settle");
  Console.WriteLine("PASS actual Shared serialization -> actual catalog/read/change parsing; explicit outer session/UI doubles only");
 }
}
