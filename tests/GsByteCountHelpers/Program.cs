using System.Buffers.Binary;
using System.Globalization;
using System.IO.Compression;
using System.Reflection;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text.Json;
using Scalar = Jianxia2.Server.GS.ScalarPairAttributeHelpers.Recovered_ScalarPairAttributeHelpers;
using Three = Jianxia2.Server.GS.AttributePackets.Recovered_ThreePairAttributeHelper;

// Input DTO deliberately omits expected/stores. Actual output comes only from
// invoking the real production overload on a single persistent byte[] per case.
internal static class Program
{
    private sealed record Input(string Id, string InitialHex, Call[] Calls);
    private sealed record Call(string Helper, int Selector, string ValueHex);
    private sealed record Step(int Returned, string AfterHex);
    private sealed record Actual(string Id, Step[] Steps);
    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
    private delegate int Entry(int selector, uint value, Span<byte> checker);
    private static readonly Entry[] Entries = [Scalar.Recovered_Append531ff6, Scalar.Recovered_Append532334,
        Scalar.Recovered_Append53284a, Scalar.Recovered_Append5329b2, Scalar.Recovered_Append532b2e, Scalar.Recovered_Append532e00];
    private static long assertions;

    public static int Main(string[] args)
    {
        try
        {
            if (args.Length is 2 or 3 && args[0] == "--dump-il") { DumpIl(args[1], args.Length == 3 ? args[2] : null); return 0; }
            bool actualOnly = args.Length == 4 && args[0] == "--actual-only";
            if (actualOnly) args = args[1..];
            if (args.Length != 3) throw new ArgumentException("Usage: fixture.jsonl.gz actual.jsonl.gz frozen-fixture-sha256 OR --dump-il output.json");
            string hash = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(args[0]))).ToLowerInvariant();
            Require(hash == args[2], "Independent fixture SHA256 does not match freeze.");
            if (!actualOnly) GuardsAndPrefix();
            long cases = 0, calls = 0;
            HashSet<string> ids = [];
            using var inputFile = File.OpenRead(args[0]);
            using var inputZip = new GZipStream(inputFile, CompressionMode.Decompress);
            using var reader = new StreamReader(inputZip);
            using var outputFile = File.Create(args[1]);
            using var outputZip = new GZipStream(outputFile, CompressionLevel.SmallestSize);
            using var writer = new StreamWriter(outputZip);
            string? line;
            while ((line = reader.ReadLine()) is not null)
            {
                if (line.Length == 0) throw new InvalidDataException("Empty fixture row.");
                Input row = JsonSerializer.Deserialize<Input>(line, Json) ?? throw new InvalidDataException("Null input row.");
                Require(!string.IsNullOrEmpty(row.Id) && ids.Add(row.Id), "Missing/duplicate fixture id.");
                byte[] checker = Convert.FromHexString(row.InitialHex);
                Require(checker.Length == 448 && row.Calls.Length != 0, "Invalid fixture shape.");
                var steps = new List<Step>();
                foreach (Call call in row.Calls)
                {
                    ulong value = ulong.Parse(call.ValueHex, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    int returned = Invoke(call.Helper, call.Selector, value, checker);
                    steps.Add(new(returned, Convert.ToHexString(checker).ToLowerInvariant()));
                    calls++;
                }
                writer.WriteLine(JsonSerializer.Serialize(new Actual(row.Id, steps.ToArray()), Json));
                cases++;
            }
            Require(cases > 0 && calls > 0, "Empty fixture.");
            Console.WriteLine($"ACTUAL {cases} cases; {calls} production calls; NEW guard/prefix checks {assertions}. Independent comparison is a separate step; no GS execution.");
            return 0;
        }
        catch (Exception e) { Console.Error.WriteLine(e); return 1; }
    }

    private static int Invoke(string helper, int selector, ulong value, Span<byte> checker) => helper switch
    {
        "531ff6" => Scalar.Recovered_Append531ff6(selector, unchecked((uint)value), checker),
        "532334" => Scalar.Recovered_Append532334(selector, unchecked((uint)value), checker),
        "53284a" => Scalar.Recovered_Append53284a(selector, unchecked((uint)value), checker),
        "5329b2" => Scalar.Recovered_Append5329b2(selector, unchecked((uint)value), checker),
        "532b2e" => Scalar.Recovered_Append532b2e(selector, unchecked((uint)value), checker),
        "532e00" => Scalar.Recovered_Append532e00(selector, unchecked((uint)value), checker),
        "53326c" => Three.Recovered_Append(selector, value, checker),
        _ => throw new InvalidDataException("Unknown fixture helper: " + helper)
    };

    private static byte[] Sentinel()
    {
        byte[] result = Enumerable.Range(0, 480).Select(i => unchecked((byte)(1 + (i * 37) % 255))).ToArray();
        result[16 + 0x1bc] = 0;
        return result;
    }
    private static void Require(bool ok, string message) { assertions++; if (!ok) throw new Exception(message); }
    private static void Throws<T>(Action action) where T : Exception
    {
        try { action(); } catch (T) { assertions++; return; }
        throw new Exception("Expected " + typeof(T).Name);
    }
    private static void GuardsAndPrefix()
    {
        // Metamorphic guard/prefix tests; these are not source-derived fixtures.
        foreach (string helper in new[] { "531ff6", "532334", "53284a", "5329b2", "532b2e", "532e00", "53326c" })
        {
            for (int bad = 6; bad <= 255; bad++)
            {
                byte[] data = Sentinel(); data[16 + 0x1bc] = checked((byte)bad);
                byte[] before = (byte[])data.Clone();
                Throws<InvalidOperationException>(() => Invoke(helper, -1, ulong.MaxValue, data.AsSpan(16, 448)));
                Require(data.AsSpan().SequenceEqual(before), "Bad count changed storage.");
            }
            for (int length = 0; length <= 480; length++)
            {
                if (length == 448) continue;
                byte[] data = Sentinel(), before = (byte[])data.Clone();
                Throws<ArgumentException>(() => Invoke(helper, -1, ulong.MaxValue, data.AsSpan(0, length)));
                Require(data.AsSpan().SequenceEqual(before), "Bad length changed storage.");
            }
        }
        // Success prefix stays committed before the next managed failure. These
        // prove only NEW managed exception behavior, not original C++ fault/UB.
        for (int family = 0; family < Entries.Length; family++)
        {
            int[] selectors = [0x0f, 0x11, 0x2f, 0x34, 0x47, 0x1c];
            byte[] data = Sentinel();
            Require(Entries[family](selectors[family], 0x89abcdef, data.AsSpan(16, 448)) == 1, "Prefix append failed.");
            byte[] prefix = (byte[])data.Clone();
            Throws<ArgumentException>(() => Entries[family](selectors[family], 1, data.AsSpan(16, 447)));
            Require(data.AsSpan().SequenceEqual(prefix), "Later shape failure lost prefix.");
            Throws<ApplicationException>(() => { Require(data[16 + 0x1bc] is 1 or 2, "Count not committed at read boundary."); throw new ApplicationException("NEW test read fault"); });
            Require(data.AsSpan().SequenceEqual(prefix), "External read exception lost prefix.");
            Require(data[16 + 0x1bd] == prefix[16 + 0x1bd] && data[16 + 0x1be] != 0 && data[16 + 0x1bf] != 0, "Padding not nonzero.");
        }
        {
            byte[] data = Sentinel();
            Require(Three.Recovered_Append(0x0f, 0xfedcba9876543210, data.AsSpan(16,448)) == 1, "Three prefix failed.");
            byte[] prefix = (byte[])data.Clone();
            Require(Three.Recovered_Append(0x0f, 0, data.AsSpan(16,448)) == 0, "Strict capacity rejection failed.");
            Require(data.AsSpan().SequenceEqual(prefix), "Capacity failure lost prefix.");
            Throws<ArgumentException>(() => Three.Recovered_Append(0x0f, 0, data.AsSpan(16,447)));
            Require(data.AsSpan().SequenceEqual(prefix), "Three guard failure lost prefix.");
        }
    }

    private static void DumpIl(string path, string? externalAssembly)
    {
        Assembly assembly = externalAssembly is null ? typeof(Scalar).Assembly : Assembly.LoadFile(Path.GetFullPath(externalAssembly));
        var opcodes = typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.FieldType == typeof(OpCode)).Select(f => (OpCode)f.GetValue(null)!)
            .ToDictionary(o => unchecked((ushort)o.Value));
        var methods = new List<object>();
        foreach (Type type in new[] { assembly.GetType(typeof(Scalar).FullName!, true)!, assembly.GetType(typeof(Three).FullName!, true)! })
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
