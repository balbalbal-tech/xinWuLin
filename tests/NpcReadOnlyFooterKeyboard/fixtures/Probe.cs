// Test-only observation seam: no model mutation, no substituted production control methods.
using Godot;
namespace Jianxia2.Client.UI;
public partial class NewConfiguredNpcReadView
{
 public Button FixtureButton(string name)=>SourcePrefabView.Descendants(this).OfType<Button>().Single(b=>GodotObject.IsInstanceValid(b)&&b.Name==name);
 public Button[] FixtureReadOnlyButtons()=>ReadOnlyKeyboardTestButtons().ToArray();
 public SourceScrollRegion FixtureOptions()=>_optionsScroll??throw new InvalidOperationException("no options scroll");
 public SourceScrollRegion FixtureText()=>_textScroll??throw new InvalidOperationException("no text scroll");
 public void FixtureRebuild(bool hadFocus)=>UpdateKeyboardChoices(hadFocus);
 public bool FixtureRefresh()=>RefreshTestEntryAvailability();
 public long FixtureGeneration=>_model.Generation;
 public bool FixturePending=>_model.Pending;
}
