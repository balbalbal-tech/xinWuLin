using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    private SourcePrefabView? _mobileIronSpearClaimPanel;
    private object? _mobileIronSpearClaimToken;
    private readonly List<Button> _mobileIronSpearClaimButtons=[];
    internal bool MobileIronSpearClaimOpen => _section == "mobile-iron-spear-claim" && ModalOpen && _mobileIronSpearClaimPanel is { } p &&
        GodotObject.IsInstanceValid(p) && ReferenceEquals(p, _sourcePanel);
    internal bool MobileIronSpearClaimCurrent(object token) => MobileIronSpearClaimOpen && ReferenceEquals(token, _mobileIronSpearClaimToken);
    internal void CloseMobileIronSpearClaim()
    {
        if (MobileIronSpearClaimOpen) CloseModal();
        _mobileIronSpearClaimPanel = null; _mobileIronSpearClaimToken = null; _mobileIronSpearClaimButtons.Clear();
    }
    internal void ShowMobileIronSpearClaimError(string message)
    {
        if (!MobileIronSpearClaimOpen || _mobileIronSpearClaimPanel is not { } panel) return;
        panel.SetRichText("$connectLbl", GsText(message), "野叟");
        DisableMobileIronSpearClaimButtons();
    }
    private void DisableMobileIronSpearClaimButtons()
    {
        foreach(var button in _mobileIronSpearClaimButtons)if(GodotObject.IsInstanceValid(button))button.Disabled=true;
    }
    internal void ShowMobileIronSpearClaim(MobileIronSpearSnapshot snapshot, object token, string actor, bool contactQueued, Func<uint,bool> claim, Action close, bool equipmentCombat = false)
    {
        if (Page != "adventure" || ModalOpen && !MobileIronSpearClaimOpen) return;
        var panel = OpenRetainedPanel("LegacyNpcMainWindow", "mobile-iron-spear-claim", exclusiveTextureLifetime: true);
        _mobileIronSpearClaimPanel = panel; _mobileIronSpearClaimToken = token; _mobileIronSpearClaimButtons.Clear();
        panel.Bind("$bgBtn", () => { });
        var grid = panel.Object("$selectGrid?") ?? throw new InvalidDataException("mobile_iron-spear_source_grid");
        var template = panel.GridTemplate(grid) ?? throw new InvalidDataException("mobile_iron-spear_source_template"); template.Visible = false;
        var state = snapshot.Value;
        bool canClaim = contactQueued && snapshot.State == MobileIronSpearLoadState.Ready &&
            state is { Enabled: true, Saved: true, Claimed: false, CanClaim: true, ContactToken.Length: > 0 };
        string status = snapshot.State switch
        {
            MobileIronSpearLoadState.Loading => "正在等待服务器铁枪领取状态…",
            MobileIronSpearLoadState.Error => "铁枪领取操作未完成：" + snapshot.Error,
            MobileIronSpearLoadState.Ready when state is { Claimed: true } => "铁枪已领取（服务器保存记录），不能再次领取铁枪。",
            MobileIronSpearLoadState.Ready when canClaim => "服务器允许领取，请点击下方确认。",
            MobileIronSpearLoadState.Ready => "当前未获领取许可：" + (state?.Code ?? "状态未同步"),
            _ => "铁枪状态尚未取得"
        };
        bool catalog=state?.SupplyCatalogVersion==MobileWeaponSupplyCatalog.Version;
        var rows=catalog?state!.Supplies??Array.Empty<MobileWeaponSupplyStatus>():Array.Empty<MobileWeaponSupplyStatus>();
        string text = "野叟\n铁枪（NEW外观测试）\n" + status +
            "\n一次领取1把原铁枪外观，服务器保存后进入实际背包。\n使用原背包装备操作；不增加攻击属性，不改变技能数值。\n药品格6/7保留；重复领取不会增加数量。";
        if(catalog)text="野叟\n武器补充目录（NEW外观测试）\n"+
            (snapshot.State==MobileIronSpearLoadState.Loading?"正在等待服务器…":snapshot.State==MobileIronSpearLoadState.Error?"操作未完成："+snapshot.Error:"服务器已同步领取记录。")+
            "\n铁枪："+(state!.Claimed?"已领取":"未领取")+"\n"+
            string.Join("\n",rows.Select(x=>(MobileWeaponSupplyCatalog.FindType(x.Type)?.Name??"未知")+"："+(x.Claimed?"已领取":"未领取")))+
            "\n每件仅领1把，单次交谈领取一件；领后关闭重谈可领另一件。\n原背包可在刀剑杖、铁枪、竹木弓、水火棍、判官笔、柳叶双刀、飞鱼手、柳叶刀、黑铁爪、新手匕首之间换装。只供外观测试，\n不增加攻击属性或弓箭射程。药品格6/7保留。";
        if(equipmentCombat)
            text="野叟\n武器实例测试（NEW）\n"+status+
                "\n铁枪/竹木弓/水火棍/判官笔/柳叶双刀/飞鱼手/柳叶刀/黑铁爪/新手匕首由服务器保存seed/time并按原算子重建实例。物攻/魔攻按实际实例重算；罗汉拳使用魔攻，实际数值以“查看测试属性”和服务器结果为准。\n请在野叟菜单使用“查看测试属性”读取当前权威数值。每件限领1把，药品格6/7保留；不扩弓箭射程。";
        var rich = panel.SetRichText("$connectLbl", GsText(text), "野叟", actor);
        float row = panel.GridCell(grid).Y; Rect2? original = panel.PanelClip(grid); Rect2 bounds = original ?? default;
        if (rich is not null && original is Rect2 clip)
        {
            var owner = (Control)rich.GetParent(); var rect = SourcePrefabView.BoundsIn(rich, (Control)grid.GetParent());
            float shown = Math.Min(rich.Size.Y, Math.Max(30, grid.Position.Y + clip.End.Y - rect.Position.Y - 17 - row*(2+rows.Count)));
            var content = new Control { Name = "MobileIronSpearClaimText", Position = rich.Position, MouseFilter = MouseFilterEnum.Ignore };
            owner.AddChild(content); rich.Reparent(content, false); rich.Position = Vector2.Zero;
            var scroll = panel.MakeScroll(owner, new(content.Position, new(rich.Size.X, shown)), content, "MobileIronSpearClaimTextScroll");
            scroll.ZIndex = rich.ZIndex; scroll.ZAsRelative = false;
            float top = rect.Position.Y + shown + 17 - grid.Position.Y;
            bounds = new(clip.Position.X, top, clip.Size.X, Math.Max(0, clip.End.Y - top));
        }
        Add(state is { Claimed: true } ? "铁枪已领取" : equipmentCombat ? "领取铁枪1把（NEW实例测试）" : "领取铁枪1把（NEW外观测试）", "MobileIronSpearClaimConfirm", 0, canClaim,
            () => { if (claim(0)) DisableMobileIronSpearClaimButtons(); }, true);
        int nextRow=1;
        foreach(var supplied in rows.OrderBy(x=>x.Ordinal))
        {
            var entry=MobileWeaponSupplyCatalog.FindOrdinal(supplied.Ordinal)??throw new InvalidDataException("mobile_weapon_supply_ui_identity");
            bool allowed=contactQueued&&snapshot.State==MobileIronSpearLoadState.Ready&&state is {Enabled:true,Saved:true,ContactToken.Length:>0}&&supplied.CanClaim&&!supplied.Claimed;
            Add(supplied.Claimed?entry.Name+"已领取":"领取"+entry.Name+(equipmentCombat?"1把（NEW实例测试）":"1把（NEW外观测试）"),"MobileWeaponSupplyClaimConfirm"+entry.Type,nextRow++,allowed,
                ()=>{if(claim(entry.Type))DisableMobileIronSpearClaimButtons();},true);
        }
        Add("离开", "MobileIronSpearClaimClose", nextRow, true, close, false);
        if (original is not null)
        {
            var content = new Control { Name = "MobileIronSpearClaimOptions", MouseFilter = MouseFilterEnum.Ignore }; grid.AddChild(content);
            foreach (var child in grid.GetChildren().OfType<Control>().Where(c => c.HasMeta("unity_file_id")).ToArray())
            { var position = child.Position; child.Reparent(content, false); child.Position = position; }
            panel.MakeScroll(grid, bounds, content, "MobileIronSpearClaimOptionsScroll");
        }
        grid.GetParent().MoveChild(grid, -1);
        void Add(string label, string name, int index, bool enabled, Action action, bool primary)
        {
            var item = panel.CloneSubtree(template, grid); item.Position = template.Position + new Vector2(0, bounds.Position.Y - (original?.Position.Y ?? 0) + index * row);
            TextIn(item, "$nameLbl", label); var button = FirstButton(item) ?? throw new InvalidDataException("mobile_iron-spear_source_button");
            button.Name = name; button.Disabled = !enabled;
            button.Pressed += () => { if (MobileIronSpearClaimCurrent(token) && !button.Disabled) action(); };
            if (primary) { _mobileIronSpearClaimButtons.Add(button); }
        }
    }
}
