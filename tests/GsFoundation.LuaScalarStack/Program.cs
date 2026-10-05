using System.Buffers.Binary;
using System.Reflection;
using System.Reflection.Emit;
using System.Text.Json;
using Jianxia2.Server.GS.LuaFreshTable;
using Outcome = Jianxia2.Server.GS.LuaFreshTable.New_ScalarStackOutcome;
internal static class Program
{
    static int checks, scenarios; static readonly List<object> vectors = new();
    static void Check(bool value, string message) { checks++; if (!value) throw new Exception(message); }
    static void Case(Action action) { action(); scenarios++; }
    static object? Field(object o, string name) => o.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(o);
    static void Field(object o, string name, object value) => o.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(o, value);
    static void Position(Fixture f, string name, int index) => Field(f.S, name, new New_StackPositionObservation(true, new New_StackPosition(f.Cells, index), null));
    static double Number(ulong bits) => BitConverter.UInt64BitsToDouble(bits);
    static void Normal(New_ScalarStackResult r) => Check(r.Outcome == Outcome.NormalEffectsCompleted && !r.NativeExecutionOccurred && !r.OriginalErrorFunctionExecuted && r.OriginalPointerReturn is null, "real normal effects without native execution");
    sealed class Fixture : IDisposable
    {
        public readonly Recovered_ColdStorage C = Recovered_ColdStorage.Recovered_CreateAtF8e5c8();
        public Recovered_StackStorageOwner S => C.Stack;
        public Recovered_StackCells Cells => S.StorageAt08.Storage!;
        public int Top => S.PositionAt00.Position!.Value.CellIndex;
        public Fixture(int logical = 16) { Check(S.Recovered_InitializeAtF88c20(logical).Outcome == New_StackInitializationOutcome.NormalInitializationEffectsCompleted, "actual initial stack"); }
        public void Buckets() { var op = C.Buckets.NewBeginAtF8e994(); Check(op.NewAdvance(C.Buckets).Phase == New_BucketOperationPhase.NormalInitializationEffectsCompleted, "actual buckets"); Check(C.Buckets.NewEnableStringStorage() == New_StringEnableOutcome.Enabled, "actual string domain"); }
        public void Dispose() => C.Dispose();
    }
    static void ScalarBytes(Fixture f, int cell, ulong bits, int type)
    {
        Check(f.Cells.NewObserveScalarPayloadBits(cell) == bits, "exact source64 payload knowledge");
        for (int at = 0; at < 16; at++)
        {
            var b = f.Cells.NewObserveCellByte(cell, at);
            if (at < 4) Check(b.Kind == New_StackCellByteKind.SourceScalar && b.Value == (byte)((uint)type >> (at * 8)), "exact type DWORD");
            else if (at < 8) Check(b.Value is null && b.Kind == New_StackCellByteKind.Unknown, "padding remains source unknown");
            else Check(b.Kind == New_StackCellByteKind.SourceScalar && b.Value == unchecked((byte)(bits >> ((at - 8) * 8))), "every source payload byte preserved");
        }
        Check(!f.Cells.NewObserveTableReference(cell).IsKnown && !f.Cells.NewObserveClosureReference(cell).IsKnown && !f.Cells.NewObserveStringReference(cell).IsKnown && !f.Cells.NewObserveUserdataReference(cell).IsKnown, "numeric overwrite drops all typed reference observations");
    }
    static void Main(string[] args)
    {
        Case(() =>
        {
            using var f = new Fixture(); ulong before = f.C.Tables.LastSourceAccountedAtB0;
            var r = f.S.Recovered_PushNilAtF859b2(); Normal(r); Check(!r.PayloadWritten && r.TypeWrites == 1 && r.TopWrites == 1 && r.LastStoreAddress == 0xf859ff, "nil source stores only type then top");
            Check(f.Top == 1 && f.S.Recovered_TypeAtF853d9(1).OriginalReturn == 1 && f.Cells.NewObserveScalarPayloadBits(0) is null, "real nil value and unknown payload");
            for (int i = 4; i < 16; i++) Check(f.Cells.ObserveByte(0, i) is null, "nil does not initialize padding or payload");
            Check(f.C.Tables.LastSourceAccountedAtB0 == before, "no original accounting charge for stack stores or NEW metadata");
            Check(f.S.NewStackTableReferenceBackingBytes == f.Cells.Capacity * 9L, "NEW actual evidence/reference metadata held and accounted separately");
        });
        ulong[] edges = { 0, 0x8000000000000000, 1, 0x8000000000000001, 0x3ff0000000000000, 0xbff0000000000000,
            0x7ff0000000000000, 0xfff0000000000000, 0x7ff8000000000001, 0x7ff0000000000001, 0xfff80000deadbeef, ulong.MaxValue };
        Case(() =>
        {
            using var f = new Fixture(); ulong accounted = f.C.Tables.LastSourceAccountedAtB0;
            foreach (ulong bits in edges)
            {
                Normal(f.S.Recovered_SetTopAtF85237(0)); var r = f.S.Recovered_PushNumberAtF85a04(Number(bits)); Normal(r);
                Check(r.PayloadWritten && r.TypeWrites == 1 && r.TopWrites == 1 && r.LastStoreAddress == 0xf85a65, "number source payload/type/top effects");
                ScalarBytes(f, 0, bits, 2); Check(f.Top == 1 && f.S.Recovered_TypeAtF853d9(1).OriginalReturn == 2 && f.S.Recovered_IsStringAtF854f9(1).OriginalReturn == 1, "new actual number through existing inspection API");
                Normal(f.S.Recovered_SetTopAtF85237(-2)); Normal(f.S.Recovered_PushNilAtF859b2()); ScalarBytes(f, 0, bits, 1);
                Check(f.S.Recovered_IsStringAtF854f9(1).OriginalReturn == 0, "nil changes only type interpretation");
                vectors.Add(new { bits, resultingNilRetainsBits = f.Cells.NewObserveScalarPayloadBits(0), top = f.Top });
            }
            var random = new Random(851047); byte[] raw = new byte[8];
            for (int i = 0; i < 1024; i++) { random.NextBytes(raw); ulong bits = BinaryPrimitives.ReadUInt64LittleEndian(raw); Normal(f.S.Recovered_SetTopAtF85237(0)); Normal(f.S.Recovered_PushNumberAtF85a04(Number(bits))); ScalarBytes(f, 0, bits, 2); }
            Check(f.C.Tables.LastSourceAccountedAtB0 == accounted, "all edge/random stores preserve original source accounting");
        });
        Case(() =>
        {
            using var f = new Fixture();
            for (int i = 0; i < 5; i++) Normal(f.S.Recovered_PushNumberAtF85a04(Number(edges[i])));
            byte[] before = ((byte[])Field(f.Cells, "_bytes")!).ToArray();
            Normal(f.S.Recovered_SetTopAtF85237(2)); Check(f.Top == 2 && ((byte[])Field(f.Cells, "_bytes")!).SequenceEqual(before), "positive shrink clears no cells");
            var grown = f.S.Recovered_SetTopAtF85237(5); Normal(grown); Check(grown.TypeWrites == 3 && grown.TopWrites == 3 && grown.LastStoreAddress == 0xf88e5a && f.Top == 5, "positive growth fills each actual cell then advances");
            for (int i = 2; i < 5; i++) ScalarBytes(f, i, edges[i], 1);
            var same = f.S.Recovered_SetTopAtF85237(-1); Normal(same); Check(same.TopWrites == 1 && same.LastStoreAddress == 0xf85285 && f.S.PositionAt00.SourceStoreAddress == 0xf85285, "negative minus1 still performs source top write");
            Normal(f.S.Recovered_SetTopAtF85237(-3)); Check(f.Top == 3, "negative relative adjustment");
            Position(f, "_position20", 1); Normal(f.S.Recovered_SetTopAtF85237(1)); Check(f.Top == 2 && f.S.Recovered_GetTopAtF84cf7().OriginalReturn == 1, "positive settop uses captured Cbase");
            Normal(f.S.Recovered_SetTopAtF85237(0)); Check(f.Top == 1, "zero is current Cbase, not absolute allocation base");
        });
        foreach (string kind in new[] { "table", "closure", "string", "userdata" })
        {
            string selected = kind;
            Case(() =>
            {
                using var f = new Fixture(); if (selected is "string" or "userdata") f.Buckets();
                // Start with numeric bytes, overwrite through each unmodified source producer API.
                Normal(f.S.Recovered_PushNumberAtF85a04(Number(0x7ff80000cafebabe))); Normal(f.S.Recovered_SetTopAtF85237(0));
                object actual;
                if (selected == "table") { Check(f.S.Recovered_PushNewTableAtF861af().Outcome == New_StackTablePushOutcome.NormalPushEffectsCompleted, "real table writer"); actual = f.Cells.NewObserveTableReference(0).Table!; }
                else if (selected == "closure") { Check(f.C.Closures.Recovered_PushErrorReporterAtF85b35().Outcome == New_StartupClosureOutcome.NormalClosurePushEffectsCompleted, "real closure writer"); actual = f.Cells.NewObserveClosureReference(0).Closure!; }
                else if (selected == "string") { Check(f.S.Recovered_PushStringAtF85aec(f.C.Buckets, "value\0"u8).Outcome == New_StringPushOutcome.NormalStringPushEffectsCompleted, "real string writer"); actual = f.Cells.NewObserveStringReference(0).String!; }
                else { Check(f.C.Buckets.Recovered_FirstUserdataAtF869de(f.S).Phase == New_UserdataPhase.NormalProducerReturn, "real userdata writer"); actual = f.Cells.NewObserveUserdataReference(0).Object!; }
                Check(actual is not null && f.Cells.NewObserveScalarPayloadBits(0) is null && (((byte[])Field(f.Cells, "_cellWriteKinds")!)[0] & 32) == 0, "each reference writer clears numeric knowledge bit");
                for (int i = 8; i < 16; i++) Check(f.Cells.NewObserveCellByte(0, i).Kind == New_StackCellByteKind.ManagedReference && f.Cells.ObserveByte(0, i) is null, "no stale number exposed as native reference bytes");
                Normal(f.S.Recovered_SetTopAtF85237(0)); Normal(f.S.Recovered_PushNilAtF859b2());
                Check(f.Cells.NewObserveScalarPayloadBits(0) is null && f.Cells.NewObserveCellByte(0, 8).Kind == New_StackCellByteKind.ManagedReference, "nil retains actual reference payload observation");
                object? kept = selected switch { "table" => f.Cells.NewObserveTableReference(0).Table, "closure" => f.Cells.NewObserveClosureReference(0).Closure, "string" => f.Cells.NewObserveStringReference(0).String, _ => f.Cells.NewObserveUserdataReference(0).Object };
                Check(ReferenceEquals(kept, actual), "nil never destroys or changes held object identity");
                Normal(f.S.Recovered_SetTopAtF85237(0)); ulong charge = f.C.Tables.LastSourceAccountedAtB0;
                Normal(f.S.Recovered_PushNumberAtF85a04(Number(0x8000000000000001))); ScalarBytes(f, 0, 0x8000000000000001, 2);
                Check(f.C.Tables.LastSourceAccountedAtB0 == charge, "reference to number replacement is not source GC/account decrement");
                Check(!(bool)actual!.GetType().GetProperty("NewStorageReleased")!.GetValue(actual)!, "clearing stack reference does not destroy owning object's backing");
                f.Dispose(); Check((bool)actual!.GetType().GetProperty("NewStorageReleased")!.GetValue(actual)! && f.C.NewOwnedBackingBytes == 0, "real owning lifetime eventually releases object and numeric metadata");
            });
        }
        foreach (bool number in new[] { false, true }) Case(() =>
        {
            using var f = new Fixture(2); Normal(f.S.Recovered_PushNumberAtF85a04(1)); ulong accounting = f.C.Tables.LastSourceAccountedAtB0;
            var r = number ? f.S.Recovered_PushNumberAtF85a04(Number(ulong.MaxValue)) : f.S.Recovered_PushNilAtF859b2();
            Check(r.Outcome == Outcome.PendingOriginalErrorAtF89a38 && r.TypeWrites == 1 && r.PayloadWritten == number && r.TopWrites == 0 && r.LimitWritten && r.StoppedBeforeAddress == 0xf88d71, "full push retains prefix and stops before error function");
            Check(f.Top == 1 && f.S.LimitAt10.Position!.Value.CellIndex == 41 && f.S.LimitAt10.SourceStoreAddress == 0xf88d5f, "actual source limit+40 with unchanged top");
            Check(f.Cells.ObserveByte(1, 0) == (number ? 2 : 1) && f.C.Tables.LastSourceAccountedAtB0 == accounting, "type prefix survives without accounting change");
            Check(f.S.Recovered_PushNilAtF859b2().Outcome == Outcome.PreviousCallIncomplete && f.S.Recovered_SetTopAtF85237(0).Outcome == Outcome.PreviousCallIncomplete && f.S.Recovered_PushNewTableAtF861af().Outcome == New_StackTablePushOutcome.PreviousCallIncomplete, "no scalar or old writer can retry the error prefix");
            Check(!r.OriginalErrorFunctionExecuted, "no simulated error return or native EH");
        });
        Case(() =>
        {
            using var f = new Fixture(5); byte[] before = ((byte[])Field(f.Cells, "_bytes")!).ToArray();
            var r = f.S.Recovered_SetTopAtF85237(4);
            Check(r.Outcome == Outcome.PendingOriginalErrorAtF89a38 && r.TypeWrites == 0 && r.TopWrites == 0 && r.LimitWritten && f.Top == 0, "adjusttop equality fails BEFORE any nil fill");
            Check(((byte[])Field(f.Cells, "_bytes")!).SequenceEqual(before) && Field(f.Cells, "_cellWriteKinds") is null, "failed growth neither changes cells nor allocates type metadata");
            using var huge = new Fixture(5); var h = huge.S.Recovered_SetTopAtF85237(int.MaxValue);
            Check(h.Outcome == Outcome.PendingOriginalErrorAtF89a38 && huge.Top == 0 && h.TypeWrites == 0, "huge positive count reaches bounded source error prefix without allocation/loop");
        });
        Case(() =>
        {
            using var f = new Fixture(5); Position(f, "_position00", 40); Position(f, "_limit10", 40);
            var r = f.S.Recovered_PushNumberAtF85a04(3);
            Check(r.Outcome == Outcome.PendingOriginalErrorAtF89a75 && r.StoppedBeforeAddress == 0xf88d45 && !r.LimitWritten && f.Top == 40 && f.S.LimitAt10.Position!.Value.CellIndex == 40, "second error branch retains numeric prefix without second reserve growth");
            ScalarBytes(f, 40, BitConverter.DoubleToUInt64Bits(3), 2);
        });
        Case(() =>
        {
            using var f = new Fixture(); Field(f.S, "_limit10", default(New_StackPositionObservation));
            var r = f.S.Recovered_PushNumberAtF85a04(7);
            Check(r.Outcome == Outcome.SourcePositionUnavailable && r.PayloadWritten && r.TypeWrites == 1 && r.TopWrites == 0 && r.StoppedBeforeAddress == 0xf85a3c && f.Top == 0, "unknown limit is observed only after true numeric stores");
            ScalarBytes(f, 0, BitConverter.DoubleToUInt64Bits(7), 2);
            Check(f.S.Recovered_SetTopAtF85237(0).Outcome == Outcome.PreviousCallIncomplete, "unknown after writes cannot become an implicit resumed operation");
            using var size = new Fixture(1); Field(size.S, "_size18", default(New_StackSizeObservation));
            var q = size.S.Recovered_PushNilAtF859b2(); Check(q.Outcome == Outcome.SourceSizeUnavailable && q.TypeWrites == 1 && !q.LimitWritten && q.StoppedBeforeAddress == 0xf88d2c, "unknown logical size preserves actual earlier nil type");
        });
        Case(() =>
        {
            using var f = new Fixture(); long required = f.Cells.Capacity * 9L;
            var r = f.S.Recovered_PushNumberAtF85a04(1, required - 1);
            Check(r.Outcome == Outcome.MetadataBudgetRejected && !r.PayloadWritten && r.TypeWrites == 0 && f.Top == 0 && Field(f.Cells, "_cellWriteKinds") is null, "NEW metadata refusal precedes source stores");
            Normal(f.S.Recovered_PushNumberAtF85a04(1, required));
            using var growth = new Fixture(); var g = growth.S.Recovered_SetTopAtF85237(1, 0);
            Check(g.Outcome == Outcome.MetadataBudgetRejected && g.TypeWrites == 0 && growth.Top == 0, "growth budget refusal after pure space check still has no source effects");
            Normal(growth.S.Recovered_SetTopAtF85237(1)); Check(growth.Top == 1 && growth.Cells.ObserveByte(0, 0) == 1, "separate call after effect-free NEW refusal works");
        });
        Case(() =>
        {
            using var f = new Fixture(); Normal(f.S.Recovered_PushNumberAtF85a04(8)); byte[] before = ((byte[])Field(f.Cells, "_bytes")!).ToArray();
            Check(f.S.Recovered_SetTopAtF85237(int.MinValue).Outcome == Outcome.NewPositionOutsideOwnedStorage && f.Top == 1, "negative int minimum rejected as NEW range, not source error");
            Normal(f.S.Recovered_SetTopAtF85237(-2)); Check(f.Top == 0 && ((byte[])Field(f.Cells, "_bytes")!).SequenceEqual(before), "after effect-free underflow refusal, actual pop still retains bytes");
            Position(f, "_position20", 4); // private alias-free observed frame
            Check(f.S.Recovered_SetTopAtF85237(int.MaxValue).Outcome == Outcome.NewPositionOutsideOwnedStorage, "DWORD extra overflow takes shrink branch then explicit owned-target rejection");
            using var above = new Fixture(); Position(above, "_position00", 10); Position(above, "_limit10", 3);
            Normal(above.S.Recovered_PushNilAtF859b2()); Check(above.Top == 11 && above.S.LimitAt10.Position!.Value.CellIndex == 3, "outer push uses equality, never invented greater-or-equal test");
        });
        Case(() =>
        {
            using var f = new Fixture(); var random = new Random(83212); int top = 0, cbase = 0; ulong[] payload = new ulong[f.Cells.Capacity]; bool[] known = new bool[payload.Length]; int?[] types = new int?[payload.Length];
            for (int i = 0; i < 512; i++)
            {
                int action = random.Next(3);
                if (action == 0 && top < 10) { ulong bits = unchecked((ulong)random.NextInt64() ^ ((ulong)random.NextInt64() << 31)); Normal(f.S.Recovered_PushNumberAtF85a04(Number(bits))); payload[top] = bits; known[top] = true; types[top++] = 2; }
                else if (action == 1 && top < 10) { Normal(f.S.Recovered_PushNilAtF859b2()); types[top++] = 1; }
                else { int next = random.Next(11); Normal(f.S.Recovered_SetTopAtF85237(next)); while (top < next) types[top++] = 1; top = cbase + next; }
                Check(f.Top == top && f.S.Recovered_GetTopAtF84cf7().OriginalReturn == top - cbase, "independent operation sequence top model");
                for (int cell = 0; cell < 11; cell++) { Check(f.Cells.NewObserveScalarPayloadBits(cell) == (known[cell] ? payload[cell] : null), "sequence payload survives nil/pop/fill"); if (types[cell] is int t) Check(f.Cells.ObserveByte(cell, 0) == t, "sequence type bytes"); }
            }
        });
        Case(() =>
        {
            using var f = new Fixture(); var top = f.S.PositionAt00;
            Field(f.S, "_position00", default(New_StackPositionObservation));
            var number = f.S.Recovered_PushNumberAtF85a04(2); var nil = f.S.Recovered_PushNilAtF859b2();
            Check(number.Outcome == Outcome.SourcePositionUnavailable && number.StoppedBeforeAddress == 0xf85a19 && !number.PayloadWritten && nil.Outcome == Outcome.SourcePositionUnavailable && nil.TypeWrites == 0, "unknown initial top has no scalar effects");
            Check(Field(f.Cells, "_cellWriteKinds") is null && f.S.Recovered_SetTopAtF85237(-1).StoppedBeforeAddress == 0xf8526c, "negative settop reads unavailable top, not a default zero");
            Field(f.S, "_position00", top); Field(f.S, "_position20", default(New_StackPositionObservation));
            Check(f.S.Recovered_SetTopAtF85237(0).StoppedBeforeAddress == 0xf85250, "positive settop first needs Cbase");
            Normal(f.S.Recovered_SetTopAtF85237(-1)); Check(f.Top == 0, "negative settop ignores unavailable Cbase");
        });
        Case(() =>
        {
            using var f = new Fixture(); var top = f.S.PositionAt00;
            Field(f.S, "_position00", default(New_StackPositionObservation));
            var missingTop = f.S.Recovered_SetTopAtF85237(1);
            Check(missingTop.Outcome == Outcome.SourcePositionUnavailable && missingTop.StoppedBeforeAddress == 0xf88df0 && missingTop.TypeWrites == 0, "adjusttop stops at its actual top read");
            Field(f.S, "_position00", top); Field(f.S, "_limit10", default(New_StackPositionObservation));
            var missingLimit = f.S.Recovered_SetTopAtF85237(1);
            Check(missingLimit.Outcome == Outcome.SourcePositionUnavailable && missingLimit.StoppedBeforeAddress == 0xf88cdd && missingLimit.TypeWrites == 0 && f.Top == 0 && Field(f.Cells, "_cellWriteKinds") is null, "growth unknown limit precedes nil writes and NEW metadata");
            Normal(f.S.Recovered_SetTopAtF85237(0)); Check(f.Top == 0, "effect-free unavailable growth does not invent an error or poison independent shrinking");
        });
        Case(() =>
        {
            using var f = new Fixture(); using var other = new Fixture();
            Field(f.S, "_position00", new New_StackPositionObservation(true, other.Cells.GetPosition(0), null));
            Check(f.S.Recovered_PushNilAtF859b2().Outcome == Outcome.NewPositionOutsideOwnedStorage && Field(f.Cells, "_cellWriteKinds") is null, "foreign destination rejected before writes");
            Position(f, "_position00", f.Cells.Capacity);
            Check(f.S.Recovered_PushNumberAtF85a04(1).Outcome == Outcome.NewPositionOutsideOwnedStorage && Field(f.Cells, "_cellWriteKinds") is null, "one-past can be arithmetic position but never scalar write destination");
            Position(f, "_position00", 0); bool invalid = false; try { f.S.Recovered_PushNilAtF859b2(-1); } catch (ArgumentOutOfRangeException) { invalid = true; }
            Check(invalid && f.Top == 0, "explicit NEW budget validation precedes source effects");
        });
        Case(() =>
        {
            using var f = new Fixture(); f.Buckets(); Normal(f.S.Recovered_PushNumberAtF85a04(Number(0x7ff8123456789abc)));
            Check(f.C.Buckets.Recovered_FirstUserdataAtF869de(f.S).Phase == New_UserdataPhase.NormalProducerReturn, "actual second-slot userdata for ordered duplicate");
            var actual = f.Cells.NewObserveUserdataReference(1).Object!; var destination = f.Cells.GetPosition(0);
            typeof(Recovered_StackCells).GetMethod("Recovered_DuplicateUserdataWordAtF85390", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(f.Cells, new object[] { 1, destination });
            Check(f.Cells.ObserveByte(0, 0) == 0 && f.Cells.NewObserveScalarPayloadBits(0) == 0x7ff8123456789abc && !f.Cells.NewObserveUserdataReference(0).IsKnown, "first QWORD copy preserves destination numeric payload until second source store");
            bool copied = (bool)typeof(Recovered_StackCells).GetMethod("Recovered_DuplicateUserdataReferenceAtF85397", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(f.Cells, new object[] { 1, destination, f.C.Buckets, actual })!;
            Check(copied && ReferenceEquals(f.Cells.NewObserveUserdataReference(0).Object, actual) && f.Cells.NewObserveScalarPayloadBits(0) is null && (((byte[])Field(f.Cells, "_cellWriteKinds")!)[0] & 32) == 0, "second actual userdata copy changes identity and clears stale scalar knowledge");
        });
        Case(() =>
        {
            var methods = typeof(Recovered_StackStorageOwner).GetMethods(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly).Where(m => m.Name.StartsWith("NewScalar", StringComparison.Ordinal) || m.Name.StartsWith("Recovered_Scalar", StringComparison.Ordinal) || m.Name == "Recovered_SetTopAtF85237").ToArray();
            foreach (var m in methods) Check(!Calls(m).Any(x => x.Name.Contains("Invoke", StringComparison.Ordinal) || x.Name.Contains("Rehash", StringComparison.Ordinal) || x.Name.Contains("Global", StringComparison.Ordinal)), "compiled operations invoke no function/global/rehash path");
            var push = Calls(typeof(Recovered_StackStorageOwner).GetMethod("Recovered_ScalarPush", BindingFlags.Instance | BindingFlags.NonPublic)!);
            Check(push.FindIndex(x => x.Name == "Recovered_NumberPayloadAtF85a20") < push.FindIndex(x => x.Name == "Recovered_ScalarTypeStore") && push.FindIndex(x => x.Name == "Recovered_ScalarTypeStore") < push.FindIndex(x => x.Name == "Recovered_ScalarSpaceCheckAtF88cca"), "compiled numeric payload/type/check source order");
            using var f = new Fixture(); f.Dispose(); bool threw = false; try { f.S.Recovered_PushNilAtF859b2(); } catch (ObjectDisposedException) { threw = true; } Check(threw, "NEW disposed lifetime guard");
        });
        string output = args.Length == 0 ? "runtime/gs-foundation/lua-scalar-stack/acceptance" : args[0]; Directory.CreateDirectory(output); var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(Path.Combine(output, "results.json"), JsonSerializer.Serialize(new { scenarios, checks, randomBitPatterns = 1024, mixedSequenceOperations = 512,
            actualSharedStack = true, nativeOrLuaExecuted = false, originalErrorExecuted = false, globalOrStdioOrRehashAdded = false, fullVmReady = false }, options) + "\n");
        File.WriteAllText(Path.Combine(output, "scalar-vectors.json"), JsonSerializer.Serialize(vectors, options) + "\n"); Console.WriteLine($"PASS: {scenarios} scenarios / {checks} checks");
    }
    static List<MethodBase> Calls(MethodInfo method)
    {
        var result = new List<MethodBase>(); byte[] il = method.GetMethodBody()!.GetILAsByteArray()!;
        var codes = typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static).Where(f => f.FieldType == typeof(OpCode)).Select(f => (OpCode)f.GetValue(null)!).ToDictionary(c => unchecked((ushort)c.Value));
        for (int at = 0; at < il.Length;) { ushort value = il[at++]; if (value == 0xfe) value = (ushort)(0xfe00 | il[at++]); var code = codes[value]; int size = code.OperandType switch { OperandType.InlineNone => 0, OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar => 1, OperandType.InlineVar => 2, OperandType.InlineI8 or OperandType.InlineR => 8, OperandType.InlineSwitch => 4 + 4 * BitConverter.ToInt32(il, at), _ => 4 }; if (code.OperandType == OperandType.InlineMethod) result.Add(method.Module.ResolveMethod(BitConverter.ToInt32(il, at))!); at += size; }
        return result;
    }
}
