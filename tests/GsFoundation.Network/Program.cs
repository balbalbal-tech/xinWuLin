using System.Buffers.Binary;
using System.Text.Json;
using Jianxia2.Server.GS;
using V = Jianxia2.Server.GS.Recovered_ApplicationFrameValidator;

int assertions = 0, scenarios = 0;
void Check(bool value, string message)
{
    assertions++;
    if (!value) throw new Exception(message);
}
void Run(string name, Action test)
{
    int before = assertions;
    test(); scenarios++;
    Console.WriteLine($"PASS {name}: {assertions - before:N0} assertions");
}
using var proof = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "elf-verification.json")));
int[] expectedSizes = proof.RootElement.GetProperty("table").GetProperty("values").EnumerateArray().Select(e => e.GetInt32()).ToArray();
var process = new KProtocolProcess();

Run("ELF-extracted table and complete handler metadata", () =>
{
    Check(proof.RootElement.GetProperty("elfSha256").GetString() == Recovered_ProtocolCatalog.SourceElfSha256, "ELF pin");
    Check(expectedSizes.Length == 85 && Recovered_ProtocolCatalog.g_nProtocolSize.Length == 85, "85 ints including sentinel");
    Check(Recovered_ProtocolCatalog.g_nProtocolSize.SequenceEqual(expectedSizes), "all ELF table values");
    Check(expectedSizes[0] == -1, "sentinel -1");
    Check(Recovered_ProtocolCatalog.Recovered_Handlers.Length == 71, "71 original bindings");
    var seen = new HashSet<byte>();
    foreach (var row in proof.RootElement.GetProperty("handlers").EnumerateArray())
    {
        byte opcode = row.GetProperty("opcode").GetByte();
        Check(seen.Add(opcode), "unique ELF opcode");
        var actual = Recovered_ProtocolCatalog.Recovered_FindHandler(opcode);
        Check(actual != null, "handler exists");
        Check(actual!.OriginalAddress == row.GetProperty("address").GetUInt64(), "original VA");
        Check(actual.OriginalMangledSymbol == row.GetProperty("symbol").GetString(), "original mangled symbol");
        Check(actual.OriginalSignature == row.GetProperty("name").GetString(), "original demangled signature");
        Check(actual.ConstructorStoreAddress == row.GetProperty("constructorStore").GetUInt64(), "constructor store");
        Check(actual.GotAddress == row.GetProperty("got").GetUInt64(), "GOT relocation");
        Check(actual.ThisAdjustment == 0, "member adjustment");
    }
    for (int op = 0; op <= 255; op++) Check((Recovered_ProtocolCatalog.Recovered_FindHandler((byte)op) != null) == seen.Contains((byte)op), "no invented handler");
    Check(!proof.RootElement.GetProperty("sessionEvidenceOnly").GetProperty("implemented").GetBoolean(), "session is evidence only");
    foreach (var f in proof.RootElement.GetProperty("functions").EnumerateArray()) Check(f.GetProperty("originalSymbols").GetArrayLength() == 0, "unknown original method names stay unknown");
});

Run("all byte opcodes, empty frame, fixed lengths and every truncation", () =>
{
    var empty = V.Recovered_Validate([]);
    Check(empty.Error == Recovered_FrameError.EmptyPacket && empty.NewSafetyGuard && !empty.IsValid, "empty NEW guard");
    byte[] buffer = new byte[131];
    for (int op = 0; op < 256; op++)
    {
        buffer[0] = (byte)op;
        if (op < 0x20 || op > 0x73)
        {
            for (int length = 1; length <= buffer.Length; length++)
            {
                var result = V.Recovered_Validate(buffer.AsSpan(0, length));
                Check(result.Error == Recovered_FrameError.OpcodeOutOfRange && !result.NewSafetyGuard, "opcode rejected by original bounds");
            }
            continue;
        }
        int expected = expectedSizes[op - 0x1f];
        if (expected == -1) continue;
        for (int length = 1; length <= buffer.Length; length++)
        {
            var result = V.Recovered_Validate(buffer.AsSpan(0, length));
            Check(result.IsValid == (length == expected), "fixed exact/truncation/trailing bytes");
            Check(result.ExpectedLength == expected && !result.NewSafetyGuard, "fixed original expected length");
        }
        var dispatch = process.Recovered_InspectDispatch(buffer.AsSpan(0, expected));
        bool named = Recovered_ProtocolCatalog.Recovered_FindHandler((byte)op) != null;
        Check(dispatch.Status == (named ? Recovered_DispatchStatus.HandlerUnimplemented : Recovered_DispatchStatus.NoOriginalGameplayBinding), "fixed unbound admission");
        Check(!dispatch.Executed, "never executes metadata");
    }
});

