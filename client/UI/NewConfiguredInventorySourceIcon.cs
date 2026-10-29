using Godot;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.UI;

// Optional art for an already confirmed inventory row, never ownership or a
// click action. Unknown/partial keys have no icon. The raw key is not a path.
internal sealed record NewLoadedInventorySourceIcon(NewMobileItemIcon Source,ImageTexture Texture);
internal sealed class NewInventorySourceIconCache : IDisposable
{
 private readonly Dictionary<string,ImageTexture> textures=new(StringComparer.Ordinal);
 private bool disposed;
 internal NewLoadedInventorySourceIcon? Resolve(string rawKey)
 {
  if(disposed)throw new ObjectDisposedException(nameof(NewInventorySourceIconCache));
  if(!NewMobileItemDirectory.TryResolve(rawKey,out var entry)||entry is not{SourcePrototypeAndIconJoinVerified:true,Metadata:not null})return null;
  var icon=entry.Icon;
  if(!textures.TryGetValue(icon.Texture,out var texture))
  {
   SourceUiPngInput.RequirePath(icon.Texture);
   using var file=Godot.FileAccess.Open(icon.Texture,Godot.FileAccess.ModeFlags.Read);
   if(file is null)throw new InvalidDataException("inventory_source_icon_missing");
   ulong length=file.GetLength();if(length<33||length>SourceUiPngInput.MaximumBytes)throw new InvalidDataException("inventory_source_icon_byte_budget");
   byte[] bytes=file.GetBuffer((long)length);if((ulong)bytes.Length!=length||file.GetLength()!=length)throw new InvalidDataException("inventory_source_icon_changed_during_read");
   var size=SourceUiPngInput.RequireHeader(bytes);
   using var image=new Image();if(image.LoadPngFromBuffer(bytes)!=Error.Ok||image.IsEmpty()||image.GetWidth()!=size.Width||image.GetHeight()!=size.Height)throw new InvalidDataException("inventory_source_icon_decode");
   texture=ImageTexture.CreateFromImage(image)??throw new InvalidDataException("inventory_source_icon_texture");textures.Add(icon.Texture,texture);
  }
  if(icon.X<0||icon.Y<0||icon.Width<=0||icon.Height<=0||(long)icon.X+icon.Width>texture.GetWidth()||(long)icon.Y+icon.Height>texture.GetHeight()||
   icon.PaddingLeft<0||icon.PaddingTop<0||icon.PaddingRight<0||icon.PaddingBottom<0||
   (long)icon.Width+icon.PaddingLeft+icon.PaddingRight!=icon.LogicalWidth||(long)icon.Height+icon.PaddingTop+icon.PaddingBottom!=icon.LogicalHeight)
   throw new InvalidDataException("inventory_source_icon_region_or_padding");
  return new(icon,texture);
 }
 // The owning View must clear every icon Control before disposing this cache.
 public void Dispose()
 {
  if(disposed)return;disposed=true;
  foreach(var texture in textures.Values)if(GodotObject.IsInstanceValid(texture))texture.Dispose();
  textures.Clear();
 }
}
public partial class NewConfiguredInventorySourceIcon : Control
{
 private NewLoadedInventorySourceIcon? loaded;
 public override void _Ready(){MouseFilter=MouseFilterEnum.Ignore;ClipContents=true;Resized+=QueueRedraw;}
 internal void SetSource(NewLoadedInventorySourceIcon? value){loaded=value;QueueRedraw();}
 internal void Clear(){loaded=null;QueueRedraw();}
 public override void _Draw()
 {
  if(loaded is not{} value||!GodotObject.IsInstanceValid(value.Texture)||Size.X<=0||Size.Y<=0)return;
  var s=value.Source;float scale=Mathf.Min(Size.X/s.LogicalWidth,Size.Y/s.LogicalHeight);
  var origin=(Size-new Vector2(s.LogicalWidth,s.LogicalHeight)*scale)*.5f;
  var destination=new Rect2(origin+new Vector2(s.PaddingLeft,s.PaddingTop)*scale,new Vector2(s.Width,s.Height)*scale);
  DrawTextureRectRegion(value.Texture,destination,new Rect2(s.X,s.Y,s.Width,s.Height),Colors.White);
 }
}
