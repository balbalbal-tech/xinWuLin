using System.Security.Cryptography;
using System.IO;
namespace Jianxia2.Client.UI;

// NEW explicit local storage. Never called by a timer or an automatic map refresh.
public sealed class WorldMapNoteStore
{
    public enum Outcome { Loaded, Missing, Saved, Invalid, Changed, Unknown, Stale }
    public sealed record Result(Outcome Status,WorldMapSavedNote[]? Notes=null);
    private sealed record Observation(bool Missing,string? Digest,bool Blocked);
    // Serialize every instance in this application, including owner switches.
    private static readonly object Gate=new();
    private readonly string directory;
    private readonly Dictionary<string,Observation> observations=new(StringComparer.Ordinal);
    public WorldMapNoteStore(string directory){this.directory=directory;}
    private static string Digest(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes));
    private static byte[]? ReadBounded(string path)
    {
        try
        {
            using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
            long length=stream.Length;
            if(length is <1 or >WorldMapNoteDocumentCodec.MaximumBytes)throw new InvalidDataException();
            var bytes=new byte[(int)length];stream.ReadExactly(bytes);
            if(stream.ReadByte()!=-1)throw new InvalidDataException();
            return bytes;
        }
        catch(FileNotFoundException){return null;}
        catch(DirectoryNotFoundException){return null;}
    }
    public Result Load(WorldMapNoteOwner owner,uint map,Func<uint,double,double,bool> allowed,Func<bool> current)
    {
        lock(Gate)
        {
            string? key=WorldMapNoteDocumentCodec.FileName(owner,map);
            if(key is null||!current())return new(Outcome.Stale);
            try
            {
                var bytes=ReadBounded(Path.Combine(directory,key));
                if(!current())return new(Outcome.Stale);
                if(bytes is null){observations[key]=new(true,null,false);return new(Outcome.Missing);}
                if(!WorldMapNoteDocumentCodec.TryDecode(bytes,owner,map,allowed,out var notes))
                {observations[key]=new(false,null,true);return new(Outcome.Invalid);}
                observations[key]=new(false,Digest(bytes),false);return new(Outcome.Loaded,notes);
            }
            catch(InvalidDataException){observations[key]=new(false,null,true);return new(Outcome.Invalid);}
            catch(IOException){observations[key]=new(false,null,true);return new(Outcome.Unknown);}
            catch(UnauthorizedAccessException){observations[key]=new(false,null,true);return new(Outcome.Unknown);}
        }
    }
    public Result Save(WorldMapNoteOwner owner,uint map,IReadOnlyList<WorldMapSavedNote> notes,
        Func<uint,double,double,bool> allowed,Func<bool> current)
    {
        lock(Gate)
        {
            string? key=WorldMapNoteDocumentCodec.FileName(owner,map);
            if(key is null||!current())return new(Outcome.Stale);
            if(!WorldMapNoteDocumentCodec.TryEncode(owner,map,notes,allowed,out var bytes))return new(Outcome.Invalid);
            string path=Path.Combine(directory,key),temporary=path+"."+Guid.NewGuid().ToString("N")+".tmp";
            bool replacementAttempted=false;
            try
            {
                var prior=ReadBounded(path);
                if(!current())return new(Outcome.Stale);
                if(!observations.TryGetValue(key,out var observed))
                {
                    // An existing file must be explicitly loaded before replacing it.
                    if(prior is not null)return new(Outcome.Changed);
                    observations[key]=observed=new(true,null,false);
                }
                if(observed.Blocked)return new(Outcome.Unknown);
                if(observed.Missing!=(prior is null)||prior is not null&&Digest(prior)!=observed.Digest)
                    return new(Outcome.Changed);
                if(prior is not null&&!WorldMapNoteDocumentCodec.TryDecode(prior,owner,map,allowed,out _))
                {observations[key]=new(false,null,true);return new(Outcome.Invalid);}
                Directory.CreateDirectory(directory);
                using(var stream=new FileStream(temporary,FileMode.CreateNew,FileAccess.Write,FileShare.None))
                {stream.Write(bytes);stream.Flush(true);}
                var recheck=ReadBounded(path);
                if(!current())return new(Outcome.Stale);
                if(observed.Missing!=(recheck is null)||recheck is not null&&Digest(recheck)!=observed.Digest)
                    return new(Outcome.Changed);
                // Not a cross-process compare-and-swap: external non-cooperating writers remain possible.
                replacementAttempted=true;
                if(observed.Missing)File.Move(temporary,path,false);
                else File.Replace(temporary,path,null);
                var confirmed=ReadBounded(path);
                if(confirmed is null||!confirmed.AsSpan().SequenceEqual(bytes))
                {observations[key]=new(false,null,true);return new(Outcome.Unknown);}
                observations[key]=new(false,Digest(bytes),false);
                return current()?new(Outcome.Saved):new(Outcome.Stale);
            }
            catch(InvalidDataException)
            {observations[key]=new(false,null,true);return new(replacementAttempted?Outcome.Unknown:Outcome.Invalid);}
            catch(IOException){observations[key]=new(false,null,true);return new(Outcome.Unknown);}
            catch(UnauthorizedAccessException){observations[key]=new(false,null,true);return new(Outcome.Unknown);}
            finally
            {
                // Cleanup is best effort and cannot change a confirmed result or erase the destination.
                try{if(File.Exists(temporary))File.Delete(temporary);}catch(IOException){}catch(UnauthorizedAccessException){}
            }
        }
    }
}
