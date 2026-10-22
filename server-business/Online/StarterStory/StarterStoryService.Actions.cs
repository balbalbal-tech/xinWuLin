using System.Globalization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost.StarterStory;
internal sealed partial class StarterStoryService
{
    // Complete rule lists are compiled at load; only private Execute proposals
    // are mutated here. Existing durable commit/publish remains all-or-nothing.
    private void ApplySourceActions(StoredAdventurePlayer player, LearningActor actor, IReadOnlyList<StarterStoryAction> actions, List<StarterStoryEffect> effects, StarterStoryMobileV2Catalog? mobileRules=null)
    {
        foreach (var action in actions)
        {
            long prior;
            switch (action.Kind)
            {
                case StarterStoryActionKind.Experience:
                    if(mobileRules?.ExperienceRulesVersion==StarterStoryMobileExperiencePolicy.PositiveInteger)
                    {
                        prior=player.Experience;player.Experience=mobileRules.AwardExperience(prior,action.Amount);
                        effects.Add(new("experience",action.SourceId,prior,player.Experience,StarterStoryMobileExperiencePolicy.Policy));break;
                    }
                    prior = player.Experience; player.Experience = awardExperience(prior, action.Amount);
                    if (player.Experience < prior || player.Experience > Math.Min(StarterStoryPolicy.ExperienceCap, checked(prior + action.Amount))) throw new InvalidDataException("starter_experience_adapter_domain");
                    effects.Add(new("experience", action.SourceId, prior, player.Experience, StarterStoryPolicy.ExperiencePolicy)); break;
                case StarterStoryActionKind.Cash:
                    prior = actor.Economy!.Cash!.Value; actor.Economy.Cash = mobileRules is null?checked(prior + action.Amount):mobileRules.AwardCash(prior,action.Amount);
                    effects.Add(new("cash", action.SourceId, prior, actor.Economy.Cash.Value)); break;
                case StarterStoryActionKind.AddTaskVariable: case StarterStoryActionKind.SetTaskVariable:
                    prior = player.Tasks[action.Key];
                    player.Tasks[action.Key] = action.Kind == StarterStoryActionKind.AddTaskVariable ? checked(prior + action.Amount) : action.Amount;
                    effects.Add(new(action.Kind == StarterStoryActionKind.AddTaskVariable ? "task-variable-add" : "task-variable-set", action.SourceId, prior, player.Tasks[action.Key], action.Key.ToString(CultureInfo.InvariantCulture))); break;
                case StarterStoryActionKind.Statistic: effects.Add(new("statistic", action.SourceId, 0, action.Amount, action.Text)); break;
                case StarterStoryActionKind.SourceItem:
                    if(mobileRules is not null)throw new InvalidDataException("mobile_task_source_item_adapter_required");
                    GrantWeapon(player, action, effects); break;
                default: throw new InvalidDataException("starter_action_kind_unsupported");
            }
        }
    }
}
