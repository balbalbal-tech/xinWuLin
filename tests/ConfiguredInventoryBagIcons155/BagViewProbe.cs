using Godot;
using System.Collections.Immutable;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
public partial class BagViewProbe:Node
{
 private readonly List<string> checks=[];private SubViewport viewport=null!;private string output="";private int worldClicks;
 private void Check(bool value,string name){if(!value)throw new InvalidDataException(name);checks.Add(name);GD.Print("PASS "+name);}
 private async Task Frames(int n=3){for(int i=0;i<n;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 private static Rect2 Rect(Control c)=>c.GetGlobalTransform()*new Rect2(Vector2.Zero,c.Size);
 private static T Field<T>(object target,string name)=>(T)target.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(target)!;
 private async Task Click(Vector2 at){viewport.PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);await Frames();viewport.PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();viewport.PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();}
 public override async void _Ready()
 {
  try
  {
   output=OS.GetEnvironment("BAG_VIEW_OUTPUT");if(output=="")throw new InvalidDataException("output_required");
   Check(typeof(NewConfiguredSourceInventoryView).Assembly.ManifestModule.ModuleVersionId.ToString()==RequiredMvid("BAG_VIEW_CLIENT_MVID"),"actual_new_client_mvid");
   Check(typeof(NewConfiguredInventoryRead).Assembly.ManifestModule.ModuleVersionId.ToString()==RequiredMvid("BAG_VIEW_SHARED_MVID"),"actual_new_shared_mvid");
   viewport=new SubViewport{Size=new Vector2I(1440,900),Disable3D=true,GuiDisableInput=false,HandleInputLocally=true,RenderTargetUpdateMode=SubViewport.UpdateMode.Always};AddChild(viewport);var canvas=new CanvasLayer();viewport.AddChild(canvas);var world=new ColorRect{Color=Colors.DarkSlateGray,MouseFilter=Control.MouseFilterEnum.Stop};canvas.AddChild(world);world.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);world.GuiInput+=e=>{if(e is InputEventMouseButton{ButtonIndex:MouseButton.Left,Pressed:true})worldClicks++;};
   foreach(var size in new[]{new Vector2I(1440,900),new Vector2I(1280,720),new Vector2I(1920,1080)})
   {
    viewport.Size=size;string tag=$"{size.X}x{size.Y}";var clock=new TestClock();var state=new NewConfiguredInventoryReadClientState(clock);var transport=new object();NewInventoryClientOwner? owner=new(transport,1,1,new("fixture-character",101,1,1,1));int requests=0,closed=0;NewInventoryReadRequest? pending=null;
    var view=new NewConfiguredSourceInventoryView();canvas.AddChild(view);view.Configure(state,()=>owner,()=>{requests++;pending=state.Refresh(owner!);},()=>closed++);var source=view.GetChildren().OfType<SourcePrefabView>().Single();var bag=source.Object("$MainBagForm?")!;var close=source.At<Button>("$MainBagForm?/topRightBtns/$CloseBtn")!;
    var status=Field<Label>(view,"status");var rows=Field<Label>(view,"rows");var refresh=Field<Button>(view,"refresh");var next=Field<Button>(view,"next");var previous=Field<Button>(view,"previous");
    var icons=Field<List<NewConfiguredInventorySourceIcon>>(view,"rowIcons");int draws=0;foreach(var icon in icons)icon.Draw+=()=>draws++;
    state.Activate(owner,NewConfiguredInventoryRead.Mode);view.Open();await Frames(6);
    Check(source.SourceNodeCount==273&&bag is not null&&close is not null,tag+"_original_bag273_and_close");
    Check(bag.GetChildren().OfType<Control>().Where(c=>c.HasMeta("unity_name")&&c.GetMeta("unity_name").AsString() is "panel" or "right").Count()==2&&bag.GetChildren().OfType<Control>().Where(c=>c.HasMeta("unity_name")&&c.GetMeta("unity_name").AsString() is "panel" or "right").All(c=>!c.IsVisibleInTree()),tag+"_sample_slots_and_currency_hidden");
    Check(view.Visible&&status.Text=="库存未同步"&&rows.Text=="",tag+"_unknown_not_empty");
    Check(icons.Count==12&&icons.All(i=>!i.Visible&&Field<object?>(i,"loaded") is null)&&Field<object?>(view,"iconCache") is null,tag+"_unknown_has_no_icons_or_cache");
    int before=worldClicks;await Click(Rect(refresh).GetCenter());Check(requests==1&&state.Loading&&worldClicks==before,tag+"_refresh_once_loading_no_world");
    await Click(Rect(refresh).GetCenter());Check(requests==1&&worldClicks==before,tag+"_loading_disables_second_refresh");
    void Deliver(ImmutableArray<NewInventoryReadRow> entries,long revision)
    {
     var scope=new NewInventoryReadScope(owner!.Source.CharacterId,101,1,1,1,revision,new string((char)('a'+revision),64),NewConfiguredInventoryRead.InventorySha256(entries));var reply=new NewInventoryReadReply(1,NewConfiguredInventoryRead.Mode,pending!.RequestId,pending.Owner,"Page","ok",scope,new(entries.Length,0,1,entries));if(!state.Receive(new(transport,1,1),owner,true,NewConfiguredInventoryRead.EncodeReply(reply)))throw new InvalidDataException("fixture_reply_not_accepted");view.Render();
    }
    Deliver([],1);await Frames();Check(status.Text.Contains("服务端已确认：背包为空")&&rows.Text=="",tag+"_complete_empty_confirmed");
    Check(icons.All(i=>!i.Visible&&Field<object?>(i,"loaded") is null),tag+"_confirmed_empty_has_no_icons");
    await Click(Rect(refresh).GetCenter());Check(state.Loading&&status.Text.Contains("上次服务端确认：")&&status.Text.Contains("背包为空"),tag+"_loading_marks_previous_snapshot");
    var rejected=new NewInventoryReadReply(1,NewConfiguredInventoryRead.Mode,pending!.RequestId,pending.Owner,"Rejected","not_ready");state.Receive(new(transport,1,1),owner,true,NewConfiguredInventoryRead.EncodeReply(rejected));view.Render();await Frames();Check(status.Text.Contains("同步被拒绝")&&status.Text.Contains("上次服务端确认："),tag+"_rejected_not_fresh_empty");
    await Click(Rect(refresh).GetCenter());var entries=Enumerable.Range(0,13).Select(i=>new NewInventoryReadRow($"{i:D2}[color=red]原始键[/color]",i+1)).ToImmutableArray();Deliver(entries,2);await Frames();Check(rows.GetClass()=="Label"&&rows.Text.Contains("[color=red]原始键[/color]")&&status.Text.Contains("本页源名称映射 0/12"),tag+"_opaque_plain_text_not_item_names");
    Check(rows.Text.Split('\n').Length==12&&new Rect2(Vector2.Zero,new Vector2(size.X,size.Y)).Encloses(Rect(rows)),tag+"_twelve_rows_control_bounds");
    Check(icons.All(i=>!i.Visible&&Field<object?>(i,"loaded") is null),tag+"_opaque_twelve_do_not_guess_icons");
    await Click(Rect(next).GetCenter());Check(rows.Text==entries[12].RawKey+" × 13"&&worldClicks==before,tag+"_next_thirteenth_no_world");
    Check(icons.All(i=>!i.Visible&&Field<object?>(i,"loaded") is null),tag+"_opaque_next_page_clears_all_icons");
    await Click(Rect(previous).GetCenter());Check(rows.Text.Split('\n').Length==12&&rows.Text.StartsWith(entries[0].RawKey)&&worldClicks==before,tag+"_previous_twelve_no_world");
    Check(rows.TooltipText.Contains(entries[0].RawKey)&&rows.TooltipText.Contains("未映射库存键")&&status.Text.EnumerateRunes().Where(r=>!char.IsWhiteSpace((char)r.Value)).All(r=>status.GetThemeFont("font").HasChar(r.Value)),tag+"_tooltip_literal_chinese_font");
    await Click(Rect(refresh).GetCenter());Check(state.Loading&&status.Text.Contains("上次服务端确认：")&&rows.Text.StartsWith(entries[0].RawKey),tag+"_directory_refresh_retains_prior_opaque_snapshot");
    var named=new[]{new NewInventoryReadRow("NEW-mobile-item-v1:1011",1),new NewInventoryReadRow("NEW-mobile-item-v1:1084",2),new NewInventoryReadRow("NEW-mobile-item-v1:31509",1000),new NewInventoryReadRow("NEW-mobile-item-v1:34546",4),new NewInventoryReadRow("NEW-mobile-item-v1:34901",7),new NewInventoryReadRow("opaque[color=red]未知[/color]",int.MaxValue)}.OrderBy(e=>e.RawKey,StringComparer.Ordinal).ToImmutableArray();
    Deliver(named,3);await Frames();
    Check(rows.Text.Split('\n').Length==6&&status.Text.Contains("本页源名称映射 5/6"),tag+"_confirmed_mixed_six_rows_five_mapped");
    Check(rows.Text.Contains("兔尾 × 1000")&&rows.Text.Contains("窝头 × 4"),tag+"_actual_source_names_rabbit_tail_and_food");
    Check(rows.Text.Contains("兔尾 × 1000")&&rows.TooltipText.Contains("源叠加字段 999"),tag+"_quantity_above_source_stack_not_clamped");
    Check(rows.TooltipText.Contains("源叠加字段 0")&&rows.TooltipText.Contains("不是当前格子数或可操作权限"),tag+"_zero_stack_metadata_not_action_permission");
    Check(rows.Text.Contains("判官笔 × 1")&&rows.Text.Contains("判官笔 × 2")&&rows.TooltipText.Contains("来源类型 1011")&&rows.TooltipText.Contains("来源类型 1084"),tag+"_same_name_variants_remain_two_rows");
    Check(rows.GetClass()=="Label"&&rows.Text.Contains("opaque[color=red]未知[/color] × 2147483647"),tag+"_mixed_unknown_key_plain_and_quantity_exact");
    Check(rows.TooltipText.Contains("库存键：NEW-mobile-item-v1:31509")&&rows.TooltipText.Contains("未映射库存键"),tag+"_tooltip_preserves_known_and_unknown_key_provenance");
    Check(rows.Text.EnumerateRunes().Where(r=>!char.IsWhiteSpace((char)r.Value)).All(r=>rows.GetThemeFont("font").HasChar(r.Value)),tag+"_mapped_text_theme_font_glyph_coverage");
    Check(state.Display(owner)!.Entries.SequenceEqual(named)&&next.Disabled&&previous.Disabled,tag+"_render_does_not_mutate_confirmed_inventory");
    var firstCache=Field<object>(view,"iconCache");var firstTextures=Field<Dictionary<string,ImageTexture>>(firstCache,"textures").Values.ToArray();
    Check(icons.Take(5).All(i=>i.IsVisibleInTree()&&Field<object?>(i,"loaded") is not null)&&icons.Skip(5).All(i=>!i.Visible&&Field<object?>(i,"loaded") is null),tag+"_five_verified_rows_only_have_icons");
    Check(firstTextures.Length>0&&firstTextures.All(t=>GodotObject.IsInstanceValid(t)&&t.GetWidth()>0&&t.GetHeight()>0),tag+"_real_png_atlas_textures_live");
    Check(icons.All(i=>i.MouseFilter==Control.MouseFilterEnum.Ignore)&&icons.Take(5).All(i=>new Rect2(Vector2.Zero,new Vector2(size.X,size.Y)).Encloses(Rect(i))),tag+"_icon_controls_bounds_and_mouse_ignore");
    int oldDraws=draws;foreach(var icon in icons.Take(5))icon.QueueRedraw();await Frames(5);Check(draws>=oldDraws+5,tag+"_five_actual_native_draw_signals");
    view.Render();await Frames();Check(ReferenceEquals(firstCache,Field<object>(view,"iconCache"))&&firstTextures.SequenceEqual(Field<Dictionary<string,ImageTexture>>(firstCache,"textures").Values),tag+"_same_owner_rerender_reuses_cache");
    int beforeIconRequest=requests,beforeIconWorld=worldClicks;await Click(Rect(icons[0]).GetCenter());Check(requests==beforeIconRequest&&worldClicks==beforeIconWorld&&state.Display(owner)!.Entries.SequenceEqual(named),tag+"_icon_click_no_request_no_world_no_inventory_change");
    await Click(Rect(refresh).GetCenter());clock.Advance(10001);await Frames();Check(state.Status=="TimedOut"&&status.Text.Contains("同步超时")&&status.Text.Contains("上次服务端确认："),tag+"_view_tick_timeout_preserves_marked_snapshot");
    Check(ReferenceEquals(firstCache,Field<object>(view,"iconCache"))&&icons.Take(5).All(i=>i.Visible)&&status.Text.Contains("上次服务端确认："),tag+"_timeout_icons_are_explicitly_last_confirmed");
    int prior=requests;owner=owner with{Source=owner.Source with{CharacterId="other-character"}};await Click(Rect(refresh).GetCenter());Check(requests==prior&&!state.IsOpen&&!view.Visible,tag+"_changed_owner_cannot_refresh_old_window");
    Check(Field<object?>(view,"iconCache") is null&&icons.All(i=>!i.Visible&&Field<object?>(i,"loaded") is null)&&firstTextures.All(t=>!GodotObject.IsInstanceValid(t)),tag+"_owner_change_clears_controls_and_disposes_textures");
    state.Activate(owner,NewConfiguredInventoryRead.Mode);view.Open();await Frames();await Click(Rect(refresh).GetCenter());Deliver(named,1);await Frames();var reopenedCache=Field<object>(view,"iconCache");var reopenedTextures=Field<Dictionary<string,ImageTexture>>(reopenedCache,"textures").Values.ToArray();Check(!ReferenceEquals(firstCache,reopenedCache)&&reopenedTextures.All(GodotObject.IsInstanceValid)&&icons.Take(5).All(i=>i.Visible),tag+"_reopened_owner_gets_new_live_cache");
    await Click(Rect(close).GetCenter());Check(closed==1&&!state.IsOpen&&!view.Visible,tag+"_original_close_retires_once");
    Check(Field<object?>(view,"iconCache") is null&&icons.All(i=>Field<object?>(i,"loaded") is null)&&reopenedTextures.All(t=>!GodotObject.IsInstanceValid(t)),tag+"_close_clears_controls_before_cache_retirement");
    int outside=worldClicks;await Click(new Vector2(40,size.Y-40));Check(worldClicks==outside+1,tag+"_closed_modal_restores_world_input");
    var textures=Field<Dictionary<string,Texture2D>>(source,"_textures");Check(textures.Count>0&&textures.Values.All(t=>t is ImageTexture)&&(!Directory.Exists(ProjectSettings.GlobalizePath("res://.godot/imported"))||!Directory.EnumerateFiles(ProjectSettings.GlobalizePath("res://.godot/imported"),"*.ctex",SearchOption.AllDirectories).Any()),tag+"_actual_raw_textures_no_ctex");
    state.Activate(owner,NewConfiguredInventoryRead.Mode);view.Open();await Frames();await Click(Rect(refresh).GetCenter());
    var thirteen=Enumerable.Range(1001,11).Concat(new[]{1084,21001}).Select(id=>new NewInventoryReadRow("NEW-mobile-item-v1:"+id,9)).OrderBy(e=>e.RawKey,StringComparer.Ordinal).ToImmutableArray();Deliver(thirteen,1);await Frames();
    bool Matches(NewConfiguredInventorySourceIcon icon,NewInventoryReadRow row){var loaded=Field<object?>(icon,"loaded");return loaded is not null&&NewMobileItemDirectory.TryResolve(row.RawKey,out var description)&&Equals(loaded.GetType().GetProperty("Source")!.GetValue(loaded),description!.Icon);}
    var pagedCache=Field<object>(view,"iconCache");Check(icons.Count==12&&icons.Select((icon,i)=>icon.Visible&&Matches(icon,thirteen[i])).All(x=>x)&&status.Text.Contains("本页源名称映射 12/12"),tag+"_mapped_page_twelve_exact_source_bindings");
    await Click(Rect(next).GetCenter());Check(icons[0].Visible&&Matches(icons[0],thirteen[12])&&icons.Skip(1).All(i=>!i.Visible&&Field<object?>(i,"loaded") is null)&&rows.Text.Split('\n').Length==1,tag+"_mapped_thirteenth_page_clears_eleven_old_bindings");
    await Click(Rect(previous).GetCenter());Check(ReferenceEquals(pagedCache,Field<object>(view,"iconCache"))&&icons.Select((icon,i)=>icon.Visible&&Matches(icon,thirteen[i])).All(x=>x),tag+"_mapped_previous_page_reuses_owned_cache");
    var pagedTextures=Field<Dictionary<string,ImageTexture>>(pagedCache,"textures").Values.ToArray();await Click(Rect(close).GetCenter());Check(pagedTextures.All(t=>!GodotObject.IsInstanceValid(t))&&Field<object?>(view,"iconCache") is null,tag+"_mapped_paging_close_retires_all_textures");
    NewMobileItemDirectory.TryResolve(thirteen[0].RawKey,out var firstDescription);string privateAtlas=ProjectSettings.GlobalizePath(firstDescription!.Icon.Texture);string privateRoot=ProjectSettings.GlobalizePath("res://");if(!Path.GetFullPath(privateAtlas).StartsWith(Path.GetFullPath(privateRoot),StringComparison.Ordinal))throw new InvalidDataException("private_fixture_asset_required");byte[] originalPng=File.ReadAllBytes(privateAtlas);
    try
    {
     // Only this fixture's copied asset, never the source repository. Fail the
     // PNG signature before any native decoder call; finally always restores.
     File.WriteAllBytes(privateAtlas,new byte[33]);state.Activate(owner,NewConfiguredInventoryRead.Mode);view.Open();await Frames();await Click(Rect(refresh).GetCenter());Deliver([thirteen[0]],1);await Frames();Check(rows.Text==firstDescription.Metadata!.Name+" × 9"&&status.Text.Contains("1 个来源图标资源不可用")&&icons.All(i=>!i.Visible)&&state.Display(owner)!.Entries.SequenceEqual(new[]{thirteen[0]}),tag+"_bad_png_preserves_confirmed_name_quantity_and_reports_art");
    }
    finally{File.WriteAllBytes(privateAtlas,originalPng);}
    view.Render();await Frames();Check(icons.All(i=>!i.Visible)&&status.Text.Contains("图标资源不可用")&&Field<HashSet<string>>(view,"unavailableIconAtlases").Count==1,tag+"_restored_png_not_retried_inside_failed_cache_lifetime");
    await Click(Rect(close).GetCenter());Check(Field<HashSet<string>>(view,"unavailableIconAtlases").Count==0&&Field<object?>(view,"iconCache") is null,tag+"_close_resets_failed_art_cache");
    state.Activate(owner,NewConfiguredInventoryRead.Mode);view.Open();await Frames();await Click(Rect(refresh).GetCenter());Deliver([thirteen[0]],1);await Frames();int restoredDraws=draws;icons[0].QueueRedraw();await Frames();Check(icons[0].Visible&&Matches(icons[0],thirteen[0])&&draws>restoredDraws&&!status.Text.Contains("图标资源不可用"),tag+"_reopen_restored_png_binds_and_draws_without_inventory_change");
    var recoveredTextures=Field<Dictionary<string,ImageTexture>>(Field<object>(view,"iconCache"),"textures").Values.ToArray();await Click(Rect(close).GetCenter());Check(recoveredTextures.All(t=>!GodotObject.IsInstanceValid(t))&&icons.All(i=>Field<object?>(i,"loaded") is null),tag+"_recovered_art_close_clears_and_disposes");
    view.QueueFree();await Frames();
   }
   File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Controlled actual native Bag View only; not Main/TCP/server inventory/raster/Windows"}));GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr(e);if(output!="")File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="FAIL",checks,error=e.ToString()}));GetTree().Quit(1);}
 }
 private static string RequiredMvid(string key){string value=OS.GetEnvironment(key);if(!Guid.TryParseExact(value,"D",out var parsed))throw new InvalidDataException("frozen_actual_mvid_required:"+key);return parsed.ToString();}
 private sealed class TestClock:TimeProvider{private long now=1;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>now;public void Advance(long milliseconds)=>now+=milliseconds;}
}
