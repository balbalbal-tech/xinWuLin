namespace Recovered.GS.Configuration;

public sealed partial class KIniFile
{
    /// <summary>0xf59138: 15 data bytes; case-insensitive true/false/1/0/yes/no.
    /// Missing or unrecognized text preserves the caller's output and returns 0.</summary>
    public int Recovered_GetBoolean(ReadOnlySpan<byte> section, ReadOnlySpan<byte> key, ref int output)
    {
        var result = Recovered_GetString(section, key, null, 16);
        if (result.Status != 1) return 0;
        var value = result.Recovered_CopyBytes();
        ReadOnlySpan<string> tokens = ["true", "false", "1", "0", "yes", "no"];
        for (int i = 0; i < tokens.Length; i++)
        {
            string token = tokens[i];
            if (value.Length != token.Length) continue;
            bool matches = true;
            for (int j = 0; j < value.Length; j++)
            {
                byte c = value[j];
                if (c is >= (byte)'A' and <= (byte)'Z') c += 32;
                if (c != token[j]) { matches = false; break; }
            }
            if (!matches) continue;
            output = (i & 1) == 0 ? 1 : 0;
            return 1;
        }
        return 0;
    }
}
