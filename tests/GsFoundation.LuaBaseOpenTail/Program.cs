using System.Reflection;
using System.Text;
using System.Text.Json;
using Jianxia2.Server.GS.LuaFreshTable;
using Jianxia2.Server.GS.LuaContextArrayOwned;
internal static class Program
{
    static int checks, scenarios;
    static readonly List<object> vectors = new();
    static void Check(bool ok, string message) { checks++; if (!ok) throw new Exception(message); }
    static void Case(Action test) { test(); scenarios++; }
    static void Throws<T>(Action test) where T : Exception { checks++; try { test(); } catch (T) { return; } throw new Exception("Expected " + typeof(T).Name); }
    static object? Field(object o, string name) => o.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(o);
    static void Set(object o, string name, object? value) => o.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(o, value);
    static object Invoke(object o, string name, params object?[] args) => o.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(o, args)!;
    static object Call(string name, params object?[] args) => typeof(Recovered_TableNodeStrings).GetMethod(name, BindingFlags.Static | BindingFlags.NonPublic)!.Invoke(null, args)!;
    static string? Text(Recovered_StringAtF8ed61? s) => s is { NewStorageReleased: false } ? Encoding.ASCII.GetString(s.NewCopyPayload()) : null;
    static Recovered_ColdStartup Cold(int raw = 10000, int strings = 16384, int buckets = 65536)
    {
        var o = Recovered_ColdStartup.NewCreateCold(raw, new() { Storage = new() { Strings = new() { MaximumOwnedStrings = strings, MaximumBuckets = buckets } } });
        Check(o.NewRunFixedInitializer() == New_ColdStartupPhase.NormalStartupEffectsCompleted, "real cold startup"); return o;
    }
    static Recovered_BaseRegistrationPrefix Register(Recovered_ColdStartup o)
    { var p = Recovered_BaseRegistrationPrefix.NewWithFixedNodeRehash(o); Check(p.Run() == New_BaseRegistrationPhase.RegistrationLoopEffectsCompleted, "real35 registration"); return p; }
    static Recovered_StringAtF8ed61 Key(Recovered_ColdStartup o, string name)
    { var b = o.Storage.Buckets.NewBeginStringAtF8ed61(Encoding.ASCII.GetBytes(name)); var r = b.Operation?.NewAdvance(o.Storage.Buckets) ?? b.Result; Check(r.ManagedNormalReturn is not null, "real intern"); return r.ManagedNormalReturn!; }
    static New_StringPushResult Push(Recovered_ColdStartup o, string text, long budget = 16 * 1024 * 1024)
        => o.Storage.Stack.Recovered_PushStringAtF85aec(o.Storage.Buckets, Encoding.ASCII.GetBytes(text + "\0"), budget);
    static Recovered_ClosureAtF89ce4 PushClosure(Recovered_ColdStartup o)
    { var r = (New_StartupClosureResult)Invoke(o.Storage.Closures, "Recovered_PushBaseFunctionAtF9fb8f", 0); Check(r.Outcome == New_StartupClosureOutcome.NormalClosurePushEffectsCompleted, "actual closure push"); return r.Closure!; }
    static New_TableNodeResult Write(Recovered_ColdStartup o, Recovered_StringAtF8ed61 key, New_TableNodePosition? existing = null, long budget = 4 * 1024 * 1024)
        => (New_TableNodeResult)Call("Recovered_WriteStringAtF92d36", o.Storage.Tables, o.GlobalTable!, key, o.Storage.Closures, existing, budget, 4L * 1024 * 1024, 4L * 1024 * 1024);
    static int Top(Recovered_ColdStartup o) => o.Storage.Stack.PositionAt00.Position!.Value.CellIndex;
    static void Pop(Recovered_ColdStartup o) => Check(o.Storage.Stack.Recovered_GlobalPopAtF8626f(o.Storage.Stack.PositionAt00.Position!.Value), "actual global pop");
    static object[] Graph(Recovered_ColdStartup o) => Enumerable.Range(0, o.GlobalTable!.NodesAt00!.Count).Select(i =>
    {
        var n = o.GlobalTable.NodesAt00!; return (object)new { index = i, key = Text(n.NewObserveStringKey(i).Reference), closure = n.NewObserveClosureValue(i).Reference?.FunctionAt00?.ToString(), str = Text(n.NewObserveStringValue(i).Reference), keyType = n.ObserveByte(i, 0).Value, valueType = n.ObserveByte(i, 16).Value, next = n.NewObserveNextAt20(i).Position?.Index };
    }).ToArray();
    static void Vector(string name, Recovered_ColdStartup o, Recovered_BaseOpenTailPrefix p)
        => vectors.Add(new { name, phase = p.Phase.ToString(), stop = p.StoppedBeforeAddress, strings = o.Storage.Buckets.NewOwnedStrings, closures = o.Storage.Closures.NewHeldClosureCount, top = Top(o), b0 = o.Storage.Tables.LastSourceAccountedAtB0, firstfree = o.GlobalTable!.FirstFreeAt10.Position!.Value.Index, e8 = o.AuxiliaryAtE8.Value, p.VersionPopped, key = Text(p.VersionKey), value = Text(p.VersionPush?.String), compat = Text(p.CompatibilityNamePush?.String), stackStringBytes = o.Storage.Stack.NewStackStringReferenceBackingBytes, nodeStringBytes = o.GlobalTable.NodesAt00!.NewStringOnlyValueReferenceBackingBytes, graph = Graph(o), trace = p.NewCopyTrace() });
    static void Main(string[] args)
    {
        Normal(); Budgets(); Resize(); Copies(); Disposal(); Edges(); Unsupported();
        string output = args.Length == 0 ? "." : args[0]; Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output, "tail-vectors.json"), JsonSerializer.Serialize(vectors, new JsonSerializerOptions { WriteIndented = true }) + "\n");
        var result = new { status = "BASE_OPEN_TAIL_PASS", scenarios, checks, nativeExecution = false };
        string json = JsonSerializer.Serialize(result); File.WriteAllText(Path.Combine(output, "results.json"), json + "\n"); Console.WriteLine(json);
    }
    static void Normal()
    {
        foreach (int raw in new[] { 0, 1, 10000 }) Case(() =>
        {
            using var o = Cold(raw); using var r = Register(o); var n = o.GlobalTable!.NodesAt00!;
            var keys = Enumerable.Range(0, 64).Select(i => n.NewObserveStringKey(i).Reference).ToArray();
            var values = Enumerable.Range(0, 64).Select(i => n.NewObserveClosureValue(i).Reference).ToArray();
            ulong b0 = o.Storage.Tables.LastSourceAccountedAtB0; long backing = o.NewOwnedBackingBytes;
            using var p = new Recovered_BaseOpenTailPrefix(o, r);
            Check(p.Run() == New_BaseOpenTailPhase.PendingOneUpvalueClosureAtF96b99, "exact tail stop " + p.NewManagedExceptionType);
            Check(p.StoppedBeforeAddress == 0xf96b99 && !p.OriginalBaseLibraryReturnedNormally && !p.NativeFunctionBodyExecuted, "honest unfinished base boundary");
            Check(o.Storage.Buckets.NewOwnedStrings == 56 && o.Storage.Closures.NewHeldClosureCount == 36 && Top(o) == 1 && o.AuxiliaryAtE8.Value == -1, "normal counts and actual signed context");
            Check(o.Storage.Tables.LastSourceAccountedAtB0 == b0 + 44 + 45 + 47, "only real string accounting");
            Check(p.VersionActualTag == 1 && p.VersionPopped && p.VersionWrite?.Node == n.GetPosition(57), "nil lookup then actual returned chain slot");
            Check(n.NewObserveNextAt20(11).Position == n.GetPosition(57) && n.NewObserveNextAt20(57).Position is null && o.GlobalTable.FirstFreeAt10.Position == n.GetPosition(56), "real chain insertion and firstfree scan");
            Check(n.NewObserveStringKey(57).Reference == p.VersionKey && n.NewObserveStringValue(57).Reference == p.VersionPush?.String && n.NewObserveClosureValue(57).Reference is null, "string key/value identity, never closure substitute");
            var cells = o.Storage.Stack.StorageAt08.Storage!;
            Check(cells.NewObserveStringReference(0).String == p.CompatibilityNamePush?.String && Text(cells.NewObserveStringReference(0).String) == "foreachvar" && !cells.NewObserveClosureReference(0).IsKnown, "first compatibility name really replaces stack payload");
            for (int i = 0; i < 64; i++)
            {
                if (i != 57) Check(n.NewObserveStringKey(i).Reference == keys[i] && n.NewObserveClosureValue(i).Reference == values[i], "all prior actual identities survive");
                for (int j = 20; j < 24; j++) Check(n.ObserveByte(i, j).Kind == New_TableByteKind.Unknown, "value padding not upgraded");
            }
            Check(o.NewOwnedBackingBytes == backing + cells.Capacity * 8L + 512 + 2 * (44 + 45 + 47), "actual new references and string raw/known backing counted once");
            Throws<InvalidOperationException>(() => p.Run());
            Check(r.OriginalLoopReturnedNormally && r.UnreachedSourceAddress == 0xf96c02 && r.CompletedEntries == 35, "old35 endpoint unchanged");
            Vector("normal-" + raw, o, p);
        });
    }
    static void Budgets()
    {
        foreach (int cap in new[] { 53, 54, 55, 56 }) Case(() =>
        {
            using var o = Cold(strings: cap); using var r = Register(o); using var p = new Recovered_BaseOpenTailPrefix(o, r); p.Run();
            var expected = cap switch { 53 => New_BaseOpenTailPhase.VersionPushStopped, 54 => New_BaseOpenTailPhase.KeyInternStopped, 55 => New_BaseOpenTailPhase.CompatibilityNamePushStopped, _ => New_BaseOpenTailPhase.PendingOneUpvalueClosureAtF96b99 };
            Check(p.Phase == expected && o.Storage.Buckets.NewOwnedStrings == cap, "actual count budget prefix " + cap);
            Check(Top(o) == (cap is 54 or 56 ? 1 : 0) && p.VersionPopped == (cap >= 55), "real push/pop prefix under string budget"); Vector("strings-" + cap, o, p);
            o.Dispose(); Check(o.NewOwnedBackingBytes == 0, "count failure cleanup");
        });
        foreach (long cap in new long[] { 80479, 80480 }) Case(() =>
        {
            using var o = Cold(); using var r = Register(o); using var p = new Recovered_BaseOpenTailPrefix(o, r, maximumStackStringReferenceBytes: cap); p.Run();
            Check((p.Phase == New_BaseOpenTailPhase.VersionPushStopped) == (cap < 80480), "stack reference budget boundary");
            Check(o.Storage.Stack.NewStackStringReferenceBackingBytes == (cap < 80480 ? 0 : 80480), "only held stack array charged"); Vector("stack-" + cap, o, p);
        });
        foreach (long cap in new long[] { 511, 512 }) Case(() =>
        {
            using var o = Cold(); using var r = Register(o); using var p = new Recovered_BaseOpenTailPrefix(o, r, maximumNodeStringReferenceBytes: cap); p.Run();
            Check((p.Phase == New_BaseOpenTailPhase.NodeStopped) == (cap < 512), "node string reference budget boundary");
            Check(o.GlobalTable!.NodesAt00!.NewStringOnlyValueReferenceBackingBytes == (cap < 512 ? 0 : 512), "actual node array budget");
            if (cap < 512) Check(p.VersionWrite?.KeyReferenceWritten == false && Top(o) == 1 && o.Storage.Buckets.NewOwnedStrings == 55, "key intern preserved before metadata stop"); Vector("node-" + cap, o, p);
        });
        foreach (bool links in new[] { false, true }) Case(() =>
        {
            using var o = Cold(); using var r = Register(o); using var p = new Recovered_BaseOpenTailPrefix(o, r, maximumNodeKeyValueReferenceBytes: links ? 1024 : 1023, maximumNodeLinkBytes: links ? 255 : 256); p.Run();
            Check(p.Phase == New_BaseOpenTailPhase.NodeStopped && !p.VersionPopped && o.Storage.Buckets.NewOwnedStrings == 55 && Top(o) == 1, "existing placement budget obeyed"); Vector(links ? "links-255" : "references-1023", o, p);
        });
    }
    static void Resize()
    {
        foreach (int extra in new[] { 9, 10, 11 }) Case(() =>
        {
            using var o = Cold(buckets: 64); using var r = Register(o); for (int i = 0; i < extra; i++) Key(o, "padding-" + i);
            using var p = new Recovered_BaseOpenTailPrefix(o, r); p.Run();
            var expected = extra switch { 11 => New_BaseOpenTailPhase.VersionPushStopped, 10 => New_BaseOpenTailPhase.KeyInternStopped, _ => New_BaseOpenTailPhase.CompatibilityNamePushStopped };
            Check(p.Phase == expected && p.PendingInternOperation is not null && o.Storage.Buckets.NewOwnedStrings == 65, "real resize allocation stop keeps inserted string");
            Check(o.Storage.Buckets.SizeAt58.Value == 64 && Top(o) == (extra == 10 ? 1 : 0), "failed resize never advances stack beyond source producer");
            Vector("resize-" + extra, o, p); var inserted = p.PendingInternOperation!.InsertedObject;
            p.Dispose(); Check(!inserted.NewStorageReleased && o.NewOwnedBackingBytes > 0, "prefix disposal keeps actual pending owner");
            o.Dispose(); Check(inserted.NewStorageReleased && o.NewOwnedBackingBytes == 0, "actual owner cleans pending failed resize");
        });
        Case(() => { using var o = Cold(); using var r = Register(o); for (int i = 0; i < 11; i++) Key(o, "padding-" + i); using var p = new Recovered_BaseOpenTailPrefix(o, r); Check(p.Run() == New_BaseOpenTailPhase.PendingOneUpvalueClosureAtF96b99 && o.Storage.Buckets.SizeAt58.Value == 128, "actual resize normal path remains reusable"); Vector("resize-normal", o, p); });
    }
    static void Copies()
    {
        Case(() =>
        {
            using var o = Cold(); using var r = Register(o); var n = o.GlobalTable!.NodesAt00!; var key = Key(o, "_ALERT"); var pos = n.GetPosition(47); var old = n.NewObserveClosureValue(47).Reference!;
            var pushed = Push(o, "string-value"); Check(pushed.TopAdvanced, "real string push");
            var written = Write(o, key, pos); Check(written.ValueReferenceWritten && n.NewObserveStringValue(47).Reference == pushed.String && n.NewObserveClosureValue(47).Reference is null && !old.NewStorageReleased, "closure to string at actual payload write");
            Pop(o); var closure = PushClosure(o); var copy = (New_TableNodeResult)Call("Recovered_CopyExistingClosureAtF92cc2", o.Storage.Tables, o.GlobalTable, key, pos, o.Storage.Closures);
            Check(copy.ValueReferenceWritten && n.NewObserveStringValue(47).Reference is null && n.NewObserveClosureValue(47).Reference == closure && !pushed.String!.NewStorageReleased, "old direct closure path clears string only on payload store");
        });
        foreach (bool existing in new[] { false, true }) Case(() =>
        {
            using var foreign = Cold(); var dead = Key(foreign, "dead-string"); foreign.Dispose();
            using var o = Cold(); using var r = Register(o); var pushed = Push(o, "live-string"); var cells = o.Storage.Stack.StorageAt08.Storage!;
            ((Recovered_StringAtF8ed61?[])Field(cells, "_stringReferences")!)[0] = dead;
            var key = Key(o, existing ? "_ALERT" : "_VERSION"); var n = o.GlobalTable!.NodesAt00!; var old = existing ? n.NewObserveClosureValue(47).Reference : null;
            var write = Write(o, key, existing ? n.GetPosition(47) : null);
            Check(write.ValueFirstWordWritten && !write.ValueReferenceWritten && write.Outcome == New_TableNodeOutcome.StringUnavailable && write.StoppedBeforeAddress == (existing ? 0xf92cd7U : 0xf92d4cU), "real word-before-reference failure");
            int i = write.Node!.Value.Index;
            Check(n.ObserveByte(i, 16).Value == 3 && n.NewObserveClosureValue(i).Reference == old && n.NewObserveStringValue(i).Reference is null && Top(o) == 1, "partial word does not clear old payload");
            Check(n.NewStringWriteIncomplete, "failed node prefix remains terminal"); o.Dispose(); Check(o.NewOwnedBackingBytes == 0, "partial typed value cleanup");
        });
        Case(() =>
        {
            using var o = Cold(); var c = o.Storage.Stack.StorageAt08.Storage!; var old = o.ClosureResult!.Value.Closure!;
            var p = Push(o, "x"); Check(c.NewObserveClosureReference(0).Closure is null && c.NewObserveStringReference(0).String == p.String && !old.NewStorageReleased, "stack closure to string"); Pop(o);
            var cl = PushClosure(o); Check(c.NewObserveStringReference(0).String is null && c.NewObserveClosureReference(0).Closure == cl, "stack string to closure"); Pop(o);
            Push(o, "y"); Pop(o); var table = o.Storage.Stack.Recovered_PushNewTableAtF861af(); Check(table.TopAdvanced && c.NewObserveStringReference(0).String is null && c.NewObserveTableReference(0).Table == table.ProducedTable, "stack string to table"); Pop(o);
            var s = Push(o, "z"); Check(c.NewObserveTableReference(0).Table is null && c.NewObserveStringReference(0).String == s.String, "stack table to string");
        });
        Case(() =>
        {
            using var o = Cold(); var first = Push(o, "same"); Pop(o); ulong count = o.Storage.Tables.LastSourceAccountedAtB0;
            var second = o.Storage.Stack.Recovered_PushStringAtF85aec(o.Storage.Buckets, "same\0ignored"u8);
            Check(second.String == first.String && second.Intern?.Outcome == New_StringInternOutcome.ExistingObjectReturned && count == o.Storage.Tables.LastSourceAccountedAtB0, "strlen first NUL and exact existing string identity");
        });
    }
    static void Disposal()
    {
        foreach (string domain in new[] { "tables", "stack", "strings", "closures", "context", "registration", "cold" }) Case(() =>
        {
            using var o = Cold(); using var r = Register(o); using var p = new Recovered_BaseOpenTailPrefix(o, r);
            if (domain == "tables") o.Storage.Tables.Dispose(); if (domain == "stack") o.Storage.Stack.Dispose(); if (domain == "strings") o.Storage.Buckets.Dispose();
            if (domain == "closures") o.Storage.Closures.Dispose(); if (domain == "context") o.Context!.Dispose(); if (domain == "registration") r.Dispose(); if (domain == "cold") o.Dispose();
            Check(p.Run() == New_BaseOpenTailPhase.BorrowedPrefixUnavailable, "early borrower disposition " + domain); o.Dispose(); Check(o.NewOwnedBackingBytes == 0, "all real owners release");
        });
        Case(() =>
        {
            using var o = Cold(); using var r = Register(o); var p = new Recovered_BaseOpenTailPrefix(o, r); p.Run(); var value = p.VersionPush!.Value.String!; var cells = o.Storage.Stack.StorageAt08.Storage!; var nodes = o.GlobalTable!.NodesAt00!; long bytes = o.NewOwnedBackingBytes;
            p.Dispose(); Check(!value.NewStorageReleased && !cells.NewStorageReleased && !nodes.NewStorageReleased && o.NewOwnedBackingBytes == bytes, "tail dispose only drops receipts");
            Throws<InvalidOperationException>(() => new Recovered_BaseOpenTailPrefix(o, r)); o.Dispose();
            Check(value.NewStorageReleased && cells.NewStorageReleased && nodes.NewStorageReleased && o.NewOwnedBackingBytes == 0 && cells.NewStringReferenceBackingBytes == 0 && nodes.NewStringOnlyValueReferenceBackingBytes == 0, "actual aggregate releases every new backing");
        });
    }
    static void Edges()
    {
        Case(() => { using var o = Cold(); using var old = new Recovered_BaseRegistrationPrefix(o); Check(old.Run() == New_BaseRegistrationPhase.PendingRehashAtF8fb7a && old.CompletedEntries == 31, "legacy31 exact stop"); using var p = new Recovered_BaseOpenTailPrefix(o, old); Check(p.Run() == New_BaseOpenTailPhase.BorrowedPrefixUnavailable, "tail cannot fake35 readiness"); });
        Case(() => { using var o = Cold(); using var foreign = Cold(); using var r = Register(foreign); using var p = new Recovered_BaseOpenTailPrefix(o, r); Check(p.Run() == New_BaseOpenTailPhase.BorrowedPrefixUnavailable && o.Storage.Buckets.NewOwnedStrings == 19, "actual registration receiver identity"); });
        Case(() => { using var o = Cold(); var p = o.Storage.Stack.Recovered_PushStringAtF85aec(o.Storage.Buckets, "unterminated"u8); Check(p.Outcome == New_StringPushOutcome.CStringUnavailable && Top(o) == 0 && o.Storage.Stack.NewStackStringReferenceBackingBytes == 0, "non-C-string rejected before effects"); });
        foreach (bool expanded in new[] { false, true }) Case(() =>
        {
            using var o = Cold(raw: 1); var stack = o.Storage.Stack; var cells = stack.StorageAt08.Storage!; var limit = stack.LimitAt10.Position!.Value;
            if (expanded) { limit = cells.GetPosition(limit.CellIndex + 40); Set(stack, "_limit10", new New_StackPositionObservation(true, limit, 0xf88d5f)); }
            Set(stack, "_position00", new New_StackPositionObservation(true, limit, null));
            var p = Push(o, "overflow"); Check(p.Outcome == (expanded ? New_StringPushOutcome.PendingOriginalErrorAtF89a75 : New_StringPushOutcome.PendingOriginalErrorAtF89a38) && p.PayloadWritten && p.TypeWritten && !p.TopAdvanced && p.LimitWritten == !expanded, "source string full-stack error prefix");
            Check(cells.NewObserveStringReference(limit.CellIndex).String == p.String && cells.NewObserveCellByte(limit.CellIndex, 0).Value == 3 && !stack.Recovered_GlobalPopAtF8626f(limit), "written full slot retained and later pop blocked");
        });
    }
    static void Unsupported()
    {
        Case(() =>
        {
            using var o = Cold(); using var r = Register(o); using var p = new Recovered_BaseOpenTailPrefix(o, r); p.Run(); Pop(o); PushClosure(o);
            var nodes = o.GlobalTable!.NodesAt00!; var stringValue = nodes.NewObserveStringValue(57).Reference; var next = nodes.NewObserveNextAt20(11);
            var key = Key(o, "collision-90"); Check((key.HashAt00 & 63) == 57, "actual displaced-string collision");
            var result = (New_TableNodeResult)Call("Recovered_WriteChainClosureAtF8f9bc", o.Storage.Tables, o.GlobalTable, key, o.Storage.Closures, 4L * 1024 * 1024, 4L * 1024 * 1024);
            Check(result.Outcome == New_TableNodeOutcome.NewRelocationSourceUnavailable && result.StoppedBeforeAddress == 0xf8faae && !result.PredecessorNextWritten && result.RelocatedWordMask == 0, "unimplemented string relocation stops before predecessor write");
            Check(nodes.NewObserveNextAt20(11) == next && nodes.NewObserveStringValue(57).Reference == stringValue && nodes.NewObserveClosureValue(57).Reference is null && o.GlobalTable.FirstFreeAt10.Position == nodes.GetPosition(56), "no closure sidecar substituted for resident string");
        });
        Case(() =>
        {
            using var o = Cold(); var assembly = typeof(Recovered_TableNodes).Assembly;
            string[] names = { "_ALERT", "_ERRORMESSAGE", "call", "collectgarbage", "copytagmethods", "dofile", "dostring", "error", "foreach", "foreachi", "gcinfo", "getglobal", "gettagmethod", "globals", "newtag", "next", "print", "rawget", "rawset", "rawgettable", "rawsettable", "setglobal", "settag", "settagmethod", "tag", "tonumber", "tostring", "type", "assert", "getn", "sort", "tinsert" };
            for (int i = 0; i < 31; i++)
            {
                var push = (New_StartupClosureResult)Invoke(o.Storage.Closures, "Recovered_PushBaseFunctionAtF9fb8f", i); Check(push.TopAdvanced, "real pre-rehash closure");
                var key = Key(o, names[i]); var write = (New_TableNodeResult)Call("Recovered_WriteChainClosureAtF8f9bc", o.Storage.Tables, o.GlobalTable, key, o.Storage.Closures, 4L * 1024 * 1024, 4L * 1024 * 1024);
                Check(write.ValueReferenceWritten, "real pre-rehash global"); Pop(o);
            }
            var old = o.GlobalTable!.NodesAt00!; var firstKey = old.NewObserveStringKey(0).Reference!; var str = Push(o, "rehash-string");
            Check(Write(o, firstKey, old.GetPosition(0)).ValueReferenceWritten, "actual first old row is string"); Pop(o);
            Invoke(o.Storage.Closures, "Recovered_PushBaseFunctionAtF9fb8f", 31); var pendingKey = Key(o, "tinsert");
            var source = assembly.GetType("Jianxia2.Server.GS.LuaFreshTable.New_RehashKeySource")!.GetMethod("Global", BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, new object[] { pendingKey });
            var placed = Call("PlaceKeyAtF8f9bc", o.Storage.Tables, o.GlobalTable, source, o.Storage.Closures, 4L * 1024 * 1024, 4L * 1024 * 1024, 8L * 1024 * 1024, null);
            var op = (New_TableRehashOperation)placed.GetType().GetProperty("Rehash")!.GetValue(placed)!;
            var top = o.Storage.Stack.PositionAt00; ulong count = o.Storage.Tables.LastSourceAccountedAtB0;
            Check(Push(o, "blocked").Outcome == New_StringPushOutcome.SharedOwnerUnavailable && o.Storage.Stack.PositionAt00 == top && o.Storage.Tables.LastSourceAccountedAtB0 == count, "new push obeys actual pending rehash");
            while (op.Phase is not (New_TableRehashPhase.Stopped or New_TableRehashPhase.Completed)) op.NewAdvance(o.Storage.Tables);
            Check(op.Phase == New_TableRehashPhase.Stopped && op.StopOutcome == New_TableNodeOutcome.NewRehashOldValueUnavailable && op.StoppedBeforeAddress == 0xf8f96c && op.NextOldIndex == 0 && op.CopiedValues == 0, "old rehash rejects string row before key placement");
            Check(!old.NewStorageReleased && old.NewObserveStringValue(0).Reference == str.String && old.NewObserveClosureValue(0).Reference is null && op.NewNodes!.NewStringOnlyValueReferenceBackingBytes == 0, "dual blocks retained, string never copied as closure");
            o.Dispose(); Check(old.NewStorageReleased && op.NewNodes!.NewStorageReleased && str.String!.NewStorageReleased && o.NewOwnedBackingBytes == 0, "unsupported string rehash cleanup");
        });
        Case(() =>
        {
            using var o = Cold(); using var r = Register(o); var key = Key(o, "_VERSION"); var old = Push(o, "prior-version"); Check(Write(o, key).ValueReferenceWritten, "actual preexisting string global"); Pop(o);
            using var p = new Recovered_BaseOpenTailPrefix(o, r); Check(p.Run() == New_BaseOpenTailPhase.PendingOneUpvalueClosureAtF96b99 && p.VersionActualTag == 3 && p.VersionWrite?.Outcome == New_TableNodeOutcome.NormalExistingValueCopied, "actual tag3 direct assignment");
            Check(!old.String!.NewStorageReleased && o.GlobalTable!.NodesAt00!.NewObserveStringValue(57).Reference == p.VersionPush?.String, "old string stays owned after value replacement");
        });
        Case(() =>
        {
            using var o = Cold(); var value = Push(o, "payload-first").String!; Pop(o); var old = PushClosure(o); Pop(o); var cells = o.Storage.Stack.StorageAt08.Storage!;
            Invoke(cells, "Recovered_StoreStringAtF85a9d", 0, value);
            Check(cells.NewObserveCellByte(0, 0).Value == 5 && cells.NewObserveStringReference(0).String == value && cells.NewObserveClosureReference(0).Closure is null && Top(o) == 0 && !old.NewStorageReleased, "payload write precedes type and top, drops only reference");
            Invoke(cells, "Recovered_StoreStringTypeAtF85aa8", 0); Check(cells.NewObserveCellByte(0, 0).Value == 3 && Top(o) == 0, "type store does not advance top");
        });
        Case(() =>
        {
            using var o = Cold(); using var r = Register(o); Push(o, "opaque-value"); var cells = o.Storage.Stack.StorageAt08.Storage!;
            ((byte[])Field(cells, "_bytes")!).AsSpan(4, 4).Fill(0xa7); var key = Key(o, "_VERSION"); var result = Write(o, key); var n = o.GlobalTable!.NodesAt00!;
            for (int i = 20; i < 24; i++) Check(((byte[])Field(n, "_bytes")!)[57 * 40 + i] == 0xa7 && n.ObserveByte(57, i).Kind == New_TableByteKind.Unknown, "actual padding bits copied with unknown evidence");
            Check(result.ValueReferenceWritten, "opaque word copy completed");
        });
        Case(() =>
        {
            using var o = Cold(); using var foreign = Cold(); var top = o.Storage.Stack.PositionAt00; ulong count = o.Storage.Tables.LastSourceAccountedAtB0;
            Check(o.Storage.Stack.Recovered_PushStringAtF85aec(foreign.Storage.Buckets, "foreign\0"u8).Outcome == New_StringPushOutcome.SharedOwnerUnavailable && top == o.Storage.Stack.PositionAt00 && count == o.Storage.Tables.LastSourceAccountedAtB0 && o.Storage.Stack.NewStackStringReferenceBackingBytes == 0, "foreign producer cannot allocate or write");
        });
    }
}
