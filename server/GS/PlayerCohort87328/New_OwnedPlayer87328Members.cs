using System.Runtime.ExceptionServices;
namespace Jianxia2.Server.GS.Actors;
public sealed class New_Player87328CohortCleanupException : Exception
{
    readonly New_OwnedPlayer87328Members owner;
    internal New_Player87328CohortCleanupException(New_OwnedPlayer87328Members owner, Exception error) : base("NEW retained cohort cleanup", error) { this.owner = owner; }
    public void New_RetryCleanup() => owner.Dispose();
}
/// <summary>Three real independent members in original order. Not a Player prefix/root or ready slot.</summary>
public sealed class New_OwnedPlayer87328Members : IDisposable
{
    readonly Recovered_Player87328Member?[] members = new Recovered_Player87328Member?[3];
    readonly int[] releases = new int[3];
    int completed, released;
    New_Player87328Stage stage;
    internal Action<New_OwnedPlayer87328Members, New_Player87328CohortPoint, int>? Fault;
    private New_OwnedPlayer87328Members() { }
    public int ConstructedMembers => completed;
    public New_Player87328Stage Stage => stage;
    public int LiveHeldMembers => members.Count(x => x is not null);
    public static New_OwnedPlayer87328Members New_ConstructSourceOrder() => Construct(null);
    static New_OwnedPlayer87328Members Construct(Action<New_OwnedPlayer87328Members, New_Player87328CohortPoint, int>? fault)
    {
        var owner = new New_OwnedPlayer87328Members { Fault = fault };
        try
        {
            for (int i = 0; i < 3; i++)
            {
                fault?.Invoke(owner, New_Player87328CohortPoint.BeforeMember, i);
                owner.members[i] = i switch { 0 => Recovered_Player87328Member.Recovered_ConstructAt4f2a98(), 1 => Recovered_Player87328Member.Recovered_ConstructAtA2491c(), _ => Recovered_Player87328Member.Recovered_ConstructAtA3cfa4() };
                owner.completed++; fault?.Invoke(owner, New_Player87328CohortPoint.AfterMember, i);
            }
            fault?.Invoke(owner, New_Player87328CohortPoint.BeforePublication, 3); return owner;
        }
        catch (Exception operation)
        {
            try { owner.Dispose(); } catch (Exception cleanup) { throw new AggregateException("NEW operation then cohort cleanup", operation, cleanup); }
            ExceptionDispatchInfo.Capture(operation).Throw(); throw;
        }
    }
    internal void EnsureLive() { if (stage != New_Player87328Stage.Live) throw new ObjectDisposedException(nameof(New_OwnedPlayer87328Members)); }
    public Recovered_Player87328View BorrowView(int index)
    { EnsureLive(); if (index < 0 || index >= completed) throw new ArgumentOutOfRangeException(nameof(index)); return new(members[index]!, this); }
    public int[] CopyCleanupOffsets() => releases[..released];
    public void Dispose()
    {
        if (stage == New_Player87328Stage.Disposed) return; stage = New_Player87328Stage.CleanupIncomplete;
        List<Exception>? errors = null;
        for (int i = completed - 1; i >= 0; i--)
        {
            if (members[i] is not { } member) continue;
            try { member.Dispose(); members[i] = null; releases[released++] = member.SourcePlayerOffset; Fault?.Invoke(this, New_Player87328CohortPoint.AfterRelease, i); }
            catch (Exception error) { (errors ??= []).Add(error); }
        }
        stage = members.Any(x => x is not null) ? New_Player87328Stage.CleanupIncomplete : New_Player87328Stage.Disposed; Fault = null;
        if (errors is not null)
        {
            Exception error = errors.Count == 1 ? errors[0] : new AggregateException("NEW reverse-order cleanup errors", errors);
            if (stage == New_Player87328Stage.CleanupIncomplete) throw new New_Player87328CohortCleanupException(this, error);
            ExceptionDispatchInfo.Capture(error).Throw();
        }
    }
    internal Recovered_Player87328Member? HeldForTest(int index) => members[index];
    internal static New_OwnedPlayer87328Members New_TestConstruct(Action<New_OwnedPlayer87328Members, New_Player87328CohortPoint, int> fault) => Construct(fault);
}
internal enum New_Player87328CohortPoint { BeforeMember, AfterMember, BeforePublication, AfterRelease }
