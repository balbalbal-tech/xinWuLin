using Godot;
namespace Jianxia2.Client.UI;

/// <summary>Adapter for pinned FormUtils.CollectGameObjects/MemberName.
/// Reuses SourcePrefabView's graph; never descends through a '?' subform root.</summary>
public sealed class SourceFormScope
{
    private readonly Dictionary<string, Control> _members = new(StringComparer.Ordinal);
    public Control Root { get; }
    public IReadOnlyDictionary<string, Control> Members => _members;
    public SourceFormScope(Control root)
    {
        Root = root;
        void Collect(Control parent)
        {
            foreach (var child in parent.GetChildren().OfType<Control>().Where(c => c.HasMeta("unity_name")))
            {
                string name = child.GetMeta("unity_name").AsString();
                if (name.StartsWith('$'))
                {
                    int alias = name.IndexOf('@');
                    string member = "m_" + (alias >= 0 ? name[1..alias] : name.EndsWith('?') ? name[1..^1] : name[1..]);
                    if (!_members.TryAdd(member, child)) throw new InvalidDataException("source_form_duplicate_member:" + member);
                }
                if (!name.EndsWith('?')) Collect(child);
            }
        }
        Collect(root);
    }
    public Control Require(string member, string? expectedFileId = null)
    {
        if (!_members.TryGetValue(member, out var node) || expectedFileId is not null &&
            node.GetMeta("unity_file_id").AsString() != expectedFileId)
            throw new InvalidDataException("source_form_binding_mismatch:" + member);
        return node;
    }
    public T Component<T>(string member, string? expectedFileId = null) where T : Control =>
        Require(member, expectedFileId).GetChildren().OfType<T>().SingleOrDefault() ??
        throw new InvalidDataException("source_form_component_missing:" + member + ":" + typeof(T).Name);
    public Button Bind(string member, Action callback, string qaName)
    {
        var button = Component<Button>(member); button.Name = qaName;
        button.MouseFilter = Control.MouseFilterEnum.Stop; button.Pressed += callback; button.Disabled = false;
        return button;
    }
    public void Text(string member, string text) => SourcePrefabView.SetSourceText(Component<Label>(member), text);
}
