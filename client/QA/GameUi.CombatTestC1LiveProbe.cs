using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    // Read-only witness that the visible retained menu has the admitted snapshot.
    internal CombatTestState? C1LiveNpcSnapshot=>_combatTestNpcState;
}
