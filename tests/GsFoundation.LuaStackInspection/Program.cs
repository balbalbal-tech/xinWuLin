using System.Buffers.Binary;
using System.Reflection;
using System.Reflection.Emit;
using System.Text.Json;
using Jianxia2.Server.GS.LuaFreshTable;
using Outcome = Jianxia2.Server.GS.LuaFreshTable.New_StackInspectionOutcome;

internal static class Program
{
    static int checks, scenarios;
    static readonly List<object> vectors = new();
    static void Check(bool value, string message) { checks++; if (!value) throw new Exception(message); }
    static void Case(Action action) { action(); scenarios++; }
    static object Field(object o, string name) => o.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(o)!;
    static void Field(object o, string name, object value) => o.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(o, value);
    static void Position(Recovered_StackStorageOwner s, string name, int index)
        => Field(s, name, new New_StackPositionObservation(true, new New_StackPosition(s.StorageAt08.Storage!, index), null));
    static void Scalar(New_StackScalarInspection result, int value, Outcome outcome = Outcome.ValueReturned)
        => Check(result.Outcome == outcome && result.OriginalReturn == value && !result.NativeExecutionOccurred, "exact scalar result and source outcome");
    static void Unknown(New_StackScalarInspection result, Outcome outcome)
        => Check(result.Outcome == outcome && result.OriginalReturn is null, "unavailable is never fabricated as -1 or false");

