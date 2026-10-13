using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;

internal static class Check
{
    public static int Count;
    public static void That(bool value, string message)
    {
        Count++;
        if (!value) throw new Exception(message);
    }
    public static void Equal<T>(T expected, T actual, string message) where T : notnull =>
        That(EqualityComparer<T>.Default.Equals(expected, actual), $"{message}: expected {expected}, got {actual}");
    public static void Bytes(byte[] expected, byte[] actual, string message) =>
        That(expected.AsSpan().SequenceEqual(actual), message);
    public static T Throws<T>(Action action, string message) where T : Exception
    {
        try { action(); }
        catch (T error) { Count++; return error; }
        throw new Exception(message);
    }
    public static string Sha(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
}

internal sealed class GoldenCorpus : IDisposable
{
    private readonly JsonDocument _document = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "source-goldens.json")));
    public JsonElement Scenarios => _document.RootElement.GetProperty("scenarios");
    public JsonElement Fixtures => _document.RootElement.GetProperty("fixtures");
    public void Dispose() => _document.Dispose();
    public static byte[] Recipe(JsonElement recipe)
    {
        using var stream = new MemoryStream();
        foreach (JsonElement piece in recipe.EnumerateArray())
        {
            if (piece.TryGetProperty("hex", out JsonElement hex)) stream.Write(Convert.FromHexString(hex.GetString()!));
            else
            {
                byte[] bytes = new byte[piece.GetProperty("count").GetInt32()];
                Array.Fill(bytes, (byte)piece.GetProperty("repeat_byte").GetInt32());
                stream.Write(bytes);
            }
        }
        return stream.ToArray();
    }
    public (ushort Opcode, byte[] Body) Fixture(string name)
    {
        JsonElement fixture = Fixtures.GetProperty(name);
        return ((ushort)fixture.GetProperty("outer_opcode").GetInt32(), Recipe(fixture.GetProperty("body_recipe")));
    }
    public SourcePacket Input(JsonElement step)
    {
        var fixture = Fixture(step.GetProperty("input_fixture").GetString()!);
        if (step.TryGetProperty("override_group_id", out JsonElement id))
            BinaryPrimitives.WriteUInt32LittleEndian(fixture.Body, id.GetUInt32());
        return new SourcePacket(fixture.Opcode, fixture.Body);
    }
    public void ValidateRecipes()
    {
        int count = 0;
        foreach (JsonProperty property in Fixtures.EnumerateObject())
        {
            JsonElement fixture = property.Value;
            var (opcode, body) = Fixture(property.Name);
            byte[] wire = new byte[4 + body.Length];
            BinaryPrimitives.WriteUInt16LittleEndian(wire, checked((ushort)wire.Length));
            BinaryPrimitives.WriteUInt16LittleEndian(wire.AsSpan(2), opcode);
            body.CopyTo(wire, 4);
            Check.Equal(fixture.GetProperty("body_bytes").GetInt32(), body.Length, property.Name + " body size");
            Check.Equal(fixture.GetProperty("ordinary_wire_bytes").GetInt32(), wire.Length, property.Name + " wire size");
            Check.Equal(fixture.GetProperty("body_sha256").GetString()!, Check.Sha(body), property.Name + " body SHA256");
            Check.Equal(fixture.GetProperty("ordinary_wire_sha256").GetString()!, Check.Sha(wire), property.Name + " wire SHA256");
            Check.Bytes(Convert.FromHexString(fixture.GetProperty("ordinary_header_hex").GetString()!), wire[..4], property.Name + " header");
            if (fixture.TryGetProperty("ordinary_wire_hex", out JsonElement hex)) Check.Bytes(Convert.FromHexString(hex.GetString()!), wire, property.Name + " full wire");
            count++;
        }
        Console.WriteLine($"PASS source recipe validation: {count} fixtures");
    }
    public static void AssertOutput(JsonElement step, ushort? opcode, byte[]? payload, string context)
    {
        if (!step.TryGetProperty("output", out JsonElement output))
        {
            Check.That(opcode is null && payload is null, context + " expected no output");
            return;
        }
        Check.That(opcode.HasValue && payload is not null, context + " expected output");
        Check.Equal((ushort)output.GetProperty("opcode").GetInt32(), opcode!.Value, context + " opcode");
        if (output.TryGetProperty("payload_bytes", out JsonElement size)) Check.Equal(size.GetInt32(), payload!.Length, context + " payload size");
        if (output.TryGetProperty("payload_sha256", out JsonElement sha)) Check.Equal(sha.GetString()!, Check.Sha(payload!), context + " payload SHA256");
        if (output.TryGetProperty("payload_hex", out JsonElement hex)) Check.Bytes(Convert.FromHexString(hex.GetString()!), payload!, context + " payload hex");
        if (output.TryGetProperty("payload_recipe", out JsonElement recipe)) Check.Bytes(Recipe(recipe), payload!, context + " payload recipe");
    }
    public void RunOracleScenarios()
    {
        int count = 0;
        foreach (JsonElement scenario in Scenarios.EnumerateArray())
        {
            string name = scenario.GetProperty("id").GetString()!;
            var oracle = new SourceOracle();
            foreach (JsonElement step in scenario.GetProperty("steps").EnumerateArray())
            {
                SourcePacket? incoming = null, output = null;
                Exception? error = null;
                if (step.TryGetProperty("event", out JsonElement evt))
                {
                    string value = evt.GetString()!;
                    if (value.StartsWith("Reset")) oracle.Reset();
                    else if (value.StartsWith("OnConnected")) oracle.Running = true;
                    else if (value.StartsWith("Session.OnDisconnected")) oracle.Running = false;
                    else throw new Exception("Unmapped oracle event " + value);
                }
                else
                {
                    incoming = Input(step);
                    try { output = oracle.Receive(incoming); }
                    catch (ArgumentException e) { error = e; }
                }
                if (step.TryGetProperty("exception", out JsonElement expectedError))
                {
                    string expected = expectedError.GetString()!;
                    Check.That(error is not null, name + " missing exception");
                    if (expected.StartsWith("ArgumentException:"))
                    {
                        Check.Equal(typeof(ArgumentException), error!.GetType(), name + " exception type");
                        Check.Equal(expected["ArgumentException: ".Length..], error.Message, name + " exception cursor");
                    }
                    else
                    {
                        Check.Equal(typeof(ArgumentOutOfRangeException), error!.GetType(), name + " exception type");
                        Check.Equal(expected["ArgumentOutOfRangeException at ".Length..], ((ArgumentOutOfRangeException)error).ParamName!, name + " exception source");
                    }
                    if (step.TryGetProperty("aggregate_rpos_at_exception", out JsonElement pos))
                        Check.Equal(pos.GetInt32(), oracle.LastAccumulator!.ReadPosition, name + " failure original rpos");
                    if (expected.Contains("rpos=0,")) Check.Equal(0, incoming!.ReadPosition, name + " incoming ID read did not move");
                }
                else Check.That(error is null, name + " unexpected exception " + error);
                AssertOutput(step, output?.Opcode, output?.Unread(), name);
                if (output is not null && step.TryGetProperty("output", out JsonElement expectedOutput))
                {
                    if (expectedOutput.TryGetProperty("original_first_packet_wpos", out JsonElement wpos))
                        Check.Equal(wpos.GetInt32(), output.WritePosition, name + " original wpos");
                    if (expectedOutput.TryGetProperty("original_first_packet_rpos", out JsonElement rpos))
                        Check.Equal(rpos.GetInt32(), output.ReadPosition, name + " original rpos");
                    if (expectedOutput.TryGetProperty("identity", out _)) Check.That(ReferenceEquals(incoming, output), name + " ordinary identity");
                }
                JsonElement groups = step.GetProperty("groups_after");
                Check.Equal(groups.EnumerateObject().Count(), oracle.Groups.Count, name + " groups count");
                foreach (JsonProperty group in groups.EnumerateObject())
                {
                    Check.That(oracle.Groups.TryGetValue(uint.Parse(group.Name), out SourcePacket? packet), name + " missing group");
                    Check.Equal(group.Value.GetProperty("aggregate_bytes").GetInt32(), packet!.WritePosition - 4, name + " aggregate length");
                    Check.Equal(group.Value.GetProperty("packet_wpos").GetInt32(), packet.WritePosition, name + " pending wpos");
                    Check.Equal(group.Value.GetProperty("packet_rpos").GetInt32(), packet.ReadPosition, name + " pending rpos");
                    Check.Equal((ushort)group.Value.GetProperty("opcode").GetInt32(), packet.Opcode, name + " pending opcode");
                }
                if (step.TryGetProperty("status_after", out JsonElement status)) Check.Equal(status.GetString() == "Running", oracle.Running, name + " source status");
            }
            Console.WriteLine("PASS source transcription: " + name);
            count++;
        }
        Check.Equal(29, count, "source scenario count");
    }
}
