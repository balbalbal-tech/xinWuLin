namespace Jianxia2.Server.GS.WalkStep;

/// <summary>Literal source table + finite binary32-distance quantizer. No trig regeneration.
/// Table bytes and relocation provenance are in the static evidence bundle.</summary>
public static class SourceDirectionMath
{
    private static readonly int[] X = [0,-100,-199,-297,-391,-482,-568,-649,-724,-791,-851,-903,-946,-979,-1004,-1019,-1024,-1019,-1004,-979,-946,-903,-851,-791,-724,-649,-568,-482,-391,-297,-199,-100,0,100,199,297,391,482,568,649,724,791,851,903,946,979,1004,1019,1024,1019,1004,979,946,903,851,791,724,649,568,482,391,297,199,100];
    private static readonly int[] Y = [1024,1019,1004,979,946,903,851,791,724,649,568,482,391,297,199,100,0,-100,-199,-297,-391,-482,-568,-649,-724,-791,-851,-903,-946,-979,-1004,-1019,-1024,-1019,-1004,-979,-946,-903,-851,-791,-724,-649,-568,-482,-391,-297,-199,-100,0,100,199,297,391,482,568,649,724,791,851,903,946,979,1004,1019];
    public static int XComponent(int direction) => X[CheckedDirection(direction)];
    public static int YComponent(int direction) => Y[CheckedDirection(direction)];
    private static int CheckedDirection(int direction) => direction is >=0 and <64 ? direction :
        throw new ArgumentOutOfRangeException(nameof(direction));
    public static int Quantize(int currentX, int currentY, int targetX, int targetY)
    {
        long dx=(long)targetX-currentX, dy=(long)targetY-currentY;
        if (dx is <=-4096 or >=4096 || dy is <=-4096 or >=4096)
            throw new ArgumentOutOfRangeException(nameof(targetX), "Finite squared distance must be below 2^24.");
        long squared=dx*dx+dy*dy;
        if (squared >= 1L<<24) throw new ArgumentOutOfRangeException(nameof(targetX));
        if (squared==0) return -1;
        // cvtsi2ss -> cvtps2pd -> sqrt -> cvttsd2si. The int->float conversion is
        // exact in our finite domain; explicit cast documents the recovered sequence.
        int distance=(int)Math.Sqrt((double)(float)(int)squared);
        if (distance==0) return -1;
        int q=checked((int)(dy*1024))/distance;
        return SelectDirectionFromQ(q, checked((int)dx));
    }
    public static int SelectDirectionFromQ(int q, int deltaX)
    {
        if (q is <-1024 or >1024) throw new ArgumentOutOfRangeException(nameof(q));
        int selected=-1;
        for (int i=0;i<32;i++) { if (Y[i]<q) break; selected=i; }
        if (selected<0) throw new InvalidOperationException("Finite table domain violated.");
        if (Y[selected]!=q && Y[selected]-q > q-Y[selected+1]) selected++;
        return deltaX>=0 && selected!=0 ? 64-selected : selected;
    }
}
