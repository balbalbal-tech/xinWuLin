using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// NEW bounded client intent, never a batch server transaction. Only a saved,
// matching terminal receipt can permit the next existing one-item request.
internal sealed class OrdinaryCraftingQueue
{
    internal const int MaximumCount = 10;
    internal const string Policy = OrdinaryCraftingDefinitions.Policy;
    internal sealed record ConfirmedProduct(uint Character,int Generation,int RecipeId,long InstanceId,long PlayerRevision);
    private readonly List<ConfirmedProduct> _products=[];
    internal object ProductBatch { get; private set; } = new();
    internal IReadOnlyList<ConfirmedProduct> ConfirmedProducts => _products.ToArray();
    internal int RecipeId { get; private set; } = 1;
    internal bool Active { get; private set; }
    internal int Requested { get; private set; }
    internal int Completed { get; private set; }
    internal string Status { get; private set; } = "";
    internal long InitialPlayerRevision { get; private set; }
    internal bool Ready => Active && _request.Length == 0;
    private string _request = "";
    private long _actor, _player;
    private ulong _submitted, _clock;
    private uint _character;
    private int _generation;
    private readonly HashSet<string> _requests = [];
    private readonly HashSet<long> _items = [];

    internal static bool Known(OrdinaryCraftingState? s) => s is {MaximumStamina:100} && OrdinaryCraftingDefinitions.KnownPolicy(s) &&
        s.Stamina is >=0 and <=100 && s.AvailableStamina == s.Stamina && OrdinaryCraftingDefinitions.Known(s.Recipe) && OrdinaryCraftingDefinitions.KnownOffers(s) &&
        s.ReservedStamina == (s.Pending is null ? 0 : OrdinaryCraftingDefinitions.KnownId(s.Pending.RecipeId) ? OrdinaryCraftingDefinitions.Recipe(s.Pending.RecipeId).StaminaCost : -1);
    // NEW intent ceiling from confirmed stamina only, not a reservation or bag-capacity promise.
    internal static int SelectionLimit(OrdinaryCraftingState? s) => Known(s) && s!.CanStart && s.Code.Length == 0 && s.Pending is null
        ? Math.Min(MaximumCount, s.AvailableStamina / s.Recipe.StaminaCost) : 0;
    internal bool Begin(int count, OrdinaryCraftingState s, ulong now)
    {
        if (Active || count < 2 || count > SelectionLimit(s) || !Known(s) || !s.CanStart || s.Code.Length != 0 || s.Pending is not null ||
            s.AvailableStamina < s.Recipe.StaminaCost || s.ActorRevision < 0 || s.PlayerRevision < 0 || s.CharacterId == 0 || s.Generation < 1) return false;
        ProductBatch=new(); _products.Clear(); RecipeId=s.Recipe.Id; Requested=count; Completed=0; InitialPlayerRevision=s.PlayerRevision; _character=s.CharacterId; _generation=s.Generation;
        _request=""; _requests.Clear(); _items.Clear(); _submitted=_clock=now; Active=true; Status="等待逐件提交"; return true;
    }
    internal bool Submitted(string id, OrdinaryCraftingState s, ulong now)
    {
        if (!Ready || !CheckProgress(now) || !Current(s) || !s.CanStart || s.Code.Length != 0 || s.Pending is not null ||
            s.AvailableStamina < s.Recipe.StaminaCost || string.IsNullOrEmpty(id) || id.Length > 128 || !_requests.Add(id) || s.ActorRevision > long.MaxValue-2 || s.PlayerRevision > long.MaxValue-2)
        { Stop("提交条件已变化"); return false; }
        _request=id; _actor=s.ActorRevision; _player=s.PlayerRevision; _submitted=now; Status="等待当前回执"; return true;
    }
    internal void Observe(OrdinaryCraftingState? s, bool accepted, bool saved, ulong now, bool recordProduct=true)
    {
        if (!Active) return;
        if (!CheckProgress(now)) return;
        if (!accepted || !saved || s is null || !Current(s)) { Stop("回执或保存待确认"); return; }
        if (_request.Length == 0) return; // Repeated completion cannot count twice.
        if (s.ActorRevision < _actor || s.PlayerRevision < _player) { Stop("回执版本不一致"); return; }
        if (s.Pending is {} pending)
        {
            if (pending.RecipeId != RecipeId || pending.CraftRequestId != _request || s.ActorRevision <= _actor || s.PlayerRevision <= _player ||
                s.LastReceipt is not {Status:"pending"} receipt || receipt.RecipeId != RecipeId || receipt.CraftRequestId != _request)
                Stop("当前制造归属待确认");
            return;
        }
        var r=s.LastReceipt;
        if (r is not {Status:"completed",Code:"",ItemInstanceId:>0} || r.RecipeId != RecipeId || r.CraftRequestId != _request ||
            s.ActorRevision < _actor+2 || s.PlayerRevision < _player+2 || !_items.Add(r.ItemInstanceId))
        { Stop("当前制造未确认完成"); return; }
        // Only expose the already accepted terminal item; this list never advances the queue.
        if(recordProduct) _products.Add(new(s.CharacterId,s.Generation,RecipeId,r.ItemInstanceId,s.PlayerRevision));
        Completed++; _request=""; _submitted=now;
        if (Completed == Requested) { Active=false; Status="全部已确认入包"; }
        else Status="当前已入包，等待下一件";
    }
    internal void Tick(ulong now)
    {
        if (Active) CheckProgress(now);
    }
    internal void Stop(string reason)
    { if (!Active) return; Active=false; _request=""; Status=reason; }
    internal void Reset()
    { ProductBatch=new(); _products.Clear(); Active=false; RecipeId=1; Requested=Completed=0; _request=""; Status=""; _requests.Clear(); _items.Clear(); }
    private bool Current(OrdinaryCraftingState s) => Known(s) && s.CharacterId == _character && s.Generation == _generation && s.Recipe.Id == RecipeId;
    private bool CheckProgress(ulong now)
    {
        if (now < _clock) { Stop("本地时序变化，后续已停止"); return false; }
        _clock=now;
        // The real frame drains receipts before Tick. Expiry must win here,
        // before Observe can count a late result or Submitted renews intent.
        // This retires only unsent work; the controller still accepts authority
        // and may reconcile its original same-ID request without replacing it.
        if (now-_submitted >= 10000) { Stop("当前结果待确认，后续已停止"); return false; }
        return true;
    }
}
