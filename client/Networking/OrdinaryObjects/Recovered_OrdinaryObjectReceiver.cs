using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Networking.OrdinaryObjects;

public enum OrdinaryObjectKind { Creature, Player }

/// Mandatory synchronous runtime operations. ReadFromCreatePacket must mutate the
/// existing locatable, not replace its controller; factory includes LoadFormPacket,
/// both GUID assignments and scene parenting. No renderer or body reader is faked.
public interface IExternal_OrdinaryObjectRuntime<T> where T : class
{
    T? FindController(ObjGuid guid);
    void ReadFromCreatePacket(T existing, PacketReader body);
    T CreateAndLoad(ObjGuid guid, OrdinaryObjectKind kind, PacketReader body);
    void Register(T controller);
    void Configure(T controller);
    void PostInit(T controller);
    void Unregister(T controller);
    bool HasLiveGameObject(T controller);
    void UnloadAssetBundle(T controller);
    void DestroyImmediate(T controller);
}

/// AppGame SpawnGameObject/DeleteGameObject ordinary Creature/remote Player seam.
/// NEW bounded entry: explicit fixed Hero identity, only TID10/11 and strict83.
/// No map admission, capacity override, AOI producer, timer or Hero recreation.
public sealed class Recovered_OrdinaryObjectReceiver<T> where T : class
{
    private readonly IExternal_OrdinaryObjectRuntime<T> runtime;
    private readonly ObjGuid hero;
    public Recovered_OrdinaryObjectReceiver(IExternal_OrdinaryObjectRuntime<T> runtime, ObjGuid hero)
    { this.runtime = runtime ?? throw new ArgumentNullException(nameof(runtime)); this.hero = hero; }

    public T Receive82(Packet packet)
    {
        ArgumentNullException.ThrowIfNull(packet);
        if (packet.Opcode != 82) throw new ProtocolException("Expected ordinary create82.");
        var reader = new PacketReader(packet.Payload);
        var guid = reader.Guid();
        var kind = ValidateOrdinary(guid);
        var existing = runtime.FindController(guid);
        if (existing is not null)
        {
            runtime.ReadFromCreatePacket(existing, reader);
            return existing; // Source returns without Configure/PostInit/Register.
        }
        var created = runtime.CreateAndLoad(guid, kind, reader);
        runtime.Register(created);
        runtime.Configure(created);
        runtime.PostInit(created);
        return created;
    }

    public void Receive83(Packet packet)
    {
        // Existing strict codec is a declared NEW framing boundary. It validates
        // before any lifecycle effects; native handler itself has no EnsureEnd.
        var guid = MobileWorldCodec.DecodeRemoveObject(packet);
        ValidateOrdinary(guid);
        var existing = runtime.FindController(guid);
        if (existing is null) return;
        runtime.Unregister(existing);
        if (!runtime.HasLiveGameObject(existing)) return;
        runtime.UnloadAssetBundle(existing);
        runtime.DestroyImmediate(existing);
    }

    private OrdinaryObjectKind ValidateOrdinary(ObjGuid guid)
    {
        if (guid == hero) throw new NotSupportedException("Hero lifecycle is outside this ordinary receiver.");
        return guid.TypeId switch { 10 => OrdinaryObjectKind.Creature, 11 => OrdinaryObjectKind.Player,
            _ => throw new NotSupportedException("Only ordinary Creature/Player are admitted.") };
    }
}
