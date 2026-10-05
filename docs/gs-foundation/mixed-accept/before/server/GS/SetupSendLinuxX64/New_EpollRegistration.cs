using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using BodySession = Jianxia2.Server.GS.NewUnpublishedAsyncArena.NewAsyncResourceSession;
using CandidateAccess = Jianxia2.Server.GS.NewLinuxAcceptedCandidate.NewAsyncCandidateAccess;

[assembly: InternalsVisibleTo("GsFoundation.EpollRegistration.Tests")]

namespace Jianxia2.Server.GS;

internal enum NewEpollRegistrationState { Prepared, AddedUnpublished, Installed, AddFailed, RetiredWithoutAdd, RetiredRemoved, RetiredUncertain }
internal enum NewEpollRetirementReason { None, NotAdded, DeleteReturnedZero, DeleteFailed, CandidateRetired, EpollRetired, ManagedFailure, EpollShutdown }
internal enum NewEpollKeyObservation { Unknown, ForeignGeneration, Retired, WrongBinding, BoundButUnpublished }
internal readonly record struct NewEpollCloseObservation(bool CallStarted, bool Returned, int? Result, int? Error);

internal static class NewEpollIdentitySequence
{
    private static long last;
    internal static void RequireDefaultAssembly()
    {
        if (AssemblyLoadContext.GetLoadContext(typeof(NewEpollIdentitySequence).Assembly) != AssemblyLoadContext.Default ||
            typeof(NewEpollIdentitySequence).Assembly.GetName().Name != "GsFoundation.SetupSend.LinuxX64")
            throw new PlatformNotSupportedException("NEW process-wide epoll identities require the single default-context Linux module.");
    }
    internal static long Next()
    {
        while (true)
        {
            long prior = Volatile.Read(ref last);
            if (prior == long.MaxValue) throw new InvalidOperationException("NEW process epoll identity range exhausted.");
            long next = prior + 1;
            if (Interlocked.CompareExchange(ref last, next, prior) == prior) return next;
        }
    }
}

// NEW cross-acceptor reservation of one actual body, without source AddRef.
// Allocation/insertion completes before ADD. Retirement removes the association.
internal static class NewEpollBodyAssociations
{
    private static readonly object gate = new();
    private static readonly Dictionary<object, NewEpollRegistration> entries = new(ReferenceEqualityComparer.Instance);
    internal static void Add(NewEpollRegistration record)
    {
        lock (gate)
        {
            if (entries.ContainsKey(record.Body!)) throw new InvalidOperationException("The actual body already has an unpublished registration.");
            entries.Add(record.Body!, record);
        }
    }
    internal static void Remove(NewEpollRegistration record)
    {
        lock (gate)
        {
            if (record.Body is not null && entries.TryGetValue(record.Body, out var actual) && ReferenceEquals(actual, record))
                entries.Remove(record.Body);
        }
    }
}

// Non-owning in the source reference-count sense. The private actual references
// protect this unpublished cleanup operation; retirement clears them permanently.
internal sealed class NewEpollRegistration
{
    internal readonly NewEpollRegistry Registry;
    internal readonly long Key;
    internal object? Body;
    internal NewLinuxAcceptedCandidate? Candidate;
    internal NewEpollRegistrationState State;
    internal NewEpollRetirementReason Retirement;
    internal bool AddCallStarted, AddReturned, DeleteCallStarted, DeleteReturned;
    internal int AddResult, AddError, DeleteResult, DeleteError;
    internal Exception? CleanupException;
    internal object? InstalledBindingIdentity;
    private NewEpollRegistration(NewEpollRegistry registry, object body, NewLinuxAcceptedCandidate candidate)
    { Registry = registry; Body = body; Candidate = candidate; Key = NewEpollIdentitySequence.Next(); }
    internal static NewEpollRegistration Bind(NewEpollRegistry registry, BodySession body, CandidateAccess candidate)
    {
        body.RequireFresh(); candidate.RequireCanPair(body.ActualBodyIdentity);
        return new(registry, body.ActualBodyIdentity, (NewLinuxAcceptedCandidate)candidate.ActualCandidateIdentity);
    }
    internal bool IsRetired => State is NewEpollRegistrationState.AddFailed or NewEpollRegistrationState.RetiredWithoutAdd or
        NewEpollRegistrationState.RetiredRemoved or NewEpollRegistrationState.RetiredUncertain;
    internal void ClearBindings() { Body = null; Candidate = null; }
    internal NewEpollCloseObservation EpollClose => Registry.CloseObservation;
}