Run("all variable opcodes, all 65536 u16 fields, wrap boundary", () =>
{
    byte[] buffer = new byte[65536];
    for (int op = 0x20; op <= 0x73; op++)
    {
        if (expectedSizes[op - 0x1f] != -1) continue;
        buffer[0] = (byte)op;
        for (int length = 1; length < 3; length++)
        {
            var shortFrame = V.Recovered_Validate(buffer.AsSpan(0, length));
            Check(shortFrame.Error == Recovered_FrameError.TruncatedVariableHeader && shortFrame.NewSafetyGuard, "variable short header NEW guard");
        }
        for (int field = 0; field <= 65535; field++)
        {
            BinaryPrimitives.WriteUInt16LittleEndian(buffer.AsSpan(1, 2), (ushort)field);
            int legacy = (field + 1) & 65535;
            Check(V.Recovered_LegacyVariableLength((ushort)field) == legacy, "exact u16 arithmetic");
            int length = Math.Max(3, field + 1);
            var result = V.Recovered_Validate(buffer.AsSpan(0, length));
            Check(result.ExpectedLength == legacy, "reported original length including wrap");
            if (field < 2)
                Check(result.Error == Recovered_FrameError.VariableLengthBelowHeader && result.NewSafetyGuard, "under-header NEW rejection");
            else if (field == 65535)
                Check(result.Error == Recovered_FrameError.VariableLengthOverflow && result.NewSafetyGuard, "65536 cannot be an original u16 expected length");
            else
                Check(result.IsValid && !result.NewSafetyGuard, "every valid variable length through 65535");
        }
    }
});

Run("variable truncation/trailing bytes, little endian and immutable input", () =>
{
    byte[] buffer = new byte[65536];
    int[] fields = [2, 3, 17, 129, 255, 256, 257, 4095, 65533, 65534];
    for (int op = 0x20; op <= 0x73; op++)
    {
        if (expectedSizes[op - 0x1f] != -1) continue;
        buffer[0] = (byte)op;
        foreach (int field in fields)
        {
            BinaryPrimitives.WriteUInt16LittleEndian(buffer.AsSpan(1, 2), (ushort)field);
            int expected = field + 1;
            for (int length = 0; length < expected; length++) Check(!V.Recovered_Validate(buffer.AsSpan(0, length)).IsValid, "every variable truncation");
            Check(V.Recovered_Validate(buffer.AsSpan(0, expected)).IsValid, "complete variable frame");
            Check(V.Recovered_Validate(buffer.AsSpan(0, expected + 1)).Error == Recovered_FrameError.LengthMismatch, "one trailing byte rejected");
            Check(!V.Recovered_Validate(buffer).IsValid, "65536 bytes rejected");
        }
        buffer[1] = 0; buffer[2] = 1;
        Check(V.Recovered_Validate(buffer.AsSpan(0, 257)).IsValid, "little-endian 256 + 1");
        Check(!V.Recovered_Validate(buffer.AsSpan(0, 3)).IsValid, "not big endian");
        var before = (byte[])buffer.Clone();
        process.Recovered_InspectDispatch(buffer.AsSpan(0, 257));
        Check(buffer.AsSpan().SequenceEqual(before), "input immutable");
    }
});

Run("71 unimplemented bindings and 13 intentionally empty gameplay slots", () =>
{
    int bound = 0, unbound = 0;
    for (int op = 0x20; op <= 0x73; op++)
    {
        int size = expectedSizes[op - 0x1f];
        byte[] frame = new byte[size == -1 ? 3 : size];frame[0] = (byte)op;
        if (size == -1) BinaryPrimitives.WriteUInt16LittleEndian(frame.AsSpan(1), 2);
        var result = process.Recovered_InspectDispatch(frame);
        Check(result.Frame.IsValid && !result.Executed, "valid framing never means gameplay executed");
        if (result.Handler == null) { unbound++; Check(result.Status == Recovered_DispatchStatus.NoOriginalGameplayBinding, "original empty slot"); }
        else { bound++; Check(result.Status == Recovered_DispatchStatus.HandlerUnimplemented, "metadata is not an implementation"); }
        var invalid = process.Recovered_InspectDispatch([0xff]);
        Check(invalid.Status == Recovered_DispatchStatus.InvalidFrame && invalid.Handler == null && !invalid.Executed, "invalid no metadata dispatch");
    }
    Check(bound == 71 && unbound == 13, "exact original directory coverage");
    foreach (byte op in new byte[] { 0x20,0x21,0x22,0x2f,0x4e,0x4f,0x56,0x5d,0x5e,0x70,0x71,0x72,0x73 })
        Check(Recovered_ProtocolCatalog.Recovered_FindHandler(op) == null, "login/extension is not guessed gameplay");
});

Run("deterministic random input and independent validation oracle", () =>
{
    var random = new Random(0x663124);
    for (int i = 0; i < 25000; i++)
    {
        int length = i % 100 == 0 ? random.Next(65530,65540) : random.Next(0,512);
        byte[] data = new byte[length]; random.NextBytes(data);
        bool expected = false;
        if (length > 0 && data[0] >= 32 && data[0] <= 115)
        {
            int size = expectedSizes[data[0]-31];
            if (size >= 0) expected = length == size;
            else if (length >= 3)
            {
                int encoded = data[1] + data[2] * 256;
                expected = encoded >= 2 && encoded < 65535 && length == encoded + 1;
            }
        }
        var result = V.Recovered_Validate(data);
        Check(result.IsValid == expected, "random oracle parity");
        var dispatch = process.Recovered_InspectDispatch(data);
        Check(!dispatch.Executed, "random input cannot execute");
        Check((dispatch.Status != Recovered_DispatchStatus.InvalidFrame) == expected, "dispatch uses exact same framing guard");
    }
});
Console.WriteLine($"PASS {scenarios}/{scenarios} scenarios; {assertions:N0} assertions. No socket, original GS execution, client database or legacy runtime dependency.");
