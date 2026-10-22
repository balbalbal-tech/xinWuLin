// Explicit boundary doubles: no engine, socket, asset load, rendering or source
// roster validation is claimed. The attachment controller and view lifecycle
// methods are linked unchanged from actual production files.
namespace Godot
{
    public class GodotObject { public bool Valid = true; public static bool IsInstanceValid(GodotObject node) => node.Valid; }
    public class Node : GodotObject
    {
        public string Name = ""; private Node? parent; public readonly List<Node> Children = [];
        public void AddChild(Node child) { Children.Add(child); child.parent = this; }
        public void RemoveChild(Node child) { Children.Remove(child); child.parent = null; }
        public Node? GetParent() => parent;
        public void QueueFree() => Valid = false;
    }
    public static class ProjectSettings { public static string GlobalizePath(string _) => "/test-boundary/no-assets"; }
}
namespace Jianxia2.Client.Networking.OrdinaryObjects
{
    public sealed class Registry { public bool Active = true; public int Count = 0; }
    public sealed class New_OrdinaryRenderScope(ulong hero, uint instance, int capacity = 0)
    {
        public ulong Hero = hero; public uint Instance = instance; public Registry Registry { get; } = new();
        public int Capacity = capacity;
    }
}
namespace Jianxia2.Client.Networking.MobileBootstrap
{
    using Jianxia2.Client.Networking.OrdinaryObjects;
    using Jianxia2.Shared;
    public enum MobileBootstrapPhase { Disconnected, Loading, AwaitingEnter, InMap, AwaitingLoad, Leaving, Failed }
    public sealed record MobileMapPresentation(ulong HeroGuid, uint InstanceGuid)
    { public MobileMapDefinition Definition => MobileMapDefinition.Resolve(InstanceGuid, true); }
    public sealed class Snapshot { public MobileMapPresentation? Map; }
    public sealed class TestConnection
    {
        public bool Connected = true; public int Ready45;
        public Task SendPacketAsync(TestPacket packet, CancellationToken stop) { stop.ThrowIfCancellationRequested(); if(packet.Opcode != 45 || packet.Payload.Length != 0)throw new Exception("wrong_ready_packet"); Ready45++;return Task.CompletedTask; }
    }
    public sealed record TestPacket(ushort Opcode, byte[] Payload);
    public static class MobileWorldCodec { public static TestPacket EncodeLoadMapFinish() => new(45, []); }
    public sealed class Deadline { public void Begin(long _) { } }
    public sealed partial class MobileBootstrapClient
    {
        public Guid InstanceId = Guid.NewGuid(); public long ConnectionGeneration = 1, AuthenticationGeneration = 1, ScopeEpoch = 1;
        public bool HasOrdinaryNpcPresentation = true, EnableSourceWorld = true;
        public MobileBootstrapPhase Phase = MobileBootstrapPhase.Loading;
        public TestConnection Connection = new(); public Snapshot Presentation = new();
        public New_OrdinaryRenderScope? OrdinaryScope, RemotePlayerScope;
        public object? LoadingMap = new(); private readonly Deadline _phaseDeadline = new();
        private readonly CancellationTokenSource _movementScope = new(); private readonly Func<long> _milliseconds = () => 0;
    }
}
namespace Jianxia2.Client.Business
{
    using Godot;
    using Jianxia2.Client.Networking.OrdinaryObjects;
    using Jianxia2.Client.Networking.MobileBootstrap;
    internal sealed record MobileBootstrapViewBinding(Guid FacadeId, long ConnectionGeneration, long ScopeEpoch, ulong HeroGuid, uint InstanceGuid, long ViewEpoch);
    internal sealed class MapDouble { public int RenderActorPosition(int position) => position; }
    internal sealed class OrdinaryObjectActorAdapter : Node
    {
        internal New_OrdinaryRenderScope Scope = null!; internal Func<bool> OwnerCurrent = null!;
        internal int ActorCount = 0; internal string? Failure = null; internal bool Retired;
        internal void Initialize(New_OrdinaryRenderScope scope, Func<bool> current, Func<int,int> _, string project) { Scope=scope;OwnerCurrent=current; }
        internal void Reconcile() { if(!OwnerCurrent() || Retired)throw new InvalidOperationException("stale_adapter"); }
        internal void Retire() { Retired=true; }
    }
    internal partial class AdventureView
    {
        internal bool GeometryReady = true; private MobileBootstrapViewBinding? _mobileBinding;
        private Node? _held = new(); private MapDouble? _map = new();
        internal MobileBootstrapViewBinding? MobileBinding => _mobileBinding;
        internal bool MobileReadyFor(MobileBootstrapViewBinding binding) => GeometryReady && MobileCurrent(binding);
        private bool MobileCurrent(MobileBootstrapViewBinding binding) => binding == _mobileBinding;
        private static int MobilePosition(int position) => position;
        private void ClearRemoteCombatPreview() { }
        internal void Setup(MobileBootstrapViewBinding binding) { _mobileBinding=binding;GeometryReady=true; }
        internal void ClearForTest() { DetachOrdinaryObjects(); GeometryReady=false; _mobileBinding=null; }
        internal OrdinaryObjectActorAdapter? Ordinary => ordinaryObjects;
        internal OrdinaryObjectActorAdapter? Remote => remotePlayers;
        internal int AttachedCount => _held!.Children.Count;
    }
    public partial class BusinessMain
    {
        private bool _mobileExiting, _leaving, _logoutPending;
        private MobileBootstrapClient? _mobile;
        private readonly AdventureView _adventure = new();
        internal AdventureView View => _adventure;
        internal MobileBootstrapClient Owner => _mobile!;
        internal void Setup(MobileBootstrapClient owner, MobileBootstrapViewBinding binding) { _mobile=owner;_adventure.Setup(binding); }
        internal void Geometry(MobileBootstrapViewBinding binding) => MobileGeometryLoaded(binding);
        internal void LegacyGeometry(MobileBootstrapViewBinding binding) => LegacyMobileGeometryLoaded(binding);
        internal bool TickAttachment(MobileBootstrapViewBinding binding) => TryAttachMobileMapScopes(binding);
        internal void SetIntent(string value) { _mobileExiting=value=="exit";_leaving=value=="leave";_logoutPending=value=="logout"; }
        internal void ReplaceOwner(MobileBootstrapClient? owner) => _mobile=owner;
        internal void ClearForTest() { _adventure.ClearForTest();_mobile=null; }
        internal static string Diagnostic(Exception error) => MobileScopeFailureReason(error);
    }
}
