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
    public bool ModalOpen=>_modal?.Visible==true;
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
        if(WantedEnvelopeProbeOnly)return;
        Theme=Ui.MakeTheme();Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;
        _page=new Control{MouseFilter=MouseFilterEnum.Ignore};AddChild(_page);Ui.Fill(_page);
        _modal=new Control{Visible=false,MouseFilter=MouseFilterEnum.Stop};AddChild(_modal);Ui.Fill(_modal);
        ShowLogin();
    }
    public override void _Process(double delta)
    {
        _sinceSnapshot+=delta;
        if(_noticeTime>0){_noticeTime-=delta;if(_noticeTime<=0&&(Page is "world" or "adventure")){if(_status!=null&&GodotObject.IsInstanceValid(_status))_status.Text="";if(_sourceNotice!=null&&GodotObject.IsInstanceValid(_sourceNotice))_sourceNotice.Visible=false;}}
        if(Page=="world"){UpdateSkillButtons();UpdateNativeBasicCooldownHint();}
        if(Page=="adventure")UpdateOrdinarySkillCastHudProgress();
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
    public void ShowLogin(string message="")=>BuildSourceLogin(message);
    private void DoAuth(bool register)
    {
        if(_username is null||_password is null)return;
        if(_username.Text.Trim().Length<3||_password.Text.Length<8){SetStatus("账号至少3位，测试密码至少8位",true);return;}
        SetStatus(register?"正在创建账号…":"正在连接服务器…");Authenticate?.Invoke(_username.Text.Trim(),_password.Text,register);
    }
    public void ShowCharacters(IReadOnlyList<CharacterSummary> characters,string username,IReadOnlyList<CharacterSummary>? archived=null)
    {if(WantedEnvelopeProbeOnly){Page="characters";_sourceActiveCharacters=characters.ToArray();return;}ShowSourceCharacters(characters,username,archived);}
    public void ShowWorld()=>BuildSourceWorld();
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
            string castTime=s.CastTimeMs>0?$" · 蓄力 {s.CastTimeMs/1000f:0.0}秒{(s.InterruptOnMove?" · 移动可中断":"")}{(s.InterruptOnDamage?" · 受击可中断":"")}":"";
            _skills[i].TooltipText=$"{s.Name} · 距离 {s.Range:0.#} · 内力 {s.MpCost}{castTime}";
        }
    }
    private void UpdateNativeBasicCooldownHint()
    {
        if(!UnityRuntimeEnabled||_sourceHud?.Object("$AutoBtn") is not { } button||_self is null||_snapshot is null)return;
        var basic=_self.Skills.FirstOrDefault(s=>s.Id=="11017");
        long estimatedServerNow=_snapshot.ServerUnixMs+(long)(_sinceSnapshot*1000);
        button.TooltipText=NativeBasicCooldownHint.Format(basic,estimatedServerNow);
    }
    public void UpdateWorld(WorldSnapshot snapshot,uint targetId)
    {
        _snapshot=snapshot;UnityRuntimeEnabled=snapshot.RuntimeMode=="unity-source";SetSourceConfiguration(snapshot.Configuration);_self=snapshot.Players.FirstOrDefault(p=>p.Id==snapshot.SelfId);TargetId=targetId;_sinceSnapshot=0;
        if(Page!="world"||_self is null)return;
        _hero.Text=$"{_self.Name}  ·  Lv.{_self.Level}";_hp.MaxValue=_self.MaxHp;_hp.Value=_self.Hp;_mp.MaxValue=_self.MaxMp;_mp.Value=_self.Mp;
        _stats.Text=$"气血 {_self.Hp}/{_self.MaxHp}  内力 {_self.Mp}/{_self.MaxMp}  银两 {_self.Gold}";
        _mapTitle.Text=MapName(snapshot.MapId);_location.Text=$"坐标 {_self.Position.X:F1}, {_self.Position.Z:F1}";_network.Text=$"同图 {(snapshot.OnlinePlayerCount>0?snapshot.OnlinePlayerCount:snapshot.Players.Count)} 人  ·  "+(_self.InSafeZone?"营地安全区":_self.ProtectedUntilUnixMs>snapshot.ServerUnixMs?"复活保护中":"江湖历练中");
        UpdateQuestTracker();_mountButton.TooltipText=_self.Mounted?"下马 R":"骑乘 R";
        _xp.MaxValue=_self.NextLevelExperience>0?_self.NextLevelExperience:Math.Max(10,_self.Level*30);_xp.Value=_self.Experience;_revive.Visible=_self.Dead;
        var target=snapshot.Monsters.FirstOrDefault(m=>m.Id==targetId&&!m.Dead);_target.Text=target is null?(_socialTargetId!=0?$"侠友：{_socialTargetName}":"点击附近敌人锁定目标"):$"{target.Name}    {target.Hp} / {target.MaxHp}";
        UpdateChatLog();SyncSourceHud();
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
        _noticeTime=8;_status.Text=message;if(Page is "world" or "characters")ShowSourceNotice(message);_status.AddThemeColorOverride("font_color",error?new Color("ef9780"):Ui.Gold);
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
