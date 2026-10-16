using System.Security.Cryptography;
namespace Jianxia2.BusinessScripts;

// An actual loaded fixed script object, not a caller-supplied path/hash grant.
internal sealed class VerifiedNpcScriptIdentity : IDisposable
{
    internal const uint FixedScriptId=0x4D26EA8F;
    private static readonly byte[] FixedPath=Convert.FromHexString("5c7363726970745cd6d0d4adb6fec7f85cb3c9b6bc5c6e70635ccad5b8fbd1a7cfb02e6c7561");
    private readonly New_FixedLuaModuleLoader loader;
    internal int Module {get;}
    internal int MainReference {get;}
    internal int ExitReference {get;}
    private bool disposed;
    private VerifiedNpcScriptIdentity(New_FixedLuaModuleLoader owner,int module,int reference,int exitReference)
    {loader=owner;Module=module;MainReference=reference;ExitReference=exitReference;}
    internal ReadOnlyMemory<byte> PathBytes {get {ValidateLive();return (byte[])FixedPath.Clone();}}
    internal uint ScriptId {get {ValidateLive();return FixedScriptId;}}
    internal void ValidateLive()
    {ObjectDisposedException.ThrowIf(disposed,this);loader.ValidateNpcScriptIdentity(this);}
    internal static VerifiedNpcScriptIdentity Load(string directory,New_FreshTaskGlobalValues globals)
    {
        byte[] Read(byte[] path)
        {
            (string File,int Length,string Hash) source=path.AsSpan().SequenceEqual(FixedPath)
                ?("lifengshou.lua",7671,"52d8dd77bedddd307f7e4bd7a52fd099d0f252429fcd0917c08c66cdbdada51d")
                :path.AsSpan().SequenceEqual("\\script\\system_switch_config.lua"u8)
                ?("system_switch_config.lua",6989,"e8aba782e0b8e3dff1ef18374d0c37ef51e5c0de6151c321ce139b78ca981eee")
                :throw new NotSupportedException("npc_script_source_path");
            byte[] bytes=File.ReadAllBytes(Path.Combine(directory,source.File));
            if(bytes.Length!=source.Length||!Convert.ToHexString(SHA256.HashData(bytes)).Equals(source.Hash,StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("npc_script_source_identity");
            return bytes;
        }
        var owner=New_FixedLuaModuleLoader.CreateFixedByteCatalog(Read,globals);
        try{return owner.PrepareNpcScriptIdentity(FixedPath,(module,reference,exitReference)=>new(owner,module,reference,exitReference));}
        catch{owner.Dispose();throw;}
    }
    internal int NativeModuleId {get {ValidateLive();return Module;}}
    internal IntPtr NativeLoaderHandle {get {ValidateLive();return loader.NpcScriptNativeHandle(this);}}
    internal NpcScriptMainResult ExecuteMainBorrowed(int playerIndex,int worldIndex,IntPtr token,IntPtr remaining,IntPtr validator,Action validateLive)
    {ValidateLive();return loader.ExecuteNpcScriptMain(this,playerIndex,worldIndex,token,remaining,validator,validateLive);}
    internal NpcScriptMainResult ExecuteMainWithReadersBorrowed(int playerIndex,int worldIndex,IntPtr token,IntPtr remaining,IntPtr validator,
        Action validateLive,Func<NpcTalkWorldPosition> readWorldPosition,Func<ReadOnlyMemory<byte>?> readTargetName,Func<int,int> readSubSystemOpen)
    {ValidateLive();return loader.ExecuteNpcScriptMainWithReaders(this,playerIndex,worldIndex,token,remaining,validator,validateLive,readWorldPosition,readTargetName,readSubSystemOpen);}
    internal NpcScriptMainResult ExecuteMainWithLifeSkillBorrowed(int playerIndex,int worldIndex,IntPtr token,IntPtr remaining,IntPtr validator,
        Action validateLive,Func<NpcTalkWorldPosition> readWorldPosition,Func<ReadOnlyMemory<byte>?> readTargetName,Func<int,int> readSubSystemOpen,Func<int,int,int> readLifeSkillLevel)
    {ValidateLive();return loader.ExecuteNpcScriptMainWithLifeSkill(this,playerIndex,worldIndex,token,remaining,validator,validateLive,readWorldPosition,readTargetName,readSubSystemOpen,readLifeSkillLevel);}
    internal NpcScriptMainResult ExecuteMainWithSayBorrowed(int playerIndex,int worldIndex,IntPtr token,IntPtr remaining,IntPtr validator,
        Action validateLive,Func<NpcTalkWorldPosition> readWorldPosition,Func<ReadOnlyMemory<byte>?> readTargetName,Func<int,int> readSubSystemOpen,Func<int,int,int> readLifeSkillLevel,
        Action<ReadOnlyMemory<byte>,IReadOnlyList<ReadOnlyMemory<byte>>> issueSay)
    {ValidateLive();return loader.ExecuteNpcScriptMainWithSay(this,playerIndex,worldIndex,token,remaining,validator,validateLive,readWorldPosition,readTargetName,readSubSystemOpen,readLifeSkillLevel,issueSay);}
    internal NpcScriptExitResult ExecuteExitDialogBorrowed(int playerIndex,int playerId,int worldIndex,IntPtr token,IntPtr remaining,IntPtr validator,Action validateLive)
    {ValidateLive();return loader.ExecuteNpcScriptExit(this,playerIndex,playerId,worldIndex,token,remaining,validator,validateLive);}
    public void Dispose(){if(disposed)return;loader.Dispose();disposed=true;}
}

internal sealed record NpcScriptMainResult(bool Succeeded,bool MainEntered,bool UnsupportedWorldPosition)
{internal string? OrdinaryError {get;init;}}
