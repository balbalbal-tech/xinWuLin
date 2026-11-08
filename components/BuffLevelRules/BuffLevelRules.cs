using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.SourceComponents;
public enum BuffRuleLoadStop { EndOfGroups, InvalidSkill }
public sealed class BuffLevelRules
{
    private readonly HashSet<int> keys=new();
    public bool Contains(int key)=>keys.Contains(key);
    public int Count=>keys.Count;
    // Reached third loop6c398e, preserving prior map contents, no generic INI emulation.
    public BuffRuleLoadStop AppendReachedGroups(Func<int,IReadOnlyList<int>?> readGroup,Func<int,int> containsSkill5d740e)
    {
        for(int index=0;;index++)
        {
            var group=readGroup(index);
            if(group is null||group.Count==0)return BuffRuleLoadStop.EndOfGroups;
            if(group.Count>16)throw new ArgumentException("NEW observed native reader capacity16.");
            for(int i=0;i<group.Count;i++)if(containsSkill5d740e(group[i])==0)return BuffRuleLoadStop.InvalidSkill;
            for(int i=0;i<group.Count;i++)keys.Add(group[i]);
        }
    }
    public bool RequiresComparison(int skill,Func<int,int> family6166da)
    {int family=family6166da(skill);return keys.Contains(family==0?skill:family);}
    // Closed fixed-resource domain; not a claim to reproduce arbitrary native INI parsing.
    public BuffRuleLoadStop AppendPinnedOriginal(ReadOnlySpan<byte> bytes,Func<int,int> containsSkill5d740e)
    {
        if(Convert.ToHexString(SHA256.HashData(bytes))!="EF6905A82FF8C7482605866933A6061DA963EAEEFFE49688FBF6DB35D807FE50")throw new ArgumentException("Pinned original skill_mutex.ini required.");
        var lines=Encoding.ASCII.GetString(bytes).Split("\r\n");
        int section=Array.IndexOf(lines,"[BuffLevelRules]");
        string text=lines[section+1];const string prefix="SkillSet0=";
        if(!text.StartsWith(prefix,StringComparison.Ordinal))throw new InvalidDataException();
        int[] group=text[prefix.Length..].Split(',').Select(int.Parse).ToArray();
        return AppendReachedGroups(i=>i==0?group:null,containsSkill5d740e);
    }
}
