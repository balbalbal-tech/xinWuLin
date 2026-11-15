using System.Globalization;
namespace Jianxia2.Client.Business;

// Local text filter only; never a source of task or contact eligibility.
internal sealed class OrdinaryJournalSearch
{
    internal string Text { get; private set; } = "";
    internal bool Set(string? value)
    {
        string next=(value??"").Trim();if(next.Length>64)next=next[..64];
        if(next==Text)return false;Text=next;return true;
    }
    internal bool Matches(int taskId,string displayedTitle)
    {
        if(Text.Length==0)return true;
        if(Text[0]=='#')return Text.Length>1&&Text.AsSpan(1).ToArray().All(c=>c is >= '0' and <= '9')&&
            int.TryParse(Text.AsSpan(1),NumberStyles.None,CultureInfo.InvariantCulture,out int id)&&id==taskId;
        return displayedTitle.Contains(Text,StringComparison.OrdinalIgnoreCase);
    }
    internal void Clear()=>Text="";
}
