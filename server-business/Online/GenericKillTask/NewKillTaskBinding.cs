using System.Collections.Immutable;
using Jianxia2.Shared.ConfiguredWorld;
using G = XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

internal sealed record NewKillTaskNpc(G.NpcIdentity Identity, string Name, double X, double Y, double Z);
internal sealed record NewKillTaskDefinition(G.QuestDefinition Quest, NewKillTaskNpc Publisher, NewKillTaskNpc Verifier, uint TargetPrototypeId);
// Owned server-only inputs. The future Host adapter must independently bind the
// actual source-NPC catalog and decoded quest source. This constructor is NOT a
// wire decoder or proof that an arbitrary deployment came from original GS.
internal sealed class NewKillTaskBinding
{
 internal G.Deployment Deployment { get; }
 internal string Identity { get; private set; }
 private readonly ImmutableDictionary<uint, NewKillTaskDefinition> definitions;
 internal NewKillTaskBinding(G.Deployment deployment, IReadOnlyDictionary<G.NpcIdentity, NewKillTaskNpc> actualSourceNpcs)
 {
  Deployment = deployment ?? throw new ArgumentNullException(nameof(deployment));
  var result = ImmutableDictionary.CreateBuilder<uint, NewKillTaskDefinition>();
  foreach (uint id in deployment.QuestIds)
  {
   var q = deployment.Get(id); if (q.Primitive != "Kill") continue;
   if (q.TargetCount is < 1 or > 10000 || q.Publishers.Length != 1 || q.Verifiers.Length != 1 || !q.TalkTargets.IsEmpty ||
       q.KillTargets.IsDefaultOrEmpty || q.KillTargets.Select(x => x.PrototypeId).Distinct().Count() != 1 ||
       q.Publishers[0].MapId != q.Verifiers[0].MapId) throw new InvalidDataException("kill_binding_single_condition");
   NewKillTaskNpc Npc(G.NpcIdentity identity)
   {
    if (!actualSourceNpcs.TryGetValue(identity, out var n) || n.Identity != identity || string.IsNullOrWhiteSpace(n.Name) ||
        !double.IsFinite(n.X) || !double.IsFinite(n.Y) || !double.IsFinite(n.Z) || !NewConfiguredKillTask.Hex(identity.SourceSha256, 64))
     throw new InvalidDataException("kill_binding_actual_source_npc");
    return n;
   }
   result.Add(id, new(q, Npc(q.Publishers[0]), Npc(q.Verifiers[0]), q.KillTargets[0].PrototypeId));
  }
  if (result.Count is < 1 or > 16) throw new InvalidDataException("kill_binding_budget");
  definitions = result.ToImmutable();
  Identity = G.Policy.Hash(new { Mode = NewConfiguredKillTask.Mode, Deployment = deployment.Sha256, Definitions = definitions.Values.OrderBy(x => x.Quest.Id).ToArray() });
 }
 internal static NewKillTaskBinding CompileComposite(NewKillTaskBindingInput input,G.Deployment fullDeployment)
 {
  if(fullDeployment.Sha256!=input.DeploymentIdentity||!fullDeployment.QuestIds.SequenceEqual(new uint[]{1204,1205,1207,1208}))throw new InvalidDataException("kill_binding_full_deployment_identity");
  var npcs=new Dictionary<G.NpcIdentity,NewKillTaskNpc>();
  foreach(var d in input.KillDefinitions)foreach(var n in new[]{d.Publisher,d.Verifier}){var id=new G.NpcIdentity(n.EntityId,n.SpawnId,n.PrototypeId,n.MapId,n.SourceSha256);npcs[id]=new(id,n.Name,n.X,n.Y,n.Z);}
  var result=new NewKillTaskBinding(fullDeployment,npcs);
  foreach(var d in input.KillDefinitions){var q=result.Get(d.QuestId);if(q.Quest.SourceSha256!=d.SourceSha256||q.TargetPrototypeId!=d.TargetPrototypeId||q.Quest.TargetCount!=d.RequiredCount||q.Quest.Experience!=d.SourceExperience)throw new InvalidDataException("kill_binding_composite_source_semantics");}
  if(!result.definitions.Keys.Order().SequenceEqual(input.KillDefinitions.Select(d=>d.QuestId)))throw new InvalidDataException("kill_binding_composite_closure");
  result.Identity=input.Identity;return result;
 }
 internal NewKillTaskBinding WithGuide1206(G.Deployment full)
 {NewGuide1206Binding.RequireExtension(Deployment,full);var result=new NewKillTaskBinding(full,definitions.Values.SelectMany(x=>new[]{x.Publisher,x.Verifier}).Distinct().ToDictionary(x=>x.Identity));result.Identity=Identity;return result;}
 internal NewKillTaskDefinition Get(uint id) => definitions.TryGetValue(id, out var d) ? d : throw new InvalidDataException("kill_binding_quest_not_configured");
 internal NewKillTaskNpc RequireSourceNpc(uint id, G.NpcIdentity identity)
 { var d = Get(id); return identity == d.Publisher.Identity ? d.Publisher : identity == d.Verifier.Identity ? d.Verifier : throw new InvalidDataException("kill_binding_foreign_npc"); }
}
