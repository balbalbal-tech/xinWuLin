using System.Collections.Immutable;
using Jianxia2.Shared.ConfiguredWorld;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

internal sealed record NewGuide1206Definition(G.QuestDefinition Quest,NewTalkFamilyNpc Publisher,NewTalkFamilyNpc Verifier,ImmutableArray<NewTalkFamilySourcePage> Pages);
internal sealed class NewGuide1206Binding
{
 internal G.Deployment Deployment{get;}
 internal string Identity{get;}
 internal NewConfiguredNpcSourceCatalog NpcSource{get;}
 private readonly NewGuide1206Definition definition;
 internal NewGuide1206Binding(NewGuide1206BindingInput input,G.Deployment full)
 {
  if(full.Sha256!=input.DeploymentIdentity||input.GuideDefinitions.Length!=1)throw new InvalidDataException("guide1206_owned_deployment");
  var d=input.GuideDefinitions[0];var q=full.Get(1206);
  if(d.QuestId!=1206||q.Primitive!="Guide"||q.SourceSha256!=d.SourceSha256||q.Experience!=650||q.Guide!=new G.GuideSourceTarget(d.Target.LandmarkId,d.Target.MapId,d.Target.MapType,d.Target.SourceIdentity,d.Target.X,d.Target.Y,d.Target.Z))throw new InvalidDataException("guide1206_source_binding");
  NewTalkFamilyNpc Npc(NewTalkFamilyDisplayNpc n,G.NpcIdentity id){if(id!=new G.NpcIdentity(n.EntityId,n.SpawnId,n.PrototypeId,n.MapId,n.SourceSha256))throw new InvalidDataException("guide1206_npc_binding");return new(id,n.Name,n.X,n.Y,n.Z);}
  definition=new(q,Npc(d.Publisher,q.Publishers.Single()),Npc(d.Verifier,q.Verifiers.Single()),d.BeforePages.Select(x=>new NewTalkFamilySourcePage(x.QuestId,x.ConditionIndex,x.GroupId,x.DialogueId,x.Text,x.TextSha256)).ToImmutableArray());
  Deployment=full;Identity=input.Identity;NpcSource=input.FourTaskPresentation.NpcSource;
 }
 internal NewGuide1206Definition Get(uint id)=>id==1206?definition:throw new InvalidDataException("guide1206_only");
 internal NewTalkFamilyNpc RequireSourceNpc(uint id,G.NpcIdentity n){var d=Get(id);return n==d.Publisher.Identity?d.Publisher:n==d.Verifier.Identity?d.Verifier:throw new InvalidDataException("guide1206_foreign_npc");}
 internal static void RequireExtension(G.Deployment original,G.Deployment full)
 {
  if(!original.QuestIds.SequenceEqual(new uint[]{1204,1205,1207,1208})||!full.QuestIds.SequenceEqual(new uint[]{1204,1205,1206,1207,1208})||full.Get(1206).Primitive!="Guide")throw new InvalidDataException("guide1206_exact_extension");
  foreach(uint id in original.QuestIds)if(G.Policy.Hash(original.Get(id))!=G.Policy.Hash(full.Get(id)))throw new InvalidDataException("guide1206_existing_quest_changed");
 }
}