internal sealed partial class NewEpollRegistry
{
    internal const int Limit = 32; // NEW active plus uncertain-retired record budget.
    internal readonly NewOwnedEpoll EpollOwner;
    internal readonly long Generation = NewEpollIdentitySequence.Next();
    private readonly NewEpollRegistration?[] entries = new NewEpollRegistration[Limit];
    private bool generationRetired;
    internal NewEpollRegistry(NewOwnedEpoll epoll) => EpollOwner = epoll;
    internal NewEpollCloseObservation CloseObservation
    {
        get
        {
            // Returned is a publication marker for the actual preallocated result.
            bool returned = Volatile.Read(ref EpollOwner.CloseReturned);
            return new(Volatile.Read(ref EpollOwner.CloseCallStarted), returned,
                returned ? EpollOwner.LastCloseResult : null, returned ? EpollOwner.LastCloseError : null);
        }
    }
    internal int Occupied { get { int n = 0; foreach (var entry in entries) if (entry is not null) n++; return n; } }
    internal void RequireOwned(NewEpollRegistration record)
    { if (!ReferenceEquals(record.Registry, this)) throw new InvalidOperationException("Registration belongs to another actual epoll owner/generation."); }
    internal NewEpollRegistration Reserve(BodySession body, CandidateAccess candidate)
    {
        if (generationRetired || EpollOwner.IsClosed || EpollOwner.IsInvalid) throw new ObjectDisposedException(nameof(NewEpollRegistry));
        int slot = Array.IndexOf(entries, null);
        if (slot < 0) throw new InvalidOperationException("NEW epoll active/uncertain record budget exhausted before ADD.");
        var record = NewEpollRegistration.Bind(this, body, candidate);
        NewEpollBodyAssociations.Add(record);
        try
        {
            candidate.NewBindEpollRecord(record);
            entries[slot] = record;
        }
        catch { NewEpollBodyAssociations.Remove(record); throw; }
        return record;
    }
    private void Remove(NewEpollRegistration record)
    { int i = Array.IndexOf(entries, record); if (i >= 0) entries[i] = null; }
    internal void FinishFailedAdd(NewEpollRegistration record)
    {
        RequireOwned(record);
        if (!record.AddReturned || record.AddResult == 0) throw new InvalidOperationException("No actual failed ADD result.");
        record.State = NewEpollRegistrationState.AddFailed;
        record.Retirement = NewEpollRetirementReason.NotAdded;
        record.Candidate!.NewForgetEpollRecord(record, false);
        NewEpollBodyAssociations.Remove(record);
        record.ClearBindings(); Remove(record);
    }
    internal void Retire(NewEpollRegistration record)
    {
        RequireOwned(record);
        if (record.IsRetired) return; // Internal session cleanup is idempotent; no raw fd retry.
        NewLinuxAcceptedCandidate? candidate = record.Candidate;
        // Lookup retirement precedes every possible syscall or resource cleanup.
        record.State = NewEpollRegistrationState.RetiredUncertain;
        try
        {
            if (!record.AddCallStarted)
            {
                record.State = NewEpollRegistrationState.RetiredWithoutAdd;
                record.Retirement = NewEpollRetirementReason.NotAdded;
            }
            else if (!record.AddReturned)
                record.Retirement = NewEpollRetirementReason.ManagedFailure;
            else if (record.AddResult != 0)
            {
                // Failed ADD owns no pre-existing kernel registration. Never DEL it.
                record.State = NewEpollRegistrationState.RetiredWithoutAdd;
                record.Retirement = NewEpollRetirementReason.NotAdded;
            }
            else if (candidate is null)
                record.Retirement = NewEpollRetirementReason.ManagedFailure;
            else candidate.NewDeleteEpollRecord(record);
        }
        catch (Exception failure)
        { record.CleanupException = failure; record.Retirement = NewEpollRetirementReason.ManagedFailure; throw; }
        finally
        {
            // Retain only diagnostics, never a callable body or a source reference.
            bool uncertain = record.State == NewEpollRegistrationState.RetiredUncertain;
            candidate?.NewForgetEpollRecord(record, uncertain);
            NewEpollBodyAssociations.Remove(record);
            record.ClearBindings();
            if (!uncertain) Remove(record);
        }
    }
    internal void RetireAll()
    {
        Exception? first = null;
        foreach (var record in entries)
        {
            if (record is null || record.IsRetired || record.State == NewEpollRegistrationState.Installed) continue;
            try { Retire(record); } catch (Exception error) { first ??= error; }
        }
        if (first is not null) throw first;
    }
    internal void RetireForEpollShutdown()
    {
        // Pure, allocation-free invalidation for explicit and finalizer shutdown.
        // Normally sessions have already retired every unpublished registration.
        generationRetired = true;
        foreach (var record in entries)
        {
            if (record is null || record.IsRetired) continue;
            record.State = NewEpollRegistrationState.RetiredUncertain;
            record.Retirement = NewEpollRetirementReason.EpollShutdown;
            NewEpollBodyAssociations.Remove(record);
            record.ClearBindings();
        }
    }
    internal NewEpollKeyObservation ObserveUnpublished(long generation, ulong key, BodySession body, CandidateAccess candidate)
    {
        // Diagnostic matching only, under all three real synchronous owners.
        // A bound record remains unpublished and grants no event dispatch authority.
        object actualBody = body.ActualBodyIdentity; object actualCandidate = candidate.ActualCandidateIdentity;
        if (generation != Generation) return NewEpollKeyObservation.ForeignGeneration;
        if (generationRetired || EpollOwner.IsClosed || EpollOwner.IsInvalid) return NewEpollKeyObservation.Retired;
        foreach (var record in entries)
        {
            if (record is null || unchecked((ulong)record.Key) != key) continue;
            if (record.IsRetired) return NewEpollKeyObservation.Retired;
            if (record.State != NewEpollRegistrationState.AddedUnpublished || !record.AddReturned || record.AddResult != 0 ||
                !ReferenceEquals(record.Body, actualBody) || !ReferenceEquals(record.Candidate, actualCandidate) || !candidate.NewEpollBindingIsLive(record))
                return NewEpollKeyObservation.WrongBinding;
            return NewEpollKeyObservation.BoundButUnpublished;
        }
        return NewEpollKeyObservation.Unknown;
    }
}

