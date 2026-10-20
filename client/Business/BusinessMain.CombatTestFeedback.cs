using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private static string ExplainCombatTestRejection(string code, CombatTestState? state)
    {
        string? feedback = code == "combat_test_resource_insufficient" && state is not null
            ? CombatTestCastFeedback.InsufficientResources(state.Mana, state.CombatManaCost, state.Stamina, state.CombatStaminaCost)
            : CombatTestCastFeedback.Explain(code);
        // Retain the original server code for reports without exposing only an opaque code.
        return feedback is null ? CombatTestTrainingPresentation.Explain(code, state) : feedback + "（" + code + "）";
    }
}
