using System.Globalization;
namespace Jianxia2.Client.Networking.OrdinaryObjects;

// UnitIcon2D.ResetInternal appends received Unit.Level only for non-NPCs.
// The caller uses the pinned admitted prototype classification; this formatter
// neither invents a missing level nor changes the underlying received name.
public static class OrdinaryOverheadName
{
    public static string Format(string receivedName, int? receivedLevel, bool sourceNonNpc) =>
        sourceNonNpc && receivedLevel is > 0
            ? receivedName + "(" + receivedLevel.Value.ToString(CultureInfo.InvariantCulture) + ")"
            : receivedName;
}
