using Godot;
using Jianxia2.Client.Business.Inventory;
namespace Jianxia2.Client.UI;

// Read-only source-form adapter. Directory projection is only applied after
// State.Display returns a verified same-owner snapshot. Loading/rejected/timeout
// retain explicit last-confirmed status; Confirmed means server-confirmed, not live.
// It cannot grant an item, action permission, or reinterpret an unknown key.
public partial class NewConfiguredSourceInventoryView : Control
{
 private SourcePrefabView source=null!;
 private Label status=null!,rows=null!;
 private Button refresh=null!,previous=null!,next=null!;
 private int page;
 private const int PageSize=12;
 private NewConfiguredInventoryReadClientState state=null!;
 private Func<NewInventoryClientOwner?> current=null!;
 private Action request=null!,close=null!;
 public override void _Ready(){Ui.Fill(this);MouseFilter=MouseFilterEnum.Stop;Hide();}
 public void Configure(NewConfiguredInventoryReadClientState state,Func<NewInventoryClientOwner?> current,Action request,Action close)
 {
  this.state=state;this.current=current;this.request=request;this.close=close;
  source=SourcePrefabView.Create(this,"LegacyRoleBagForm",exclusiveTextureLifetime:true);
  source.RetainOnlySubtree("$MainBagForm?");
  var bag=source.Object("$MainBagForm?")??throw new InvalidDataException("source_main_bag_missing");
  foreach(var (_,button) in source.Buttons()){button.Disabled=true;button.MouseFilter=MouseFilterEnum.Stop;button.TooltipText="当前仅只读库存，未接入此操作";}
  // Do not expose prefab's sample slots, currencies or shop affordances.
  foreach(string child in new[]{"panel","right"})foreach(var c in bag.GetChildren().OfType<Control>().Where(c=>c.HasMeta("unity_name")&&c.GetMeta("unity_name").AsString()==child))c.Hide();
  foreach(var label in SourcePrefabView.Descendants(bag).OfType<Label>())label.Text="";
  var title=SourcePrefabView.ChildComponent<Label>(bag,"lisu_title");if(title is not null)SourcePrefabView.SetSourceText(title,"背包 · 只读");
  var closeButton=source.At<Button>("$MainBagForm?/topRightBtns/$CloseBtn")??throw new InvalidDataException("source_bag_close_missing");
  closeButton.Disabled=false;closeButton.Pressed+=Close;
  // NEW plain-text projection occupies the original main bag item area. Only
  // explicit verified directory keys get names; no original bag-cell identity.
  var body=new VBoxContainer{Name="ReadonlyInventoryProjection",Position=new Vector2(-220,-220),Size=new Vector2(440,500),ZIndex=4090,ZAsRelative=false,MouseFilter=MouseFilterEnum.Stop};bag.AddChild(body);
  status=new Label{AutowrapMode=TextServer.AutowrapMode.WordSmart,CustomMinimumSize=new Vector2(440,65),Text="库存未同步"};body.AddChild(status);
  status.AddThemeFontOverride("font",SourceFonts.Load("res://assets/ui/source/UTM CAFETA_98_04d2424978.ttf"));status.AddThemeFontSizeOverride("font_size",22);
  rows=new Label{CustomMinimumSize=new Vector2(440,320),ClipText=true,AutowrapMode=TextServer.AutowrapMode.Off};body.AddChild(rows);
  rows.AddThemeFontOverride("font",SourceFonts.Load("res://assets/ui/source/UTM CAFETA_98_04d2424978.ttf"));rows.AddThemeFontSizeOverride("font_size",20);
  var buttons=new HBoxContainer();body.AddChild(buttons);
  previous=new Button{Text="上一页"};next=new Button{Text="下一页"};refresh=new Button{Text="刷新（只读）"};
  foreach(var b in new[]{previous,next,refresh}){b.MouseFilter=MouseFilterEnum.Stop;buttons.AddChild(b);}
  previous.Pressed+=()=>{if(page>0)page--;Render();};next.Pressed+=()=>{page++;Render();};
  refresh.Pressed+=()=>{try{if(!Visible||!state.Observe(current())||state.Loading)return;request();}finally{Render();}};
 }
 public void Open(){page=0;Render();}
 public void Close(){state.Retire();Hide();close();}
 public override void _Process(double delta){if(source is not null&&Visible){try{state.Tick(current());}finally{Render();}}}
 public void Render()
 {
  var owner=current();var snapshot=state.Display(owner);
  Visible=state.IsOpen;if(!Visible)return;
  refresh.Disabled=state.Loading;
  string progress=state.Status switch{"Loading"=>"同步中（完整分页验证前不确认库存）","Rejected"=>"同步被拒绝","TimedOut"=>"同步超时","AwaitingWorld"=>"等待当前世界状态确认",_=>""};
  if(snapshot is null){status.Text=progress.Length>0?progress:"库存未同步";rows.Text="";rows.TooltipText="";previous.Disabled=true;next.Disabled=true;return;}
  int count=snapshot.Entries.Length;int pages=Math.Max(1,(count+PageSize-1)/PageSize);page=Math.Clamp(page,0,pages-1);
  var visibleRows=snapshot.Entries.Skip(page*PageSize).Take(PageSize).Select(e=>NewConfiguredInventoryItemProjection.FromConfirmedRow(e.RawKey,e.Quantity)).ToArray();
  int mapped=visibleRows.Count(e=>e.HasVerifiedDirectoryEntry);
  status.Text=(progress.Length>0?progress+"\n上次服务端确认：":"服务端已确认：")+(count==0?"背包为空":$"{count} 条库存；本页源名称映射 {mapped}/{visibleRows.Length}")+$"\n第 {page+1}/{pages} 页";
  // Label.Text is deliberately not RichTextLabel/BBCode; raw keys are literal.
  rows.Text=string.Join("\n",visibleRows.Select(e=>e.PlainLabel));
  rows.TooltipText=string.Join("\n",visibleRows.Select(e=>$"{e.PlainLabel}\n{e.SourceDescription}"));
  previous.Disabled=page==0;next.Disabled=page+1>=pages;
 }
}
