using System.Text.Json;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;
internal static partial class MobileBootstrapAssets
{
    // One synchronous Mount owns this context. Only successful, fully validated
    // manifest documents are reused; no model closure or failure is cached.
    internal sealed class MountManifestContext : IDisposable
    {
        private readonly Dictionary<(string Root, string Path), JsonDocument> _documents = new();
        private bool _disposed;
        internal JsonElement Read(string root, string relative, CancellationToken stop)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            stop.ThrowIfCancellationRequested();
            root = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar);
            if (relative != CharacterRoot + "manifest.json" && relative != CharacterRoot + "female-characters-manifest.json")
                throw new InvalidDataException("mount_manifest_path");
            var key = (root, relative);
            if (_documents.TryGetValue(key, out var cached)) return cached.RootElement;
            // Read performs the original safe-path, size and duplicate-field checks.
            // Failure publishes nothing and remains inside the caller's old catch.
            var document = JsonDocument.Parse(AssetFile.Read(root, relative, stop, 16 * 1024 * 1024));
            try { stop.ThrowIfCancellationRequested(); _documents.Add(key, document); }
            catch { document.Dispose(); throw; }
            return document.RootElement;
        }
        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            foreach (var document in _documents.Values) document.Dispose();
            _documents.Clear();
        }
    }
}
