using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Server;
internal sealed class AccountRecord
{
    public string Username {get;set;}=""; public string Salt {get;set;}=""; public string PasswordHash {get;set;}="";
    public int PasswordIterations {get;set;}=210000; public List<uint> CharacterIds {get;set;}=[];
}
internal sealed class CharacterRecord
{
    public uint Id {get;set;} public string Name {get;set;}=""; public string Account {get;set;}=""; public uint AppearanceId {get;set;}=1011;
    public string Archetype {get;set;}="sword"; public string Gender {get;set;}="male"; public Vec3 Position {get;set;}
    public int Hp {get;set;}=100; public int Mp {get;set;}=50; public int Level {get;set;}=1; public int Experience {get;set;} public int Gold {get;set;}
    public List<InventoryItem> Inventory {get;set;}=[]; public bool QuestAccepted {get;set;} public int QuestProgress {get;set;} public bool QuestClaimed {get;set;}
    public Dictionary<string,long> Cooldowns {get;set;}=[];
    public bool Mounted {get;set;}
    public uint MapId {get;set;}=10001;public string ZoneId {get;set;}="";
    public Dictionary<string,QuestProgressRecord> Quests {get;set;}=[];
    public Dictionary<string,int> SkillRanks {get;set;}=[];
    public Dictionary<string,EconomyReceipt> EconomyReceipts {get;set;}=[];
    public long NativeActionUntil {get;set;} public string NativeLastAction {get;set;}=""; public long NativeLastActionSequence {get;set;}
    public bool NativeCombatInitialized {get;set;} public uint NativeGeneration {get;set;}=1;
    public uint NativeRoleId {get;set;} public long NativeExperience {get;set;}
    public bool Archived {get;set;}
}
internal sealed class QuestProgressRecord {public bool Accepted {get;set;} public int Progress {get;set;} public bool Claimed {get;set;}}
internal sealed class EconomyReceipt {public ushort Opcode {get;set;} public string PayloadHash {get;set;}="";public ActionResult Result {get;set;}=new();}
internal sealed class SaveState
{
    public string RuntimeMode {get;set;}="demo-fixture";
    public int Version {get;set;}=1;public uint NextCharacterId {get;set;}=10001;public uint NextItemId {get;set;}=1;public uint NextLootId {get;set;}=2000001;
    public Dictionary<string,AccountRecord> Accounts {get;set;}=[];public Dictionary<uint,CharacterRecord> Characters {get;set;}=[];
    public Dictionary<string,JsonElement> SocialState {get;set;}=[];
    public Dictionary<string,DungeonRecord> Dungeons {get;set;}=[];
    public Dictionary<uint,NativeMonsterRecord> NativeMonsters {get;set;}=[];
}
internal sealed class DungeonReturnRecord {public uint MapId {get;set;} public Vec3 Position {get;set;}}
internal sealed class DungeonEnemyRecord
{
    public uint Id {get;set;} public Vec3 Spawn {get;set;} public Vec3 Position {get;set;} public int Hp {get;set;} public int MaxHp {get;set;} public int Attack {get;set;} public int Experience {get;set;} public int Gold {get;set;} public int Level {get;set;} public bool Boss {get;set;} public string Name {get;set;}="";public string ModelPath {get;set;}="";
}
internal sealed class DungeonRecord
{
    public string Id {get;set;}="";public string DungeonId {get;set;}="bandit_trial";public uint MapId {get;set;} public int Level {get;set;}=1;public int Wave {get;set;}=1;public int TotalWaves {get;set;}=3;public bool Completed {get;set;}
    public List<uint> Members {get;set;}=[];public HashSet<uint> Left {get;set;}=[];public HashSet<uint> Claimed {get;set;}=[];public Dictionary<uint,DungeonReturnRecord> Returns {get;set;}=[];
    public int RewardGold {get;set;} public int RewardExperience {get;set;} public List<ItemStack> RewardItems {get;set;}=[];
    public List<DungeonEnemyRecord> Enemies {get;set;}=[];public List<LootState> Loot {get;set;}=[];
    public List<int> WaveCounts {get;set;}=[2,3,1];public float EnemyHpMultiplier {get;set;}=1;public float BossHpMultiplier {get;set;}=4;
}
internal sealed class StateStore
{
    private readonly string _file;public SaveState State {get;}
    public StateStore(string directory,string runtimeMode="demo-fixture")
    {
        Directory.CreateDirectory(directory);_file=Path.Combine(directory,"state.json");
        if(File.Exists(_file))
        {
            if(new FileInfo(_file).Length>32*1024*1024)throw new InvalidDataException("save_too_large");
            State=JsonSerializer.Deserialize<SaveState>(File.ReadAllBytes(_file),WireJson.Options)??throw new InvalidDataException("empty_save");
            if(State.Version!=1)throw new InvalidDataException("unsupported_save_version");
        }
        else State=new(){RuntimeMode=runtimeMode};
        if(State.RuntimeMode!=runtimeMode)throw new InvalidDataException("save_runtime_mode_mismatch");
    }
    public void Save()
    {
        string tmp=_file+".tmp";byte[] data=JsonSerializer.SerializeToUtf8Bytes(State,WireJson.Options);
        using(var f=new FileStream(tmp,FileMode.Create,FileAccess.Write,FileShare.None)){f.Write(data);f.Flush(true);}
        // Set permissions before the atomic replacement, so permission errors cannot occur after commit.
        if(!OperatingSystem.IsWindows())File.SetUnixFileMode(tmp,UnixFileMode.UserRead|UnixFileMode.UserWrite);
        File.Move(tmp,_file,true);
    }
    public static AccountRecord CreateAccount(string username,string password)
    {
        byte[] salt=RandomNumberGenerator.GetBytes(16);const int iterations=210000;
        return new(){Username=username,Salt=Convert.ToBase64String(salt),PasswordHash=Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(password,salt,iterations,HashAlgorithmName.SHA256,32)),PasswordIterations=iterations};
    }
    public static bool Verify(AccountRecord account,string password)
    {
        byte[] expected=Convert.FromBase64String(account.PasswordHash);
        byte[] actual=Rfc2898DeriveBytes.Pbkdf2(password,Convert.FromBase64String(account.Salt),account.PasswordIterations,HashAlgorithmName.SHA256,32);
        return CryptographicOperations.FixedTimeEquals(expected,actual);
    }
}

internal sealed record NativeMonsterRecord
{
    public int Hp {get;set;} public uint Generation {get;set;}=1; public long DeadAt {get;set;} public long RespawnAt {get;set;} public long DisappearAt {get;set;}
    public string LastAction {get;set;}=""; public long ActionSequence {get;set;} public long ActionUntil {get;set;}
}
