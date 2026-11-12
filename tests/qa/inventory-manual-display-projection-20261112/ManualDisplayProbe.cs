using Godot;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
// New source candidate only. An independent identity-first bootstrap is required.
public partial class ManualDisplayProbe : Node
{
 int cases,assertions;bool durable;string currentCase="";readonly List<NewManualLevelRequest> sent=[];
 NewConfiguredManualLevelClient control=null!;NewManualClientContext context=new(1,11,25,21,31);
 string character="manual-owner";NewManualLevelView View=>control.GetChildren().OfType<NewManualLevelView>().Single();
 Label Hud=>control.GetNode<Label>("NewManualLevelHud");Button Entry=>control.GetNode<Button>("NewManualLevelOpen");
 static void Need(bool ok,string why){if(!ok)throw new InvalidDataException(why);}
 void A(bool ok,string why){assertions++;Need(ok,why);}
 async Task Frames(){for(int i=0;i<4;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 NewManualLevelState State(NewManualLevelRequest q)=>new(new(character,context.ServerConnection,q.MapId,q.MapEpoch,q.WorldRevision,durable?8:7,new string(durable?'d':'c',64)),14,NewTrainingEquipmentProtocol.StorageProfile,NewTrainingEquipmentProtocol.LedgerUiContract,NewConfiguredManualLevelProtocol.Policy,NewConfiguredManualLevelProtocol.TableSha256,1,durable?2:1,100,durable?10:0,durable?90:100,durable?20:10);
 NewManualLevelReply Prompt(NewManualLevelRequest q)=>new(q.RequestId,true,"prompt",State(q),new(Guid.NewGuid(),10000,NewTrainingEquipmentProtocol.TrainingLedgerNotice));
 NewManualLevelReply Commit(NewManualLevelRequest q){durable=true;var s=State(q);return new(q.RequestId,true,"committed",s,null,new(s.Scope,Guid.NewGuid().ToString("N"),new string('e',64),1,2,10));}
 async Task Seed()
 {
  int n=sent.Count;control.RequestRefresh();await Frames();Need(sent.Count==n+1&&sent[^1].Operation==NewManualLevelOperation.Read,"seed real process read");var q=sent[^1];control.Receive(NewConfiguredManualLevelProtocol.State,new(q.RequestId,true,"state",State(q)));await Frames();Need(!Entry.Disabled,"seed actual entry enabled");
 }
 async Task<NewManualLevelRequest> Open()
 {
  int n=sent.Count;await Click(Entry);Need(sent.Count==n+1&&sent[^1].Operation==NewManualLevelOperation.Open,"actual entry sends only Open");return sent[^1];
 }
 SourcePrefabView CurrentPanel()
 {
  var live=View.GetChildren().OfType<SourcePrefabView>().Where(x=>GodotObject.IsInstanceValid(x)&&!x.IsQueuedForDeletion()&&x.IsVisibleInTree()).ToArray();
  Need(live.Length==1&&live[0].SourcePath=="Assets/OtherAssets/Gui/ManuallevelupForm.prefab"&&live[0].SourceNodeCount==11,"unique current original source panel");
  GD.Print("FORM_NODE_ROLE panel="+live[0].GetPath());return live[0];
 }
 Label CurrentLedger()
 {
  // Select visual roles independently of the expected authority/receipt text.
  var labels=View.GetChildren().OfType<Label>().Where(x=>GodotObject.IsInstanceValid(x)&&!x.IsQueuedForDeletion()&&x.IsVisibleInTree()).ToArray();
  Need(labels.Length==2,"exact current notice and ledger Labels");
  string noticeText=NewManualLevelUiSource.Notice+"\n原表单“当前经验”在本测试显示可用余额；获得/花费分账如下。";
  var notices=labels.Where(x=>x.Text==noticeText).ToArray();Need(notices.Length==1,"unique static notice role");
  var ledger=labels.Single(x=>!ReferenceEquals(x,notices[0]));
  Need(ledger.OffsetTop==125&&ledger.OffsetBottom==280&&ledger.MouseFilter==Control.MouseFilterEnum.Ignore,"current ledger visual role");
  GD.Print("FORM_NODE_ROLE notice="+notices[0].GetPath()+" ledger="+ledger.GetPath());return ledger;
 }
 async Task<SourcePrefabView> Show()
 {
  var q=await Open();control.Receive(NewConfiguredManualLevelProtocol.Reply,Prompt(q));await Frames();Need(View.IsOpen,"real View opened");return CurrentPanel();
 }
 async Task RunCase(string name,int expectedAssertions,Func<Task> body)
 {
  context=new(1,11,25,21,31);character="manual-owner";durable=false;currentCase=name;sent.Clear();control=new(){Name="FormManualControl"};AddChild(control);
  control.Configure(()=>context,q=>{sent.Add(q);GD.Print("FORM_SEND "+System.Text.Json.JsonSerializer.Serialize(new{@case=currentCase,q.RequestId,operation=q.Operation.ToString(),q.MapId,q.MapEpoch,q.WorldRevision,emptyCapability=q.Capability==Guid.Empty}));return Task.CompletedTask;},()=>true,()=>true,()=>{},_=>{},x=>throw new InvalidDataException("fatal:"+x),()=>true);control.AuthenticateTrainingEquipment(context);
  int beforeAssertions=assertions;Exception? failure=null;Node[] owned=[];
  try{await Seed();await body();}
  catch(Exception e){failure=e;}
  finally{owned=Descendants(control).ToArray();control.QueueFree();await Frames();}
  Need(!GodotObject.IsInstanceValid(control)&&owned.All(x=>!GodotObject.IsInstanceValid(x)),"entire real subtree freed");
  if(failure is not null)throw failure;Need(assertions-beforeAssertions==expectedAssertions,"exact case assertion count:"+name);cases++;GD.Print("CASE "+name+" PASS");
 }
 static IEnumerable<Node> Descendants(Node n){foreach(var c in n.GetChildren()){yield return c;foreach(var d in Descendants(c))yield return d;}}
 const string Ledger="服务端等级：2\n累计获得：100　已花费：10　可用余额：90\n服务器显示本级升级费用：20";
 const string DurableReceipt="本次服务器已持久化：等级1→2，扣除10经验。";
 const string NoCapability="尚无服务器一次性授权；仅显示状态";
 bool ExactDurableState()=>control.DisplayState is{} s&&s.DerivedLevel==2&&s.Earned==100&&s.Spent==10&&s.Available==90&&s.NextCost==20&&
  s.Scope.StoreRevision==8&&s.Scope.AggregateSha256==new string('d',64)&&s.Scope.CharacterId==character&&s.Scope.Connection==context.ServerConnection&&
  s.Scope.MapId==context.MapId&&s.Scope.MapEpoch==context.MapEpoch&&s.Scope.WorldRevision==context.WorldRevision;
 bool Slots(SourcePrefabView panel)=>panel.Component<Label>("$Manuallevelupcur")!.Text=="90"&&panel.Component<Label>("$ManuallevelupNeed")!.Text=="20";
 bool LedgerMetadata(SourcePrefabView panel)=>panel.GetMeta("manual_level_server_level").AsInt64()==2&&panel.GetMeta("manual_level_available").AsInt64()==90&&
  panel.GetMeta("manual_level_spent").AsInt64()==10&&panel.GetMeta("manual_level_earned").AsInt64()==100;
 bool ExactRequest(NewManualLevelRequest q,long id,NewManualLevelOperation op)=>q.RequestId==id&&q.Operation==op&&
  q.MapId==context.MapId&&q.MapEpoch==context.MapEpoch&&q.WorldRevision==context.WorldRevision&&q.Capability==Guid.Empty;
 void SetupVisual(SourcePrefabView panel)
 {
  Need(panel.SourcePath=="Assets/OtherAssets/Gui/ManuallevelupForm.prefab"&&panel.SourceNodeCount==11,"setup exact original form");
  var font=panel.Component<Label>("$Manuallevelupcur")!.GetThemeFont("font");
  Need(font is FontFile f&&!f.AllowSystemFallback&&font.GetMeta("source_font_sha256").AsString()=="04d2424978ab93cd524970aff21200ec88358176992af718ecd9fe96be5ae4b8"&&font.GetMeta("source_font_path").AsString()=="res://assets/ui/source/UTM CAFETA_97_04d2424978.ttf","setup exact real primary font");
  Need(font.Fallbacks.Count==1&&font.Fallbacks[0] is FontFile ff&&!ff.AllowSystemFallback&&ff.GetMeta("source_font_sha256").AsString()=="aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8","setup explicit CJK fallback");
  var images=Descendants(panel).OfType<SourcePrefabImage>().ToArray();
  Need(images.Length==2&&images.All(x=>x.IsVisibleInTree()&&x.Texture is not null&&GodotObject.IsInstanceValid(x.Texture)&&x.Texture.GetWidth()>0&&x.Texture.GetHeight()>0),"setup both original textures loaded");
 }
 async Task<SourcePrefabView> PositiveCommit()
 {
  var panel=await Show();SetupVisual(panel);int n=sent.Count;
  Need(n==2&&ExactRequest(sent[0],1,NewManualLevelOperation.Read)&&ExactRequest(sent[1],2,NewManualLevelOperation.Open),"setup exact Read1 Open2 only");
  Need(panel.Component<Label>("$Manuallevelupcur")!.Text=="100"&&panel.Component<Label>("$ManuallevelupNeed")!.Text=="10","setup initial actual slots100/10");
  var confirm=panel.Component<Button>("$ManuallevelupBtn")!;await Click(confirm);var q=sent[^1];
  Need(sent.Count==n+1&&q.RequestId==3&&q.Operation==NewManualLevelOperation.Confirm&&q.Capability!=Guid.Empty&&q.MapId==25&&q.MapEpoch==21&&q.WorldRevision==31,"setup exactly explicit correlated Confirm3");
  Need(confirm.Disabled&&Hud.GetMeta("manual_derived_level").AsInt64()==1&&control.HasUnsettledMutation,"setup pending no optimistic level");
  await RepeatDisabledConfirm(confirm);Need(sent.Count==n+1,"setup disabled pending real press/release cannot duplicate");
  control.Receive(NewConfiguredManualLevelProtocol.Reply,Commit(q));await Frames();
  Need(!GodotObject.IsInstanceValid(panel)&&!control.HasUnsettledMutation&&ExactDurableState(),"setup correlated durable commit and rebuilt current panel");
  var current=CurrentPanel();SetupVisual(current);
  Need(CurrentLedger().Text==Ledger+"\n"+DurableReceipt+"\n"+NoCapability,"setup positive current receipt");
  return current;
 }
 public async Task RunVerified()
 {
  RequireResources();
  // Match the established real-input fixture: headless Window defaults may stay64x64.
  // Set the real root viewport before mounting UI; never relax target containment.
  GetTree().Root.Size = new Vector2I(960, 540);
  GetTree().Root.ContentScaleSize = Vector2I.Zero;
  await Frames();
  var actualViewport = GetViewport().GetVisibleRect();
  Need(GetTree().Root.Size == new Vector2I(960, 540) &&
       GetTree().Root.ContentScaleSize == Vector2I.Zero &&
       actualViewport.Position == Vector2.Zero && actualViewport.Size == new Vector2(960, 540),
       "actual headless root viewport must be960x540 before interaction");
  GD.Print("VIEWPORT_READY real root960x540; original input bounds/hit testing retained");
  await RunCase("committed_original_slots_and_disabled_input",3,async()=>{
   var panel=await PositiveCommit();
   A(Slots(panel),"committed original slots are available90/cost20, not earned100");
   A(ExactDurableState()&&LedgerMetadata(panel)&&CurrentLedger().Text==Ledger+"\n"+DurableReceipt+"\n"+NoCapability,"full100/10/90 ledger and current durable receipt");
   int n=sent.Count;var disabled=panel.Component<Button>("$ManuallevelupBtn")!;
   await DisabledCurrentConfirm(disabled);
   A(disabled.Disabled&&sent.Count==n&&sent.Count(q=>q.Operation==NewManualLevelOperation.Confirm)==1,"consumed capability actual disabled click sends nothing");
  });
  await RunCase("view_only_no_current_receipt_projection",2,async()=>{
   var before=await PositiveCommit();var state=control.DisplayState!;int callbacks=0,n=sent.Count;
   // Deliberately bypass only Control projection here, not its state. This case proves public View.Show.
   // It is NOT a Control Read reconciliation claim. Current authenticated local connection maps the wire scope.
   var scope=new Jianxia2.Client.UI.NewManualLevelScope(state.Scope.CharacterId,context.LocalConnection,state.Scope.MapId,state.Scope.MapEpoch,state.Scope.WorldRevision,state.Scope.StoreRevision,state.Scope.AggregateSha256);
   var snapshot=new NewManualLevelSnapshot(scope,state.UiContractId,state.Policy,state.TableSha256,state.DerivedLevel,state.Earned,state.Spent,state.Available,state.NextCost,"",0);
   GD.Print("PROJECTION_BOUNDARY View.Show same authenticated scope/snapshot; empty capability; no currentReceipt; not Control Read reconciliation");
   View.Show(snapshot,_=>callbacks++,currentReceipt:null);await Frames();
   Need(!GodotObject.IsInstanceValid(before)&&View.IsOpen,"setup rebuilt public View projection");
   var panel=CurrentPanel();SetupVisual(panel);string ledger=CurrentLedger().Text;
   A(Slots(panel)&&LedgerMetadata(panel)&&ExactDurableState()&&ledger==Ledger+"\n\n"+NoCapability&&!ledger.Contains("本次服务器已持久化",StringComparison.Ordinal),"View-only same ledger90/20 with no stale current receipt");
   var disabled=panel.Component<Button>("$ManuallevelupBtn")!;await DisabledCurrentConfirm(disabled);
   A(disabled.Disabled&&callbacks==0&&sent.Count==n,"View-only actual disabled press/release invokes neither callback nor request");
  });
  await RunCase("control_close_cancel_read_reopen_current_ledger",3,async()=>{
   var committed=await PositiveCommit();int n=sent.Count;
   await Click(committed.Component<Button>("$closePanleBtn")!);
   Need(sent.Count==n+1&&ExactRequest(sent[^1],4,NewManualLevelOperation.Cancel),"setup actual close emits exact Cancel4");
   var cancel=sent[^1];control.Receive(NewConfiguredManualLevelProtocol.Reply,new(cancel.RequestId,true,"cancelled",State(cancel)));await Frames();
   A(!View.IsOpen&&!GodotObject.IsInstanceValid(committed)&&sent.Count==n+1&&ExactDurableState()&&Hud.GetMeta("manual_store_revision").AsInt64()==8&&Hud.GetMeta("manual_aggregate_sha256").AsString()==new string('d',64),"matching Cancel4 preserves committed revision8/hashd/ledger");
   control.RequestRefresh();await Frames();Need(sent.Count==n+2&&ExactRequest(sent[^1],5,NewManualLevelOperation.Read),"setup current exact Read5");
   var read=sent[^1];control.Receive(NewConfiguredManualLevelProtocol.State,new(read.RequestId,true,"state",State(read)));await Frames();
   A(!View.IsOpen&&ExactDurableState()&&control.AuthenticatedCharacterId==character&&sent.Count==n+2&&sent.Count(q=>q.Operation==NewManualLevelOperation.Confirm)==1,"matching current Read5 preserves durable ledger without display or autoConfirm");
   var open=await Open();Need(sent.Count==n+3&&ExactRequest(open,6,NewManualLevelOperation.Open),"setup new exact Open6 without extra Cancel");
   var prompt=Prompt(open);Need(prompt.State==State(open)&&prompt.Prompt is{} cap&&cap.Capability!=Guid.Empty,"setup fresh capability and unchanged durable reply");
   control.Receive(NewConfiguredManualLevelProtocol.Reply,prompt);await Frames();
   var panel=CurrentPanel();SetupVisual(panel);string ledger=CurrentLedger().Text;
   A(View.IsOpen&&Slots(panel)&&LedgerMetadata(panel)&&ExactDurableState()&&ledger==Ledger+"\n\n"&&!ledger.Contains("本次服务器已持久化",StringComparison.Ordinal)&&
     !panel.Component<Button>("$ManuallevelupBtn")!.Disabled&&sent.Count==n+3&&sent.Count(q=>q.Operation==NewManualLevelOperation.Confirm)==1,
     "new Open6 prompt shows original90/20/fullledger without stale receipt or autoConfirm; fresh capability reenables confirm");
  });
  Need(cases==3&&assertions==8,"exact complete display case/assertion count");
  GD.Print($"PASS real Manual display: {cases} cases, {assertions} assertions; real Control/View/mouse; projection boundary explicit; sender/context/permissions/replies doubles; no fullMain/server/GPU/OSinput proof.");
 }
    private int pointerDiagnosticBytes;
    private Control? lastClickedControl;
    private Vector2 lastClickedPoint;
    private void PointerDiagnostic(Control control, Rect2 bounds, Rect2 viewport, string phase,
        Vector2? point = null, Control? hovered = null)
    {
        var record = System.Text.Json.JsonSerializer.Serialize(new
        {
            kind = "pointer_diagnostic", phase, target = control.Name.ToString(),
            visible = control.IsVisibleInTree(), queued = control.IsQueuedForDeletion(),
            disabled = control is BaseButton button && button.Disabled,
            bounds = new[] { bounds.Position.X, bounds.Position.Y, bounds.Size.X, bounds.Size.Y },
            viewport = new[] { viewport.Position.X, viewport.Position.Y, viewport.Size.X, viewport.Size.Y },
            point = point is Vector2 at ? new[] { at.X, at.Y } : null,
            hovered = hovered is null ? null : hovered.GetPath().ToString()
        });
        pointerDiagnosticBytes += System.Text.Encoding.UTF8.GetByteCount(record) + 1;
        Need(pointerDiagnosticBytes <= 32768, "pointer_diagnostic_total_32KiB");
        GD.Print(record);
    }
    private bool PointIsEligible(Control control, Vector2 point, Rect2 viewport, bool allowDisabled = false)
    {
        if (!GodotObject.IsInstanceValid(control) || control.IsQueuedForDeletion() ||
            !control.IsVisibleInTree() || control.MouseFilter == Control.MouseFilterEnum.Ignore ||
            control is BaseButton button && button.Disabled && !allowDisabled || !viewport.HasPoint(point)) return false;
        var transform = control.GetGlobalTransformWithCanvas();
        if (!float.IsFinite(transform.Determinant()) || Mathf.Abs(transform.Determinant()) < .000001f) return false;
        var local = transform.AffineInverse() * point;
        if (!new Rect2(Vector2.Zero, control.Size).HasPoint(local)) return false;
        // Respect the actual retained depth-aware control hit test, not merely its bounding box.
        if (control is SourceDepthButton depth && !depth._HasPoint(local)) return false;
        for (Node? node = control.GetParent(); node is not null; node = node.GetParent())
            if (node is Control parent && parent.ClipContents)
            {
                var parentTransform = parent.GetGlobalTransformWithCanvas();
                if (!float.IsFinite(parentTransform.Determinant()) || Mathf.Abs(parentTransform.Determinant()) < .000001f ||
                    !new Rect2(Vector2.Zero, parent.Size).HasPoint(parentTransform.AffineInverse() * point)) return false;
            }
        return true;
    }
    private async Task Click(Control control)
    {
        Need(GodotObject.IsInstanceValid(control) && !control.IsQueuedForDeletion(), "pointer_target_alive");
        var viewport = GetViewport().GetVisibleRect();
        var bounds = control.GetGlobalTransformWithCanvas() * new Rect2(Vector2.Zero, control.Size);
        PointerDiagnostic(control, bounds, viewport, "before");
        Need(control.IsVisibleInTree() && bounds.Size.X > 0 && bounds.Size.Y > 0 &&
            float.IsFinite(bounds.Position.X) && float.IsFinite(bounds.Position.Y) &&
            float.IsFinite(bounds.Size.X) && float.IsFinite(bounds.Size.Y), "pointer_target_visible_finite:" + control.Name);
        // Narrow exception for the retained 3000x3000 close background, not a global relaxation.
        bool closeBackground = control.Name == "NewManualLevelClose" && control is SourceDepthButton close &&
            close.SourceView is { SourcePath: "Assets/OtherAssets/Gui/ManuallevelupForm.prefab" } &&
            ReferenceEquals(close.SourceView.Component<Button>("$closePanleBtn"), control);
        if (!closeBackground)
            Need(viewport.Grow(.5f).Encloses(bounds), "pointer_target_inside_viewport:" + control.Name);
        var area = bounds.Intersection(viewport).Grow(-4);
        Need(area.Size.X > 0 && area.Size.Y > 0, "pointer_visible_interior:" + control.Name);
        var fractions = closeBackground
            ? new[] { new Vector2(.5f, .5f), new Vector2(.1f, .1f), new Vector2(.9f, .1f),
                new Vector2(.1f, .9f), new Vector2(.9f, .9f), new Vector2(.5f, .1f),
                new Vector2(.5f, .9f), new Vector2(.1f, .5f), new Vector2(.9f, .5f) }
            : new[] { new Vector2(.5f, .5f) };
        Vector2? selected = null;
        foreach (var fraction in fractions)
        {
            var candidate = area.Position + area.Size * fraction;
            if (!PointIsEligible(control, candidate, viewport)) continue;
            GetViewport().PushInput(new InputEventMouseMotion { Position = candidate, GlobalPosition = candidate }, true);
            await Frames();
            Need(GodotObject.IsInstanceValid(control) && !control.IsQueuedForDeletion(), "pointer_target_survives_motion");
            var hovered = GetViewport().GuiGetHoveredControl();
            PointerDiagnostic(control, control.GetGlobalTransformWithCanvas() * new Rect2(Vector2.Zero, control.Size),
                GetViewport().GetVisibleRect(), "after_motion", candidate, hovered);
            // The exact Button must own hover. A child/overlay or geometric overlap alone is insufficient.
            if (!ReferenceEquals(hovered, control) || !PointIsEligible(control, candidate, GetViewport().GetVisibleRect())) continue;
            selected = candidate;
            break;
        }
        Need(selected.HasValue, "pointer_no_verified_visible_hit:" + control.Name);
        var at = selected!.Value;
        lastClickedControl = control; lastClickedPoint = at;
        Need(ReferenceEquals(GetViewport().GuiGetHoveredControl(), control) &&
            PointIsEligible(control, at, GetViewport().GetVisibleRect()), "pointer_verified_before_press");
        GetViewport().PushInput(new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = MouseButton.Left, Pressed = true }, true);
        await Frames();
        GetViewport().PushInput(new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = MouseButton.Left, Pressed = false }, true);
        await Frames();
    }
    private async Task RepeatDisabledConfirm(Button confirm)
    {
        // Negative input probe only: never enables the control or invokes its callback/signal.
        Need(GodotObject.IsInstanceValid(confirm) && !confirm.IsQueuedForDeletion() && confirm.Disabled &&
            ReferenceEquals(confirm, lastClickedControl) && confirm is SourceDepthButton source &&
            source.SourceView is { SourcePath: "Assets/OtherAssets/Gui/ManuallevelupForm.prefab" } &&
            ReferenceEquals(source.SourceView.Component<Button>("$ManuallevelupBtn"), confirm),
            "repeat exact disabled original confirm");
        var viewport = GetViewport().GetVisibleRect();
        var bounds = confirm.GetGlobalTransformWithCanvas() * new Rect2(Vector2.Zero, confirm.Size);
        Need(viewport.Grow(.5f).Encloses(bounds) &&
            PointIsEligible(confirm, lastClickedPoint, viewport, allowDisabled: true), "repeat actual visible point");
        GetViewport().PushInput(new InputEventMouseMotion { Position = lastClickedPoint, GlobalPosition = lastClickedPoint }, true);
        await Frames();
        Need(GodotObject.IsInstanceValid(confirm) && !confirm.IsQueuedForDeletion() && confirm.Disabled &&
            ReferenceEquals(GetViewport().GuiGetHoveredControl(), confirm) &&
            PointIsEligible(confirm, lastClickedPoint, GetViewport().GetVisibleRect(), allowDisabled: true),
            "repeat disabled exact hover");
        PointerDiagnostic(confirm, bounds, GetViewport().GetVisibleRect(), "repeat_disabled_confirm", lastClickedPoint, confirm);
        GetViewport().PushInput(new InputEventMouseButton { Position = lastClickedPoint, GlobalPosition = lastClickedPoint, ButtonIndex = MouseButton.Left, Pressed = true }, true);
        await Frames();
        GetViewport().PushInput(new InputEventMouseButton { Position = lastClickedPoint, GlobalPosition = lastClickedPoint, ButtonIndex = MouseButton.Left, Pressed = false }, true);
        await Frames();
    }
    private async Task DisabledCurrentConfirm(Button confirm)
    {
        // A rebuilt disabled button is a new node, so select its current original role, never an old name/expected text.
        Need(GodotObject.IsInstanceValid(confirm)&&!confirm.IsQueuedForDeletion()&&confirm.Disabled&&
            confirm is SourceDepthButton source&&source.SourceView is {SourcePath:"Assets/OtherAssets/Gui/ManuallevelupForm.prefab"}&&
            ReferenceEquals(source.SourceView,CurrentPanel())&&ReferenceEquals(source.SourceView.Component<Button>("$ManuallevelupBtn"),confirm),"disabled current original confirm role");
        var viewport=GetViewport().GetVisibleRect();var bounds=confirm.GetGlobalTransformWithCanvas()*new Rect2(Vector2.Zero,confirm.Size);
        var at=bounds.GetCenter();
        Need(viewport.Grow(.5f).Encloses(bounds)&&bounds.Size.X>0&&bounds.Size.Y>0&&PointIsEligible(confirm,at,viewport,allowDisabled:true),"disabled current actual visible interior");
        GetViewport().PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);await Frames();
        Need(GodotObject.IsInstanceValid(confirm)&&!confirm.IsQueuedForDeletion()&&confirm.Disabled&&
            ReferenceEquals(GetViewport().GuiGetHoveredControl(),confirm)&&PointIsEligible(confirm,at,GetViewport().GetVisibleRect(),allowDisabled:true),"disabled current exact hover");
        PointerDiagnostic(confirm,bounds,GetViewport().GetVisibleRect(),"disabled_current_confirm",at,confirm);
        GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();
        GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();
    }
 void RequireResources()
 {
  var assets=new (string path,long bytes,string sha)[]{
   ("res://assets/ui/source/LegacyManuallevelupForm.json",25910L,"28c6ead12cc4d08dcf498391d70a0ae4ba352499a9488b1d68d1a13387b704fc"),
   ("res://assets/ui/source/UI_BG_1_389440ff29.png",209472L,"389440ff29add23342494cb3dddca0d53343b608327def6a1c40bb89e4707d89"),
   ("res://assets/ui/source/UI_Button_f88be553bf.png",427602L,"f88be553bf1d7ea72a38559e8f26c27bba15bc17a3c28da92e579f8c9d25cc5e"),
   ("res://assets/ui/source/UTM CAFETA_97_04d2424978.ttf",166836L,"04d2424978ab93cd524970aff21200ec88358176992af718ecd9fe96be5ae4b8"),
   ("res://assets/ui/source/simhei_aa4560dd8f.ttf",9753388L,"aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8"),
   ("res://assets/fonts/simhei.ttf",9753388L,"aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8"),
  };
  foreach(var asset in assets)
  {
   using var f=Godot.FileAccess.Open(asset.path,Godot.FileAccess.ModeFlags.Read);Need(f is not null&&f.GetLength()==(ulong)asset.bytes,"resource length:"+asset.path);
   var b=f!.GetBuffer(asset.bytes);Need(b.LongLength==asset.bytes&&Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(b)).ToLowerInvariant()==asset.sha,"resource original bytes:"+asset.path);
  }
 }
}
