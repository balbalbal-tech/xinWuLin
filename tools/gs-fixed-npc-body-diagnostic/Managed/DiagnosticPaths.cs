namespace Jianxia2.Diagnostics.FixedNpcBody;

// Diagnostic-only filesystem isolation. Inspect each lexical component BEFORE
// canonicalization so a symlink/../ pair cannot disappear during normalization.
public static class DiagnosticPaths
{
    public static string NoLinks(string input, bool requireExisting = true)
    {
        if (string.IsNullOrWhiteSpace(input) || input.Any(char.IsControl)) throw Bad("path_text");
        string absolute = Path.IsPathRooted(input) ? input : Path.Combine(System.Environment.CurrentDirectory,input);
        string root = Path.GetPathRoot(absolute)!; string current = root;
        foreach (string part in absolute[root.Length..].Split(Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries))
        {
            if (part == ".") continue;
            if (part == "..") { current = Path.GetDirectoryName(current.TrimEnd(Path.DirectorySeparatorChar)) ?? root; continue; }
            current = Path.Combine(current,part);
            var info = new FileInfo(current);
            if (info.LinkTarget is not null || (File.Exists(current) || Directory.Exists(current)) &&
                (File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0) throw Bad("symlink");
            if (requireExisting && !File.Exists(current) && !Directory.Exists(current)) throw Bad("missing");
        }
        return Path.GetFullPath(absolute);
    }
    public static string RequireAttempt(string candidateRoot, string output, string mode)
    {
        candidateRoot = NoLinks(candidateRoot).TrimEnd(Path.DirectorySeparatorChar);
        output = NoLinks(output).TrimEnd(Path.DirectorySeparatorChar);
        if (mode is not ("managed" or "engine")) throw Bad("mode");
        string name = Path.GetFileName(output), prefix = "gui-"+mode+"-attempt-";
        if (Path.GetDirectoryName(output) != Path.Combine(candidateRoot,"logs") || !name.StartsWith(prefix,StringComparison.Ordinal) ||
            name.Length != prefix.Length + 3 || name[prefix.Length..].Any(c => c is < '0' or > '9') || !Directory.Exists(output))
            throw Bad("attempt_containment");
        return output;
    }
    public static void WriteNew(string attemptDirectory, string fileName, byte[] bytes)
    {
        attemptDirectory = NoLinks(attemptDirectory);
        if (bytes is null || bytes.Length is < 1 or > 16 * 1024 * 1024) throw Bad("artifact_budget");
        if (fileName.Length is < 1 or > 80 || fileName.Any(c => !(char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.')) || fileName is "." or "..") throw Bad("artifact_name");
        string path = NoLinks(Path.Combine(attemptDirectory,fileName),false);
        using var stream = new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None);
        stream.Write(bytes); // Never overwrite a pre-existing artifact or follow a link.
    }
    public static void RejectOptionalLoaderManifest(string assetDirectory)
    {
        assetDirectory = NoLinks(assetDirectory);
        string optional = Path.Combine(assetDirectory,"female-characters-manifest.json");
        if (File.Exists(optional) || Directory.Exists(optional) || new FileInfo(optional).LinkTarget is not null) throw Bad("unexpected_optional_loader_manifest");
    }
    private static InvalidDataException Bad(string reason) => new("fixed_npc_body_paths_"+reason);
}
