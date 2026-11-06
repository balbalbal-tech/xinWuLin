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
}

// Offsets are display pixels, never world coordinates or a navigation request.
public readonly record struct WorldMapLocalScrollTarget(double Horizontal,double Vertical);
