using System.Collections.Immutable;
using G=XinWuLin.GuideSixQuest;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31SourceMonsters;
namespace XinWuLin.GuideSixManualLevel.Persistence;

public sealed partial class FreshCombatQuestStore
{
 // Explicit NEW test genesis only, never a career change/import/selection on an
 // existing character. Existing schema5 and GenericProfile keep Career1.
 public const string GenericTalk1204Career2TestProfile="NEW-talk1204-career2-root-fresh-test-v1";
 public static FreshCombatQuestStore CreateGenericTalk1204Career2Test(string directory,PinnedPolicy policy,QuestWorldPosition position,All31Registry registry,G.Deployment deployment,TimeProvider? clock=null)
 {RequireCareer2Talk1204Deployment(deployment);return CreateInternal(directory,policy,position,registry,clock,false,null,deployment,true);}
 public static FreshCombatQuestStore OpenGenericTalk1204Career2Test(string directory,PinnedPolicy policy,All31Registry registry,G.Deployment deployment,IQuestStoreFaultInjector? faults=null,TimeProvider? clock=null)
 {RequireCareer2Talk1204Deployment(deployment);return OpenInternal(directory,policy,registry,faults,clock,false,null,deployment,true);}
 private static QuestState CreateCareer2TestSeed(PinnedPolicy policy)=>QuestModel.CreateIsolatedFixture(policy,
  new("新侠客",1,2,0,0,ImmutableSortedDictionary.Create<string,int>(StringComparer.Ordinal)));
 private static void RequireCareer2Talk1204Deployment(G.Deployment d)
 {
  ArgumentNullException.ThrowIfNull(d);RequireGenericRootDeployment(d);
  if(d.QuestIds.Length!=1||d.QuestIds[0]!=1204)throw new InvalidDataException("career2_test_single1204_only");
  var q=d.Get(1204);
  if(q.Primitive!="Talk"||q.TargetCount!=1||q.Experience!=70||q.MinLevel!=1||q.MaxLevel!=0||q.CareerMask!=4||q.Sect!=0||q.Gender!=0||q.Camp!=0||!q.Prerequisites.IsEmpty||!q.KillTargets.IsEmpty||q.Publishers.Length!=1||q.Verifiers.Length!=1||q.TalkTargets.Length!=1||!q.TalkTargets.SequenceEqual(q.Verifiers))throw new InvalidDataException("career2_test1204_reviewed_shape");
  static bool Is(G.NpcIdentity n,long entity,uint spawn,uint prototype)=>n.EntityId==entity&&n.SpawnId==spawn&&n.PrototypeId==prototype&&n.MapId==1;
  if(!Is(q.Publishers[0],100013154,13154,1001)||!Is(q.Verifiers[0],100013421,13421,1003))throw new InvalidDataException("career2_test1204_source_npcs");
 }
}
