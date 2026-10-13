using System.Buffers.Binary;

internal static class Program
{
    public static int Main()
    {
        try
        {
            Check.That(BitConverter.IsLittleEndian, "Source golden support domain is little-endian only");
            using var corpus = new GoldenCorpus();
            corpus.ValidateRecipes();
            corpus.RunOracleScenarios();
            OracleBoundaries(corpus);
#if !ORACLE_ONLY
            ReceiverTests.Run(corpus);
#endif
            Console.WriteLine($"PASS all selected tests; assertions={Check.Count}");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
    private static void OracleBoundaries(GoldenCorpus corpus)
    {
        for (int length = 0; length < 4; length++)
        {
            var source = new SourceOracle();
            var full = corpus.Fixture("exact_full");
            source.Receive(new SourcePacket(full.Opcode, full.Body));
            var shortId = new SourcePacket(65535, new byte[length]);
            Check.Throws<ArgumentException>(() => source.Receive(shortId), "short ID must throw");
            Check.Equal(0, shortId.ReadPosition, "short ID original position");
            Check.Equal(1, source.Groups.Count, "short ID preserves groups");
        }
        for (int length = 0; length < 6; length++)
        {
            var source = new SourceOracle();
            var packet = new SourcePacket(65535, new byte[4 + length]);
            Check.Throws<ArgumentException>(() => source.Receive(packet), "short aggregate must throw");
            Check.Equal(length < 4 ? 4 : 8, packet.ReadPosition, "short aggregate original position");
            Check.Equal(1, source.Adds, "short aggregate added");
            Check.Equal(1, source.Removes, "short aggregate removed before header");
            Check.Equal(0, source.Groups.Count, "short aggregate removed");
        }
        var original = new SourceOracle();
        var first = new SourcePacket(65535, corpus.Fixture("two_first").Body);
        var tail = new SourcePacket(65535, corpus.Fixture("two_tail").Body);
        Check.That(original.Receive(first) is null, "full fragment waits");
        SourcePacket result = original.Receive(tail)!;
        Check.That(ReferenceEquals(first, result), "source returns first packet identity");
        Check.Equal(10, result.ReadPosition, "source returns rpos 10");
        Check.Equal(65532, result.WritePosition, "source wpos includes first ID and large header");
        Check.Equal(4, tail.ReadPosition, "append does not consume source beyond ID");
        Check.Equal(0x01020304u, BinaryPrimitives.ReadUInt32LittleEndian(result.Buffer), "first ID remains in underlying source buffer");
        Console.WriteLine("PASS source raw boundary and identity probes: short ID 0..3, aggregate 0..5, append identity/cursors");
    }
}
