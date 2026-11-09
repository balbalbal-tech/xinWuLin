namespace Jianxia2.SourceComponents;
public readonly record struct MissileCellLayerObservation(int? Raw170,byte? Overlay1570,byte? Overlay1170);
public readonly record struct MissileCellQuery(int Region,int CellX,int CellY);
public static class MissileCellProbe
{
    //6cf71c reached with explicit cell observations. Null is an unread/unknown layer.
    public static byte? Inspect(MissileCellLayerObservation layers,int u,int v)
    {
        if(layers.Raw170 is not int raw)return null;
        int value=raw&15,shape=(raw>>4)&15;
        bool clear=shape switch{2=>unchecked(u+v)>32,3=>u<v,4=>u>v,5=>unchecked(u+v)<=31,_=>false};
        if(clear)value=0;
        if(value!=0)return (byte)value;
        if(layers.Overlay1570 is not byte first)return null;
        if(first!=0)return 5;
        if(layers.Overlay1170 is not byte second)return null;
        return second!=0?(byte)4:(byte)0;
    }
}
