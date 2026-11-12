// Some fixture fields deliberately model unreachable production branches.
#pragma warning disable CS0649, CS0414
using Godot;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
// No physical rendering, source-object dispatcher, authenticated owner or cast writer.
namespace Jianxia2.Client.Business
{
    public sealed class AdventureDouble
    {public bool HeroReady=true;public void ClearMobileCombatVisual(){}public void ClearMobileCombatRetaliation(){} }
    public partial class BusinessMain
    {
        private readonly Jianxia2.Client.UI.GameUi _ui;
        private MobileBootstrapClient? _mobile;private readonly AdventureDouble _adventure=new();
        private bool _mobileCombatPracticeEnabled=true,_mobileExiting,_leaving,_logoutPending,_worldProfileRejected;
        private MobileBootstrapClient? _mobileCombatOwner,_mobileCombatReceiptOwner;private MobileHeroPresentation? _mobileCombatHero;
        private object _mobileCombatUiIdentity=new();private long _mobileCombatEventCursor;private string _mobileCombatNoticeError="";
        private MobileCombatSelection? _mobileCombatSelected;
        private MobileNpcSelection? _mobileCombatLessonSelection;private object? _mobileCombatLessonDeath,_mobileCombatLessonToken;
        private bool _mobileCombatLessonOpenAfterState,_mobileCombatLessonOpenQueued,_mobileCombatInspectOnly;
        private object? _mobileCombatLessonPriorState;private int _mobileCombatLessonSkillId=35;private string _mobileCombatLessonSignature="";
        public BusinessMain(MobileBootstrapClient owner,Jianxia2.Client.UI.GameUi ui){_mobile=owner;_ui=ui;}
        public void Tick()=>ProcessMobileCombat();public void TickLesson()=>ProcessMobileCombatLesson();
        public void ReplaceOwner(MobileBootstrapClient owner)=>_mobile=owner;
        public void SetExit(bool value)=>_mobileExiting=value;
        public void SetHeroReady(bool value)=>_adventure.HeroReady=value;
        public void OpenNpc(New_OrdinaryObject npc,int skill=35)
        {
            var o=_mobile??throw new InvalidOperationException("fixture_no_owner");
            OpenMobileCombatLesson(new(o,o.OrdinaryScope,npc,npc.CreationIdentity),skill);
        }
        public void CloseLesson()=>CloseMobileCombatLesson();
        private void ResetMobileTargetCycle(){} private void ClearMobileCombatTarget()=>_mobileCombatSelected=null;
        private void CloseMobileCombatRebuild(){} private void ProcessMobileCombatRebuild(){} private void CloseMobileStarter261(){}
        private void PrepareMobileRetaliationReceipts(MobileBootstrapClient? owner,bool unavailable){}
        private void ObserveOrderedMobileCombatEvents(MobileBootstrapClient owner)
        {if(owner.CombatPracticeEvents.Count!=0)throw new InvalidOperationException("events_outside_slice");}
        private static string BoundedMobileReason(string s)=>s.Length<=128?s:throw new InvalidOperationException("long_reason_outside_slice");
    }
}
namespace Jianxia2.Client.UI
{
    using Jianxia2.Client.Business;
    public partial class GameUi:Control
    {
        public string Page="adventure";public bool ModalOpen;public bool WantedEnvelopeProbeOnly;
        private readonly Control _page=new();private string _section="";private SourcePrefabView? _sourcePanel;
        private SourcePrefabView? _mobileCombatHud;private object? _mobileCombatHudOwner;private long _mobileCombatHudEpoch;
        private readonly MobileCombatShortcutBook _mobileCombatShortcuts=new();
        private readonly Dictionary<int,Control> _mobileCombatSlots=[];private readonly HashSet<int> _mobileCombatCastable=[];
        private Button? _mobileCombatSkillsButton;private string _mobileCombatShortcutReason="";
        private SourcePrefabView? _mobileCombatLessonPanel;private object? _mobileCombatLessonViewToken;private Button? _mobileCombatLessonActionButton;
        private SourcePrefabView? _mobileCombatSkillPanel;private int? _mobileCombatSkillDetailId;
        private readonly List<Control> _mobileCombatSkillRows=[];private readonly Dictionary<Button,Action> _mobileCombatSkillClicks=[];
        private SourceScrollRegion? _mobileCombatSkillScroll,_mobileCombatSkillStatusScroll;
        public string Notice="",Status="";public int PanelCreates,RowRenderCalls;
        public string TextForChecks=>_sourcePanel?.LastText??"";
        public string ReasonForChecks=>_mobileCombatShortcutReason;
        public object? LessonTokenForChecks=>_mobileCombatLessonViewToken;
        public Button? ActionForChecks=>_mobileCombatLessonActionButton;
        public bool SkillKnownForChecks(int id)=>_mobileCombatShortcuts.Learned(id);
        public bool HudPresentForChecks=>_mobileCombatHud is {Visible:true,Valid:true};
        public bool OpenSkillsForChecks()=>ToggleMobileCombatSkills();
        public void OtherModalForChecks(){ModalOpen=true;_section="other";}
        private SourcePrefabView OpenRetainedPanel(string name,string section,bool exclusiveTextureLifetime)
        {
            if(_sourcePanel is {} old){old.Visible=false;old.QueueFree();}
            _sourcePanel=SourcePrefabView.Create(_page,name,exclusiveTextureLifetime);_section=section;ModalOpen=true;PanelCreates++;return _sourcePanel;
        }
        public void CloseModal(){ModalOpen=false;_section="";if(_sourcePanel is {} p)p.Visible=false;}
        public void SetMobileBootstrapNotice(string text)=>Notice=text;public void SetStatus(string text)=>Status=text;
        internal void ObserveMobileFuhuCastbar(object owner,object? bar){if(bar is not null)throw new InvalidOperationException("fuhu_outside_slice");}
        internal void ResetMobileFuhuCastbar(){}
        private static IEnumerable<Node> Tree(Node n)=>SourcePrefabView.Descendants(n);
        private static Button? FirstButton(Control c)=>Tree(c).OfType<Button>().FirstOrDefault();
        private static void TextIn(Control c,string name,string text){if(SourcePrefabView.ChildComponent<Label>(c,name) is {} l)l.Text=text;}
        private static void VisibleIn(Control c,string name,bool visible){if(SourcePrefabView.ChildNamed(c,name) is {} n)n.Visible=visible;}
        private static void SpriteIn(Control c,string name,object texture){}
        private static string GsText(string text)=>text;
        private void FitMobileCombatHud(){} private void BindMobileCombatHudTooltips(SourcePrefabView source){}
        private static void RefreshMobileCombatLiveHudHint(Button b,string text)=>b.TooltipText=text;
        private void ResetMobileCombatResourceFeedback(){} private bool ObserveMobileCombatResourceFeedback(long? mp)=>false;
        private string MobileCombatResourceDetail(int id)=>"";
        private bool HandleMobileCombatShortcut(int slot)=>throw new InvalidOperationException("shortcut_cast_outside_slice");
        private void BindMobileCombatSkillScrollCancellation(SourcePrefabView p,SourceScrollRegion s){}
        private void RefreshMobileCombatSkillStatusBounds(){}
        private void BindMobileCombatSkillSlider(SourcePrefabView p,Control b,Control l,SourceScrollRegion s){}
        private void RenderMobileCombatSkillRows(bool preserveChoice=false)=>RowRenderCalls++;
    }
}