public sealed partial class Recovered_KG_SocketServerAcceptor
{
    private NewEpollRegistry? newEpollRegistrations;
    private int newActiveEpollRegistrationSessions;
    internal NewEpollRegistrationSession New_BorrowEpollRegistrationSession() => NewEpollRegistrationSession.Acquire(this, null);
    internal NewEpollRegistrationSession New_BorrowEpollRegistrationForTest(NewEpollRegistrationProbe probe) => NewEpollRegistrationSession.Acquire(this, probe);
    internal sealed partial class NewEpollRegistrationSession : IDisposable
    {
        private readonly Recovered_KG_SocketServerAcceptor acceptor;
        private readonly NewEpollRegistry registry;
        private readonly NewEpollRegistrationProbe? probe;
        private readonly int threadId = Environment.CurrentManagedThreadId;
        private bool ended;
        private NewEpollRegistrationSession(Recovered_KG_SocketServerAcceptor acceptor, NewEpollRegistry registry, NewEpollRegistrationProbe? probe)
        { this.acceptor = acceptor; this.registry = registry; this.probe = probe; }
        internal static NewEpollRegistrationSession Acquire(Recovered_KG_SocketServerAcceptor acceptor, NewEpollRegistrationProbe? probe)
        {
            Monitor.Enter(acceptor.gate);
            try
            {
                ObjectDisposedException.ThrowIf(acceptor.closed, acceptor);
                if (acceptor.newActiveEpollRegistrationSessions != 0) throw new InvalidOperationException("One synchronous epoll registration session per acceptor.");
                if (acceptor.epoll is null || acceptor.epoll.IsClosed || acceptor.epoll.IsInvalid) throw new InvalidOperationException("No actual owned epoll.");
                NewEpollIdentitySequence.RequireDefaultAssembly(); NewPinnedSystemLibc.EnsureEpollControlExport(); NewNativeEpollControl.ValidateAbi();
                acceptor.newEpollRegistrations ??= new(acceptor.epoll);
                var result = new NewEpollRegistrationSession(acceptor, acceptor.newEpollRegistrations, probe);
                acceptor.newActiveEpollRegistrationSessions++;
                return result;
            }
            catch { Monitor.Exit(acceptor.gate); throw; }
        }
        private void RequireThread()
        { if (Environment.CurrentManagedThreadId != threadId) throw new InvalidOperationException("Registration session belongs to its creating thread."); }
        private void RequireActive() { RequireThread(); ObjectDisposedException.ThrowIf(ended, this); if (newPublicationCommitted) throw new InvalidOperationException("Registration session transferred its authority."); }
        internal NewEpollRegistration AddUnpublished(BodySession body, CandidateAccess candidate)
        {
            RequireActive(); NewRequireAdmissionRole(); ArgumentNullException.ThrowIfNull(body); ArgumentNullException.ThrowIfNull(candidate);
            probe?.Inject(NewEpollRegistrationFault.BeforeReserve);
            var record = registry.Reserve(body, candidate);
            try
            {
                probe?.Inject(NewEpollRegistrationFault.AfterReserve);
                candidate.NewAddEpollRecord(record);
                probe?.RecordAdd(record);
                if (record.AddResult != 0) { registry.FinishFailedAdd(record); return record; }
                probe?.Inject(NewEpollRegistrationFault.AfterActualAdd);
                return record;
            }
            catch
            {
                try { registry.Retire(record); } catch { /* Recorded separately; preserve the initiating managed exception. */ }
                throw;
            }
        }
        internal void RetireUnpublished(NewEpollRegistration record, BodySession body, CandidateAccess candidate)
        {
            RequireActive(); registry.RequireOwned(record);
            // One-shot actual retirement. Repeated calls are a NEW admission refusal.
            if (record.IsRetired || !ReferenceEquals(record.Body, body.ActualBodyIdentity) ||
                !ReferenceEquals(record.Candidate, candidate.ActualCandidateIdentity))
                throw new InvalidOperationException("Retirement requires the original live three-party binding.");
            registry.Retire(record);
        }
        internal long NewGenerationForTest { get { RequireActive(); return registry.Generation; } }
        internal int NewOccupiedForTest { get { RequireActive(); return registry.Occupied; } }
        internal NewEpollKeyObservation NewObserveCopiedKeyForTest(long generation, ulong key, BodySession body, CandidateAccess candidate)
        { RequireActive(); return registry.ObserveUnpublished(generation, key, body, candidate); }
        public void Dispose()
        {
            RequireThread(); if (ended) return;
            try { if (newCleanupState is null && !newPublicationCommitted) registry.RetireAll(); }
            finally { ended = true; acceptor.newActiveEpollRegistrationSessions--; Monitor.Exit(acceptor.gate); }
        }
    }
}

internal enum NewEpollRegistrationFault { None, BeforeReserve, AfterReserve, AfterActualAdd }
internal sealed class NewEpollRegistrationProbe
{
    internal NewEpollRegistrationFault Fault;
    internal int AddReturns;
    internal NewEpollRegistration? LastReturned;
    internal void RecordAdd(NewEpollRegistration record) { LastReturned = record; unchecked { AddReturns++; } }
    internal void Inject(NewEpollRegistrationFault fault)
    { if (Fault == fault) throw new NewEpollRegistrationInjectedException(fault); }
}
internal sealed class NewEpollRegistrationInjectedException(NewEpollRegistrationFault fault) : Exception("NEW epoll registration fault: " + fault);
