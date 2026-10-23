using System.Globalization;
namespace Jianxia2.Shared;

// Syntax only. The Host must additionally resolve the exact deployed catalog.
// This is not permission to issue an item or an original GS action protocol.
public static class ConfiguredEquipmentGrantAction
{
    public const string Prefix = "grant-configured-item:";
    public const int MaximumSelections = 32;
    public static string ForSource(int genre,int detail,int particular)
    {
        if(genre<0||detail<0||particular<0)throw new ArgumentOutOfRangeException(nameof(genre));
        return Prefix+genre.ToString(CultureInfo.InvariantCulture)+"/"+detail.ToString(CultureInfo.InvariantCulture)+"/"+particular.ToString(CultureInfo.InvariantCulture);
    }
    public static bool TryParse(string? action,out int genre,out int detail,out int particular)
    {
        genre=detail=particular=0;
        if(action is null||action.Length>64||!action.StartsWith(Prefix,StringComparison.Ordinal))return false;
        var cells=action[Prefix.Length..].Split('/');
        return cells.Length==3&&Number(cells[0],out genre)&&Number(cells[1],out detail)&&Number(cells[2],out particular);
    }
    private static bool Number(string cell,out int value)=>int.TryParse(cell,NumberStyles.None,CultureInfo.InvariantCulture,out value)&&value>=0&&value.ToString(CultureInfo.InvariantCulture)==cell;
}
