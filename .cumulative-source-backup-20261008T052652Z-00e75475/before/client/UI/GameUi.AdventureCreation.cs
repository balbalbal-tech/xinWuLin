using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public bool AdventureUiEnabled { get; set; }
    public event Action<string, uint, string>? AdventureCreateRequested;
    public event Action? AdventureCreationCancelled;
    private AdventureCreationCatalog? _adventureCreationCatalog;
    private bool _adventureCreationBusy, _adventureCreatorOpen, _adventureCreationDismissed;
    public void BeginAdventureAccount() => _adventureCreationDismissed = false;
    private Button? _adventureCreateButton;
    public void SetAdventureCreationCatalog(AdventureCreationCatalog catalog)
    {
        _adventureCreationCatalog = catalog; _adventureCreationBusy = false;
        if (Page != "characters") return;
        if (WantedEnvelopeProbeOnly) return;
        if (_sourceActiveCharacters.Count == 0 && !_adventureCreationDismissed && catalog.Enabled && catalog.CanCreate) OpenAdventureCharacterCreator();
        else if (!_adventureCreatorOpen) { BuildSourceCharacterSelector(); ApplyAdventureCharacterRestrictions(); }
        SetAdventureCreationBusy(false);
    }
    public void SetAdventureCreationBusy(bool busy)
    {
        _adventureCreationBusy = busy;
        if (_adventureCreateButton is not null && GodotObject.IsInstanceValid(_adventureCreateButton))
            _adventureCreateButton.Disabled = busy || _adventureCreationCatalog?.CanCreate != true;
    }
    public void ResetAdventureCreation()
    { _adventureCreationCatalog = null; _adventureCreationBusy = false; _adventureCreatorOpen = false; _adventureCreateButton = null; }
    public void SelectAdventureCreatedCharacter(uint id)
    {
        _sourceSelectedCharacter = id;
        if (!WantedEnvelopeProbeOnly) { BuildSourceCharacterSelector(); ApplyAdventureCharacterRestrictions(); }
    }
    private void ApplyAdventureCharacterRestrictions()
    {
        if (_sourceCharacterView is not { } p || WantedEnvelopeProbeOnly) return;
        p.SetVisible("RenameBtn", false); p.SetVisible("DelBtn", false); p.SetVisible("$RecoverRole", false);
        if (p.Component<Button>("$AddNewRole") is { } create)
        { create.Disabled = _adventureCreationBusy || _adventureCreationCatalog?.CanCreate != true; create.TooltipText = _adventureCreationCatalog?.CanCreate == true ? "创建新侠客" : "正在确认服务器创建资格"; }
        if (_sourceActiveCharacters.Count == 0)
        { p.SetText("$RoleName", "暂无角色"); p.SetText("$RoleCareer", ""); p.SetText("$RoleLevel", "—"); p.SetText("$RoleMap", "—"); }
    }
    private void OpenAdventureCharacterCreator()
    {
        if (_adventureCreationCatalog is not { Enabled: true, CanCreate: true } catalog || _adventureCreationBusy) return;
        var choice = catalog.Choices.Single(c => c.AppearanceId == 1011 && c.Gender == "male");
        var p = OpenSourceCharacterPage("LegacyRoleCreatorForm"); _adventureCreatorOpen = true;
        _sourceCreateAppearance = choice.AppearanceId; _sourceCreateGender = choice.Gender;
        _sourceCreateName = p.Component<LineEdit>("$inputLbl")!; _sourceCreateName.Name = "CharacterName";
        _sourceCreateName.PlaceholderText = "侠客姓名（2–16字）"; _sourceCreateName.MaxLength = 16;
        SourceCaption(p, "$createBtn", "创建角色"); SourceCaption(p, "$returnBtn", "返回");
        p.Bind("$returnBtn", () => { _adventureCreationDismissed = true; _adventureCreatorOpen = false; BuildSourceCharacterSelector(); ApplyAdventureCharacterRestrictions(); AdventureCreationCancelled?.Invoke(); }, "CharacterCreateBack");
        foreach (string name in new[] { "$randNameBtn", "bzMan", "big_Man", "bzWoman", "small_Woman" })
            if (p.Component<Button>(name) is { } button) { button.Disabled = true; button.TooltipText = name == "bzMan" ? "当前可用外观" : "此选项尚未开放"; }
        foreach (string name in new[] { "$itemGrid?", "$LiuPaiGrid?" })
            if (p.Object(name) is { } grid)
                foreach (var button in SourcePrefabView.Descendants(grid).OfType<Button>()) { button.Disabled = true; button.TooltipText = "尚未加入门派"; }
        ArrangeAdventureCreator(p);
        bool previewReady = ShowCharacterPreview(p, choice.AppearanceId, choice.Gender, true);
        p.SetText("$miaosu", "未入门派\n男体型\n\n角色创建后从泉州出发。\n门派须在江湖中拜师加入。\n\n当前仅开放这一外观。" + (previewReady ? "\n可点击模型或箭头旋转。" : "\n原角色资源加载失败。"));
        _adventureCreateButton = p.Bind("$createBtn", () =>
        {
            if (_adventureCreationBusy || _sourceCreateName is null) return;
            string name = _sourceCreateName.Text.Trim();
            if (name.Length < 2) { SetStatus("侠客姓名至少2字", true); return; }
            AdventureCreateRequested?.Invoke(name, choice.AppearanceId, choice.Gender);
        }, "CreateCharacterButton");
        SetAdventureCreationBusy(_adventureCreationBusy); _sourceCreateName.GrabFocus();
    }
}
