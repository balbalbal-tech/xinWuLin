using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// NEW source discovery, never current quest eligibility or a capability.
internal sealed record NewFirstTaskSource(int Career,uint QuestId,string Title,string NpcName,uint MapId,double X,double Z,string QuestSourceSha256,uint SpawnId,uint EntityId,uint PrototypeId,string NpcSourceSha256)
{
 internal string ObjectiveAndRewards{get;init;}="";
 internal uint PreviousQuestId{get;init;}
 internal int MinimumLevel{get;init;}=1;
 internal int MaximumLevel{get;init;}
 internal uint CareerMask{get;init;}
 internal string Caption=>$"{(PreviousQuestId==0?"主线起点":"已知后续")}（来源） · 任务 {QuestId}\n新手村武林盟 · {NpcName}";
 internal string Help=>$"{Title}\n来源任务 {QuestId}；前置 {(PreviousQuestId==0?"无":PreviousQuestId.ToString(CultureInfo.InvariantCulture))}。\n原等级下限 {MinimumLevel} / 上限 {(MaximumLevel==0?"不设上限":MaximumLevel.ToString(CultureInfo.InvariantCulture))}；原职业位掩码 {CareerMask}（非当前资格）。\n地图 {MapId} 新手村武林盟 · {NpcName}\n来源坐标 X {X.ToString("0.####",CultureInfo.InvariantCulture)} / Z {Z.ToString("0.####",CultureInfo.InvariantCulture)}\n仅来源指引，不表示当前可接或尚未接取。\n点击只定位世界地图来源点，不自动走近或传送；请自行使用既有入口前往，抵达后由服务器核验，再手动接取。";
 internal static NewFirstTaskSource? Read(NewTalkFamilyBindingInput? binding,int career)
 {
  if(binding is null||career is not(1 or 2 or 3))return null;
  uint quest=career switch{1=>1201u,2=>1204u,_=>1207u};
  var anchor=binding.Definitions.SingleOrDefault(d=>d.QuestId==1204)?.Publisher;
  if(anchor is not{EntityId:100013154,SpawnId:13154,PrototypeId:1001,MapId:1,SourceSha256:"e4a721ee756ebbbe4444f0d496f7a4e59c93f8d9a99ad733511f894650228a17",Name:"少林方丈玄慈",X:-23.374500274658203,Y:0,Z:-28.06679916381836,Heading:180})return null;
  using var document=JsonDocument.Parse(binding.NpcJson);
  var npc=document.RootElement.GetProperty("npcs").EnumerateArray().Single(n=>n.GetProperty("entityId").GetUInt32()==anchor.EntityId);
  var choice=npc.GetProperty("choices").EnumerateArray().Single(c=>c.GetProperty("key").GetString()==$"quest:{quest}:publisher");
  var fields=choice.GetProperty("sourceFields");
  string source=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(NewConfiguredJsonInput.CanonicalText(fields)))).ToLowerInvariant();
  string title=choice.GetProperty("label").GetString()??"";
  if(fields.GetProperty("questTypeID").GetUInt32()!=quest||fields.GetProperty("questReqCareer").GetInt32()!=(1<<career)||fields.GetProperty("questReqMinLv").GetInt32()!=1||fields.GetProperty("questReqMaxLv").GetInt32()!=0||fields.GetProperty("questReqQuests").ValueKind!=JsonValueKind.Null||fields.GetProperty("questFlags").GetProperty("isAutoAccept").GetBoolean()||title.Length is <1 or >256||title.Any(char.IsControl))return null;
  if(career==1)
  {if(source!=NewConfiguredQuest1201Protocol.QuestRowSha256)return null;}
  else
  {
   var definition=binding.Definitions.SingleOrDefault(d=>d.QuestId==quest);
   if(definition is null||definition.SourceSha256!=source||definition.Publisher!=anchor||definition.CareerMask!=(1<<career)||definition.MinimumLevel!=1||definition.MaximumLevel!=0||definition.Title!=title)return null;
  }
  // The owned catalog validates complete choice/publisher references and labels;
  // additionally bind all displayed source coordinates to the compiled anchor.
  var position=npc.GetProperty("sourcePosition");
  if(npc.GetProperty("spawnId").GetUInt32()!=anchor.SpawnId||npc.GetProperty("prototypeId").GetUInt32()!=anchor.PrototypeId||npc.GetProperty("mapId").GetUInt32()!=anchor.MapId||npc.GetProperty("sourceRecordSha256").GetString()!=anchor.SourceSha256||npc.GetProperty("name").GetString()!=anchor.Name||position.GetProperty("x").GetDouble()!=anchor.X||position.GetProperty("y").GetDouble()!=anchor.Y||position.GetProperty("z").GetDouble()!=anchor.Z||position.GetProperty("heading").GetDouble()!=anchor.Heading)return null;
  return new(career,quest,title,anchor.Name,anchor.MapId,anchor.X,anchor.Z,source,anchor.SpawnId,anchor.EntityId,anchor.PrototypeId,anchor.SourceSha256){CareerMask=(uint)(1<<career),ObjectiveAndRewards=DescribeSourceFields(fields)};
 }
 // Called only after the exact quest-row identity has matched. No runtime eligibility evaluation.
 private static string DescribeSourceFields(JsonElement fields)
 {
  var text=new StringBuilder("来源目标与奖励（只读）\n来源目标不是运行时完成条件；以下数字不是本次可领取承诺。\n");
  foreach(var condition in fields.GetProperty("questConditions").EnumerateArray())
  {
   uint kind=condition.GetProperty("conditionType").GetUInt32();
   string name=kind switch{1=>"Talk / 对白",2=>"Kill / 击杀",8=>"Guide / 引导",_=>"未解释类型"};
   text.Append("目标类型 ").Append(name).Append("（原值 ").Append(kind.ToString(CultureInfo.InvariantCulture)).Append("）\n原目标ID：")
    .Append(string.Join(", ",condition.GetProperty("conditionIds").EnumerateArray().Select(x=>x.GetUInt32().ToString(CultureInfo.InvariantCulture))))
    .Append("；原数量：").Append(condition.GetProperty("conditionNum").GetUInt64().ToString(CultureInfo.InvariantCulture))
    .Append("\n原参数：").Append(condition.GetProperty("conditionArgs").GetRawText()).Append("\n原标志：").Append(condition.GetProperty("conditionFlags").GetRawText()).Append('\n');
   if(kind==8)text.Append("当前已支持流程使用 NEW 地点确认替代；此处不执行或证明原陪同/战斗剧情。\n");
  }
  text.Append("\n原表奖励：\n");
  var cheques=fields.GetProperty("questRewardCheques");
  if(cheques.ValueKind==JsonValueKind.Array)
   foreach(var cheque in cheques.EnumerateArray())
   {
    uint kind=cheque.GetProperty("chequeType").GetUInt32();
    text.Append(kind==1?"经验":"未解释货币类型 "+kind.ToString(CultureInfo.InvariantCulture)).Append(" · 来源值 ")
     .Append(cheque.GetProperty("chequeValue").GetUInt64().ToString(CultureInfo.InvariantCulture))
     .Append("；isExtra=").Append(cheque.GetProperty("isExtra").GetRawText())
     .Append("；chance=").Append(cheque.GetProperty("chance").GetRawText()).Append('\n');
   }
  // Current fixed nine source rows have no item rewards. Do not silently omit later changed data.
  if(fields.GetProperty("questRewardItems").ValueKind!=JsonValueKind.Null)throw new InvalidDataException("known_task_source_items_changed");
  text.Append("原表无物品奖励项。\nchance/isExtra 为原字段值，此预览不将 chance=0 解释为必给或不给；真实完成与奖励只认原独立流程服务端核验和回执。\n没有接取、提交、移动或确认对白操作。");
  return text.ToString();
 }
 internal static NewFirstTaskSource? ReadKnownNext(NewTalkFamilyBindingInput? binding,NewFirstTaskSource previous)
 {
  if(binding is null)return null;
  uint next=previous.QuestId switch{1201=>1202,1202=>1203,1204=>1205,1205=>1206,1207=>1208,1208=>1209,_=>0};
  if(next==0)return null;
  using var document=JsonDocument.Parse(binding.NpcJson);
  var pair=document.RootElement.GetProperty("npcs").EnumerateArray().SelectMany(n=>n.GetProperty("choices").EnumerateArray()
   .Where(c=>c.GetProperty("key").GetString()==$"quest:{next}:publisher").Select(c=>(Npc:n,Choice:c))).Single();
  var n=pair.Npc;var c=pair.Choice;var fields=c.GetProperty("sourceFields");
  string hash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(NewConfiguredJsonInput.CanonicalText(fields)))).ToLowerInvariant();
  string expected=next switch{
   1202=>"3c348b913aeaed6515a4acb0a2e1e22351818414515c154c48ea239ad22575e6",
   1203=>"eccd59896f8d0f3474ef558a38d2135609a0ce6507d53b1d3c0a08ee26efe5e0",
   1205=>"0514b7a0a9155f6bfdf1f2b5e4a128556bc6e1c265d7a27e702e78cb00d333df",
   1206=>"7188589c3923643a31c4b1eedae0aca9ee1d7b95a29c613fda63dd17b8568df2",
   1208=>"b729a7cbdf28aa741a34073428ca08cc6b429dedd8b8bee99c138c52188412d4",
   1209=>"d52ceef62f08534ed9461e85b65efb075a338b2b6ff79bdc10fe48a9bda3fced",
   _=>""};
  if(hash!=expected||fields.GetProperty("questTypeID").GetUInt32()!=next||fields.GetProperty("questReqQuests").GetArrayLength()!=1||
     fields.GetProperty("questReqQuests")[0].GetUInt32()!=previous.QuestId||fields.GetProperty("questReqCareer").GetUInt32()!=(1u<<previous.Career))return null;
  var position=n.GetProperty("sourcePosition");
  // Exact publisher identity and coordinates from the fixed catalog, not a packet or inferred ID+1.
  bool publisher=next switch{
   1202 or 1203=>n.GetProperty("entityId").GetUInt32()==100013420&&n.GetProperty("spawnId").GetUInt32()==13420&&n.GetProperty("prototypeId").GetUInt32()==1002&&n.GetProperty("mapId").GetUInt32()==1&&n.GetProperty("name").GetString()=="少林俗家首座玄悲"&&n.GetProperty("sourceRecordSha256").GetString()=="4afaf8687a00c1e56a65e732041631b229408b7b9f2c679ef1b576b7122b2fa4"&&position.GetProperty("x").GetDouble()==-26.689899444580078&&position.GetProperty("y").GetDouble()==0.0&&position.GetProperty("z").GetDouble()==-26.454599380493164&&position.GetProperty("heading").GetDouble()==180.0,
   1205 or 1206=>n.GetProperty("entityId").GetUInt32()==100013421&&n.GetProperty("spawnId").GetUInt32()==13421&&n.GetProperty("prototypeId").GetUInt32()==1003&&n.GetProperty("mapId").GetUInt32()==1&&n.GetProperty("name").GetString()=="少林禅宗首座玄晦"&&n.GetProperty("sourceRecordSha256").GetString()=="5b0f13baf1c6ff6fd3c7534e6d85d0a3616033a5b3e2a76fde0ed018deb5d762"&&position.GetProperty("x").GetDouble()==-24.406099319458008&&position.GetProperty("y").GetDouble()==0.0&&position.GetProperty("z").GetDouble()==-26.399999618530273&&position.GetProperty("heading").GetDouble()==180.0,
   1208 or 1209=>n.GetProperty("entityId").GetUInt32()==100013422&&n.GetProperty("spawnId").GetUInt32()==13422&&n.GetProperty("prototypeId").GetUInt32()==1004&&n.GetProperty("mapId").GetUInt32()==1&&n.GetProperty("name").GetString()=="少林武宗首座玄苦"&&n.GetProperty("sourceRecordSha256").GetString()=="dca16f42426c2d869d30af10d40f00f0456e2fb669eda83ba31ed2915cb09b65"&&position.GetProperty("x").GetDouble()==-22.261499404907227&&position.GetProperty("y").GetDouble()==0.0&&position.GetProperty("z").GetDouble()==-26.34000015258789&&position.GetProperty("heading").GetDouble()==180.0,
   _=>false};
  if(!publisher)return null;
  string title=c.GetProperty("label").GetString()??"";
  if(title!=(next is 1202 or 1205 or 1208?"血战天阴教":"大破辽援"))return null;
  return new(previous.Career,next,title,n.GetProperty("name").GetString()!,n.GetProperty("mapId").GetUInt32(),position.GetProperty("x").GetDouble(),position.GetProperty("z").GetDouble(),hash,
   n.GetProperty("spawnId").GetUInt32(),n.GetProperty("entityId").GetUInt32(),n.GetProperty("prototypeId").GetUInt32(),n.GetProperty("sourceRecordSha256").GetString()!)
   {ObjectiveAndRewards=DescribeSourceFields(fields),PreviousQuestId=previous.QuestId,MinimumLevel=fields.GetProperty("questReqMinLv").GetInt32(),MaximumLevel=fields.GetProperty("questReqMaxLv").GetInt32(),CareerMask=fields.GetProperty("questReqCareer").GetUInt32()};
 }
}
internal sealed record NewFirstTaskSourceOwner(object Transport,int LocalGeneration,int ReceiveGeneration,long ServerGeneration,string CharacterId,int Career,object Binding,long MapEpoch)
{
 internal bool Same(NewFirstTaskSourceOwner? other)=>other is not null&&ReferenceEquals(Transport,other.Transport)&&LocalGeneration==other.LocalGeneration&&ReceiveGeneration==other.ReceiveGeneration&&ServerGeneration==other.ServerGeneration&&CharacterId==other.CharacterId&&Career==other.Career&&ReferenceEquals(Binding,other.Binding)&&MapEpoch==other.MapEpoch;
}
internal sealed record NewFirstTaskSourceDisplay(NewFirstTaskSourceOwner Owner,NewFirstTaskSource Source);
