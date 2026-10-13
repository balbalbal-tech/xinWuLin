using System.Buffers.Binary;
using System.Globalization;
using System.IO.Compression;
using System.Reflection;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Server.GS.InplaceAttributeCallers;
using Jianxia2.Server.GS.CacheReset;

// The input DTO and executable never load the independent expected file. Source
// tapes provide raw data only; all state observations are copied from live bytes.
internal static class Program
{
    private sealed record Input(string Id, string Category, string Before, Call[] Steps);
    private sealed record Call(string Op, int Slot, string? Npc, Read[]? Reads, string? Owner,
        [property: JsonPropertyName("memory_null")] bool MemoryNull = false);
    private sealed record Read(int Width, string Address, string Value, bool Throw = false);
    private sealed record Event(int Width, string Address, string Value, string Before,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] bool Throw = false);
    private sealed record Step(string Op, string Before, string After, Event[] Events, string Exit);
    private sealed record Actual(string Id, Step[] Steps, string After);
    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
    private sealed class SourceFault : Exception { }
    private sealed class TapeMismatch : Exception { }
    private delegate void Entry(Span<byte> checker, ulong npc, IRecovered_CheckerRawMemory memory);
    private static readonly Entry[] Entries = [Recovered_InplaceAttributeCallers.Recovered_RunSlot1,
        Recovered_InplaceAttributeCallers.Recovered_RunSlot2, Recovered_InplaceAttributeCallers.Recovered_RunSlot3,
        Recovered_InplaceAttributeCallers.Recovered_RunSlot4, Recovered_InplaceAttributeCallers.Recovered_RunSlot5,
        Recovered_InplaceAttributeCallers.Recovered_RunSlot6];
    private static string Hex(byte[] bytes) => Convert.ToHexString(bytes).ToLowerInvariant();
    private static ulong Bits(string value) => ulong.Parse(value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);

    private sealed class Port(byte[] checker, Read[] reads) : IRecovered_CheckerRawMemory
    {
        public readonly List<Event> Events = [];
        private int index;
        public bool Exhausted => index == reads.Length;
        private ulong Read(int width, ulong address)
        {
            string before = Hex(checker); // Snapshot the actual shared 448 B at the real call.
            if (index >= reads.Length)
            {
                Events.Add(new(width, address.ToString("x16"), "", before));
                throw new TapeMismatch();
            }
            Read source = reads[index++];
            Events.Add(new(width, address.ToString("x16"), source.Value, before, source.Throw));
            if (source.Width != width || Bits(source.Address) != address) throw new TapeMismatch();
            if (source.Throw) throw new SourceFault();
            return Bits(source.Value);
        }
        public byte Read8(ulong address) => checked((byte)Read(8, address));
        public ushort Read16(ulong address) => checked((ushort)Read(16, address));
        public uint Read32(ulong address) => checked((uint)Read(32, address));
        public ulong Read64(ulong address) => Read(64, address);
    }

    public static int Main(string[] args)
    {
        try
        {
            if (args.Length == 3 && args[0] == "--dump-il") { DumpIl(args[1], args[2]); return 0; }
            if (args.Length != 3) throw new ArgumentException("inputs.jsonl.gz actual.jsonl.gz frozen-input-sha256");
            if (Hex(SHA256.HashData(File.ReadAllBytes(args[0]))) != args[2])
                throw new InvalidDataException("Frozen input SHA256 mismatch.");
            using var input = new StreamReader(new GZipStream(File.OpenRead(args[0]), CompressionMode.Decompress));
            using var output = new StreamWriter(new GZipStream(File.Create(args[1]), CompressionLevel.SmallestSize));
            HashSet<string> ids = [];
            int cases = 0, calls = 0, loads = 0;
            string? line;
            while ((line = input.ReadLine()) is not null)
            {
                Input row = JsonSerializer.Deserialize<Input>(line, Json) ?? throw new InvalidDataException("Null fixture.");
                if (!ids.Add(row.Id) || row.Steps.Length == 0) throw new InvalidDataException("Duplicate/empty fixture.");
                byte[] checker = Convert.FromHexString(row.Before);
                List<Step> results = [];
                foreach (Call call in row.Steps)
                {
                    string before = Hex(checker), exit = "return";
                    Port port = new(checker, call.Reads ?? []);
                    try
                    {
                        switch (call.Op)
                        {
                            case "slot":
                                if (call.Slot < 1 || call.Slot > 6) throw new InvalidDataException("Unknown slot.");
                                Entries[call.Slot - 1](checker, Bits(call.Npc!), call.MemoryNull ? null! : port);
                                break;
                            case "drain":
                                // TEST-ONLY count clear; no scheduler, encoder or route is claimed.
                                checker[0x1bc] = 0;
                                break;
                            case "reset_full": Recovered_CheckerDataReset.Recovered_ResetDataState(checker, Bits(call.Owner!)); break;
                            case "reset_partial": Recovered_CheckerDataReset.Recovered_ResetNotify0eCache(checker); break;
                            default: throw new InvalidDataException("Unknown operation.");
                        }
                    }
                    catch (SourceFault) { exit = "read_fault"; }
                    catch (TapeMismatch) { exit = "tape_mismatch"; }
                    catch (ArgumentException) { exit = "guard"; }
                    catch (InvalidOperationException) { exit = "guard"; }
                    catch (OverflowException) { exit = "guard"; }
                    if (exit == "return" && !port.Exhausted) exit = "tape_unconsumed";
                    results.Add(new(call.Op, before, Hex(checker), port.Events.ToArray(), exit));
                    calls++; loads += port.Events.Count;
                }
                output.WriteLine(JsonSerializer.Serialize(new Actual(row.Id, results.ToArray(), Hex(checker)), Json));
                cases++;
            }
            if (cases == 0 || calls == 0) throw new InvalidDataException("Empty fixture is not a pass.");
            Console.WriteLine($"ACTUAL {cases} cases; {calls} steps; {loads} raw source reads. Expected comparison is separate.");
            return 0;
        }
        catch (Exception e) { Console.Error.WriteLine(e); return 1; }
    }
    private static void DumpIl(string path, string externalAssembly)
    {
        Assembly assembly = Assembly.LoadFile(Path.GetFullPath(externalAssembly));
        var opcodes = typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.FieldType == typeof(OpCode)).Select(f => (OpCode)f.GetValue(null)!)
            .ToDictionary(o => unchecked((ushort)o.Value));
        var methods = new List<object>();
        foreach (Type type in assembly.GetTypes().Where(t => t.IsClass && t.Namespace?.StartsWith("Jianxia2.Server.GS.", StringComparison.Ordinal) == true).OrderBy(t => t.FullName))
        foreach (MethodInfo method in type.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly).OrderBy(m => m.MetadataToken))
        {
            byte[] code = method.GetMethodBody()?.GetILAsByteArray() ?? [];
            var instructions = new List<object>();
            int position = 0;
            while (position < code.Length)
            {
                int offset = position;
                ushort key = code[position++];
                if (key == 0xfe) key = checked((ushort)(0xfe00 | code[position++]));
                OpCode opcode = opcodes[key];
                object? operand = null;
                switch (opcode.OperandType)
                {
                    case OperandType.InlineNone: break;
                    case OperandType.ShortInlineI: operand = unchecked((sbyte)code[position++]); break;
                    case OperandType.ShortInlineVar: operand = code[position++]; break;
                    case OperandType.InlineVar: operand = BinaryPrimitives.ReadUInt16LittleEndian(code.AsSpan(position)); position += 2; break;
                    case OperandType.InlineI: operand = BinaryPrimitives.ReadInt32LittleEndian(code.AsSpan(position)); position += 4; break;
                    case OperandType.InlineI8: operand = BinaryPrimitives.ReadInt64LittleEndian(code.AsSpan(position)); position += 8; break;
                    case OperandType.ShortInlineR: operand = BitConverter.ToSingle(code, position); position += 4; break;
                    case OperandType.InlineR: operand = BitConverter.ToDouble(code, position); position += 8; break;
                    case OperandType.ShortInlineBrTarget:
                        int delta8 = unchecked((sbyte)code[position++]); operand = position + delta8; break;
                    case OperandType.InlineBrTarget:
                        int delta32 = BinaryPrimitives.ReadInt32LittleEndian(code.AsSpan(position)); position += 4; operand = position + delta32; break;
                    case OperandType.InlineSwitch:
                        int count = BinaryPrimitives.ReadInt32LittleEndian(code.AsSpan(position)); position += 4;
                        int next = position + 4 * count; var targets = new int[count];
                        for (int i = 0; i < count; i++) { targets[i] = next + BinaryPrimitives.ReadInt32LittleEndian(code.AsSpan(position)); position += 4; }
                        operand = targets; break;
                    case OperandType.InlineString:
                        operand = method.Module.ResolveString(BinaryPrimitives.ReadInt32LittleEndian(code.AsSpan(position))); position += 4; break;
                    case OperandType.InlineSig:
                        operand = Convert.ToHexString(method.Module.ResolveSignature(BinaryPrimitives.ReadInt32LittleEndian(code.AsSpan(position)))); position += 4; break;
                    case OperandType.InlineMethod:
                    case OperandType.InlineField:
                    case OperandType.InlineType:
                    case OperandType.InlineTok:
                        int token = BinaryPrimitives.ReadInt32LittleEndian(code.AsSpan(position)); position += 4;
                        MemberInfo member = method.Module.ResolveMember(token, type.GetGenericArguments(), method.GetGenericArguments()) ?? throw new InvalidDataException("Unresolved IL member.");
                        operand = (member.DeclaringType?.FullName ?? "") + "::" + member; break;
                    default: throw new InvalidDataException("Unsupported IL operand type.");
                }
                instructions.Add(new { offset, opcode = opcode.Name, operand });
            }
            methods.Add(new { type = type.FullName, signature = method.ToString(), rawIlSha256 = Convert.ToHexString(SHA256.HashData(code)).ToLowerInvariant(), instructions });
        }
        File.WriteAllText(path, JsonSerializer.Serialize(new { assembly = assembly.Location, assemblySha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(assembly.Location))).ToLowerInvariant(), mvid = assembly.ManifestModule.ModuleVersionId, methods }, new JsonSerializerOptions(Json) { WriteIndented = true }));
        Console.WriteLine("IL DUMP " + path);
    }
}
