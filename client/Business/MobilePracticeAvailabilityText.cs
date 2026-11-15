using System.Text;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Display only. Never use prose or this version marker as learned/cast authority.
internal static class MobilePracticeAvailabilityText
{
    private const string Prefix="\nNEW-real-owner-skill-availability-";
    private const string Marker="\nNEW-real-owner-skill-availability-v1:\n";
    internal static string Read(OrdinaryCombatState? state)
    {
        if(state is not {Enabled:true,Saved:true,ContactKey:"yesou",
            PolicyId:"new-mobile-l2-practice-gs35-v1",CombatNamespace:"new-mobile-practice/gs35-v1"}||
            state.Provenance is not {} text||text.Length>4096)return "";
        int start=text.IndexOf(Marker,StringComparison.Ordinal);
        if(start<0||text.IndexOf(Prefix,StringComparison.Ordinal)!=start||
            text.IndexOf(Prefix,start+Prefix.Length,StringComparison.Ordinal)>=0)return "";
        string summary=text[(start+Marker.Length)..];
        if(string.IsNullOrWhiteSpace(summary)||summary.Length>768||Encoding.UTF8.GetByteCount(summary)>2048||
            summary.Any(c=>char.IsControl(c)&&c!='\n')||summary.IndexOfAny(['[',']','<','>'])>=0||
            summary.Contains("NpcName",StringComparison.Ordinal)||summary.Contains("PlayerName",StringComparison.Ordinal))return "";
        // The actual server v1 emits plain bounded prose. Reject formatting or
        // source-name substitutions rather than interpreting them as rich text.
        return summary;
    }
}
