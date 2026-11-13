namespace Jianxia2.Client.Business;
public sealed record CombatTestSkillBinding(int SkillId, int Level);
public partial class BusinessMain
{
    private sealed record Pending(ushort Opcode, long Connection, long Authentication, uint Character);
    private bool Match(string id, ushort opcode, out Pending pending)
    {
        if (_pending.TryGetValue(id, out var found) && found.Opcode == opcode && found.Connection == _connectionGeneration && found.Authentication == _authenticationGeneration)
        { pending = found; return true; }
        pending = null!; return false;
    }
}
