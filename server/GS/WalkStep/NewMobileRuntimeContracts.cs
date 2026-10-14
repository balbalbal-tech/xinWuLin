using System.Security.Cryptography;
using System.Text;
using Jianxia2.Server.GS.Actors;
namespace Jianxia2.Server.GS.WalkStep;

public static class NewMobileRuntimeProfile
{
    public const string Id="new-mobile-simple-runtime-v1";
    public const int Version=1,GlobalR=18,TemplateId=1;
    public const string TemplateName="new-mobile-simple-idle-template-v1";
    public const string WorldPolicy="new-mobile-owned-idle-region-v1";
    public const string Definition="new-mobile-simple-runtime-v1;version=1;hp=caller-bounded;mp=100/100;third=100/100;A99=1;R=18;template=1:new-mobile-simple-idle-template-v1;effects=empty;skills=empty;companion=none;kind=1;active=1;flags138=512;idle=5bc85e;map=100;region=0;origin=512x1024-floor;cell=32;Q16-to-source=exact-div64;triggers=NEW-none;terrain=unknown;movement=disabled";
    public static string Hash { get; }=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Definition))).ToLowerInvariant();
}
public sealed record NewMobileAdmissionInput(string AccountId,string CharacterId,long CharacterGeneration,
    string PeerId,long SelectionEpoch,int Hp,int MaxHp,long XQ16,long YQ16,sbyte Direction=0);

/// <summary>Opaque exact registry-issued lifetime. No public constructor, authority, queue,
/// or writable root. Input is immutable caller business identity, not authenticated by GS.</summary>
public sealed class NewMobileRuntimeHandle
{
    internal NewMobileRuntimeHandle(object registry,NewMobileAdmissionInput input,int slot,long generation,uint sourceId)
    {Registry=registry;Input=input;Slot=slot;SlotGeneration=generation;SourceId=sourceId;Identity=$"{NewMobileRuntimeProfile.Id}/{sourceId}/{slot}/{generation}";}
    internal object Registry { get; }
    internal int Slot { get; }
    public NewMobileAdmissionInput Input { get; }
    public long SlotGeneration { get; }
    public uint SourceId { get; }
    public string Identity { get; }
}
/// <summary>Read-only diagnostic facts read from the real owned objects. Lifetime values
/// are opaque reference identity only, not native pointers or independent mutable state.</summary>
public sealed record NewMobileRuntimeInspection(object RootLifetime,object FifoLifetime,object PlayerLifetime,
    object RegionLifetime,int RootSlot,int PlayerSlot,long SlotGeneration,bool Published,
    bool RootPoolResolvesSame,bool PlayerPoolResolvesSame,bool AttributeOwnerIsSelf,bool SameAttributeConstruction,bool SameFifoConstruction,
    int ChildIndex,int Template14D0,int Hp,int MaxHp,int Mp,int MaxMp,int Third,int MaxThird,
    int OccupancyCount,int PlayerActive,uint PlayerFlags8720C,uint PlayerFlags8721C,
    int SourceCounter18D4,ulong ManagedTopologyToken,string WorldPolicy,string ProfileHash);

/// <summary>NEW read-only facts from the actual metric Entry.Player backing.
/// Opaque addresses are registered labels; they are not native pointers. Known
/// bytes are finite admission facts, not full Player construction/reset/load.</summary>
public sealed record NewMobilePlayerBackingInspection(object PlayerLifetime,ulong PlayerAddress,
    object NpcLifetime,ulong NpcAddress,int PlayerPoolIndex,int NpcPoolIndex,long SlotGeneration,
    int RepresentedExtent,int KnownByteCount,bool ConnectionRegistered);
