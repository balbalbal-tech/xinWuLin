using XinWuLin.NewQuest1201.Persistence.Durability;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

/// <summary>Fresh-only envelope. No old save reader, no migration, no reset, one aggregate owns world+inventory+quest+XP.</summary>
public sealed class NewConfiguredQuest1201Save:INewConfiguredWorldPersistence,INewConfiguredQuestPersistence
{
    public const string TokenFile="quest1201.access-token",Marker="quest1201-world.profile.json";
    public FreshQuestStateStore Store{get;}
    IQuestStateStore INewConfiguredQuestPersistence.QuestStore=>Store;
    public PinnedPolicy Policy{get;}
    public string DurabilityContract=>QuestStoreDurability.ContractId;
    private readonly FileStream lease;private readonly string token;private readonly NewConfiguredWorldCatalog catalog;
    public bool IsFaulted=>Store.IsFaulted;
    public NewConfiguredWorldPosition Position=>World(Store.Read().Position);
    public static NewConfiguredWorldPosition World(QuestWorldPosition p)=>new((uint)p.MapId,NewConfiguredWorldContract.RuntimeMapId((uint)p.MapId),p.MapEpoch,p.Revision,p.X,p.Z);
    public static QuestWorldPosition Stored(NewConfiguredWorldPosition p)=>new((int)p.ClientMapId,p.MapEpoch,p.Revision,p.X,0,p.Z);
    public NewConfiguredQuest1201Save(string directory,NewConfiguredWorldCatalog catalog,uint start,string policyFile,string populationSha,string npcSha)
    {
        if(!Path.IsPathFullyQualified(directory)||!Path.IsPathFullyQualified(policyFile))throw new InvalidDataException("quest1201_absolute_path_required");
        string root=Path.GetFullPath(directory);QuestStoreDurability.EnsureSupportedRoot(root);
        for(string? p=root;p is not null;p=Path.GetDirectoryName(p))if(File.Exists(p)||Directory.Exists(p))NoLink(p);
        using(var f=new FileStream(policyFile,FileMode.Open,FileAccess.Read,FileShare.Read)){if(f.Length is <1 or >65536)throw new InvalidDataException("quest1201_policy_budget");byte[] bytes=new byte[(int)f.Length];f.ReadExactly(bytes);if(f.ReadByte()!=-1)throw new InvalidDataException("quest1201_policy_changed");Policy=PinnedPolicy.Load(bytes);}
        this.catalog=catalog;
        string identity=JsonSerializer.Serialize(new{version=1,profile=NewConfiguredQuest1201Protocol.Mode,durabilityContract=QuestStoreDurability.ContractId,policySha256=Policy.Sha256,catalogSha256=catalog.IdentitySha256,populationSha256=populationSha,npcSourceSha256=npcSha})+"\n";
        var allowed=new HashSet<string>{Marker,TokenFile,"quest1201-world.lease","aggregate"};
        bool existing=Directory.Exists(root)&&Directory.EnumerateFileSystemEntries(root).Any();
        if(existing)
        {
            foreach(var p in Directory.EnumerateFileSystemEntries(root)){NoLink(p);if(!allowed.Contains(Path.GetFileName(p)))throw new InvalidDataException("quest1201_foreign_save_no_import");}
            if(!File.Exists(Path.Combine(root,Marker)))throw new InvalidDataException("quest1201_incomplete_or_old_save_no_reset");
        }
        QuestStoreDurability.PrepareNewDirectory(root);
        lease=QuestStoreDurability.OpenFile(Path.Combine(root,"quest1201-world.lease"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
        try
        {
            if(existing)
            {
                if(Read(Path.Combine(root,Marker),2048)!=identity)throw new InvalidDataException("quest1201_world_profile_identity");
                token=Read(Path.Combine(root,TokenFile),128).Trim();if(token.Length!=64||token.Any(c=>!char.IsAsciiHexDigit(c)))throw new InvalidDataException("quest1201_token_shape");
                Store=FreshQuestStateStore.Open(Path.Combine(root,"aggregate"),Policy);
            }
            else
            {
                if(Directory.EnumerateFileSystemEntries(root).Any(p=>Path.GetFileName(p)!="quest1201-world.lease"))throw new InvalidDataException("quest1201_creation_race");
                token=Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
                Store=FreshQuestStateStore.Create(Path.Combine(root,"aggregate"),Policy,Stored(catalog.Entry(start)));
                Write(root,TokenFile,token+"\n");Write(root,Marker,identity);QuestStoreDurability.SyncDirectory(root);QuestStoreDurability.SyncDirectory(Path.GetDirectoryName(root)!);
            }
            var current=Position;_=catalog.RequirePlayable(current.ClientMapId);
            if(!catalog.Contains(current.ClientMapId,current.X,current.Z))throw new InvalidDataException("quest1201_saved_world_navigation");
        }
        catch{Store?.Dispose();lease.Dispose();throw;}
    }
    public bool Authorize(string value)=>value is not null&&value.Length==token.Length&&CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(value),Encoding.ASCII.GetBytes(token));
    public void Commit(NewConfiguredWorldPosition position)
    {
        NewConfiguredWorldContract.Validate(position);_=catalog.RequirePlayable(position.ClientMapId);
        if(!catalog.Contains(position.ClientMapId,position.X,position.Z))throw new InvalidDataException("quest1201_world_navigation");
        var before=Store.Read();var next=Stored(position);if(before.Position==next)return;
        Store.TrustedUpdateWorld(before,next,before.Inventory);
    }
    private static void NoLink(string p){if((File.GetAttributes(p)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("quest1201_symlink_forbidden");}
    private static string Read(string p,int limit){NoLink(p);using var f=File.OpenRead(p);if(f.Length is <1||f.Length>limit)throw new InvalidDataException("quest1201_envelope_budget");byte[] b=new byte[(int)f.Length];f.ReadExactly(b);return Encoding.UTF8.GetString(b);}
    private static void Write(string root,string name,string value)
    {using var f=QuestStoreDurability.OpenFile(Path.Combine(root,name),FileMode.CreateNew,FileAccess.Write,FileShare.None,FileOptions.WriteThrough);f.Write(Encoding.UTF8.GetBytes(value));f.Flush(true);}
    public void Dispose(){Store.Dispose();lease.Dispose();}
}
