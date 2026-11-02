using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public sealed class NewNpcQuestStatusClientState
{
 private bool negotiated;private long sequence;private NewNpcQuestStatusRequest? pending;
 public void Join(bool enabled,string? echoed)
 {Invalidate();negotiated=enabled&&echoed==NewNpcQuestStatusProtocol.Profile;if(enabled&&!negotiated||!enabled&&echoed is not null)throw new InvalidDataException("npc_status_negotiation");}
 public void Invalidate(){negotiated=false;pending=null;}
 public void Close(){pending=null;}
 public NewNpcQuestStatusRequest? Begin(long generation,NewConfiguredNpcReadResult menu)
 {
  if(!negotiated)return null;
  return pending=new(1,NewNpcQuestStatusProtocol.Profile,checked(++sequence),generation,menu.ClientMapId,menu.MapEpoch,menu.Revision,0,menu.EntityId,menu.SourceSpawnId,menu.PrototypeId,menu.Generation);
 }
 public bool Accept(NewNpcQuestStatusReply r,long generation,long connection,NewConfiguredWorldPosition world,NewConfiguredNpcReadResult? menu,NewConfiguredNpcSourceCatalog source)
 {
  var p=pending;
  if(!negotiated||p is null||menu is null||r.RequestId!=p.RequestId||r.ViewGeneration!=p.ViewGeneration||generation!=p.ViewGeneration)return false;
  pending=null;
  if(r.Version!=1||r.Profile!=NewNpcQuestStatusProtocol.Profile||!r.Accepted||r.ExecutionEnabled||r.Code!="observed-stored-phase-only"||r.Connection!=connection||r.Map!=world.ClientMapId||r.Map!=p.Map||r.Epoch!=world.MapEpoch||r.Epoch!=p.Epoch||r.WorldRevision!=world.Revision||r.WorldRevision<p.WorldRevision||r.StoreRevision<p.StoreRevision||!NewNpcQuestStatusProtocol.Hex(r.AggregateSha)||r.Entity!=p.Entity||r.Spawn!=p.Spawn||r.Prototype!=p.Prototype||r.Generation!=p.Generation||r.Entity!=menu.EntityId||r.Generation!=menu.Generation||r.RowSha!=menu.SourceRecordSha256||r.SourceSha!=menu.SourceSha256||r.DerivedRows is not{Length:>0 and <=NewNpcQuestStatusProtocol.MaximumRows}||r.DerivedRows.Any(x=>!NewNpcQuestStatusProtocol.ValidRow(x)))return false;
  var expected=new HashSet<(uint,string)>();bool service=false;var first=source.Page(menu.EntityId,"",0);
  if(first.Pages>6)return false;
  for(int page=0;page<first.Pages;page++)foreach(var choice in (page==0?first:source.Page(menu.EntityId,"",page)).Choices)
  {
   if(choice.Kind=="Function"){service=true;continue;}
   var parts=choice.Key.Split(':');if(parts.Length!=3||parts[0]!="quest"||!uint.TryParse(parts[1],out var id))return false;
   expected.Add((id,parts[2]));
  }
  bool hasQuests=expected.Count>0;
  if(service)expected.Add((0,"service"));if(!hasQuests)expected.Add((0,"none"));
  return r.DerivedRows.Length==expected.Count&&r.DerivedRows.Select(x=>(x.QuestId,x.Role)).Distinct().Count()==r.DerivedRows.Length&&expected.SetEquals(r.DerivedRows.Select(x=>(x.QuestId,x.Role)))&&r.DerivedRows.All(x=>x.QuestId is >=1201 and <=1203 or 1204 or 1205 or 1206 or 1207 or 1208 or 1209||x.QuestId==0||x.Category=="UnsupportedOrUnknown");
 }
}
