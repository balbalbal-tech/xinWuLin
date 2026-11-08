namespace Jianxia2.SourceComponents;
public readonly record struct DefendSeriesWrite(bool Written,int Before,int After,bool RefreshRequired);
public sealed partial class NonPlayerDefenseRefresh
{
    // Reached71377a AFTER the actual template lookup. Stops BEFORE609b7e.
    public DefendSeriesWrite WriteReachedDefendSeries(int incoming,int mode,byte observedTemplate4C)
    {
        int before=words[0x9b];
        int templateDefault=unchecked((sbyte)observedTemplate4C);
        int requested=incoming==7?0:incoming;
        bool write=mode!=0||(before==templateDefault&&requested!=templateDefault);
        if(write)words[0x9b]=mode!=0?templateDefault:requested;
        return new(write,before,words[0x9b],true);
    }
    // Exact selected loader field write, not the complete template loader.
    public static byte DefendSeriesByteFromReachedColumn3(int parsedColumn3)=>unchecked((byte)parsedColumn3);
}
