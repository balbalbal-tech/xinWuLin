using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// NEW source discovery, never current quest eligibility or a capability.
internal sealed record NewFirstTaskSource(int Career,uint QuestId,string Title,string NpcName,uint MapId,double X,double Z,string QuestSourceSha256,uint SpawnId,uint EntityId,uint PrototypeId,string NpcSourceSha256)
{
 internal string Caption=>$"主线起点（来源） · 任务 {QuestId}\n新手村武林盟 · {NpcName}";
 internal string Help=>$"{Title}\n职业来源任务 {QuestId}；来源最低等级 1。\n地图 {MapId} 新手村武林盟 · {NpcName}\n来源坐标 X {X.ToString("0.####",CultureInfo.InvariantCulture)} / Z {Z.ToString("0.####",CultureInfo.InvariantCulture)}\n仅来源指引，不表示当前可接或尚未接取。\n点击只定位世界地图来源点，不自动走近或传送；请自行使用既有入口前往，抵达后由服务器核验，再手动接取。";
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
  return new(career,quest,title,anchor.Name,anchor.MapId,anchor.X,anchor.Z,source,anchor.SpawnId,anchor.EntityId,anchor.PrototypeId,anchor.SourceSha256);
 }
}
internal sealed record NewFirstTaskSourceOwner(object Transport,int LocalGeneration,int ReceiveGeneration,long ServerGeneration,string CharacterId,int Career,object Binding,long MapEpoch)
{
 internal bool Same(NewFirstTaskSourceOwner? other)=>other is not null&&ReferenceEquals(Transport,other.Transport)&&LocalGeneration==other.LocalGeneration&&ReceiveGeneration==other.ReceiveGeneration&&ServerGeneration==other.ServerGeneration&&CharacterId==other.CharacterId&&Career==other.Career&&ReferenceEquals(Binding,other.Binding)&&MapEpoch==other.MapEpoch;
}
internal sealed record NewFirstTaskSourceDisplay(NewFirstTaskSourceOwner Owner,NewFirstTaskSource Source);
