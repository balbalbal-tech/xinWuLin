using System.Runtime.ExceptionServices;
namespace Jianxia2.Server.GS.Actors;
public sealed class New_Player875a8CohortCleanupException : Exception
{
    readonly New_OwnedPlayer875a8Members owner;
    internal New_Player875a8CohortCleanupException(New_OwnedPlayer875a8Members owner, Exception error) : base("NEW retained cohort cleanup", error) { this.owner = owner; }
    public void New_RetryCleanup() => owner.Dispose();
}
/// <summary>Three real independent members in original order. Not a Player prefix/root or ready slot.</summary>
public sealed class New_OwnedPlayer875a8Members : IDisposable
{
    readonly Recovered_Player875a8Member?[] members = new Recovered_Player875a8Member?[3];
    readonly int[] releases = new int[3];
    int completed, released;
    New_Player875a8Stage stage;
    internal Action<New_OwnedPlayer875a8Members, New_Player875a8CohortPoint, int>? Fault;
    private New_OwnedPlayer875a8Members() { }
    public int ConstructedMembers => completed;
    public New_Player875a8Stage Stage => stage;
    public int LiveHeldMembers => members.Count(x => x is not null);
    public static New_OwnedPlayer875a8Members New_ConstructSourceOrder() => Construct(null);
    static New_OwnedPlayer875a8Members Construct(Action<New_OwnedPlayer875a8Members, New_Player875a8CohortPoint, int>? fault)
    {
        var owner = new New_OwnedPlayer875a8Members { Fault = fault };
        try
        {
            for (int i = 0; i < 3; i++)
            {
                fault?.Invoke(owner, New_Player875a8CohortPoint.BeforeMember, i);
                owner.members[i] = i switch { 0 => Recovered_Player875a8Member.Recovered_ConstructAt4f367a(), 1 => Recovered_Player875a8Member.Recovered_ConstructAtA83328(), _ => Recovered_Player875a8Member.Recovered_ConstructAt4f2e1e() };
                owner.completed++; fault?.Invoke(owner, New_Player875a8CohortPoint.AfterMember, i);
            }
            fault?.Invoke(owner, New_Player875a8CohortPoint.BeforePublication, 3); return owner;
        }
        catch (Exception operation)
        {
            try { owner.Dispose(); } catch (Exception cleanup) { throw new AggregateException("NEW operation then cohort cleanup", operation, cleanup); }
            ExceptionDispatchInfo.Capture(operation).Throw(); throw;
        }
    }
    internal void EnsureLive() { if (stage != New_Player875a8Stage.Live) throw new ObjectDisposedException(nameof(New_OwnedPlayer875a8Members)); }
    public Recovered_Player875a8View BorrowView(int index)
    { EnsureLive(); if (index < 0 || index >= completed) throw new ArgumentOutOfRangeException(nameof(index)); return new(members[index]!, this); }
    public int[] CopyCleanupOffsets() => releases[..released];
    public void Dispose()
    {
        if (stage == New_Player875a8Stage.Disposed) return; stage = New_Player875a8Stage.CleanupIncomplete;
        List<Exception>? errors = null;
        for (int i = completed - 1; i >= 0; i--)
        {
            if (members[i] is not { } member) continue;
            try { member.Dispose(); members[i] = null; releases[released++] = member.SourcePlayerOffset; Fault?.Invoke(this, New_Player875a8CohortPoint.AfterRelease, i); }
            catch (Exception error) { (errors ??= []).Add(error); }
        }
        stage = members.Any(x => x is not null) ? New_Player875a8Stage.CleanupIncomplete : New_Player875a8Stage.Disposed; Fault = null;
        if (errors is not null)
        {
            Exception error = errors.Count == 1 ? errors[0] : new AggregateException("NEW reverse-order cleanup errors", errors);
            if (stage == New_Player875a8Stage.CleanupIncomplete) throw new New_Player875a8CohortCleanupException(this, error);
            ExceptionDispatchInfo.Capture(error).Throw();
        }
    }
    internal Recovered_Player875a8Member? HeldForTest(int index) => members[index];
    internal static New_OwnedPlayer875a8Members New_TestConstruct(Action<New_OwnedPlayer875a8Members, New_Player875a8CohortPoint, int> fault) => Construct(fault);
}
internal enum New_Player875a8CohortPoint { BeforeMember, AfterMember, BeforePublication, AfterRelease }
