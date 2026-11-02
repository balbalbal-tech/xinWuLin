using System.Collections.Immutable;
using Jianxia2.Shared.ConfiguredWorld;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Historical type name retained; this new fresh binding owns exactly two reviewed guides.
internal sealed record NewGuide1206Definition(G.QuestDefinition Quest,NewTalkFamilyNpc Publisher,NewTalkFamilyNpc Verifier,ImmutableArray<NewTalkFamilySourcePage> Pages);
internal sealed class NewGuide1206Binding
{
 internal G.Deployment Deployment{get;}
 internal string Identity{get;}
 internal NewConfiguredNpcSourceCatalog NpcSource{get;}
 private readonly ImmutableDictionary<uint,NewGuide1206Definition> definitions;
 internal IEnumerable<uint> QuestIds=>definitions.Keys.Order();
 internal bool Contains(uint id)=>definitions.ContainsKey(id);
 internal NewGuide1206Binding(NewGuide1206BindingInput input,G.Deployment full)
 {
  if(full.Sha256!=input.DeploymentIdentity||!full.QuestIds.SequenceEqual(new uint[]{1204,1205,1206,1207,1208,1209})||!input.GuideDefinitions.Select(x=>x.QuestId).Order().SequenceEqual(new uint[]{1206,1209}))throw new InvalidDataException("reviewed_guides_owned_deployment");
  var values=ImmutableDictionary.CreateBuilder<uint,NewGuide1206Definition>();
  foreach(var d in input.GuideDefinitions)
  {
   var q=full.Get(d.QuestId);
   if(q.Primitive!="Guide"||q.SourceSha256!=d.SourceSha256||q.Experience!=650||q.Guide!=new G.GuideSourceTarget(d.Target.LandmarkId,d.Target.MapId,d.Target.MapType,d.Target.SourceIdentity,d.Target.X,d.Target.Y,d.Target.Z)||d.BeforePages.Length!=7||d.BeforePages.Any(x=>x.QuestId!=d.QuestId))throw new InvalidDataException("reviewed_guide_source_binding");
   NewTalkFamilyNpc Npc(NewTalkFamilyDisplayNpc n,G.NpcIdentity id){if(id!=new G.NpcIdentity(n.EntityId,n.SpawnId,n.PrototypeId,n.MapId,n.SourceSha256))throw new InvalidDataException("reviewed_guide_npc_binding");return new(id,n.Name,n.X,n.Y,n.Z);}
   values.Add(d.QuestId,new(q,Npc(d.Publisher,q.Publishers.Single()),Npc(d.Verifier,q.Verifiers.Single()),d.BeforePages.Select(x=>new NewTalkFamilySourcePage(x.QuestId,x.ConditionIndex,x.GroupId,x.DialogueId,x.Text,x.TextSha256)).ToImmutableArray()));
  }
  definitions=values.ToImmutable();Deployment=full;Identity=input.Identity;NpcSource=input.FourTaskPresentation.NpcSource;
 }
 internal NewGuide1206Definition Get(uint id)=>definitions.TryGetValue(id,out var value)?value:throw new InvalidDataException("reviewed_guide_not_bound");
 internal NewTalkFamilyNpc RequireSourceNpc(uint id,G.NpcIdentity n){var d=Get(id);return n==d.Publisher.Identity?d.Publisher:n==d.Verifier.Identity?d.Verifier:throw new InvalidDataException("reviewed_guide_foreign_npc");}
 internal static void RequireExtension(G.Deployment original,G.Deployment full)
 {
  if(!original.QuestIds.SequenceEqual(new uint[]{1204,1205,1207,1208})||!full.QuestIds.SequenceEqual(new uint[]{1204,1205,1206,1207,1208,1209})||full.Get(1206).Primitive!="Guide"||full.Get(1209).Primitive!="Guide")throw new InvalidDataException("reviewed_guides_exact_extension");
  foreach(uint id in original.QuestIds)if(G.Policy.Hash(original.Get(id))!=G.Policy.Hash(full.Get(id)))throw new InvalidDataException("reviewed_guides_existing_quest_changed");
 }
}
