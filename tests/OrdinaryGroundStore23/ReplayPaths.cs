using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
namespace OrdinaryGroundSmallWindow;

internal static class ReplayPaths
{
    private static StringComparison Comparison => OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
    private static bool Within(string path, string root) => string.Equals(path, root, Comparison) ||
        path.StartsWith(Path.EndsInDirectorySeparator(root) ? root : root + Path.DirectorySeparatorChar, Comparison);
    private static FileAttributes? Attributes(string path)
    {
        try { return File.GetAttributes(path); }
        catch (FileNotFoundException) { return null; }
        catch (DirectoryNotFoundException) { return null; }
    }
    private static bool HasLink(string path) => new FileInfo(path).LinkTarget is not null || new DirectoryInfo(path).LinkTarget is not null;
    internal static void RejectLinks(string path)
    {
        for (string? p = path; p is not null; p = Path.GetDirectoryName(p))
        {
            var a = Attributes(p);
            if (HasLink(p) || a is not null && (a.Value & FileAttributes.ReparsePoint) != 0)
                throw new IOException("replay_links_forbidden");
            if (p != path && a is not null && (a.Value & FileAttributes.Directory) == 0)
                throw new IOException("replay_ancestor_not_directory");
        }
    }
    internal static void RequireAbsent(string path)
    {
        RejectLinks(path);
        if (Attributes(path) is not null || Directory.Exists(path) || File.Exists(path))
            throw new IOException("replay_existing_output_forbidden");
        string parent = Path.GetDirectoryName(path) ?? throw new IOException("replay_filesystem_root_forbidden");
        if (!Directory.Exists(parent)) throw new IOException("replay_output_parent_must_exist");
    }
    internal static (string Inputs, string Parent) ValidateArguments(string rawInputs, string rawParent)
    {
        if (!Path.IsPathFullyQualified(rawInputs) || !Path.IsPathFullyQualified(rawParent))
            throw new ArgumentException("replay_absolute_paths_required");
        string inputs = Path.TrimEndingDirectorySeparator(Path.GetFullPath(rawInputs));
        string parent = Path.TrimEndingDirectorySeparator(Path.GetFullPath(rawParent));
        if (parent == Path.GetPathRoot(parent) || Within(parent, inputs) || Within(inputs, parent))
            throw new IOException("replay_disjoint_private_output_required");
        RejectLinks(inputs); RequireAbsent(parent);
        if (!Directory.Exists(inputs)) throw new DirectoryNotFoundException("replay_input_root_missing");
        return (inputs, parent);
    }
    internal static void VerifyInputs(string root)
    {
        using var resource = Assembly.GetExecutingAssembly().GetManifestResourceStream("Store23Replay.Inputs.v1")
            ?? throw new InvalidDataException("replay_input_manifest_missing");
        using var document = JsonDocument.Parse(resource);
        var files = document.RootElement.GetProperty("files").EnumerateArray().ToArray();
        if (files.Length != 37) throw new InvalidDataException("replay_exact_37_inputs_required");
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var file in files)
        {
            string relative = file.GetProperty("path").GetString() ?? throw new InvalidDataException("replay_input_path_missing");
            if (Path.IsPathRooted(relative) || relative.Split('/').Any(x => x is "" or "." or "..") || !seen.Add(relative))
                throw new InvalidDataException("replay_canonical_input_path_required");
            string path = Path.GetFullPath(Path.Combine(root, relative));
            if (!Within(path, root)) throw new InvalidDataException("replay_input_escape");
            RejectLinks(path);
            if (!File.Exists(path) || new FileInfo(path).Length != file.GetProperty("bytes").GetInt64())
                throw new InvalidDataException("replay_input_missing_or_size_mismatch:" + relative);
            using var stream = File.OpenRead(path);
            string actual = Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
            if (actual != file.GetProperty("sha256").GetString())
                throw new InvalidDataException("replay_input_hash_mismatch:" + relative);
        }
    }
}
