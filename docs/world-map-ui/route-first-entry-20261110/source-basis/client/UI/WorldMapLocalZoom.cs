namespace Jianxia2.Client.UI;

// NEW display-only fit-relative zoom, not an original default or movement rule.
public readonly record struct WorldMapLocalImageLayout(double ViewportWidth,double ViewportHeight,double CanvasWidth,double CanvasHeight);
public static class WorldMapLocalZoom
{
    // NEW fixed 11-step, fit-relative display rule. Original button increments
    // do not establish slider drag quantization or its actual startup scale.
    public const int MaxStep=10;
    public static int ClampStep(int step)=>Math.Clamp(step,0,MaxStep);
    public static int Shift(int step,int direction)=>Math.Clamp(ClampStep(step)+Math.Sign(direction),0,MaxStep);
    public static bool TryLayout(OriginalWorldMapLocalMap? map,double maxWidth,double maxHeight,int step,out WorldMapLocalImageLayout layout)
    {
        layout=default;
        if(map is null||map.Width<=0||map.Height<=0||!double.IsFinite(maxWidth)||!double.IsFinite(maxHeight)||maxWidth<=0||maxHeight<=0)return false;
        double fit=Math.Min(maxWidth/map.Width,maxHeight/map.Height);
        double width=map.Width*fit,height=map.Height*fit,scale=1+ClampStep(step)/10d;
        double canvasWidth=width*scale,canvasHeight=height*scale;
        if(!double.IsFinite(width)||!double.IsFinite(height)||!double.IsFinite(canvasWidth)||!double.IsFinite(canvasHeight)||
            width<=0||height<=0||canvasWidth<=0||canvasHeight<=0)return false;
        layout=new(width,height,canvasWidth,canvasHeight);return true;
    }

    // NEW display-only normalized viewport center. A fitted axis uses the
    // image center, not the center of blank space beyond the image.
    public static bool TryViewportCenter(double canvasWidth,double canvasHeight,double pageWidth,double pageHeight,
        double horizontal,double vertical,out WorldMapLocalScrollTarget ratio)
    {
        ratio=default;
        if(!ValidExtent(canvasWidth)||!ValidExtent(canvasHeight)||!ValidExtent(pageWidth)||!ValidExtent(pageHeight)||
            !double.IsFinite(horizontal)||!double.IsFinite(vertical)||horizontal<0||vertical<0||
            horizontal>Math.Max(0,canvasWidth-pageWidth)||vertical>Math.Max(0,canvasHeight-pageHeight))return false;
        ratio=new((horizontal+Math.Min(pageWidth,canvasWidth)/2)/canvasWidth,
            (vertical+Math.Min(pageHeight,canvasHeight)/2)/canvasHeight);return true;
    }

    public static bool TryRestoreViewportCenter(WorldMapLocalScrollTarget ratio,double canvasWidth,double canvasHeight,
        double pageWidth,double pageHeight,out WorldMapLocalScrollTarget target)
    {
        target=default;
        if(!ValidExtent(canvasWidth)||!ValidExtent(canvasHeight)||!ValidExtent(pageWidth)||!ValidExtent(pageHeight)||
            !double.IsFinite(ratio.Horizontal)||!double.IsFinite(ratio.Vertical)||
            ratio.Horizontal<0||ratio.Horizontal>1||ratio.Vertical<0||ratio.Vertical>1)return false;
        target=new(Math.Clamp(ratio.Horizontal*canvasWidth-pageWidth/2,0,Math.Max(0,canvasWidth-pageWidth)),
            Math.Clamp(ratio.Vertical*canvasHeight-pageHeight/2,0,Math.Max(0,canvasHeight-pageHeight)));return true;
    }
    private static bool ValidExtent(double value)=>double.IsFinite(value)&&value>0&&value<=int.MaxValue;

    // NEW explicit view centering. The caller supplies the actual scroll page
    // sizes after layout; this is not original automatic centering or movement.
    public static bool TryCenter(OriginalWorldMapLocalMap? map,double x,double z,
        double canvasWidth,double canvasHeight,double pageWidth,double pageHeight,out WorldMapLocalScrollTarget target)
    {
        target=default;
        if(map is null||!double.IsFinite(map.MinX)||!double.IsFinite(map.MinZ)||!double.IsFinite(map.MaxX)||!double.IsFinite(map.MaxZ)||
            !double.IsFinite(x)||!double.IsFinite(z)||x<map.MinX||x>map.MaxX||z<map.MinZ||z>map.MaxZ||
            !double.IsFinite(canvasWidth)||!double.IsFinite(canvasHeight)||!double.IsFinite(pageWidth)||!double.IsFinite(pageHeight)||
            canvasWidth<=0||canvasHeight<=0||canvasWidth>int.MaxValue||canvasHeight>int.MaxValue||pageWidth<=0||pageHeight<=0)return false;
        double spanX=map.MaxX-map.MinX,spanZ=map.MaxZ-map.MinZ;
        if(!double.IsFinite(spanX)||!double.IsFinite(spanZ)||spanX<=0||spanZ<=0)return false;
        double px=(x-map.MinX)/spanX*canvasWidth,pz=(1-(z-map.MinZ)/spanZ)*canvasHeight;
        double horizontal=Math.Clamp(px-pageWidth/2,0,Math.Max(0,canvasWidth-pageWidth));
        double vertical=Math.Clamp(pz-pageHeight/2,0,Math.Max(0,canvasHeight-pageHeight));
        if(!double.IsFinite(horizontal)||!double.IsFinite(vertical))return false;
        target=new(horizontal,vertical);return true;
    }

    // NEW static configuration-point preview only. Identity and selected map
    // are checked here; the View separately fences its current row generation.
    public static bool TryLocateEntity(WorldMapCatalog? catalog,uint selectedMapId,WorldMapCatalogNpc? row,
        OriginalWorldMapLocalMap? map,double canvasWidth,double canvasHeight,double pageWidth,double pageHeight,
        IReadOnlyCollection<uint>? allowedMaps,out WorldMapLocalEntityTarget target)
    {
        target=default;
        if(catalog is null||row is null||map is null||row.MapId!=selectedMapId||map.MapId!=selectedMapId||
            allowedMaps is not null&&!allowedMaps.Contains(selectedMapId)||
            !catalog.Npcs.Any(value=>ReferenceEquals(value,row))||
            !TryCenter(map,row.X,row.Z,canvasWidth,canvasHeight,pageWidth,pageHeight,out var scroll))return false;
        double pointX=(row.X-map.MinX)/(map.MaxX-map.MinX)*canvasWidth;
        double pointY=(1-(row.Z-map.MinZ)/(map.MaxZ-map.MinZ))*canvasHeight;
        target=new(pointX,pointY,scroll.Horizontal,scroll.Vertical);return true;
    }
}

// A static directory point and display offsets, not a live entity or target.
public readonly record struct WorldMapLocalEntityTarget(double X,double Y,double Horizontal,double Vertical);

// Offsets are display pixels, never world coordinates or a navigation request.
public readonly record struct WorldMapLocalScrollTarget(double Horizontal,double Vertical);
