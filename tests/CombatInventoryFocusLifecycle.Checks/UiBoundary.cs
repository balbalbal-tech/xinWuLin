using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
// Neither collaborator can load source JSON, textures or native objects.
public sealed class SourcePrefabView:Control
{
    public static SourcePrefabView Create()=>throw new InvalidOperationException("forbidden_original_constructor");
    public object GetImage()=>throw new InvalidOperationException("forbidden_GetImage");
}
internal sealed class CombatTestItemSelectionView:Control { }
public partial class GameUi:Control
{
    public string Page="adventure";
    private string _section="combat-test-items";
    private Control? _modal;
    private SourcePrefabView? _sourcePanel,_sourceItemTip;
    public bool ModalOpen=true,TextFocused;
    internal int RoleResetCalls,ModalCloseCalls;
    private void ResetCombatTestRoleModel(){RoleResetCalls++;GetViewport().Calls.Add("reset-role");}
    // Modal teardown itself is deliberately not substituted with assertions about native release.
    private void CloseModal(){ModalCloseCalls++;ModalOpen=false;GetViewport().Calls.Add("close-modal");}
    private void RenderCombatTestItems()=>throw new InvalidOperationException("forbidden_Render_or_original_constructor");
    private object GetImage()=>throw new InvalidOperationException("forbidden_GetImage");
    internal int ActionSubscriptions=>CombatTestItemActionRequested?.GetInvocationList().Length??0;
}
