using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Text.Json;
using Jianxia2.Server.GS;
using Core = Jianxia2.Server.GS.NewLinuxAsyncResourceCore;

internal static class Program
{
    private static int assertions, scenarios, actualCandidates;
    private static void Check(bool ok, string why) { Interlocked.Increment(ref assertions); if (!ok) throw new Exception(why); }
    private static void Throws<T>(Action work, string why) where T : Exception
    { try { work(); } catch (T) { Check(true, why); return; } throw new Exception("Expected " + typeof(T).Name + ": " + why); }
    private static void Run(string name, Action test) { test(); scenarios++; Console.WriteLine("PASS " + name); }
    private static int Fd(SafeSocketHandle h) => checked((int)h.DangerousGetHandle());
    private static bool Open(int fd) => NativeRead.Fcntl(fd, 1, 0) != -1;
    private sealed class Pair : IDisposable
    {
        internal readonly Recovered_KG_SocketServerAcceptor Acceptor;
        internal readonly Socket Client;
        internal readonly NewLinuxAcceptedCandidate Candidate;
        internal readonly NewAcceptCandidateProbe AcceptProbe = new();
        internal readonly Recovered_SetupStatePair States;
        internal Pair(int receive = 8192, int send = 1048576, int identify = 2)
        {
            Check(Recovered_KG_SocketServerAcceptor.Recovered_Init("127.0.0.1", 0, 8, receive, send, 0, identify, out var acceptor) == 1, "actual own-loopback listener and epoll startup");
            Acceptor = acceptor!;
            Client = new(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            Client.ReceiveTimeout = 5000;
            Client.Connect(Acceptor.New_CopyLocalEndPoint());
            Check(Acceptor.New_AcceptCandidate(out var candidate, out int error, AcceptProbe) == NewAcceptCandidateStatus.Candidate && error == 0, "actual native accepted owner");
            Candidate = candidate!; actualCandidates++;
            Check(NewLinuxCandidateMode0Setup.SendOnce(Candidate, out States) == 1, "actual complete setup before isolated Init fixture");
            byte[] wire = new byte[44]; int offset = 0;
            while (offset != wire.Length) { int n = Client.Receive(wire.AsSpan(offset)); if (n == 0) throw new Exception("early setup EOF"); offset += n; }
            Check(wire[0] == 44 && wire[1] == 0, "own client received actual setup envelope");
        }
        public void Dispose() { Candidate.Dispose(); Client.Dispose(); Acceptor.Dispose(); }
    }
    private static void CheckTyped(KG_AsyncSocketStream body, NewUnpublishedAsyncProbe probe)
    {
        var writes = probe.Source.Writes.Take(probe.Source.Count).ToArray();
        foreach (int offset in new[] { 0x58, 0x68 })
        {
            var row = writes.Last(x => x.Offset == offset);
            Check(row.Kind == NewSourceValueKind.ManagedBinding && row.Value is null && row.ManagedIdentity is not null && row.Symbol is null, "actual managed identity with unknown numeric pointer");
            Check(ReferenceEquals(row.ManagedIdentity, offset == 0x58 ? body.Recovered_BufferAt58 : body.Recovered_DataAt68), "write records the actual installed reference");
        }
        foreach (int offset in new[] { 0x80, 0x88, 0x10 })
        {
            var row = writes.Last(x => x.Offset == offset);
            Check(row.Kind == NewSourceValueKind.OriginalSymbol && row.Value is null && row.ManagedIdentity is null && row.Symbol is not null, "noncallable original symbol, numeric pointer unknown");
        }
        Check(ReferenceEquals(body.Recovered_TransformOutAt80, NewOriginalSymbolIdentity.Encode) && ReferenceEquals(body.Recovered_TransformInAt88, NewOriginalSymbolIdentity.Decode) &&
            ReferenceEquals(body.Recovered_IdentifyInAt10, NewOriginalSymbolIdentity.Verify) && body.Recovered_IdentifyOutAt08 is null, "exact fixed mode0/identify2 symbol storage");
        Check(writes.Last(x => x.Offset == 0x08) == new NewSourceStoreWitness(8, 8, 0), "null identify-out is still a real numeric zero store");
    }
    private static void Normal()
    {
        using var pair = new Pair(); using var arena = new NewUnpublishedAsyncArena(); var probe = new NewUnpublishedAsyncProbe(); var token = arena.NewConstructForTest(probe);
        int descriptor = Fd(pair.AcceptProbe.AcceptedHandle!); int before = NativeRead.Fcntl(descriptor, 3, 0); Check((before & 0x800) == 0, "accepted and setup candidate still really blocking");
        using (var access = pair.Candidate.NewBorrowForAsyncResources())
        using (var session = arena.NewBorrowForResources(token))
        {
            var native = new NewAsyncResourceProbe();
            Check(Core.NewInitForTest(session, access, native) == 1, "complete actual isolated Init resource function");
            var state = session.NewSnapshotForTest;
            var peer = pair.AcceptProbe.ActualPeer;
            ulong low = peer.Family | ((ulong)peer.PortNetworkOrder << 16) | ((ulong)peer.AddressNetworkOrder << 32);
            Check(state.PeerLowAt40 == low && state.PeerHighAt48 == peer.Zero, "exact two QWORDs from actual native accept, including tail");
            Check(access.Inputs.ReceiveBytes == 8192 && access.Inputs.SendBytes == 1048576 && access.Inputs.Mode == 0 && access.Inputs.Identify == 2, "actual acceptor parameters retained");
            Check(state.TransformOutStateAt78 == pair.States.Outgoing && state.TransformInStateAt7c == pair.States.Incoming && state.IdentifyOutStateAt18 == pair.States.Outgoing && state.IdentifyInStateAt1c == pair.States.Incoming, "actual committed setup states flow directly");
            Check(state.Descriptor == descriptor && state.ValueAt98 == 0 && state.References == 1 && state.m_uRecvBufferSize == 8192 && state.HasBufferAt58 && state.HasDataAt68, "source descriptor written only after real resource steps");
            Check(session.NewBufferUsageForTest == new Recovered_KgBufferUsage(1, 1, 8200), "actual allocator owns payload plus eight bytes");
            Check(native.NonblockCalls == 1 && native.SendBufferCalls == 1 && native.Nonblock!.Value.GetResult == before && native.Nonblock.Value.SetResult == 0 && native.SendBuffer!.Value.Result == 0, "actual native helper results");
            Check((NativeRead.Fcntl(descriptor, 3, 0) & 0x800) != 0, "actual O_NONBLOCK appears at Init stage");
            Check(pair.AcceptProbe.WrappedSocket!.SendBufferSize > 0, "real socket option has a kernel value, without assuming it equals request");
            using (var data = session.NewBorrowDataForTest()) { Check(data.Bytes.Length == 8192, "source DataIdentity binds actual reported payload"); data.Bytes[19] = 0x6d; }
            using (var data = session.NewBorrowDataForTest()) Check(data.Bytes[19] == 0x6d, "same actual payload survives subsequent borrow");
            CheckTyped(probe.Source.Captured!, probe);
            Check(session.NewKnownnessForTest.Sum(x => x) == 108, "five nonnull pointers have unknown numeric bytes; scalar +98 known");
            foreach (int at in new[] { 0x58, 0x68, 0x80, 0x88, 0x10 }) Check(session.NewKnownnessForTest.Skip(at).Take(8).All(x => x == 0), "old null observation retired");
            Throws<InvalidOperationException>(() => arena.NewInspect(token), "public fresh inspection does not expose an initialized fd");
            Check(Core.Recovered_UnInit(session, access) == 1, "real full UnInit");
            state = session.NewSnapshotForTest;
            Check(state.Descriptor == -1 && state.ValueAt98 == 0 && !state.HasBufferAt58 && !state.HasDataAt68 && !state.HasTransformOutAt80 && !state.HasTransformInAt88 && !state.HasIdentifyInAt10 && state.References == 1, "full source cleanup stores");
            Check(session.NewKnownnessForTest.Sum(x => x) == 148, "actual null stores restore raw knownness");
            Check(session.NewBufferUsageForTest == new Recovered_KgBufferUsage(0, 0, 0), "actual owned buffer released");
            Check(pair.AcceptProbe.HandleClosed && pair.AcceptProbe.DisposeTransitions == 1 && !Open(descriptor), "matching actual fd closed before return");
            Check(probe.Source.Count == 61 && !probe.Source.Overflowed, "27 constructor plus 19 Init plus 15 UnInit writes");
            Check(Core.Recovered_UnInit(session, access) == 1 && pair.AcceptProbe.DisposeTransitions == 1, "repeat UnInit performs no second actual close/Release");
        }
        token.Dispose(); Check(probe.Source.Captured!.NewOwnershipDropped && probe.Source.Captured.Recovered_ReferenceCountAt20 == 1, "direct destructor preserves original source count");
        pair.Candidate.Dispose(); Check(pair.AcceptProbe.DisposeTransitions == 1, "public disposal remains idempotent after access ends");
    }
    private static void PairingAndReentry()
    {
        using var one = new Pair(); using var two = new Pair(); using var arena = new NewUnpublishedAsyncArena(); var token = arena.NewConstruct(); var fresh = arena.NewConstruct();
        using (var a = one.Candidate.NewBorrowForAsyncResources())
        using (var b = two.Candidate.NewBorrowForAsyncResources())
        using (var s = arena.NewBorrowForResources(token))
        {
            Throws<InvalidOperationException>(() => one.Candidate.Dispose(), "same-thread public candidate Dispose refuses active access");
            Throws<InvalidOperationException>(() => token.Dispose(), "same-thread public object Dispose refuses active session");
            Throws<InvalidOperationException>(() => arena.Dispose(), "same-thread public arena Dispose refuses active session");
            Throws<InvalidOperationException>(() => arena.NewBorrowForResources(fresh), "exclusive session per arena");
            Throws<InvalidOperationException>(() => one.Candidate.NewBorrowForAsyncResources(), "exclusive access per candidate");
            Check(Open(Fd(one.AcceptProbe.AcceptedHandle!)) && arena.NewLiveObjects == 2, "reentrant refusals retain actual owners");
            Check(Core.Recovered_Init(s, a) == 1, "first actual Init");
            using (var otherArena = new NewUnpublishedAsyncArena())
            {
                var otherToken = otherArena.NewConstruct();
                using (var otherSession = otherArena.NewBorrowForResources(otherToken))
                {
                    Throws<InvalidOperationException>(() => Core.Recovered_Init(otherSession, a), "same candidate cannot initialize another actual fresh body");
                    Check(otherSession.Phase == NewAsyncResourcePhase.Fresh && otherSession.NewBufferUsageForTest.Buffers == 0, "candidate pairing refusal precedes all second-body writes/allocation");
                }
                otherToken.Dispose();
            }
            var state = s.NewSnapshotForTest; var known = s.NewKnownnessForTest; var buffer = s.NewBufferIdentityForTest; var data = s.NewDataIdentityForTest;
            Throws<InvalidOperationException>(() => Core.Recovered_Init(s, a), "repeat Init refuses before overwrite");
            Throws<InvalidOperationException>(() => Core.Recovered_Init(s, b), "repeat with foreign owner refuses before overwrite");
            Throws<InvalidOperationException>(() => Core.Recovered_UnInit(s, b), "foreign actual candidate cannot release buffer or close fd");
            Check(s.NewSnapshotForTest == state && s.NewKnownnessForTest.SequenceEqual(known) && ReferenceEquals(buffer, s.NewBufferIdentityForTest) && ReferenceEquals(data, s.NewDataIdentityForTest), "all admission errors preserve existing resource identity and fields");
            Check(one.AcceptProbe.DisposeTransitions == 0 && two.AcceptProbe.DisposeTransitions == 0, "no owner closed on admission errors");
            Check(Core.Recovered_UnInit(s, a) == 1, "matching actual owner cleans");
        }
        token.Dispose(); fresh.Dispose();
    }
    private static void InitFaults()
    {
        foreach (var fault in Enum.GetValues<NewAsyncResourceFault>().Where(x => x >= NewAsyncResourceFault.BeforeAdmission && x <= NewAsyncResourceFault.AfterSendBuffer))
        {
            using var pair = new Pair(); using var arena = new NewUnpublishedAsyncArena(); var writes = new NewUnpublishedAsyncProbe(); var token = arena.NewConstructForTest(writes); int descriptor = Fd(pair.AcceptProbe.AcceptedHandle!);
            using (var access = pair.Candidate.NewBorrowForAsyncResources())
            using (var session = arena.NewBorrowForResources(token))
            {
                var p = new NewAsyncResourceProbe { Fault = fault };
                Throws<NewAsyncResourceInjectedException>(() => Core.NewInitForTest(session, access, p), "NEW fault " + fault);
                Check(session.NewBufferUsageForTest == new Recovered_KgBufferUsage(0, 0, 0) && Open(descriptor), "Init failure releases real buffer but leaves caller fd open");
                if (fault == NewAsyncResourceFault.BeforeAdmission)
                {
                    Check(session.Phase == NewAsyncResourcePhase.Fresh && writes.Source.Count == 27, "admission refusal wrote nothing and remains retryable");
                    Check(Core.Recovered_Init(session, access) == 1, "admission refusal permits real first attempt"); Core.Recovered_UnInit(session, access);
                }
                else
                {
                    var state = session.NewSnapshotForTest;
                    Check(session.Phase == NewAsyncResourcePhase.Failed && state.Descriptor == -1 && state.ValueAt98 is null && !state.HasBufferAt58 && !state.HasDataAt68 && state.m_uRecvBufferSize == 0 && state.References == 1, "failed prefix never pretends fd transfer or +98 success");
                    Check(state.TransformOutStateAt78 == pair.States.Outgoing && state.IdentifyInStateAt1c == pair.States.Incoming, "committed source state prefix not rolled back");
                    bool symbols = fault >= NewAsyncResourceFault.AfterSymbols;
                    Check(state.HasTransformOutAt80 == symbols && state.HasTransformInAt88 == symbols && state.HasIdentifyInAt10 == symbols, "symbol store prefix retained exactly");
                    Check(session.NewKnownnessForTest.Sum(x => x) == (symbols ? 120 : 144), "failed raw mask reflects exact reached pointer prefix");
                    Check((NativeRead.Fcntl(descriptor, 3, 0) & 0x800) != 0 == (fault >= NewAsyncResourceFault.AfterNonblocking), "actual nonblocking effect is neither anticipated nor rolled back");
                    var before = session.NewSnapshotForTest;
                    Throws<InvalidOperationException>(() => Core.Recovered_Init(session, access), "admitted failed body is not retried");
                    Throws<InvalidOperationException>(() => Core.Recovered_UnInit(session, access), "failed Init does not run full UnInit");
                    Check(session.NewSnapshotForTest == before, "retry refusal preserves exact failure prefix");
                }
            }
            token.Dispose(); Check(writes.Source.Captured!.NewOwnershipDropped, "failed unpublished body directly destroyed");
            pair.Candidate.Dispose(); Check(pair.AcceptProbe.DisposeTransitions == 1 && !Open(descriptor), "caller closes actual remaining candidate after direct destruction");
        }
    }
    private static void CleanupPrefixes()
    {
        foreach (var fault in new[] { NewAsyncResourceFault.BeforeUnInit, NewAsyncResourceFault.AfterBufferRelease, NewAsyncResourceFault.BeforeOwnedClose })
        {
            using var pair = new Pair(); using var arena = new NewUnpublishedAsyncArena(); var token = arena.NewConstruct();
            using (var access = pair.Candidate.NewBorrowForAsyncResources())
            using (var s = arena.NewBorrowForResources(token))
            {
                Core.Recovered_Init(s, access); var initial = s.NewSnapshotForTest;
                Throws<NewAsyncResourceInjectedException>(() => Core.NewUnInitForTest(s, access, new() { Fault = fault }), "explicit cleanup fault prefix");
                Check(Open(Fd(pair.AcceptProbe.AcceptedHandle!)), "no early close before actual close stage");
                if (fault == NewAsyncResourceFault.BeforeUnInit) Check(s.NewSnapshotForTest == initial && s.NewBufferUsageForTest.Buffers == 1, "cleanup admission leaves fields and buffer");
                else Check(!s.NewSnapshotForTest.HasBufferAt58 && !s.NewSnapshotForTest.HasDataAt68 && s.NewSnapshotForTest.Descriptor == initial.Descriptor && s.NewBufferUsageForTest.Buffers == 0, "actual Release retained, fd reset not invented");
                Check(Core.Recovered_UnInit(s, access) == 1 && s.NewBufferUsageForTest.Buffers == 0 && pair.AcceptProbe.DisposeTransitions == 1, "cleanup retry releases only remaining actual resources");
            }
            token.Dispose();
        }
        using var p2 = new Pair(); using var a2 = new NewUnpublishedAsyncArena(); var t2 = a2.NewConstruct();
        using (var access = p2.Candidate.NewBorrowForAsyncResources())
        using (var s = a2.NewBorrowForResources(t2))
        {
            Core.Recovered_Init(s, access); var identity = s.NewBufferIdentityForTest;
            using (var held = s.NewBorrowDataForTest())
            {
                Throws<InvalidOperationException>(() => Core.Recovered_UnInit(s, access), "real active Buffer borrow refuses actual Release");
                Check(ReferenceEquals(identity, s.NewBufferIdentityForTest) && s.NewBufferUsageForTest.References == 1 && Open(Fd(p2.AcceptProbe.AcceptedHandle!)), "failed actual Release retains buffer owner and socket");
                var partial = s.NewSnapshotForTest;
                Check(partial.HasBufferAt58 && partial.HasDataAt68 && partial.m_uRecvBufferSize == 8192 && !partial.HasTransformOutAt80 && !partial.HasIdentifyInAt10, "failed virtual Release preserves pointer/size prefix after earlier symbol clears");
                Check(s.NewKnownnessForTest.Sum(x => x) == 132, "failed Release does not invent null pointer stores");
            }
            Check(Core.Recovered_UnInit(s, access) == 1 && s.NewBufferUsageForTest.Buffers == 0, "actual UnInit resumes after borrow ends");
        }
        t2.Dispose();
    }
    private static void BudgetAndProfile()
    {
        using (var pair = new Pair(receive: 65537))
        using (var arena = new NewUnpublishedAsyncArena())
        {
            var token = arena.NewConstruct();
            using (var access = pair.Candidate.NewBorrowForAsyncResources())
            using (var s = arena.NewBorrowForResources(token))
            {
                Throws<ArgumentOutOfRangeException>(() => Core.Recovered_Init(s, access), "actual NEW payload budget rejects oversized source request");
                Check(s.Phase == NewAsyncResourcePhase.Failed && s.NewBufferUsageForTest.BackingBytes == 0 && s.NewSnapshotForTest.ValueAt98 is null && Open(Fd(pair.AcceptProbe.AcceptedHandle!)), "actual allocation failure prefix, not fabricated native null/0");
            }
            token.Dispose();
        }
        using var outside = new Pair(identify: 3);
        Throws<InvalidOperationException>(() => outside.Candidate.NewBorrowForAsyncResources(), "actual unsupported identify selector is NEW admission refusal");
        Check(Open(Fd(outside.AcceptProbe.AcceptedHandle!)), "profile refusal leaves caller owner available");
    }
    private static void AggregateBudget()
    {
        using var arena = new NewUnpublishedAsyncArena(32);
        var pairs = new List<Pair>(); var tokens = new List<NewUnpublishedAsyncObject>(); var calls = new NewAsyncResourceProbe();
        try
        {
            for (int i = 0; i < 32; i++)
            {
                var pair = new Pair(receive: 65536, send: 8192); pairs.Add(pair);
                var token = arena.NewConstruct(); tokens.Add(token);
                using var access = pair.Candidate.NewBorrowForAsyncResources();
                using var session = arena.NewBorrowForResources(token);
                if (i < 31) Check(Core.NewInitForTest(session, access, calls) == 1 && session.NewSnapshotForTest.m_uRecvBufferSize == 65536, "real aggregate capacity and actual reported size before 2MiB bound");
                else
                {
                    Throws<InvalidOperationException>(() => Core.NewInitForTest(session, access, calls), "32 maximal payloads plus headroom exceed actual 2MiB budget");
                    Check(session.Phase == NewAsyncResourcePhase.Failed, "aggregate budget failure is admitted NEW failure");
                }
                int live = Math.Min(i + 1, 31);
                Check(session.NewBufferUsageForTest == new Recovered_KgBufferUsage(live, live, (long)live * (65536 + 8)), "actual backing bytes include every headroom");
            }
            Check(calls.NonblockCalls == 32 && calls.SendBufferCalls == 31, "actual helper counters accumulate across successes and allocation failure");
            for (int i = 0; i < 31; i++)
            {
                using var access = pairs[i].Candidate.NewBorrowForAsyncResources();
                using var session = arena.NewBorrowForResources(tokens[i]);
                Core.Recovered_UnInit(session, access);
                Check(session.NewBufferUsageForTest.BackingBytes == (long)(30 - i) * (65536 + 8), "actual aggregate budget returned on each real Release");
            }
        }
        finally { foreach (var token in tokens) token.Dispose(); foreach (var pair in pairs) pair.Dispose(); }
    }
    private static void ThreadAndLifetime()
    {
        using var pair = new Pair(); using var arena = new NewUnpublishedAsyncArena(); var token = arena.NewConstruct();
        var access = pair.Candidate.NewBorrowForAsyncResources(); var s = arena.NewBorrowForResources(token);
        var wrong = Task.Run(() => { Throws<InvalidOperationException>(() => access.Dispose(), "wrong-thread access dispose"); Throws<InvalidOperationException>(() => s.Dispose(), "wrong-thread session dispose"); Throws<InvalidOperationException>(() => _ = access.Inputs, "wrong-thread access read"); });
        Check(wrong.Wait(2000), "wrong-thread misuse refuses without blocking"); wrong.GetAwaiter().GetResult();
        pair.Acceptor.Dispose(); Check(Core.Recovered_Init(s, access) == 1, "isolated resource fixture uses retained actual peer/parameters after acceptor disposal");
        Core.Recovered_UnInit(s, access); s.Dispose(); s.Dispose(); access.Dispose(); access.Dispose(); token.Dispose();
        Check(pair.AcceptProbe.DisposeTransitions == 1 && arena.NewLiveObjects == 0, "all real owners retired once");
    }
    private static void RetiredOwnerReuse()
    {
        using var pair = new Pair(); using var arena = new NewUnpublishedAsyncArena(); var token = arena.NewConstruct(); int oldFd = Fd(pair.AcceptProbe.AcceptedHandle!);
        using (var access = pair.Candidate.NewBorrowForAsyncResources()) using (var s = arena.NewBorrowForResources(token)) Core.Recovered_Init(s, access);
        pair.Candidate.Dispose(); Check(!Open(oldFd), "caller actually retired its own handle between sessions");
        var replacements = new List<Socket>();
        try
        {
            bool reused = false;
            for (int i = 0; i < 64 && !reused; i++) { var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp); replacements.Add(socket); reused = Fd(socket.SafeHandle) == oldFd; }
            Check(reused, "OS naturally reused the old descriptor without closing unrelated descriptors");
            using (var access = pair.Candidate.NewBorrowForAsyncResources())
            using (var s = arena.NewBorrowForResources(token))
            {
                Check(Core.Recovered_UnInit(s, access) == 1 && s.NewBufferUsageForTest.Buffers == 0, "matched cleanup after real owner retirement");
                Check(Open(oldFd) && pair.AcceptProbe.DisposeTransitions == 1, "cleanup never closes a reused integer");
            }
            token.Dispose();
        }
        finally { foreach (var socket in replacements) socket.Dispose(); }
    }
    private static List<(OpCode Op, MemberInfo? Member)> Instructions(MethodBase m)
    {
        var table = typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static).Where(f => f.FieldType == typeof(OpCode)).Select(f => (OpCode)f.GetValue(null)!).ToDictionary(o => unchecked((ushort)o.Value));
        var bytes = m.GetMethodBody()!.GetILAsByteArray()!; int i = 0; var rows = new List<(OpCode, MemberInfo?)>();
        while (i < bytes.Length)
        {
            ushort code = bytes[i++]; if (code == 0xfe) code = (ushort)(0xfe00 | bytes[i++]); var op = table[code]; MemberInfo? member = null;
            int n = op.OperandType switch { OperandType.InlineNone => 0, OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar => 1, OperandType.InlineVar => 2, OperandType.InlineI8 or OperandType.InlineR => 8, OperandType.InlineSwitch => 4 + 4 * BitConverter.ToInt32(bytes, i), _ => 4 };
            if (op.OperandType == OperandType.InlineMethod) member = m.Module.ResolveMethod(BitConverter.ToInt32(bytes, i)); rows.Add((op, member)); i += n;
        }
        return rows;
    }
    private static void ScopeAndModels()
    {
        Check(typeof(KG_AsyncSocketStream).Assembly == typeof(NewUnpublishedAsyncArena).Assembly && typeof(KG_AsyncSocketStream).Assembly.GetName().Name == "GsFoundation.AsyncStream", "one actual Async assembly identity");
        Check(typeof(Core).Assembly.GetReferencedAssemblies().Any(x => x.Name == "GsFoundation.AsyncStream"), "native module references same Async assembly");
        Check(typeof(Core).IsNotPublic && typeof(Core).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly).Length == 0, "no public unregistered Init/accept route");
        Check(typeof(NewLinuxAcceptedCandidate).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly).All(m => m.Name is "CopyLocalEndPoint" or "CopyPeerEndPoint" or "Dispose"), "candidate public API remains bounded");
        var native = typeof(NewNativeAsyncResources).GetMethod("SetNonBlocking", BindingFlags.Static | BindingFlags.NonPublic)!; var il = Instructions(native);
        var calls = il.Select((x, i) => (x, i)).Where(x => x.x.Member?.Name == "Fcntl").ToArray(); Check(calls.Length == 2, "real helper contains both fcntl calls");
        Check(il.Skip(calls[0].i + 1).Take(calls[1].i - calls[0].i - 1).All(x => x.Op.FlowControl != FlowControl.Cond_Branch), "no invented first-fcntl error shortcut");
        foreach (var method in typeof(NewNativeAsyncResources).GetMethods(BindingFlags.Static | BindingFlags.NonPublic).Where(x => x.GetCustomAttribute<DllImportAttribute>() is not null))
        { var a = method.GetCustomAttribute<DllImportAttribute>()!; Check(method.IsPrivate && a.CallingConvention == CallingConvention.Cdecl && a.SetLastError && a.Value == "libc.so.6", "private existing-held-libc syscall binding"); }
        var coreInit = Instructions(typeof(Core).GetMethod("Init", BindingFlags.Static | BindingFlags.NonPublic)!);
        foreach (string name in new[] { "SetNonBlocking", "AllocateBuffer", "ReadAndStoreSize", "ReadAndStoreData", "SetSendBuffer", "CommitInit" })
            Check(coreInit.Count(x => x.Member?.Name == name) == 1, "real Init must reach fixed operation " + name);
        var nativeOption = Instructions(typeof(NewNativeAsyncResources).GetMethod("SetSendBuffer", BindingFlags.Static | BindingFlags.NonPublic)!);
        Check(nativeOption.Count(x => x.Member?.Name == "SetSocketOption") == 1, "send-buffer result originates in actual native setsockopt");
        // MODEL ONLY: actual fd0 and rare native failures are not forced on the OS.
        Check(new NewAsyncNonblockResult(0, -1, 9, 0, 0).SourceReturn == 1, "source helper return depends on second call only");
        Check(new NewAsyncNonblockResult(0, 2, 0, -1, 9).SourceReturn == 0, "actual source native-failure predicate model");
        Check(new NewAsyncNonblockResult(0, 2, 0, 1, 0).SourceReturn == 0, "source second result must equal zero");
    }
    private static int Main()
    {
        try
        {
            Run("actual isolated Init and full UnInit", Normal); Run("actual pairing and reentrant admission", PairingAndReentry); Run("all Init prefixes and retry admission", InitFaults); Run("actual partial UnInit and resumed cleanup", CleanupPrefixes);
            Run("actual allocator budget and fixed source profile", BudgetAndProfile); Run("actual aggregate backing budget", AggregateBudget); Run("thread-affine sessions and independent candidate lifetime", ThreadAndLifetime); Run("retired owner and natural descriptor reuse", RetiredOwnerReuse); Run("single type identity and bounded native models", ScopeAndModels);
            Console.WriteLine(JsonSerializer.Serialize(new { scenarios, assertions, actualCandidates, sourceGsExecuted = false, formalEpollRegistration = false, callbackExecution = false })); return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
internal static class NativeRead
{
    [DllImport("libc.so.6", EntryPoint = "fcntl", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
    internal static extern int Fcntl(int descriptor, int command, int value);
}
