using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi : Control
{
    public event Action<ushort,object>? Request;
    public event Action<string,string,bool>? Authenticate;
    public event Action? Logout;
    public event Action? Reconnect;
    public event Action<string>? WorldAction;
    public string Page {get;private set;}="login";
    public uint TargetId {get;set;}
    public bool ModalOpen=>_modal.Visible;
    public bool TextFocused=>GetViewport().GuiGetFocusOwner() is LineEdit or TextEdit;
    private Control _page=null!,_modal=null!;
    private Label _status=null!,_hero=null!,_stats=null!,_location=null!,_mapTitle=null!,_target=null!,_quest=null!,_chatLog=null!,_network=null!;
    private ProgressBar _hp=null!,_mp=null!,_xp=null!;
    private Button _questButton=null!,_revive=null!,_mountButton=null!;
    private readonly List<Button> _skills=[];
    private LineEdit? _username,_password,_chatInput;
    private Label? _modalStatus;
    private PlayerState? _self;
    private WorldSnapshot? _snapshot;
    private double _noticeTime,_sinceSnapshot;
    private uint _knownMap;
    private bool _musicMuted;
    public override void _Ready()
    {
        Theme=Ui.MakeTheme();Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;
        _page=new Control{MouseFilter=MouseFilterEnum.Ignore};AddChild(_page);Ui.Fill(_page);
        _modal=new Control{Visible=false,MouseFilter=MouseFilterEnum.Stop};AddChild(_modal);Ui.Fill(_modal);
        ShowLogin();
    }
    public override void _Process(double delta)
    {
        _sinceSnapshot+=delta;
        if(_noticeTime>0){_noticeTime-=delta;if(_noticeTime<=0&&Page=="world")_status.Text="";}
        if(Page=="world")UpdateSkillButtons();
    }
    private void Background(float darkness=.18f)
    {
        var img=new TextureRect{Texture=GD.Load<Texture2D>("res://assets/ui/loginbg.png"),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCovered,MouseFilter=MouseFilterEnum.Ignore};
        _page.AddChild(img);Ui.Fill(img);
        var shade=new ColorRect{Color=new Color(.015f,.03f,.04f,darkness),MouseFilter=MouseFilterEnum.Ignore};_page.AddChild(shade);Ui.Fill(shade);
    }
    private Label Title(VBoxContainer box,string title,string subtitle)
    {
        box.AddChild(Ui.Label(title,32,Ui.Gold));var s=Ui.Wrap(subtitle,17,Ui.Muted);box.AddChild(s);return s;
    }
    public void ShowLogin(string message="")
    {
        Page="login";CloseModal();_self=null;_snapshot=null;_knownMap=0;ResetCatalogs();Ui.Clear(_page);Background();
        var badge=Ui.Panel(_page,new Vector2(38,32),new Vector2(302,90));var br=Ui.Column(badge,2);
        br.AddChild(Ui.Label("新 武 林",34,Ui.Gold));br.AddChild(Ui.Label("仗剑千山  ·  共赴江湖",16,Ui.Muted));
        var p=Ui.Panel(_page,Vector2.Zero,new Vector2(422,542));Ui.Anchor(p,LayoutPreset.CenterRight,new Vector2(-478,-271),new Vector2(422,542));
        var c=Ui.Column(p,15);Title(c,"重返江湖","独立联机世界 · 新版江湖规则");
        c.AddChild(Ui.Label("账号",17,Ui.Muted));_username=Ui.Input("输入本地账号（3–24位）");_username.Name="Username";c.AddChild(_username);
        c.AddChild(Ui.Label("密码",17,Ui.Muted));_password=Ui.Input("本地测试密码（至少8位）",true);_password.Name="Password";c.AddChild(_password);
        _password.TextSubmitted+=_=>DoAuth(false);
        var enter=Ui.Button("进 入 江 湖",()=>DoAuth(false),new Vector2(0,54));enter.Name="LoginButton";c.AddChild(enter);
        var register=Ui.Button("创建本地账号",()=>DoAuth(true));register.Name="RegisterButton";c.AddChild(register);
        _status=Ui.Wrap(message,17,Ui.Gold);c.AddChild(_status);
        c.AddChild(Ui.Wrap("仅用于自己的开发服务器，请勿复用真实账号密码。角色、装备与进度由服务端保存",15,Ui.Muted));
        var foot=Ui.Label("原始场景与角色资源  ·  Godot 联机版  ·  本地开发服",16,Ui.TextColor);_page.AddChild(foot);Ui.Anchor(foot,LayoutPreset.BottomLeft,new Vector2(38,-42),new Vector2(720,26));
        _username.GrabFocus();
    }
    private void DoAuth(bool register)
    {
        if(_username is null||_password is null)return;
        if(_username.Text.Trim().Length<3||_password.Text.Length<8){SetStatus("账号至少3位，测试密码至少8位",true);return;}
        SetStatus(register?"正在创建账号…":"正在连接服务器…");Authenticate?.Invoke(_username.Text.Trim(),_password.Text,register);
    }
    public void ShowCharacters(IReadOnlyList<CharacterSummary> characters,string username,IReadOnlyList<CharacterSummary>? archived=null)
    {
        Page="characters";CloseModal();_self=null;_snapshot=null;_knownMap=0;ResetCatalogs();Ui.Clear(_page);Background(.43f);
        var p=Ui.Panel(_page,new Vector2(46,58),new Vector2(585,756));var c=Ui.Column(p,15);
        Title(c,"择一位侠客",$"账号 {username}  ·  活动角色 {characters.Count}/4");
        var sc=new ScrollContainer{SizeFlagsVertical=SizeFlags.ExpandFill,HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled};c.AddChild(sc);var roster=new VBoxContainer{SizeFlagsHorizontal=SizeFlags.ExpandFill};sc.AddChild(roster);
        foreach(var ch in characters)
        {
            var row=Ui.Row(roster);
            var card=Ui.IconButton($"{ch.Name}    Lv.{ch.Level}\n{ClassName(ch.Archetype)} · {MapName(ch.MapId)}",ch.Gender=="female"?"icon_zhuJieMianW1JueSeAnNiu":"icon_zhuJieMianM2JueSeAnNiu",()=>{SetStatus("正在进入地图…");Request?.Invoke(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=ch.Id});},new Vector2(0,90));
            card.AddThemeConstantOverride("icon_max_width",64);card.Name="SelectCharacter_"+ch.Id;card.SizeFlagsHorizontal=SizeFlags.ExpandFill;card.ClipText=true;row.AddChild(card);
            var archive=Ui.Button("封存",()=>ShowCharacterLifecycle(ch,false),new Vector2(78,42));archive.Name="ArchiveCharacter_"+ch.Id;row.AddChild(archive);
        }
        if(characters.Count==0)roster.AddChild(Ui.Wrap("尚无侠客。右侧创建新角色，即可踏入江湖",20,Ui.Muted));
        if(archived is {Count:>0})
        {
            Ui.Divider(roster);roster.AddChild(Ui.Label($"封存的侠客 · {archived.Count}",21,Ui.Gold));roster.AddChild(Ui.Wrap("封存保留全部存档，不占活动角色名额。恢复需有空余名额",15,Ui.Muted));
            foreach(var ch in archived)
            {
                var row=Ui.Row(roster);row.AddChild(Ui.Wrap($"{ch.Name}  ·  Lv.{ch.Level}\n{ClassName(ch.Archetype)} · {MapName(ch.MapId)}",18,Ui.Muted));
                var restore=Ui.Button(characters.Count>=4?"名额已满":"恢复",()=>ShowCharacterLifecycle(ch,true),new Vector2(110,42));restore.Name="RestoreCharacter_"+ch.Id;restore.Disabled=characters.Count>=4;row.AddChild(restore);
            }
        }
        _status=Ui.Wrap("",18,Ui.Gold);c.AddChild(_status);c.AddChild(Ui.Button("返回登录",()=>Logout?.Invoke()));
        var create=Ui.Panel(_page,Vector2.Zero,new Vector2(444,568));Ui.Anchor(create,LayoutPreset.CenterRight,new Vector2(-490,-238),new Vector2(444,568));
        var cc=Ui.Column(create,14);Title(cc,"初入江湖","择一门武学，走自己的路");
        var name=Ui.Input("侠客姓名（2–16字）");name.Name="CharacterName";cc.AddChild(name);
        var archetype=new OptionButton{CustomMinimumSize=new Vector2(0,46)};archetype.AddItem("剑客 · 均衡剑术",0);archetype.AddItem("刀客 · 强攻近战",1);archetype.AddItem("灵师 · 灵息疗愈",2);cc.AddChild(archetype);
        var body=new OptionButton{CustomMinimumSize=new Vector2(0,46)};body.Name="CharacterAppearance";body.AddItem("身形一 · 江湖侠客",0);body.AddItem("身形二 · 另一种风采",1);cc.AddChild(body);
        var gender=new OptionButton{CustomMinimumSize=new Vector2(0,46)};gender.AddItem("男侠",0);gender.AddItem("女侠",1);cc.AddChild(gender);
        cc.AddChild(Ui.Wrap("提剑历练，游历名山大川\n结识江湖人物，锻造趁手兵刃",17,Ui.Muted));
        var cb=Ui.Button("创 建 侠 客",()=>{
            if(name.Text.Trim().Length<2){SetStatus("侠客姓名至少2字",true);return;}
            Request?.Invoke(Op.CharacterCreate,new CharacterCreateRequest{Name=name.Text.Trim(),AppearanceId=gender.Selected==0?(body.Selected==0?1011u:1012u):(body.Selected==0?2011u:2012u),Gender=gender.Selected==0?"male":"female",Archetype=new[]{"sword","blade","spirit"}[archetype.Selected]});
        },new Vector2(0,52));cb.Name="CreateCharacterButton";cb.Disabled=characters.Count>=4;cc.AddChild(cb);
        if(characters.Count>=4)cc.AddChild(Ui.Wrap("活动角色名额已满，可先封存一位离线侠客。封存不会删除存档",15,Ui.Muted));
    }
    public void ShowWorld()
    {
        Page="world";CloseModal();Ui.Clear(_page);
        var head=Ui.Panel(_page,new Vector2(24,22),new Vector2(372,150));var h=Ui.Column(head,0);
        var hr=Ui.Row(h);hr.AddChild(SourceIcons.View("icon_zhuJieMianM2JueSeAnNiu",45));_hero=Ui.Label("侠客",23,Ui.Gold);_hero.ClipText=true;_hero.SizeFlagsHorizontal=SizeFlags.ExpandFill;hr.AddChild(_hero);
        _hp=Ui.Bar(new Color("b95547"),15);h.AddChild(_hp);_mp=Ui.Bar(new Color("4c92a8"),11);h.AddChild(_mp);
        _stats=Ui.Label("",15,Ui.Muted);h.AddChild(_stats);
        var top=Ui.Panel(_page,Vector2.Zero,new Vector2(314,312));Ui.Anchor(top,LayoutPreset.TopRight,new Vector2(-338,22),new Vector2(314,312));var tc=Ui.Column(top,0);
        _mapTitle=Ui.Label("武林盟",25,Ui.Gold);tc.AddChild(_mapTitle);_location=Ui.Label("",16,Ui.Muted);tc.AddChild(_location);_network=Ui.Label("连接中",15,Ui.Jade);tc.AddChild(_network);Ui.Divider(tc);
        var menus=new GridContainer{Columns=2};menus.AddThemeConstantOverride("h_separation",8);menus.AddThemeConstantOverride("v_separation",7);tc.AddChild(menus);
        AddMenu(menus,"山河图","icon_chuansong",OpenTravel,"OpenTravel");AddMenu(menus,"任务录","icon_renWu",OpenJournal,"OpenJournal");
        AddMenu(menus,"武 学","icon_jiNeng",OpenSkills,"OpenSkills");AddMenu(menus,"锻造坊","icon_xiuLi",OpenCrafting,"OpenCrafting");
        AddMenu(menus,"行 囊","icon_ChuWuXiang_a-001",ToggleInventory,"OpenInventory");AddMenu(menus,"商 铺","icon_maiRu",OpenShop,"OpenShop");
        AddMenu(menus,"侠 友","icon_haoYou",OpenSocial,"OpenSocial");AddMenu(menus,"交 易","icon_jiaoYiHang",()=>{_socialTab="trade";OpenSocial();},"OpenTrade");
        var q=Ui.Panel(_page,new Vector2(24,200),new Vector2(302,232));var qc=Ui.Column(q,0);qc.AddChild(Ui.Label("江湖历练",22,Ui.Gold));_quest=Ui.Wrap("",17);qc.AddChild(_quest);
        _questButton=Ui.Button("查看任务",OpenJournal,new Vector2(0,40));qc.AddChild(_questButton);
        _target=Ui.Label("点击附近敌人锁定目标",19,Ui.Gold);_target.HorizontalAlignment=HorizontalAlignment.Center;_page.AddChild(_target);Ui.Anchor(_target,LayoutPreset.CenterTop,new Vector2(-250,30),new Vector2(500,30));Outline(_target);
        var bottom=Ui.Panel(_page,Vector2.Zero,new Vector2(672,164));Ui.Anchor(bottom,LayoutPreset.BottomRight,new Vector2(-696,-190),new Vector2(672,164));
        var bc=Ui.Column(bottom,0);var sr=Ui.Row(bc);_skills.Clear();
        foreach(var skill in new[]{("1  普攻","strike","icon_gongJiGuaiWu"),("2  破势","power","icon_jiNeng"),("3  回春","heal","icon_sit")})
        {var id=skill.Item2;var b=Ui.IconButton(skill.Item1,skill.Item3,()=>WorldAction?.Invoke(id),new Vector2(205,64));b.Name="Skill_"+id;b.AddThemeConstantOverride("icon_max_width",36);sr.AddChild(b);_skills.Add(b);}
        var row=Ui.Row(bc);row.AddThemeConstantOverride("separation",7);
        _mountButton=Ui.Button("骑乘 R",()=>WorldAction?.Invoke("mount"),new Vector2(84,40));_mountButton.Name="MountButton";row.AddChild(_mountButton);
        var auto=Ui.Button("自动 4",()=>WorldAction?.Invoke("auto"),new Vector2(84,40));auto.Name="AutoButton";row.AddChild(auto);
        var interact=Ui.Button("交谈 F",()=>WorldAction?.Invoke("interact"),new Vector2(84,40));interact.Name="InteractButton";row.AddChild(interact);
        var pickup=Ui.Button("拾取 E",()=>WorldAction?.Invoke("pickup"),new Vector2(84,40));pickup.Name="PickupButton";row.AddChild(pickup);
        var characters=Ui.Button("选角",()=>WorldAction?.Invoke("characters"),new Vector2(66,40));characters.Name="CharacterLeaveButton";row.AddChild(characters);
        var quit=Ui.Button("退出",()=>Logout?.Invoke(),new Vector2(66,40));quit.Name="LogoutButton";row.AddChild(quit);
        var music=Ui.Button(_musicMuted?"静音":"音乐",()=>{},new Vector2(66,40));music.Name="MusicButton";music.Pressed+=()=>{_musicMuted=!_musicMuted;music.Text=_musicMuted?"静音":"音乐";WorldAction?.Invoke("toggle_music");};row.AddChild(music);
        var chat=Ui.Panel(_page,Vector2.Zero,new Vector2(446,196));Ui.Anchor(chat,LayoutPreset.BottomLeft,new Vector2(24,-222),new Vector2(446,196));var chatc=Ui.Column(chat,0);
        var ch=Ui.Row(chatc);ch.AddChild(Ui.Label("世界频道",16,Ui.Gold));Ui.Spacer(ch);ch.AddChild(Ui.Label("ENTER 发言",13,Ui.Muted));
        _chatLog=Ui.Wrap("世界频道已连接",15,Ui.Muted);_chatLog.CustomMinimumSize=new Vector2(0,78);_chatLog.MaxLinesVisible=4;chatc.AddChild(_chatLog);
        var cr=Ui.Row(chatc);cr.AddThemeConstantOverride("separation",6);_chatChannel=new OptionButton{CustomMinimumSize=new Vector2(78,36)};_chatChannel.Name="ChatChannel";_chatChannel.AddItem("世界");_chatChannel.AddItem("队伍");_chatChannel.AddItem("私聊");_chatChannel.AddThemeFontSizeOverride("font_size",15);cr.AddChild(_chatChannel);_chatChannel.ItemSelected+=_=>UpdateChatLog();
        _chatInput=Ui.Input("说点什么…");_chatInput.Name="ChatInput";_chatInput.MaxLength=200;_chatInput.CustomMinimumSize=new Vector2(190,36);_chatInput.AddThemeFontSizeOverride("font_size",15);cr.AddChild(_chatInput);var send=Ui.Button("发送",SendChat,new Vector2(62,36));send.Name="ChatSendButton";cr.AddChild(send);_chatInput.TextSubmitted+=_=>SendChat();
        _xp=Ui.Bar(new Color("b59750"),5);_page.AddChild(_xp);_xp.SetAnchorsAndOffsetsPreset(LayoutPreset.BottomWide);_xp.OffsetTop=-8;_xp.OffsetBottom=-3;
        var statusPanel=Ui.Panel(_page,Vector2.Zero,new Vector2(672,54));
        Ui.Anchor(statusPanel,LayoutPreset.BottomRight,new Vector2(-696,-250),new Vector2(672,54));statusPanel.MouseFilter=MouseFilterEnum.Ignore;
        _status=Ui.Label("WASD / 点击移动 · 1/2/3施技 · F交谈 · I行囊 · 滚轮缩放",16,Ui.TextColor);statusPanel.AddChild(_status);
        _status.HorizontalAlignment=HorizontalAlignment.Center;_status.AutowrapMode=TextServer.AutowrapMode.WordSmart;_status.MaxLinesVisible=2;
        _revive=Ui.Button("在营地复活",()=>Request?.Invoke(Op.Revive,new EmptyRequest()),new Vector2(220,60));_revive.Name="ReviveButton";_page.AddChild(_revive);Ui.Anchor(_revive,LayoutPreset.Center,new Vector2(-110,20),new Vector2(220,60));_revive.Visible=false;
    }
    private static void AddMenu(Node parent,string text,string icon,Action action,string name)
    {var b=Ui.IconButton(text,icon,action,new Vector2(138,38));b.Name=name;b.AddThemeFontSizeOverride("font_size",17);parent.AddChild(b);}
    private static void Outline(Label label){label.AddThemeColorOverride("font_outline_color",new Color("172326"));label.AddThemeConstantOverride("outline_size",6);}
    private void UpdateSkillButtons()
    {
        if(_self is null||_snapshot is null)return;
        string[] ids=["strike","power","heal"];
        for(int i=0;i<_skills.Count;i++)
        {
            var s=_self.Skills.FirstOrDefault(x=>x.Id==ids[i]);if(s is null)continue;
            var left=Math.Max(0,s.ReadyAtUnixMs-_snapshot.ServerUnixMs-_sinceSnapshot*1000);
            _skills[i].Text=$"{i+1}  {s.Name}"+(left>0?$"\n{left/1000:F1}秒":s.MpCost>0?$"\n内力 {s.MpCost}":"\n无需内力");
            _skills[i].Disabled=_self.Dead||left>0||_self.Mp<s.MpCost;
            _skills[i].TooltipText=$"{s.Name} · 距离 {s.Range:0.#} · 内力 {s.MpCost}";
        }
    }
    public void UpdateWorld(WorldSnapshot snapshot,uint targetId)
    {
        _snapshot=snapshot;_self=snapshot.Players.FirstOrDefault(p=>p.Id==snapshot.SelfId);TargetId=targetId;_sinceSnapshot=0;
        if(Page!="world"||_self is null)return;
        _hero.Text=$"{_self.Name}  ·  Lv.{_self.Level}";_hp.MaxValue=_self.MaxHp;_hp.Value=_self.Hp;_mp.MaxValue=_self.MaxMp;_mp.Value=_self.Mp;
        _stats.Text=$"气血 {_self.Hp}/{_self.MaxHp}  内力 {_self.Mp}/{_self.MaxMp}  银两 {_self.Gold}";
        _mapTitle.Text=MapName(snapshot.MapId);_location.Text=$"坐标 {_self.Position.X:F1}, {_self.Position.Z:F1}";_network.Text=$"同图 {(snapshot.OnlinePlayerCount>0?snapshot.OnlinePlayerCount:snapshot.Players.Count)} 人  ·  "+(_self.InSafeZone?"营地安全区":_self.ProtectedUntilUnixMs>snapshot.ServerUnixMs?"复活保护中":"江湖历练中");
        UpdateQuestTracker();_mountButton.Text=_self.Mounted?"下马 R":"骑乘 R";
        _xp.MaxValue=_self.NextLevelExperience>0?_self.NextLevelExperience:Math.Max(10,_self.Level*30);_xp.Value=_self.Experience;_revive.Visible=_self.Dead;
        var target=snapshot.Monsters.FirstOrDefault(m=>m.Id==targetId&&!m.Dead);_target.Text=target is null?(_socialTargetId!=0?$"侠友：{_socialTargetName}":"点击附近敌人锁定目标"):$"{target.Name}    {target.Hp} / {target.MaxHp}";
        UpdateChatLog();
        if(_knownMap!=snapshot.MapId){_knownMap=snapshot.MapId;MapChanged();}
        RefreshOpenView();
    }
    private void SendChat()
    {
        if(_chatInput is null||string.IsNullOrWhiteSpace(_chatInput.Text))return;
        var text=_chatInput.Text.Trim();var channel=_chatChannel?.Selected??0;
        if(channel==0)Request?.Invoke(Op.ChatSend,new ChatRequest{Text=text});
        else if(channel==1)Request?.Invoke(SocialOp.ChatSend,new SocialChatRequest{Channel="party",Text=text,RequestId=RequestToken()});
        else {if(_socialTargetId==0&&string.IsNullOrEmpty(_socialTargetName)){SetStatus("请先点击一位侠友，或在侠友面板填写私聊对象",true);return;}Request?.Invoke(SocialOp.ChatSend,new SocialChatRequest{Channel="private",TargetCharacterId=_socialTargetId,TargetName=_socialTargetName,Text=text,RequestId=RequestToken()});}
        _chatInput.Text="";_chatInput.ReleaseFocus();
    }
    public void FocusChat(){if(Page=="world")_chatInput?.GrabFocus();}
    public void SetStatus(string message,bool error=false)
    {
        if(_status is null)return;if(_modal.Visible&&_modalStatus is not null){_modalStatus.Text=message;_modalStatus.AddThemeColorOverride("font_color",error?new Color("ef9780"):Ui.Gold);}
        _noticeTime=8;_status.Text=message;_status.AddThemeColorOverride("font_color",error?new Color("ef9780"):Ui.Gold);
    }
    public void Disconnected(string reason,bool canResume)
    {
        ResetEconomy();_socialPending=false;SetStatus(reason,true);if(Page!="world"||!canResume)return;
        CloseModal();_modal.Visible=true;var v=new ColorRect{Color=new Color(0,0,0,.5f)};_modal.AddChild(v);Ui.Fill(v);
        var p=Ui.Panel(_modal,Vector2.Zero,new Vector2(480,260));Ui.Anchor(p,LayoutPreset.Center,new Vector2(-240,-130),new Vector2(480,260));var c=Ui.Column(p,10);
        Title(c,"连接中断",reason);var resume=Ui.Button("重新连接并恢复角色",()=>{CloseModal();Reconnect?.Invoke();});resume.Name="ReconnectButton";c.AddChild(resume);c.AddChild(Ui.Button("返回登录",()=>Logout?.Invoke()));
    }
    private static string ClassName(string type)=>type switch{"blade"=>"刀客","spirit"=>"灵师",_=>"剑客"};
}
