using Godot;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.UI;

// The Main admission layer owns authority. This is a display/callback lease,
// not a packet decoder, local health model, or grant of revival permission.
public sealed record NewOrdinaryLifeUiSnapshot(object Transport,int LocalGeneration,NewOrdinaryPlayerLifeState State,
 bool CanRevive,bool RevivePending,bool ReviveUnconfirmed);
public partial class NewConfiguredOrdinaryLifeView:Control
{
 private Func<NewOrdinaryLifeUiSnapshot?> current=null!;private Func<bool> request=null!;private Action? reconnect;
 private SourcePrefabView? source;private Button? revive;private NewOrdinaryLifeUiSnapshot? opened;private long windowGeneration;
 public override void _Ready(){Ui.Fill(this);MouseFilter=MouseFilterEnum.Stop;Hide();}
 public void Configure(Func<NewOrdinaryLifeUiSnapshot?> current,Func<bool> request,Action? reconnect=null){this.current=current;this.request=request;this.reconnect=reconnect;}
 private static bool SameDeath(NewOrdinaryLifeUiSnapshot a,NewOrdinaryLifeUiSnapshot b)=>
  ReferenceEquals(a.Transport,b.Transport)&&a.LocalGeneration==b.LocalGeneration&&a.State.Scope==b.State.Scope&&
  a.State.LifeSequence==b.State.LifeSequence&&a.State.DeathNonce==b.State.DeathNonce;
 public void Retire()
 {
  windowGeneration=checked(windowGeneration+1);opened=null;revive=null;Hide();
  if(source is{} old){source=null;RemoveChild(old);old.QueueFree();}
 }
 public override void _Process(double delta){if(current is not null)Render();}
 public void Render()
 {
  var snapshot=current();
  if(snapshot is null||snapshot.State.Phase!="Dead"||snapshot.State.Hp!=0){if(source is not null||Visible)Retire();return;}
  if(opened is null||!SameDeath(opened,snapshot))
  {
   Retire();opened=snapshot;long own=windowGeneration;
   source=SourcePrefabView.Create(this,"LegacyRelifeForm",exclusiveTextureLifetime:true);source.ShowRoot();
   source.SetVisible("$costReviveObj",false);source.SetVisible("$defaultObj",true);
   foreach(var (_,button) in source.Buttons()){button.Disabled=true;button.FocusMode=FocusModeEnum.None;button.MouseFilter=MouseFilterEnum.Stop;}
   var root=source.Object("$relife_Btn")??throw new InvalidDataException("ordinary_life_original_button_missing");
   foreach(var label in SourcePrefabView.Descendants(root).OfType<Label>())SourcePrefabView.SetSourceText(label,"确认复活\n（NEW）");
   revive=source.Bind("$relife_Btn",()=>
   {
    var actual=current();
    if(own!=windowGeneration||!IsVisibleInTree()||opened is null||actual is null||!SameDeath(opened,actual)||
      actual.State.Phase!="Dead"||actual.State.Hp!=0||(actual.RevivePending&&!actual.ReviveUnconfirmed)||revive is not{Disabled:false})return;
    // Unknown write outcome must never resend Revive. The same original button
    // offers only transport reconnection, after rechecking the current UI lease.
    if(actual.ReviveUnconfirmed){reconnect?.Invoke();return;}
    if(!actual.CanRevive)return;
    if(request()&&revive is{} accepted)accepted.Disabled=true;
   },"OrdinaryPlayerExplicitRevive")??throw new InvalidDataException("ordinary_life_original_button_missing");
  }
  Show();bool reconnectOnly=snapshot.ReviveUnconfirmed&&reconnect is not null;
  revive!.Disabled=!reconnectOnly&&(snapshot.RevivePending||!snapshot.CanRevive||snapshot.ReviveUnconfirmed);
  var buttonRoot=source!.Object("$relife_Btn")!;
  foreach(var label in SourcePrefabView.Descendants(buttonRoot).OfType<Label>())SourcePrefabView.SetSourceText(label,reconnectOnly?"重新连接\n核对生命":"确认复活\n（NEW）");
  string status=snapshot.ReviveUnconfirmed?"复活尚未确认。\n请重新连接核对；不会自动重试。":snapshot.RevivePending?"复活请求已提交。\n等待服务端确认，尚未复活。":snapshot.CanRevive?"你已倒下。\n确认复活由服务端处理。":"你已倒下。\n等待当前世界与生命状态确认。";
  source!.SetRichText("$hint",status);
  revive.TooltipText="NEW持久角色生命；只有服务端确认后更新生命和位置。未接入收费复活。";
 }
 public override void _ExitTree(){opened=null;revive=null;windowGeneration=checked(windowGeneration+1);}
}
