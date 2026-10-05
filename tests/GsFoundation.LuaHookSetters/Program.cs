using System.Buffers.Binary;
using System.Reflection;
using System.Reflection.Emit;
using System.Text.Json;
using Jianxia2.Server.GS.LuaFreshTable;
using Jianxia2.Server.GS.LuaContextArrayOwned;

internal static class Program
{
    static int checks, scenarios;
    static readonly List<object> vectors = new();
    static readonly int[] offsets = { 0xb8, 0xc0, 0xc8 };
    static readonly uint[] stores = { 0xf87101, 0xf87131, 0xf87161 };
    static readonly string[] names = { "lua_setcallhook", "lua_setlinehook", "lua_settraphook" };
    static void Check(bool value, string name) { checks++; if (!value) throw new Exception(name); }
    static void Case(Action action) { action(); scenarios++; }
    static void ThrowsDisposed(Action action)
    {
        checks++;
        try { action(); } catch (ObjectDisposedException) { return; }
        throw new Exception("Expected ObjectDisposedException");
    }
    static New_ColdScalar[] Words(Recovered_ColdStorage s) => new[] { s.FieldB8, s.FieldC0, s.FieldC8 };
    static ulong Exchange(Recovered_ColdStorage s, int field, ulong bits) => field switch
    {
        0 => s.lua_setcallhook(bits), 1 => s.lua_setlinehook(bits), 2 => s.lua_settraphook(bits),
        _ => throw new ArgumentOutOfRangeException(nameof(field))
    };
    static void CheckExchange(Recovered_ColdStorage s, int field, ulong bits, string label)
    {
        var before = Words(s); ulong charge = s.Tables.LastSourceAccountedAtB0;
        long backing = s.NewOwnedBackingBytes; var trace = s.NewCopyColdTrace();
        ulong returned = Exchange(s, field, bits); var after = Words(s);
        Check(returned == before[field].Value, label + " returns captured previous full-width word");
        Check(after[field] == new New_ColdScalar(bits, stores[field]), label + " same word and exact store provenance");
        for (int i = 0; i < 3; i++) if (i != field) Check(after[i] == before[i], label + " other hook word unchanged");
        Check(s.Tables.LastSourceAccountedAtB0 == charge, label + " source accounting untouched");
        Check(s.NewOwnedBackingBytes == backing, label + " owned backing untouched");
        Check(s.NewCopyColdTrace().SequenceEqual(trace), label + " cold construction history not rewritten");
        vectors.Add(new { field = offsets[field], before = before[field].Value, bits, returned, sourceStore = stores[field] });
    }
    static void Main(string[] args)
    {
        Case(() =>
        {
            using var s = Recovered_ColdStorage.Recovered_CreateAtF8e5c8();
            Check(s.FieldB8 == new New_ColdScalar(0, 0xf8e6c6), "actual call hook source null");
            Check(s.FieldC0 == new New_ColdScalar(0, 0xf8e6d5), "actual line hook source null");
            Check(s.FieldC8 == new New_ColdScalar(0, 0xf8e6e4), "actual trap hook source null");
            Check(s.NewOwnedBackingBytes == 0, "no resource allocation required");
            for (int field = 0; field < 3; field++) CheckExchange(s, field, 0, "cold null self exchange");
        });
        ulong[] boundaries = { 0, 1, 0x7fffffff, 0x80000000, 0xffffffff, 0x100000000,
            0x7fffffffffffffff, 0x8000000000000000, 0xffffffffffffffff, 0x0123456789abcdef, 0xfedcba9876543210 };
        for (int field = 0; field < 3; field++)
        {
            int selected = field;
            Case(() =>
            {
                using var s = Recovered_ColdStorage.Recovered_CreateAtF8e5c8();
                foreach (ulong value in boundaries)
                {
                    CheckExchange(s, selected, value, "boundary transition");
                    CheckExchange(s, selected, value, "nonzero or zero self assignment");
                }
                CheckExchange(s, selected, 0, "remove nonzero opaque observation");
            });
        }
        Case(() =>
        {
            using var s = Recovered_ColdStorage.Recovered_CreateAtF8e5c8();
            byte[] model = new byte[240]; var random = new Random(731941);
            Span<byte> bytes = stackalloc byte[8];
            for (int i = 0; i < 4096; i++)
            {
                random.NextBytes(bytes); ulong next = BinaryPrimitives.ReadUInt64LittleEndian(bytes); int field = random.Next(3);
                ulong previous = BinaryPrimitives.ReadUInt64LittleEndian(model.AsSpan(offsets[field], 8));
                BinaryPrimitives.WriteUInt64LittleEndian(model.AsSpan(offsets[field], 8), next);
                ulong actual = Exchange(s, field, next); Check(actual == previous, "independent little-endian byte oracle previous");
                for (int n = 0; n < 3; n++) Check(Words(s)[n].Value == BinaryPrimitives.ReadUInt64LittleEndian(model.AsSpan(offsets[n], 8)), "independent held byte oracle");
            }
            Check(s.Tables.LastSourceAccountedAtB0 == 240 && s.NewOwnedBackingBytes == 0, "4096 swaps retain empty cold backing/account");
        });
        Case(() =>
        {
            using var one = Recovered_ColdStorage.Recovered_CreateAtF8e5c8();
            using var two = Recovered_ColdStorage.Recovered_CreateAtF8e5c8();
            for (int field = 0; field < 3; field++)
            {
                CheckExchange(one, field, boundaries[9], "first receiver");
                CheckExchange(two, field, boundaries[10], "second receiver");
                Check(Words(one)[field].Value == boundaries[9], "no shared/global hook backing");
            }
        });
        Case(() =>
        {
            using var startup = Recovered_ColdStartup.NewCreateCold(10000);
            Check(startup.NewRunFixedInitializer() == New_ColdStartupPhase.NormalStartupEffectsCompleted, "accepted initializer builds actual backing only");
            var s = startup.Storage; var global = startup.GlobalTable!; var root = s.Tables.RootAt50!;
            var stack = s.Stack.StorageAt08.Storage!; var nodes = global.NodesAt00!; var bucket = s.Buckets.StorageAt68.Storage!;
            var tags = s.Tags.ObservedTableAt88!; var refs = s.References.ArrayAt98.Rows!; var closure = s.Closures.RootAt48.Closure!;
            var context = startup.Context!; var contextArray = context.ArrayAtE0;
            var top = s.Stack.PositionAt00; var threshold = s.ThresholdAtA8; var control = startup.AllowHooksAtD0;
            var phase = startup.Phase; ulong accounting = s.Tables.LastSourceAccountedAtB0; long bytes = s.NewOwnedBackingBytes;
            var nodeEvidence = Enumerable.Range(0, nodes.Count * 40).Select(i => nodes.ObserveByte(i / 40, i % 40)).ToArray();
            var stackEvidence = Enumerable.Range(0, stack.Capacity * 16).Select(i => stack.ObserveByte(i / 16, i % 16)).ToArray();
            var tagEvidence = Enumerable.Range(0, 6 * 128).Select(i => tags.ObserveByte(i / 128, i % 128)).ToArray();
            foreach (ulong value in boundaries) for (int field = 0; field < 3; field++) CheckExchange(s, field, value, "real populated held receiver");
            Check(ReferenceEquals(root, s.Tables.RootAt50) && ReferenceEquals(global, startup.GlobalTable), "table chain and actual global identity retained");
            Check(ReferenceEquals(stack, s.Stack.StorageAt08.Storage) && ReferenceEquals(nodes, global.NodesAt00), "same stack and node backing");
            Check(ReferenceEquals(bucket, s.Buckets.StorageAt68.Storage) && ReferenceEquals(tags, s.Tags.ObservedTableAt88), "same actual buckets and tag backing");
            Check(ReferenceEquals(refs, s.References.ArrayAt98.Rows) && ReferenceEquals(closure, s.Closures.RootAt48.Closure), "same reference/closure owner identities");
            Check(ReferenceEquals(context, startup.Context) && ReferenceEquals(contextArray, context.ArrayAtE0), "same context array, no fabricated second receiver");
            Check(s.Stack.PositionAt00 == top && s.ThresholdAtA8 == threshold && startup.AllowHooksAtD0 == control && startup.Phase == phase, "non-hook control state unchanged");
            Check(s.Tables.LastSourceAccountedAtB0 == accounting && s.NewOwnedBackingBytes == bytes && bytes > 0, "real accounting and live backing unchanged");
            Check(Enumerable.Range(0, nodes.Count * 40).Select(i => nodes.ObserveByte(i / 40, i % 40)).SequenceEqual(nodeEvidence), "all actual global node observations unchanged");
            Check(Enumerable.Range(0, stack.Capacity * 16).Select(i => stack.ObserveByte(i / 16, i % 16)).SequenceEqual(stackEvidence), "all actual stack observations unchanged");
            Check(Enumerable.Range(0, 6 * 128).Select(i => tags.ObserveByte(i / 128, i % 128)).SequenceEqual(tagEvidence), "all initialized tag bytes unchanged");
            Check(!startup.NativeExecutionOccurred && startup.OriginalProtectedReturn is null, "no native execution or invented protected return");
            var history = Words(s); startup.Dispose();
            Check(s.NewOwnedBackingBytes == 0 && stack.NewStorageReleased && nodes.NewStorageReleased && tags.NewStorageReleased && refs.NewStorageReleased && closure.NewStorageReleased, "existing real resource cleanup still works");
            Check(Words(s).SequenceEqual(history), "NEW disposal preserves last scalar observations without asserting native hook cleanup");
        });
        Case(() =>
        {
            var s = Recovered_ColdStorage.Recovered_CreateAtF8e5c8();
            for (int field = 0; field < 3; field++) Exchange(s, field, boundaries[9 + field % 2]);
            s.Dispose(); var prior = Words(s);
            for (int field = 0; field < 3; field++) { int selected = field; ThrowsDisposed(() => Exchange(s, selected, 0)); }
            Check(Words(s).SequenceEqual(prior), "disposed admission does not mutate words");
            s.Dispose(); Check(s.NewDisposed, "idempotent NEW cleanup unchanged");
        });
        Case(() =>
        {
            foreach (string name in names)
            {
                var method = typeof(Recovered_ColdStorage).GetMethod(name)!;
                Check(method is not null && method.ReturnType == typeof(ulong) && method.GetParameters().Single().ParameterType == typeof(ulong), "exported original name with explicit scalar observation API");
                var calls = DecodeCalls(method!);
                Check(calls.All(m => m.DeclaringType == typeof(ObjectDisposedException) || m.DeclaringType == typeof(New_ColdScalar) || m.DeclaringType == typeof(Recovered_ColdStorage)), "compiled leaf has no invocation, native interop, registration or runtime dependency");
                string word = name switch { "lua_setcallhook" => "FieldB8", "lua_setlinehook" => "FieldC0", _ => "FieldC8" };
                Check(calls.Count(m => m.Name == "get_" + word) == 1 && calls.Count(m => m.Name == "set_" + word) == 1, "one actual same held property read and write");
                Check(calls.FindIndex(m => m.Name == "get_" + word) < calls.FindIndex(m => m.Name == "set_" + word), "compiled read-before-write");
            }
        });
        string output = args.Length == 0 ? "runtime/gs-foundation/lua-hook-setters/acceptance" : args[0];
        Directory.CreateDirectory(output); var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(Path.Combine(output, "results.json"), JsonSerializer.Serialize(new { scenarios, checks, vectors = vectors.Count, byteOracleOperations = 4096,
            originalFunctionBytes = 144, originalOrLuaExecution = false, hookInvocation = false, sameHeldColdStorage = true, startupBoundaryUnchanged = "f9935c", vmReadyClaim = false }, options) + "\n");
        File.WriteAllText(Path.Combine(output, "exchange-vectors.json"), JsonSerializer.Serialize(vectors, options) + "\n");
        Console.WriteLine($"PASS: {scenarios} scenarios / {checks} checks / {vectors.Count} vectors");
    }
    static List<MethodBase> DecodeCalls(MethodInfo method)
    {
        var result = new List<MethodBase>(); byte[] il = method.GetMethodBody()!.GetILAsByteArray()!;
        var codes = typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static).Where(f => f.FieldType == typeof(OpCode)).Select(f => (OpCode)f.GetValue(null)!).ToDictionary(c => unchecked((ushort)c.Value));
        for (int at = 0; at < il.Length;)
        {
            ushort value = il[at++]; if (value == 0xfe) value = (ushort)(0xfe00 | il[at++]); var code = codes[value];
            int size = code.OperandType switch { OperandType.InlineNone => 0, OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar => 1,
                OperandType.InlineVar => 2, OperandType.InlineI8 or OperandType.InlineR => 8, OperandType.InlineSwitch => 4 + 4 * BitConverter.ToInt32(il, at), _ => 4 };
            if (code.OperandType == OperandType.InlineMethod) result.Add(method.Module.ResolveMethod(BitConverter.ToInt32(il, at))!);
            at += size;
        }
        return result;
    }
}
