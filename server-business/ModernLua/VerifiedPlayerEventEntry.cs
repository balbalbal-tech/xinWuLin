using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.BusinessScripts;

// Fixed-source derivation, not a general Lua4 translator or Include loader.
internal static class VerifiedPlayerEventEntry
{
    internal static byte[] Read(string directory)
    {
        byte[] implementation = ReadPinned(directory, "event_impl.lua", "49dc111b839d506015b33f4542dd8e80698105ef13a0ade75229927e2b0d23d6");
        byte[] definitions = ReadPinned(directory, "event_def_ks.lua", "ad995f14d124791f26f08605fc63df24379af2659af549d82517b063a37f38f9");
        using var output = new MemoryStream();
        output.Write("-- NEW definitions-only extraction; no isolate/watch registration or event dispatch.\n"u8);
        output.Write(Lines(implementation, 8, 55));
        output.Write(definitions);
        output.Write(Lines(implementation, 125, 141));
        byte[] helpers = Lines(implementation, 288, 329);
        helpers = ReplaceOnce(helpers, "for k,v in self.events_with_player_event_switch do", "for k,v in pairs(self.events_with_player_event_switch) do");
        helpers = ReplaceOnce(helpers, "for k,tEvent in self.events do", "for k,tEvent in pairs(self.events) do");
        helpers = ReplaceOnce(helpers, "return %base[i]", "return base[i]");
        helpers = ReplaceOnce(helpers, "settag(derive,newtag())\r\n\tsettagmethod(tag(derive),\"index\",foo)", "setmetatable(derive,{__index=foo})");
        helpers = ReplaceOnce(helpers, "for i,v in base do", "for i,v in pairs(base) do");
        output.Write(helpers);
        output.Write(Lines(implementation, 434, 468));
        output.Write(Lines(implementation, 891, 904));
        output.Write("\nfunction __initialize_event_definitions() EventImpl:_init() end\n"u8);
        byte[] module = output.ToArray();
        if (Convert.ToHexString(SHA256.HashData(module)).ToLowerInvariant() != ModuleSha256)
            throw new InvalidDataException("event_module_identity");
        return module;
    }
    internal const string ModuleSha256 = "3757ca005187e18951f25b6bd7cb2b9b8a0792eb969027897b61a73129f55bd6";
    private static byte[] ReadPinned(string directory, string name, string sha)
    {
        byte[] bytes = BoundedFile.Read(Path.Combine(directory, name), 65536);
        if (Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != sha)
            throw new InvalidDataException("event_source_identity: " + name);
        return bytes;
    }
    private static byte[] Lines(byte[] bytes, int first, int last)
    {
        int line = 1, begin = -1;
        for (int i = 0; i < bytes.Length; i++)
        {
            if (line == first && begin < 0) begin = i;
            if (bytes[i] == (byte)'\n')
            {
                if (line == last && begin >= 0) return bytes.AsSpan(begin, i + 1 - begin).ToArray();
                line++;
            }
        }
        throw new InvalidDataException("event_source_lines");
    }
    private static byte[] ReplaceOnce(byte[] bytes, string oldText, string newText)
    {
        byte[] oldBytes = Encoding.ASCII.GetBytes(oldText), newBytes = Encoding.ASCII.GetBytes(newText);
        int at = bytes.AsSpan().IndexOf(oldBytes);
        if (at < 0 || bytes.AsSpan(at + oldBytes.Length).IndexOf(oldBytes) >= 0)
            throw new InvalidDataException("event_source_derivation");
        return [.. bytes.AsSpan(0, at), .. newBytes, .. bytes.AsSpan(at + oldBytes.Length)];
    }
}