    sealed class Fixture : IDisposable
    {
        public readonly Recovered_ColdStorage Cold = Recovered_ColdStorage.Recovered_CreateAtF8e5c8();
        public Recovered_StackStorageOwner Stack => Cold.Stack;
        public Recovered_StackCells Cells => Stack.StorageAt08.Storage!;
        public Fixture(bool values = true)
        {
            Check(Stack.Recovered_InitializeAtF88c20(32).Outcome == New_StackInitializationOutcome.NormalInitializationEffectsCompleted, "actual stack initialized");
            if (!values) return;
            var bucket = Cold.Buckets.NewBeginAtF8e994();
            Check(bucket.NewAdvance(Cold.Buckets).Phase == New_BucketOperationPhase.NormalInitializationEffectsCompleted, "actual independent bucket initialization");
            Check(Cold.Buckets.NewEnableStringStorage() == New_StringEnableOutcome.Enabled, "actual same-owner string domain");
            Check(Stack.Recovered_PushNewTableAtF861af().Outcome == New_StackTablePushOutcome.NormalPushEffectsCompleted, "actual table at slot0");
            Check(Cold.Closures.Recovered_PushErrorReporterAtF85b35().Outcome == New_StartupClosureOutcome.NormalClosurePushEffectsCompleted, "actual symbolic C closure at slot1, not invoked");
            Check(Stack.Recovered_PushStringAtF85aec(Cold.Buckets, "argument\0"u8).Outcome == New_StringPushOutcome.NormalStringPushEffectsCompleted, "actual string at slot2");
            Check(Cold.Buckets.Recovered_FirstUserdataAtF869de(Stack).Phase == New_UserdataPhase.NormalProducerReturn, "actual first userdata at slot3, no stdio/library/global setup");
        }
        public void Dispose() => Cold.Dispose();
    }
    static string Snapshot(Fixture f)
    {
        var c = f.Cold; var s = f.Stack; var cells = f.Cells;
        return JsonSerializer.Serialize(new
        {
            top = s.PositionAt00.Position?.CellIndex, cbase = s.PositionAt20.Position?.CellIndex, limit = s.LimitAt10.Position?.CellIndex,
            topEvidence = s.PositionAt00.SourceStoreAddress, baseEvidence = s.PositionAt20.SourceStoreAddress, limitEvidence = s.LimitAt10.SourceStoreAddress,
            size = s.SizeAt18, b0 = c.Tables.LastSourceAccountedAtB0, backing = c.NewOwnedBackingBytes, c.FieldB8, c.FieldC0, c.FieldC8, c.ThresholdAtA8,
            cellBytes = Enumerable.Range(0, cells.Capacity * 16).Select(i => cells.NewObserveCellByte(i / 16, i % 16)).ToArray(),
            raw = (byte[])Field(cells, "_bytes"), kinds = Field(cells, "_cellWriteKinds"),
            stringCount = c.Buckets.CountAt60, userdataCount = c.Buckets.CountAt78, stringSize = c.Buckets.SizeAt58, userdataSize = c.Buckets.SizeAt70,
            tableRootCount = c.Tables.RootAt50?.NodesAt00?.Count,
            closure = c.Closures.RootAt48.Closure is { NewStorageReleased: false } closure ? Enumerable.Range(0, 32).Select(closure.ObserveByte).ToArray() : null,
            userdata = c.Buckets.NewOwnedUserdata is { NewStorageReleased: false } userdata ? Enumerable.Range(0, 56).Select(userdata.ObserveByte).ToArray() : null,
            coldTrace = c.NewCopyColdTrace()
        });
    }
    static void InvokeAll(Fixture f, int index)
    {
        _ = f.Stack.Recovered_AcceptableIndexAtF84c0e(index); _ = f.Stack.Recovered_GetTopAtF84cf7(); _ = f.Stack.Recovered_StackSpaceAtF84cce();
        _ = f.Stack.Recovered_TypeAtF853d9(index); _ = f.Stack.Recovered_IsStringAtF854f9(index); _ = f.Stack.Recovered_IsCFunctionAtF85440(index);
    }
    static void Main(string[] args)
    {
        Case(() =>
        {
            using var f = new Fixture(); var s = f.Stack;
            var table = f.Cells.NewObserveTableReference(0).Table; var closure = f.Cells.NewObserveClosureReference(1).Closure;
            var str = f.Cells.NewObserveStringReference(2).String; var userdata = f.Cells.NewObserveUserdataReference(3).Object;
            Check(table is not null && closure is not null && str is not null && userdata is not null, "all four real producer identities");
            string before = Snapshot(f); Scalar(s.Recovered_GetTopAtF84cf7(), 4); Scalar(s.Recovered_StackSpaceAtF84cce(), 27);
            int[] types = { 4, 5, 3, 0 };
            for (int i = 0; i < 4; i++) foreach (int index in new[] { i + 1, i - 4 })
            {
                var located = s.Recovered_AcceptableIndexAtF84c0e(index);
                Check(located.Outcome == Outcome.ValueReturned && located.Position == f.Cells.GetPosition(i), "positive and negative resolve same actual cell");
                Scalar(s.Recovered_TypeAtF853d9(index), types[i]); Scalar(s.Recovered_IsStringAtF854f9(index), types[i] == 3 ? 1 : 0);
                Scalar(s.Recovered_IsCFunctionAtF85440(index), types[i] == 5 ? 1 : 0);
                vectors.Add(new { index, slot = i, type = types[i] });
            }
            Scalar(s.Recovered_TypeAtF853d9(5), -1, Outcome.OriginalNoValue); Scalar(s.Recovered_IsStringAtF854f9(5), 0, Outcome.OriginalNoValue);
            Scalar(s.Recovered_IsCFunctionAtF85440(5), 0, Outcome.OriginalNoValue);
            Unknown(s.Recovered_TypeAtF853d9(0), Outcome.NewPositionOutsideOwnedStorage);
            Unknown(s.Recovered_TypeAtF853d9(-5), Outcome.NewPositionOutsideOwnedStorage);
            Check(Snapshot(f) == before, "successful and rejected inspection leaves complete actual state unchanged");
            Check(ReferenceEquals(table, f.Cells.NewObserveTableReference(0).Table) && ReferenceEquals(closure, f.Cells.NewObserveClosureReference(1).Closure) &&
                ReferenceEquals(str, f.Cells.NewObserveStringReference(2).String) && ReferenceEquals(userdata, f.Cells.NewObserveUserdataReference(3).Object), "all original object identities retained");
        });
        Case(() =>
        {
            using var f = new Fixture(false); var s = f.Stack;
            Scalar(s.Recovered_GetTopAtF84cf7(), 0); Scalar(s.Recovered_StackSpaceAtF84cce(), 31);
            Scalar(s.Recovered_TypeAtF853d9(1), -1, Outcome.OriginalNoValue);
            Unknown(s.Recovered_TypeAtF853d9(-1), Outcome.NewPositionOutsideOwnedStorage);
            Position(s, "_position00", 1);
            Unknown(s.Recovered_TypeAtF853d9(1), Outcome.SourceTypeUnavailable);
            Unknown(s.Recovered_IsStringAtF854f9(1), Outcome.SourceTypeUnavailable);
            Unknown(s.Recovered_IsCFunctionAtF85440(1), Outcome.SourceTypeUnavailable);
        });
        Case(() =>
        {
            using var f = new Fixture(); var s = f.Stack;
            Position(s, "_position20", 2);
            Scalar(s.Recovered_GetTopAtF84cf7(), 2);
            Scalar(s.Recovered_TypeAtF853d9(0), 5); // source accepts physical Cbase-1; do not invent index-zero rejection
            Scalar(s.Recovered_TypeAtF853d9(1), 3); Scalar(s.Recovered_TypeAtF853d9(-1), 0);
            Scalar(s.Recovered_TypeAtF853d9(3), -1, Outcome.OriginalNoValue);
            Position(s, "_position20", 6); Scalar(s.Recovered_GetTopAtF84cf7(), -2);
            Position(s, "_limit10", 2); Scalar(s.Recovered_StackSpaceAtF84cce(), -2);
            Field(s, "_position20", default(New_StackPositionObservation));
            Scalar(s.Recovered_TypeAtF853d9(-1), 0); // negative helper must not read Cbase
            Unknown(s.Recovered_TypeAtF853d9(1), Outcome.SourcePositionUnavailable);
        });
        Case(() =>
        {
            using var f = new Fixture(); var s = f.Stack;
            int[] indices = { int.MinValue, -10000, -73, -5, -4, -1, 0, 1, 2, 4, 5, 72, 10000, int.MaxValue };
            var random = new Random(923781); int cases = 0;
            for (int trial = 0; trial < 512; trial++)
            {
                int top = random.Next(f.Cells.Capacity + 1), cbase = random.Next(f.Cells.Capacity + 1), limit = random.Next(f.Cells.Capacity + 1);
                Position(s, "_position00", top); Position(s, "_position20", cbase); Position(s, "_limit10", limit);
                Scalar(s.Recovered_GetTopAtF84cf7(), top - cbase); Scalar(s.Recovered_StackSpaceAtF84cce(), limit - top);
                foreach (int index in indices)
                {
                    // Independent arbitrary-width oracle: sign extension precedes the -1 or scaled offset.
                    System.Numerics.BigInteger cell = index >= 0 ? (System.Numerics.BigInteger)cbase + index - 1 : (System.Numerics.BigInteger)top + index;
                    Outcome expected = index >= 0 && cell >= top ? Outcome.OriginalNoValue : cell < 0 || cell >= f.Cells.Capacity ? Outcome.NewPositionOutsideOwnedStorage : Outcome.ValueReturned;
                    var actual = s.Recovered_AcceptableIndexAtF84c0e(index);
                    Check(actual.Outcome == expected, "independent full signed32 index oracle");
                    Check(expected == Outcome.ValueReturned ? actual.Position == f.Cells.GetPosition((int)cell) : actual.Position is null, "exact real backing index or absent position");
                    cases++;
                }
            }
            Check(cases == 7168, "all index boundary vectors checked without large allocation");
            Position(s, "_position00", f.Cells.Capacity); Position(s, "_position20", f.Cells.Capacity);
            Check(s.Recovered_AcceptableIndexAtF84c0e(-1).Position == f.Cells.GetPosition(f.Cells.Capacity - 1), "one-past arithmetic to actual last cell");
        });
        Case(() =>
        {
            using var f = new Fixture(); var s = f.Stack;
            // Private raw observation fixtures cover tags whose source producers are not yet reconstructed.
            var bytes = (byte[])Field(f.Cells, "_bytes");
            foreach (int type in new[] { int.MinValue, -1, 0, 1, 2, 3, 4, 5, 6, 7, 8, int.MaxValue })
            {
                BinaryPrimitives.WriteInt32LittleEndian(bytes, type);
                Scalar(s.Recovered_TypeAtF853d9(1), type);
                Scalar(s.Recovered_IsStringAtF854f9(1), type is 2 or 3 ? 1 : 0);
                if (type != 5) Scalar(s.Recovered_IsCFunctionAtF85440(1), 0);
                else Unknown(s.Recovered_IsCFunctionAtF85440(1), Outcome.SourceClosureUnavailable);
            }
            var kinds = (byte[])Field(f.Cells, "_cellWriteKinds"); kinds[0] &= 253;
            Unknown(s.Recovered_TypeAtF853d9(1), Outcome.SourceTypeUnavailable);
        });
        Case(() =>
        {
            using var f = new Fixture(); var closure = f.Cells.NewObserveClosureReference(1).Closure!;
            var bytes = (byte[])Field(closure, "_bytes"); var known = (byte[])Field(closure, "_known");
            foreach (ushort kind in new ushort[] { 0, 1, 2, 255, 256, 32768, 65535 })
            { BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(24), kind); Scalar(f.Stack.Recovered_IsCFunctionAtF85440(2), kind == 0 ? 0 : 1); }
            known[25] = 0; Unknown(f.Stack.Recovered_IsCFunctionAtF85440(2), Outcome.SourceClosureKindUnavailable);
            known[25] = (byte)New_ClosureByteKind.SourceScalar;
            f.Cold.Closures.Dispose(); Scalar(f.Stack.Recovered_TypeAtF853d9(2), 5);
            Unknown(f.Stack.Recovered_IsCFunctionAtF85440(2), Outcome.SourceClosureUnavailable);
            Scalar(f.Stack.Recovered_IsStringAtF854f9(2), 0);
        });
        Case(() =>
        {
            using var f = new Fixture(); var s = f.Stack;
            var top = s.PositionAt00; var cbase = s.PositionAt20; var limit = s.LimitAt10;
            Field(s, "_position00", default(New_StackPositionObservation)); Field(s, "_position20", default(New_StackPositionObservation));
            Check(s.Recovered_GetTopAtF84cf7().StoppedBeforeAddress == 0xf84d03, "gettop reads top before unknown Cbase");
            Check(s.Recovered_AcceptableIndexAtF84c0e(1).StoppedBeforeAddress == 0xf84c23, "positive helper reads Cbase before top");
            Check(s.Recovered_AcceptableIndexAtF84c0e(-1).StoppedBeforeAddress == 0xf84c5a, "negative helper reads top only");
            Field(s, "_limit10", default(New_StackPositionObservation));
            Check(s.Recovered_StackSpaceAtF84cce().StoppedBeforeAddress == 0xf84cda, "stackspace reads limit before top");
            Field(s, "_position00", top); Field(s, "_position20", cbase); Field(s, "_limit10", limit);
            using var foreign = new Fixture(false);
            Field(s, "_position00", new New_StackPositionObservation(true, foreign.Cells.GetPosition(0), null));
            Unknown(s.Recovered_GetTopAtF84cf7(), Outcome.NewPositionOutsideOwnedStorage);
            Position(s, "_position00", -1); Unknown(s.Recovered_GetTopAtF84cf7(), Outcome.NewPositionOutsideOwnedStorage);
            Position(s, "_position00", f.Cells.Capacity + 1); Unknown(s.Recovered_GetTopAtF84cf7(), Outcome.NewPositionOutsideOwnedStorage);
        });
        Case(() =>
        {
            string[] expected = { "userdata", "nil", "number", "string", "table", "function", "", "lightuserdata" };
            Check(Recovered_LuaTypeNames.luaO_typenames.SequenceEqual(expected), "exact exported original8-entry data, including empty6 and lightuserdata7");
            for (int type = 0; type < 8; type++)
            {
                var result = Recovered_LuaTypeNames.Recovered_TypeNameAtF85413(type);
                Check(result.Outcome == Outcome.ValueReturned && result.Name == expected[type] && result.SourceLiteralAddress is not null && result.OriginalRuntimePointerReturn is null, "type name data without invented runtime pointer");
            }
            Check(Recovered_LuaTypeNames.Recovered_TypeNameAtF85413(-1) == new New_StackTypeNameInspection(Outcome.OriginalNoValue, "no value", 0x157f0f6), "original minus1 literal branch");
            foreach (int type in new[] { int.MinValue, -2, 8, int.MaxValue })
            { var result = Recovered_LuaTypeNames.Recovered_TypeNameAtF85413(type); Check(result.Outcome == Outcome.NewTypeOutsideNameTable && result.Name is null && result.SourceLiteralAddress is null, "unsafe source table offset rejected by explicit NEW bound"); }
        });
        Case(() =>
        {
            using var f = new Fixture(); string before = Snapshot(f);
            foreach (int index in new[] { int.MinValue, -5, -4, -1, 0, 1, 2, 3, 4, 5, int.MaxValue }) for (int n = 0; n < 100; n++) InvokeAll(f, index);
            Check(Snapshot(f) == before, "1100 complete API traversals leave every captured live byte/reference/field unchanged");
            var table = f.Cells.NewObserveTableReference(0).Table!; var closure = f.Cells.NewObserveClosureReference(1).Closure!;
            var str = f.Cells.NewObserveStringReference(2).String!; var userdata = f.Cells.NewObserveUserdataReference(3).Object!; var cells = f.Cells;
            f.Dispose(); Check(cells.NewStorageReleased && table.NewStorageReleased && closure.NewStorageReleased && str.NewStorageReleased && userdata.NewStorageReleased && f.Cold.NewOwnedBackingBytes == 0, "ordinary same-owner cleanup still releases real backing");
            foreach (Action action in new Action[] { () => f.Stack.Recovered_GetTopAtF84cf7(), () => f.Stack.Recovered_TypeAtF853d9(1), () => f.Stack.Recovered_IsCFunctionAtF85440(1) })
            { bool caught = false; try { action(); } catch (ObjectDisposedException) { caught = true; } Check(caught, "explicit NEW disposed receiver admission"); }
        });
        Case(() =>
        {
            var methods = typeof(Recovered_StackStorageOwner).GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(m => m.Name is "NewReadInspectionPosition" or "Recovered_AcceptableIndexAtF84c0e" or "Recovered_StackSpaceAtF84cce" or "Recovered_GetTopAtF84cf7" or "Recovered_TypeAtF853d9" or "Recovered_IsCFunctionAtF85440" or "Recovered_IsStringAtF854f9").ToArray();
            Check(methods.Length == 7, "all actual receiver helper/API bodies covered");
            foreach (var method in methods)
            {
                var ops = Decode(method);
                Check(!ops.Any(o => o.Code == OpCodes.Stfld || o.Code == OpCodes.Stsfld || o.Code.Name!.StartsWith("stelem", StringComparison.Ordinal)), "compiled inspector has no receiver/array writes");
                Check(!ops.Any(o => o.Name is not null && (o.Name.Contains("Push", StringComparison.Ordinal) || o.Name.Contains("Write", StringComparison.Ordinal) || o.Name.Contains("Advance", StringComparison.Ordinal) || o.Name.Contains("Invoke", StringComparison.Ordinal))), "compiled inspector has no producer or execution calls");
            }
        });
        string output = args.Length == 0 ? "runtime/gs-foundation/lua-stack-inspection/acceptance" : args[0]; Directory.CreateDirectory(output);
        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(Path.Combine(output, "results.json"), JsonSerializer.Serialize(new { scenarios, checks, sourceFunctions = 7, fullSourceBytes = 425,
            indexOracleCases = 7168, pureReadTraversals = 1100, globalStdioRehashOrFunctionExecution = false, originalOrLuaExecuted = false,
            privateUnknownAndRawTypeFixtures = true, fullVmReady = false }, options) + "\n");
        File.WriteAllText(Path.Combine(output, "actual-value-vectors.json"), JsonSerializer.Serialize(vectors, options) + "\n");
        Console.WriteLine($"PASS: {scenarios} scenarios / {checks} checks");
    }
    static List<(OpCode Code, string? Name)> Decode(MethodInfo method)
    {
        var result = new List<(OpCode, string?)>(); var il = method.GetMethodBody()!.GetILAsByteArray()!;
        var codes = typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static).Where(f => f.FieldType == typeof(OpCode)).Select(f => (OpCode)f.GetValue(null)!).ToDictionary(c => unchecked((ushort)c.Value));
        for (int at = 0; at < il.Length;)
        {
            ushort value = il[at++]; if (value == 0xfe) value = (ushort)(0xfe00 | il[at++]); var code = codes[value];
            int size = code.OperandType switch { OperandType.InlineNone => 0, OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar => 1,
                OperandType.InlineVar => 2, OperandType.InlineI8 or OperandType.InlineR => 8, OperandType.InlineSwitch => 4 + 4 * BitConverter.ToInt32(il, at), _ => 4 };
            MemberInfo? member = code.OperandType is OperandType.InlineMethod or OperandType.InlineField ? method.Module.ResolveMember(BitConverter.ToInt32(il, at)) : null;
            result.Add((code, member?.Name)); at += size;
        }
        return result;
    }
}
