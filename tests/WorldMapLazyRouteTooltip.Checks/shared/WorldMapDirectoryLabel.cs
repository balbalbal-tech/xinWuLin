namespace Jianxia2.Client.UI;

// NEW read-only directory label. Current location and viewed detail are distinct.
// This projection neither selects a map nor grants movement/travel permission.
public static class WorldMapDirectoryLabel
{
    public static string Format(uint mapId,string name,uint currentMapId,uint selectedMapId,bool detail)
    {
        string prefix=mapId==currentMapId?"● ":"";
        if(detail&&mapId==selectedMapId)prefix+="[正在查看] ";
        return prefix+name+"  ["+mapId+"]";
    }
}
