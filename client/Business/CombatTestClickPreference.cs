namespace Jianxia2.Client.Business;
// Local next-click preference only. No slot, pending, gate or learned-state mutation.
internal sealed class CombatTestClickPreference
{
    private CombatTestSkillBookSnapshot? _snapshot;
    private long _epoch;
    private string _context="";
    private CombatTestSkillBinding? _binding;
    internal CombatTestSkillBinding? Current(CombatTestSkillBook book,string context)
    {
        if(string.IsNullOrEmpty(context)||context!=_context||!book.Ready||book.Epoch!=_epoch||!ReferenceEquals(book.Snapshot,_snapshot))Clear();
        return _binding;
    }
    internal bool Set(CombatTestSkillBook book,long epoch,CombatTestSkillView expected,int level,string context)
    {
        if(string.IsNullOrEmpty(context)||!book.Ready||book.Epoch!=epoch||!ReferenceEquals(book.Skill(expected.SkillId),expected)||
            !CombatTestLearnedDirectory.CanCastAtCurrentTarget(expected,level))return false;
        _snapshot=book.Snapshot;_epoch=epoch;_context=context;_binding=new(expected.SkillId,level);return true;
    }
    internal void Clear(){_snapshot=null;_epoch=-1;_binding=null;_context="";}
}
