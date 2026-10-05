using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.BusinessScripts;

internal static class VerifiedEntry
{
    private const string Expected = "76b2894b9e964c6614f8765f096cd1e02eebee26d0b7f915598aaff8b6d7282f";
    public static byte[] Read(string directory)
    {
        byte[] fish = ReadBase64(directory, "fish-chief.source.base64");
        byte[] vars = ReadBase64(directory, "task-var-id.source.base64");
        if (Blob(fish) != "15e7f97191248ea7add939050c7739855bbcfced" || Blob(vars) != "729ddcfd5f13ebefa1f62be12350af2f614efc30")
            throw new InvalidDataException("original_source_hash_mismatch");
        ReadOnlySpan<byte> marker = "function OnDeath()"u8;
        int index = fish.AsSpan().IndexOf(marker);
        if (index < 0 || vars.AsSpan().IndexOf("TASK_YZ_FOUR = 149;"u8) < 0) throw new InvalidDataException("source_extraction_contract");
        byte[] prefix = Encoding.ASCII.GetBytes("-- DERIVED ENTRY ONLY; original Include graph is not loaded.\r\nlocal TASK_YZ_FOUR = 149;\r\n");
        byte[] derived = [..prefix, ..fish[index..]];
        byte[] module = ReadBase64(directory, "fish-chief.ondeath.base64");
        if (!derived.AsSpan().SequenceEqual(module) || Convert.ToHexString(SHA256.HashData(module)).ToLowerInvariant() != Expected)
            throw new InvalidDataException("derived_module_hash_mismatch");
        return module;
    }
    private static byte[] ReadBase64(string directory, string name)
    {
        string path = Path.Combine(directory, name);
        return Convert.FromBase64String(Encoding.UTF8.GetString(BoundedFile.Read(path, 16384)));
    }
    private static string Blob(byte[] bytes) => Convert.ToHexString(SHA1.HashData([..Encoding.ASCII.GetBytes($"blob {bytes.Length}\0"), ..bytes])).ToLowerInvariant();
}
