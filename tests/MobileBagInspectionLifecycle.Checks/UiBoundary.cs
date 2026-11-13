using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.Networking.MobileBootstrap
{
    // Controlled input, not the real protocol/admission state machine.
    public sealed class MobileEquipmentState
    {
        public bool Active { get; set; } = true;
        public bool Busy { get; set; }
        public long Revision { get; set; } = 8;
    }
}
namespace Jianxia2.Client.UI
{
    public static class Ui { public static Theme MakeTheme() => new(); }
    public class SourceScrollRegion : Control
    {
        public int RefreshCalls { get; private set; }
        public List<float> Offsets { get; } = new();
        public void RefreshBounds() => RefreshCalls++;
        public void SetOffset(float offset) => Offsets.Add(offset);
    }
    // This is the entire explicitly fake prefab boundary. No JSON, images,
    // fonts, file access, actual Godot/SourcePrefab or source resource loader.
    public class SourcePrefabView : Control
    {
        public static readonly List<SourcePrefabView> Created = new();
        private readonly Dictionary<string, Control> objects = new(StringComparer.Ordinal);
        private readonly Dictionary<string, Label> labels = new(StringComparer.Ordinal);
        public int CloneCalls { get; private set; }
        public int SourceTextCalls { get; private set; }
        public Control? DescriptionAnchor { get; private set; }
        public Label? Description { get; private set; }
        public SourceScrollRegion? Scroll { get; private set; }
        public static SourcePrefabView Bag(Control parent)
        {
            var p = new SourcePrefabView(); parent.AddChild(p);
            var entry = new Button { Name = "$FightingBtn", Size = new(76,30) }; p.AddChild(entry); p.objects.Add("$FightingBtn",entry);
            var label = new Label { Name = "$FightingBtn" }; entry.AddChild(label); p.labels.Add("$FightingBtn",label);
            return p;
        }
        public static SourcePrefabView Create(Control parent, string resource, bool exclusiveTextureLifetime = false)
        {
            if (resource != "LegacyItemTips" || !exclusiveTextureLifetime) throw new InvalidOperationException("unexpected_fake_resource");
            var p = new SourcePrefabView(); parent.AddChild(p); Created.Add(p);
            var close = new Button { Name = "$closeBg" }; p.AddChild(close); p.objects.Add("$closeBg",close);
            var grid = new Control { Name = "$btnGrid?" }; p.AddChild(grid); p.objects.Add("$btnGrid?",grid);
            var template = new Control { Name = "template" }; grid.AddChild(template);
            template.AddChild(new Button { Name = "template_button" }); template.AddChild(new Label { Name = "$name" });
            var anchor = new Control { Name = "description_anchor" }; p.AddChild(anchor); p.DescriptionAnchor=anchor;
            var description = new Label { Name = "$itemDes", Position = new(7,9), Size = new(360,100) };
            anchor.AddChild(description); p.Description=description; p.labels.Add("$itemDes",description);
            return p;
        }
        public void ShowRoot() => Show();
        public void SetLegacyLayerOffset(int offset) { }
        public IEnumerable<(string,Button)> Buttons() => Walk(this).OfType<Button>().Select(b => (b.Name,b));
        public Button? Bind(string name, Action action, string binding)
        { if (Object(name) is not Button b) return null; b.Pressed += action; return b; }
        public Control? Object(string name) => objects.GetValueOrDefault(name);
        public void SetVisible(string name, bool visible) { if (Object(name) is { } c) c.Visible=visible; }
        public void SetText(string name, string text) { if (labels.TryGetValue(name,out var label)) label.Text=text; }
        public T? Component<T>(string name) where T:Control
        {
            if (labels.TryGetValue(name,out var label))
            {
                // Reparented description deliberately stops resolving through
                // original direct-child lookup; production must keep its ref.
                if (name=="$itemDes" && !ReferenceEquals(label.GetParent(),DescriptionAnchor)) return null;
                return label as T;
            }
            return Object(name) as T;
        }
        public Control? GridTemplate(Control grid) => grid.GetChildren().OfType<Control>().FirstOrDefault(c=>c.Name=="template");
        public Control CloneSubtree(Control template, Control parent)
        {
            if (template.Name!="template") throw new InvalidOperationException("unexpected_template");
            CloneCalls++;
            var row = new Control { Name="refresh_row", Visible=true }; parent.AddChild(row);
            row.AddChild(new Button { Name="refresh_button" }); row.AddChild(new Label { Name="$name" }); return row;
        }
        public SourceScrollRegion MakeScroll(Control parent, Rect2 rect, Control content, string name)
        { var s=new SourceScrollRegion {Name=name,Position=rect.Position,Size=rect.Size};parent.AddChild(s);Scroll=s;return s; }
        public static void SetSourceText(Label label,string text)
        {
            label.Text=text;
            for(Node? p=label;p is not null;p=p.GetParent()) if(p is SourcePrefabView tip) {tip.SourceTextCalls++;break;}
        }
        public static IEnumerable<Control> Descendants(Control root) => Walk(root).Skip(1).OfType<Control>();
        internal static IEnumerable<Node> Walk(Node root)
        {yield return root;foreach(var child in root.GetChildren())foreach(var item in Walk(child))yield return item;}
    }
    public partial class GameUi : Control
    {
        private string Page="adventure", _section="mobile-equipment";
        private readonly Control _modal=new();
        private SourcePrefabView? _sourceItemTip, _sourcePanel, _mobileEquipmentPanel;
        private MobileEquipmentState? _mobileEquipment;
        private long _mobileEquipmentEpoch;
        private bool TextFocused=false;
        private bool ModalOpen => _modal.Visible;
    public bool MobileEquipmentOpen=>Page=="adventure"&&_section=="mobile-equipment"&&ModalOpen&&_mobileEquipmentPanel is {} p&&GodotObject.IsInstanceValid(p)&&ReferenceEquals(p,_sourcePanel);
        private static void TextIn(Control row,string name,string text)
        {foreach(var l in SourcePrefabView.Walk(row).OfType<Label>().Where(x=>x.Name==name))l.Text=text;}
    private static IEnumerable<Control> Tree(Control root)=>new[]{root}.Concat(SourcePrefabView.Descendants(root));
    private static Button? FirstButton(Control root){var button=root.GetChildren().OfType<Button>().FirstOrDefault()??Tree(root).OfType<Button>().FirstOrDefault();if(button!=null)button.MouseFilter=MouseFilterEnum.Stop;return button;}
        private void CloseMobileMedicineTip() { MedicineCloseCalls++; }
        private int MedicineCloseCalls, QueryCalls;
        private bool AcceptRequests=true;
        private MobileEquipmentState? LastRequestedState;
        private Viewport TestViewport = null!;
        private Button Entry => (Button)(_mobileEquipmentPanel!.Object("$FightingBtn")!);
        private SourcePrefabView Tip => _mobileBagInspectionTip ?? throw new InvalidOperationException("tip_absent");
        private Button RefreshButton => _mobileBagInspectionRefresh ?? throw new InvalidOperationException("refresh_absent");
        private static GameUi Fixture(bool enabled=true)
        {
            var ui=new GameUi();var v=new Viewport();v.AddChild(ui);ui.AddChild(ui._modal);ui.TestViewport=v;
            ui._mobileEquipment=new MobileEquipmentState();ui._mobileEquipmentEpoch=41;
            ui._mobileEquipmentPanel=ui._sourcePanel=SourcePrefabView.Bag(ui._modal);
            ui._mobileBagInspectionEnabled=enabled;
            ui.MobileBagInspectionRequested+=state=>{ui.QueryCalls++;ui.LastRequestedState=state;return ui.AcceptRequests;};
            ui.BindMobileBagInspection(ui._mobileEquipmentPanel,ui._mobileEquipment,ui._mobileEquipmentEpoch);
            return ui;
        }
    }
}
