using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;

namespace Jianxia2.Client.UI;

// A single, presentation-only lookup for bag, equipment slots and item details.
// Cache owns these textures; retained panels may reference but never dispose them.
internal static class CombatTestItemIcons
{
    private static readonly Dictionary<string,Texture2D> Textures=new(StringComparer.Ordinal);
    private static readonly Dictionary<string,AtlasTexture> Sprites=new(StringComparer.Ordinal);

    internal static Texture2D? Get(CombatTestItemSnapshot? item,out string diagnostic)
    {
        return Get(CombatTestItemIconCatalog.Find(item),out diagnostic);
    }

    // Exact original ItemPrototype.itemIconId for the six preview types.
    // Reuse atlas metadata/cache; never fabricate a CombatTestItemSnapshot.
    internal static Texture2D? GetMobile(uint itemTypeId,out string diagnostic)
    {
        int iconId=itemTypeId switch{1001=>10001,1010=>30597,2249=>32595,2171=>32578,2177=>32694,7595=>32872,_=>0};
        return Get(CombatTestItemIconCatalog.Items.SingleOrDefault(x=>x.IconId==iconId),out diagnostic);
    }

    private static Texture2D? Get(CombatTestItemIconIdentity? identity,out string diagnostic)
    {
        diagnostic="缺图：原物品图标未闭合";
        if(identity is null)return null;
        string key=identity.IconKey;
        if(Sprites.TryGetValue(key,out var cached))
        {diagnostic="原图标 "+key;return cached;}
        string path=identity.TexturePath;
        if(!Textures.TryGetValue(path,out var texture))
        {
            diagnostic="缺图：原纹理 "+path;
            try
            {
                var bytes=AssetFile.Read(ProjectSettings.GlobalizePath("res://"),path[6..],CancellationToken.None,8*1024*1024);
                using var image=new Image();
                if(image.LoadPngFromBuffer(bytes)!=Error.Ok)
                {diagnostic="缺图：原纹理解码失败 "+path;return null;}
                texture=ImageTexture.CreateFromImage(image);
            }
            catch(InvalidDataException e)
            {diagnostic="缺图：原纹理不可读 "+path+" ("+e.Message+")";return null;}
            Textures[path]=texture;
        }
        if(identity.X<0||identity.Y<0||identity.Width<=0||identity.Height<=0||
            identity.X+identity.Width>texture.GetWidth()||identity.Y+identity.Height>texture.GetHeight())
        {diagnostic="缺图：原图谱范围不匹配 "+key;return null;}
        // NGUI UISpriteData x/y already use top-left pixels; do not flip Y.
        var sprite=new AtlasTexture{Atlas=texture,
            Region=new Rect2(identity.X,identity.Y,identity.Width,identity.Height),
            Margin=new Rect2(identity.Left,identity.Top,identity.Left+identity.Right,identity.Top+identity.Bottom),
            FilterClip=true};
        Sprites[key]=sprite;diagnostic="原图标 "+key;return sprite;
    }
}
