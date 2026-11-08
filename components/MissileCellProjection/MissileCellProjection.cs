namespace Jianxia2.SourceComponents;
public readonly record struct MissileCellFields(int Region90,int Cell94,int Cell98,int Fraction9c,int FractionA0);
public enum CellProjectionBoundary { ReturnZero, SelectorUnavailable, RelativeBranch, ReturnOneWithoutWrite, RegionResolution }
public readonly record struct MissileCellProjectionResult(CellProjectionBoundary Boundary,MissileCellFields? Locals);
/// <summary>e26cbe normal-branch local arithmetic up to e26eb3. Not a position commit.</summary>
public static class MissileCellProjection
{
    public static MissileCellProjectionResult Inspect(MissileCellFields observed,int? observedSelector21,int dx,int dy)
    {
        if(observed.Region90<0)return new(CellProjectionBoundary.ReturnZero,null);
        if(observedSelector21 is not int selector)return new(CellProjectionBoundary.SelectorUnavailable,null);
        if(selector!=0)return new(CellProjectionBoundary.RelativeBranch,null);
        if(dx==0&&dy==0)return new(CellProjectionBoundary.ReturnOneWithoutWrite,null);
        unchecked
        {
            int x=observed.Fraction9c+dx,y=observed.FractionA0+dy;
            int cx=observed.Cell94,cy=observed.Cell98;
            if(x<0){cx--;x+=32768;}else if(x>32768){cx++;x-=32768;}
            if(y<0){cy--;y+=32768;}else if(y>32768){cy++;y-=32768;}
            return new(CellProjectionBoundary.RegionResolution,new(observed.Region90,cx,cy,x,y));
        }
    }
}
