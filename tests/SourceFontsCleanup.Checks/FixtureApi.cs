using System;
using System.Collections.Generic;
using System.Linq;

namespace FontOwnershipFixture
{
    // Deterministic API double only. It models explicit calls, not native references.
    internal static class Probe
    {
        internal static readonly Dictionary<string,byte[]> Files = new(StringComparer.Ordinal);
        internal static readonly HashSet<string> ShortReads = new(StringComparer.Ordinal);
        internal static readonly List<Godot.FontFile> Created = new();
        internal static readonly List<(string Path,string Stage,Exception Error)> Faults = new();
        internal static readonly List<string> Events = new();
        internal static string LastOpenedPath = "";
        internal static int Opens, ConstructorAttempts, FileDisposals;
        internal static byte[] Header() => new byte[] {0,1,0,0,0,0,0,0,0,0,0,0};
        internal static void Hit(string path,string stage)
        {
            Events.Add(stage+":"+path);
            foreach(var fault in Faults)
                if(fault.Path==path && fault.Stage==stage) throw fault.Error;
        }
    }
}

namespace Godot
{
    public class Font { }
    public sealed class FontFile : Font, IDisposable
    {
        public string InputPath {get;}
        public int DisposeAttempts {get;private set;}
        public bool Disposed {get;private set;}
        private byte[] data = System.Array.Empty<byte>();
        private bool allow = true;
        private string name = "";
        private Collections.Array<Font> fallbacks = new();
        public readonly Dictionary<string,string> Metadata = new(StringComparer.Ordinal);
        public FontFile()
        {
            string path=FontOwnershipFixture.Probe.LastOpenedPath;
            FontOwnershipFixture.Probe.ConstructorAttempts++;
            FontOwnershipFixture.Probe.Hit(path,"Constructor");
            InputPath=path;
            FontOwnershipFixture.Probe.Created.Add(this);
        }
        public byte[] Data
        {
            get=>data;
            set { FontOwnershipFixture.Probe.Hit(InputPath,"Data"); data=value; }
        }
        public bool AllowSystemFallback
        {
            get=>allow;
            set { FontOwnershipFixture.Probe.Hit(InputPath,"AllowSystemFallback"); allow=value; }
        }
        public string ResourceName
        {
            get=>name;
            set { FontOwnershipFixture.Probe.Hit(InputPath,"ResourceName"); name=value; }
        }
        public Collections.Array<Font> Fallbacks
        {
            get=>fallbacks;
            set { FontOwnershipFixture.Probe.Hit(InputPath,"Fallbacks"); fallbacks=value; }
        }
        public void SetMeta(string key,string value)
        {
            FontOwnershipFixture.Probe.Hit(InputPath,"SetMeta:"+key);
            Metadata[key]=value;
        }
        public void Dispose()
        {
            DisposeAttempts++;
            FontOwnershipFixture.Probe.Hit(InputPath,"Dispose");
            Disposed=true;
            // Drop only this double's borrowed references; never call fallback.Dispose.
            fallbacks=new();
        }
    }
    public sealed class FileAccess : IDisposable
    {
        public enum ModeFlags { Read }
        private readonly string path;
        private readonly byte[] bytes;
        private FileAccess(string path,byte[] bytes) {this.path=path;this.bytes=bytes;}
        public static FileAccess? Open(string path,ModeFlags mode)
        {
            FontOwnershipFixture.Probe.Opens++;
            FontOwnershipFixture.Probe.LastOpenedPath=path;
            FontOwnershipFixture.Probe.Hit(path,"Open");
            return FontOwnershipFixture.Probe.Files.TryGetValue(path,out var bytes)
                ?new FileAccess(path,bytes):null;
        }
        public ulong GetLength() => (ulong)bytes.Length;
        public byte[] GetBuffer(long length)
        {
            FontOwnershipFixture.Probe.Hit(path,"GetBuffer");
            int count=checked((int)length);
            if(FontOwnershipFixture.Probe.ShortReads.Contains(path)) count--;
            return bytes.Take(Math.Max(0,count)).ToArray();
        }
        public void Dispose()
        {
            FontOwnershipFixture.Probe.FileDisposals++;
            FontOwnershipFixture.Probe.Hit(path,"FileDispose");
        }
    }
}
namespace Godot.Collections
{
    public sealed class Array<T> : List<T> { }
}
