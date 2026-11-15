using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action? OrdinaryRestCreationRetryRequested;
    private VBoxContainer? _restCreationBox;
    private CheckButton? _restCreationChoice;
    private Button? _restCreationRetry;
    private Label? _restCreationNotice;
    private bool _restCreationBlocked;
    public bool OrdinaryRestCreationSelected=>_adventureCreatorOpen&&_restCreationChoice?.ButtonPressed==true&&OrdinaryRestDefinitions.Known(_adventureCreationCatalog?.RestOffer);
    public void SetOrdinaryRestCreationState(bool blocked,bool retry,string notice)
    {
        _restCreationBlocked=blocked;
        if(_restCreationBox is null){
            _restCreationBox=new VBoxContainer{Position=new Vector2(16,96),CustomMinimumSize=new Vector2(360,0),ZIndex=100};AddChild(_restCreationBox);
            _restCreationChoice=new CheckButton{Text="NEW：新角色启用休息恢复（仅此新存档）",ButtonPressed=false};
            _restCreationNotice=new Label{AutowrapMode=TextServer.AutowrapMode.WordSmart,CustomMinimumSize=new Vector2(360,0)};
            _restCreationRetry=new Button{Text="核对上次创建（同一请求）"};
            _restCreationRetry.Pressed+=()=>{if(Page=="characters"&&!_restCreationRetry.Disabled)OrdinaryRestCreationRetryRequested?.Invoke();};
            _restCreationBox.AddChild(_restCreationChoice);_restCreationBox.AddChild(_restCreationNotice);_restCreationBox.AddChild(_restCreationRetry);
        }
        _restCreationBox.Visible=Page=="characters"&&AdventureUiEnabled&&!WantedEnvelopeProbeOnly;
        _restCreationChoice!.Visible=_adventureCreatorOpen&&OrdinaryRestDefinitions.Known(_adventureCreationCatalog?.RestOffer);
        _restCreationChoice.Disabled=blocked||_adventureCreationBusy;
        _restCreationRetry!.Visible=blocked;_restCreationRetry.Disabled=!retry;
        _restCreationNotice!.Text=notice;
        if(_adventureCreateButton is not null&&GodotObject.IsInstanceValid(_adventureCreateButton))
            _adventureCreateButton.Disabled=blocked||_adventureCreationBusy||_adventureCreationCatalog?.CanCreate!=true;
    }
    public bool AdventureUiEnabled { get; set; }
    public bool MobileFemaleProfileUiEnabled { get; set; }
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
            _adventureCreateButton.Disabled = _restCreationBlocked || busy || _adventureCreationCatalog?.CanCreate != true;
        if (_adventureCreatorOpen && _sourceCharacterView is { } page)
            foreach (var entry in new[] { ("bzMan",1011u,"male"), ("bzWoman",10212u,"female") })
                if (page.Component<Button>(entry.Item1) is { } button)
                    button.Disabled = busy || _adventureCreationCatalog?.Choices.Any(c => c.AppearanceId == entry.Item2 && c.Gender == entry.Item3) != true;
    }
    public void ResetAdventureCreation()
    { ResetQuest293CreationChoice(); ResetHeadgearFocusCreationChoice(); if(_restCreationChoice is not null)_restCreationChoice.ButtonPressed=false; ClearCharacterPreview(); _adventureCreationCatalog = null; _adventureCreationBusy = false; _adventureCreatorOpen = false; _adventureCreateButton = null; }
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
        ResetQuest293CreationChoice(); ResetHeadgearFocusCreationChoice();
        if (_adventureCreationCatalog is not { Enabled: true, CanCreate: true } catalog || _adventureCreationBusy) return;
        if(_restCreationChoice is not null)_restCreationChoice.ButtonPressed=false;
        var choice = Jianxia2.Client.Networking.MobileBootstrap.MobileCreationProfile.InitialChoice(catalog);
        if (choice is null) return;
        var p = OpenSourceCharacterPage("LegacyRoleCreatorForm"); _adventureCreatorOpen = true;
        _sourceCreateAppearance = choice.AppearanceId; _sourceCreateGender = choice.Gender;
        _sourceCreateName = p.Component<LineEdit>("$inputLbl")!; _sourceCreateName.Name = "CharacterName";
        _sourceCreateName.PlaceholderText = "侠客姓名（2–16字）"; _sourceCreateName.MaxLength = 16;
        SourceCaption(p, "$createBtn", "创建角色"); SourceCaption(p, "$returnBtn", "返回");
        p.Bind("$returnBtn", () => { if (_sourceCharacterView != p || !_adventureCreatorOpen) return; _adventureCreationDismissed = true; _adventureCreatorOpen = false; BuildSourceCharacterSelector(); ApplyAdventureCharacterRestrictions(); AdventureCreationCancelled?.Invoke(); }, "CharacterCreateBack");
        foreach (string name in new[] { "$randNameBtn", "bzMan", "big_Man", "bzWoman", "small_Woman" })
            if (p.Component<Button>(name) is { } button) { button.Disabled = true; button.TooltipText = name == "bzMan" ? "当前可用外观" : "此选项尚未开放"; }
        foreach (string name in new[] { "$itemGrid?", "$LiuPaiGrid?" })
            if (p.Object(name) is { } grid)
                foreach (var button in SourcePrefabView.Descendants(grid).OfType<Button>()) { button.Disabled = true; button.TooltipText = "尚未加入门派"; }
        foreach (var entry in new[] { ("bzMan",1011u,"male"), ("bzWoman",10212u,"female") })
        {
            var selected = entry;
            var button = p.Bind(entry.Item1, () =>
            {
                if (_sourceCharacterView != p || !_adventureCreatorOpen || _adventureCreationBusy ||
                    _adventureCreationCatalog?.Choices.Any(c => c.AppearanceId == selected.Item2 && c.Gender == selected.Item3) != true) return;
                if (_sourceCreateAppearance == selected.Item2 && _sourceCreateGender == selected.Item3) return;
                _sourceCreateAppearance = selected.Item2; _sourceCreateGender = selected.Item3;
                UpdateAdventureCreatorPresentation(p);
            }, "CharacterBody_" + entry.Item2);
            if (button is not null) button.TooltipText = entry.Item3 == "female" ? "选择女侠外观" : "选择侠客外观";
        }
        ArrangeAdventureCreator(p);
        UpdateAdventureCreatorPresentation(p);
        _adventureCreateButton = p.Bind("$createBtn", () =>
        {
            if (_sourceCharacterView != p || !_adventureCreatorOpen || _restCreationBlocked || _adventureCreationBusy || _sourceCreateName is null ||
                _adventureCreationCatalog is not { Enabled:true, CanCreate:true } current ||
                !current.Choices.Any(c => c.AppearanceId == _sourceCreateAppearance && c.Gender == _sourceCreateGender)) return;
            string name = _sourceCreateName.Text.Trim();
            if (name.Length < 2) { SetStatus("侠客姓名至少2字", true); return; }
            AdventureCreateRequested?.Invoke(name, _sourceCreateAppearance, _sourceCreateGender);
        }, "CreateCharacterButton");
        SetAdventureCreationBusy(_adventureCreationBusy); _sourceCreateName.GrabFocus();
    }
    private void UpdateAdventureCreatorPresentation(SourcePrefabView page)
    {
        if (_sourceCharacterView != page || !_adventureCreatorOpen) return;
        // Original atlas states: 1 selected gold frame, 2 available color,
        // 3 disabled grey. Reuse them so the visible selection matches the wire.
        foreach (var entry in new[] { ("bzMan",1011u,"male"), ("bzWoman",10212u,"female") })
            if (page.Object(entry.Item1) is { } body)
            {
                bool available=_adventureCreationCatalog?.Choices.Any(c=>c.AppearanceId==entry.Item2&&c.Gender==entry.Item3)==true;
                bool selected=available&&_sourceCreateAppearance==entry.Item2&&_sourceCreateGender==entry.Item3;
                VisibleIn(body,"$TiXing_1",selected);VisibleIn(body,"$TiXing_2",available&&!selected);VisibleIn(body,"$TiXing_3",!available);
            }
        bool ready = ShowCharacterPreview(page,_sourceCreateAppearance,_sourceCreateGender,true);
        page.SetText("$miaosu", "未入门派\n" + (_sourceCreateGender == "female" ? "女侠体型" : "侠客体型") +
            (MobileFemaleProfileUiEnabled ? "\n\nNEW 女侠展示与移动测试。\n仅新建角色、泉州基本移动；任务、战斗、跨图与装备领取尚未开放。\n\n" : "\n\n角色创建后从泉州出发。\n门派须在江湖中拜师加入。\n\n") + (ready ? "可点击模型或箭头旋转。" : "原角色资源加载失败。"));
    }
}
