using Godot;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.UI;

// Explicitly NEW UI, not a reconstructed original player-health window.
public partial class NewPlayerHealthView:VBoxContainer
{
 private Label value=null!,notice=null!;private ProgressBar bar=null!;private Button revive=null!;
 private bool shownEnabled,shownWorld,shownPending,shownUnconfirmed,shownTransfer;private NewPlayerHealthState? shownState;
 public void Configure(Theme? theme,Action confirm)
 {
  Name="NewSessionPlayerHealth";Position=new(12,185);CustomMinimumSize=new(540,0);Theme=theme;MouseFilter=MouseFilterEnum.Ignore;
  value=new Label{MouseFilter=MouseFilterEnum.Ignore};AddChild(value);
  bar=new ProgressBar{MinValue=0,MaxValue=100,Value=0,ShowPercentage=false,CustomMinimumSize=new(360,15),MouseFilter=MouseFilterEnum.Ignore};AddChild(bar);
  notice=new Label{MouseFilter=MouseFilterEnum.Ignore,AutowrapMode=TextServer.AutowrapMode.WordSmart};AddChild(notice);
  revive=new Button{Text="确认复活：回本图入口",Visible=false,Disabled=true};revive.Pressed+=()=>{if(!revive.Disabled&&revive.Visible)confirm();};AddChild(revive);Visible=false;
 }
 public void Present(bool enabled,NewPlayerHealthState? state,bool worldAdmitted,bool pending,bool unconfirmed,bool transferEnabled=false)
 {
  if(enabled==shownEnabled&&state==shownState&&worldAdmitted==shownWorld&&pending==shownPending&&unconfirmed==shownUnconfirmed&&transferEnabled==shownTransfer)return;
  shownEnabled=enabled;shownState=state;shownWorld=worldAdmitted;shownPending=pending;shownUnconfirmed=unconfirmed;shownTransfer=transferEnabled;
  Visible=enabled;if(!enabled)return;
  if(state is null){value.Text="NEW会话生命：等待服务器（尚不可行动）";bar.Value=0;notice.Text="100生命 / 原型接触伤害由服务器配置（默认10），是NEW测试规则，不是原版数值。";revive.Visible=false;return;}
  value.Text=$"NEW会话生命：{state.Hp}/{state.MaxHp} · 生命代次 {state.LifeSequence}";bar.Value=state.Hp;
  notice.Text=state.Hp==0?(unconfirmed?"复活尚未确认；不自动重试，可显式重新连接核对。":pending?"等待服务器确认复活；尚未复活。":"已倒下；确认后回本图安全入口。不扣经验/物品；重连满血也是NEW规则。"):
   worldAdmitted?(transferEnabled?"NEW接触扣血；传送保留当前生命，完整目的入场后才可行动。死亡须显式复活。":"NEW接触扣血；非原技能公式。死亡须显式复活，跨图禁用。"):"复活/进入状态已收到，等待真实地图、实体与完整健康快照。";
  revive.Text=$"确认复活：回地图{state.Scope.MapId}入口";revive.Visible=state.Hp==0;revive.Disabled=pending||!worldAdmitted;
 }
}
