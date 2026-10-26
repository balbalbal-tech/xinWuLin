using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

public sealed record NewConfiguredWorldSavedCharacter(int Version,string Profile,string CatalogSha256,string Name,
    NewConfiguredWorldPosition Position,Dictionary<string,int> Inventory);

// Fresh local-only NEW profile. This store cannot read/import/upgrade any old BusinessStore or mobile save.
public sealed class NewConfiguredWorldSave:IDisposable
{
    public const string Marker="new-configured-world.profile.json",StateFile="new-configured-world.character.json",TokenFile="new-configured-world.access-token";
    private readonly string root;private readonly FileStream lease;private readonly NewConfiguredWorldCatalog catalog;private NewConfiguredWorldSavedCharacter state;
    public NewConfiguredWorldPosition Position=>state.Position;
    public string Name=>state.Name;
    public bool IsFaulted {get;private set;}
    public string AccessToken{get;}
    public NewConfiguredWorldSave(string directory,NewConfiguredWorldCatalog catalog,uint start)
    {
        if(!Path.IsPathFullyQualified(directory))throw new InvalidDataException("configured_world_save_absolute");
        this.catalog=catalog;root=Path.GetFullPath(directory);
        if(root==Path.GetPathRoot(root))throw new InvalidDataException("configured_world_save_root");
        for(string? at=root;at is not null;at=Path.GetDirectoryName(at))
            if(Directory.Exists(at)&&(File.GetAttributes(at)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("configured_world_save_link");
        string marker=Path.Combine(root,Marker);var allowed=new HashSet<string>(StringComparer.Ordinal){Marker,StateFile,TokenFile,"new-configured-world.lock"};
        if(Directory.Exists(root)&&Directory.EnumerateFileSystemEntries(root).Any())
        {
            if(!File.Exists(marker)||Directory.EnumerateFileSystemEntries(root).Any(p=>!allowed.Contains(Path.GetFileName(p))))throw new InvalidDataException("configured_world_requires_fresh_separate_save");
            foreach(string p in Directory.EnumerateFileSystemEntries(root))if((File.GetAttributes(p)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("configured_world_save_link");
        }
        Directory.CreateDirectory(root);
        lease=new(Path.Combine(root,"new-configured-world.lock"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None,1,FileOptions.DeleteOnClose);
        try
        {
            string identity=JsonSerializer.Serialize(new{version=1,profile=NewConfiguredWorldContract.Profile,catalogSha256=catalog.IdentitySha256})+"\n";
            if(File.Exists(marker))
            {
                if(ReadText(marker,256)!=identity)throw new InvalidDataException("configured_world_save_identity");
                state=JsonSerializer.Deserialize<NewConfiguredWorldSavedCharacter>(ReadText(Path.Combine(root,StateFile),1024*1024),NewConfiguredWorldContract.Json)??throw new InvalidDataException("configured_world_save_empty");
                if(state.Version!=1||state.Profile!=NewConfiguredWorldContract.Profile||state.CatalogSha256!=catalog.IdentitySha256||state.Inventory is null||state.Inventory.Count>4096)throw new InvalidDataException("configured_world_save_schema");
                NewConfiguredWorldContract.Validate(state.Position);_ =catalog.RequirePlayable(state.Position.ClientMapId);
                if(!catalog.Contains(state.Position.ClientMapId,state.Position.X,state.Position.Z))throw new InvalidDataException("configured_world_save_position");
                AccessToken=ReadText(Path.Combine(root,TokenFile),128).Trim();
                if(AccessToken.Length!=64||AccessToken.Any(c=>!char.IsAsciiHexDigit(c)))throw new InvalidDataException("configured_world_token_shape");
            }
            else
            {
                state=new(1,NewConfiguredWorldContract.Profile,catalog.IdentitySha256,"新侠客",catalog.Entry(start),new());
                AccessToken=Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
                WriteAtomic(StateFile,JsonSerializer.SerializeToUtf8Bytes(state,NewConfiguredWorldContract.Json));
                WriteAtomic(TokenFile,System.Text.Encoding.UTF8.GetBytes(AccessToken+"\n"));
                WriteAtomic(Marker,System.Text.Encoding.UTF8.GetBytes(identity));
            }
        }
        catch{lease.Dispose();throw;}
    }
    public bool Authorize(string token)
    {
        if(token is null||token.Length!=AccessToken.Length)return false;
        return CryptographicOperations.FixedTimeEquals(System.Text.Encoding.ASCII.GetBytes(token),System.Text.Encoding.ASCII.GetBytes(AccessToken));
    }
    public void Commit(NewConfiguredWorldPosition position)
    {
        if(IsFaulted)throw new IOException("configured_world_save_fault_requires_reload");
        NewConfiguredWorldContract.Validate(position);
        if(position.MapEpoch<state.Position.MapEpoch||position.Revision<state.Position.Revision||
            position.MapEpoch==state.Position.MapEpoch&&position.ClientMapId!=state.Position.ClientMapId||
            !catalog.Contains(position.ClientMapId,position.X,position.Z))throw new InvalidDataException("configured_world_save_scope_or_navigation");
        var next=state with{Position=position}; // Retain complete inventory; travel never clears player data.
        try{WriteAtomic(StateFile,JsonSerializer.SerializeToUtf8Bytes(next,NewConfiguredWorldContract.Json));state=next;}
        catch{IsFaulted=true;throw;}
    }
    private void WriteAtomic(string name,byte[] bytes)
    {
        string destination=Path.Combine(root,name),temporary=destination+".tmp-"+Guid.NewGuid().ToString("N");
        try{using(var f=new FileStream(temporary,FileMode.CreateNew,FileAccess.Write,FileShare.None)){f.Write(bytes);f.Flush(true);}File.Move(temporary,destination,true);}
        finally{if(File.Exists(temporary))File.Delete(temporary);}
    }
    private static string ReadText(string path,int limit)
    {using var f=File.OpenRead(path);if(f.Length is <1||f.Length>limit)throw new InvalidDataException("configured_world_save_budget");var bytes=new byte[(int)f.Length];f.ReadExactly(bytes);return System.Text.Encoding.UTF8.GetString(bytes);}
    public void Dispose()=>lease.Dispose();
}
