using Godot;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.UI;

// Original NGUI MainWindow hierarchy/artwork; NEW bindings to this profile's
// accepted state only. This is not the later Unity UGUI placeholder MainWindow.
public partial class NewConfiguredSourceHudView : Control
{
 private SourcePrefabView source=null!;
 private bool menuOpen;
 public bool NavigationMenuOpen=>menuOpen;
 private Button upgrade=null!,map=null!,bag=null!,character=null!,journal=null!;
 public override void _Ready(){Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;}
 public void Configure(Action openMap,Action openUpgrade,Action? openBag=null,Action? openCharacter=null,Action? openJournal=null)
 {
  source=SourcePrefabView.Create(this,"LegacyMainWindow",exclusiveTextureLifetime:true);
  source.RetainOnlySubtrees("PlayerHud","$BasicBtn","$menuBtn","$menuGo","$WorldMapBtn","$Manuallevelup","$OtherPlayerHead?");
  foreach(var (_,button) in source.Buttons())
  {button.Disabled=true;button.MouseFilter=MouseFilterEnum.Stop;button.TooltipText="当前服务器模式尚未接入此功能";}
  foreach(string name in new[]{"$time","$myJlSlider","$myJYSlider","$WorldLevel"})source.SetVisible(name,false);
  var portrait=source.Object("PlayerHud") is{} player?SourcePrefabView.ChildNamed(player,"head"):null;if(portrait is not null)portrait.Hide();
  source.SetText("$playerName","角色 · 服务端数据");
  source.SetText("$mpLbl","未接入");SetGauge("$myMpSlider/fg",null);
  // The original exp bar represents level-table experience. NEW manual spendable
  // experience is not that quantity, so do not fabricate a percentage from it.
  SetGauge("$expSlider/Foreground",null);
  // This retained menu is inactive in the serialized prefab and overlaps the
  // active map control. NEW adapter activation places it 110 design pixels below.
  source.Object("$menuBtn")!.Position+=new Vector2(0,110);
  Bind("$menuBtn",()=>SetMenu(!menuOpen),"SourceHudMenu");
  map=Bind("$WorldMapBtn",openMap,"SourceHudWorldMap");
  upgrade=Bind("$Manuallevelup",openUpgrade,"SourceHudManualUpgrade");
  bag=source.Component<Button>("$bagBtn")??throw new InvalidDataException("source_hud_bag_missing");
  if(openBag is not null){bag.Pressed+=openBag;bag.Name="SourceHudInventory";}
  character=source.Component<Button>("$AttributeBtn")??throw new InvalidDataException("source_hud_character_missing");
  if(openCharacter is not null){character.Pressed+=openCharacter;character.Name="SourceHudCharacter";}
  journal=source.Component<Button>("$QuestListBtn")??throw new InvalidDataException("source_hud_journal_missing");
  if(openJournal is not null){journal.Pressed+=openJournal;journal.Name="SourceHudQuestJournal";}
  ConfigureTargetHud();SetMenu(false);Present(false,null,null,false,false);
 }
 private Button Bind(string member,Action action,string name)
 {
  var button=source.Bind(member,action,name)??throw new InvalidDataException("source_hud_button_missing:"+member);
  button.Disabled=false;button.TooltipText="";return button;
 }
 // UI-first Escape closes only the visible expanded source menu. The caller
 // consumes it before world intent/motion cancellation; all other input is unchanged.
 public bool TryDismissMenu(InputEvent input)
 {
  if(!IsVisibleInTree()||!menuOpen||input is not InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape})return false;
  SetMenu(false);return true;
 }
 private void SetMenu(bool open)
 {menuOpen=open;source.SetVisible("$menuGo",open);source.SetVisible("$opened",open);source.SetVisible("$closed",!open);}
 private void SetGauge(string path,double? value)
 {
  var image=source.At<SourcePrefabImage>(path)??throw new InvalidDataException("source_hud_gauge_missing:"+path);
  image.Visible=value.HasValue;if(value is{} fraction)source.SetFill(path,fraction);
 }
 public void Present(bool admitted,NewPlayerHealthState? hp,NewManualLevelState? ledger,bool canMap,bool canUpgrade,bool canBag=false,bool canCharacter=false,bool canJournal=false)
 {
  Visible=admitted;if(!admitted){SetMenu(false);return;}
  source.SetText("$hpLbl",hp is null?"未同步":$"{hp.Hp}/{hp.MaxHp}");
  SetGauge("$myHpSlider/fg",hp is null?null:(double)hp.Hp/hp.MaxHp);
  source.SetText("$HeroLevel",ledger is null?"—":ledger.DerivedLevel.ToString());
  source.SetText("$lblexp",ledger is null?"经验未同步":$"可用 {ledger.Available}");
  var exp=source.Object("exp_bar");if(exp is not null)exp.TooltipText=ledger is null?"尚未收到服务端存档":$"上次服务端确认：累计 {ledger.Earned}，已花费 {ledger.Spent}，可用 {ledger.Available}。NEW 手动升级成本：{ledger.NextCost?.ToString()??"已达上限"}；不是原版自动升级经验百分比。";
  journal.Disabled=!canJournal;journal.TooltipText=canJournal?"NEW只读已记录任务（1204–1208），不接取/提交/寻路":"任务日志读取未协商或角色状态未就绪";
  character.Disabled=!canCharacter;character.TooltipText=canCharacter?"人物 · 只读服务器确认等级/经验/生命":"等待当前角色的已确认存档";
  bag.Disabled=!canBag;bag.TooltipText=canBag?"读取当前服务器库存（只读）":"库存读取未启用或等待真实角色同步";
  map.Disabled=!canMap;upgrade.Disabled=ledger is null||!canUpgrade;
 }
 // Name is a read-only projection of Main's fully admitted directory selection.
 // This is not a request identity, editable local alias or authorization capability.
 public void PresentConfirmedName(string? admittedName)
 {
  if(admittedName is not null)NewNamedCharacterNamePolicy.Validate(admittedName);
  source.SetText("$playerName",admittedName??"角色 · 服务端数据");
  var label=source.Component<Label>("$playerName");
  if(label is not null){label.ClipText=true;label.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;label.TooltipText=admittedName??"尚无已核验的目录姓名";}
 }
 // Ordinary life is admitted by its own Main state, never disguised as Field health.
 public void PresentOrdinaryHealth(NewOrdinaryPlayerLifeState? hp)
 {
  source.SetText("$hpLbl",hp is null?"未同步":$"{hp.Hp}/{hp.MaxHp}");
  SetGauge("$myHpSlider/fg",hp is null?null:(double)hp.Hp/hp.MaxHp);
 }
}
