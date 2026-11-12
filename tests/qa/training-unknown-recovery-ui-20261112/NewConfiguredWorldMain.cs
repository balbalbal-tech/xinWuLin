using Godot;
using System.Text.Json;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Explicit local composition, NOT the full Main or an authenticated transport.
// UiMethods contains exact production Open/Refresh/Close/RetireSession. Other members
// here are controlled fixture suppliers and must not be described as real world,
// network admission, persistence or Actor appearance.
public partial class NewConfiguredWorldMain : Node
{
    private sealed class Clock : TimeProvider
    {
        private long now;
        public override long TimestampFrequency => 1000;
        public override long GetTimestamp() => now;
        public void Advance(long milliseconds)
        { if (milliseconds < 0) throw new InvalidDataException("negative_fixture_time"); now = checked(now + milliseconds); }
    }
    private readonly Clock clock = new();
    private readonly NewTrainingEquipmentClientState trainingEquipment;
    public NewConfiguredWorldMain() { trainingEquipment = new(clock); }
    private readonly NewTrainingEquipmentAppearanceState trainingAppearance = new();
    private int appearanceRetirements;
    private void RetireTrainingEquipmentAppearance(string reason)
    { if (reason != "session_retired") throw new InvalidDataException("unexpected_retirement"); appearanceRetirements++; }
    private NewTrainingEquipmentView? trainingEquipmentView;
    private bool trainingEquipmentNegotiated = true, trainingEquipmentAuthenticated;
    private long? trainingEquipmentNpcGeneration;
    private bool trainingEquipmentUnknownNotified;
    private readonly Label status = new();
    private readonly CanvasLayer inventoryCanvas = new();
    private NewTrainingEquipmentClientContext? suppliedContext;
    private NewTrainingEquipmentClientContext? TrainingEquipmentContext => suppliedContext;
    private bool SourceHudVisible => suppliedContext is not null;
    private object? commandRevision = null, queuedMove = null, pendingPortal = null;
    private sealed record FixtureEntity(uint EntityId);
    private sealed record FixtureRoster(bool Alive, long Generation, FixtureEntity Entity);
    private readonly List<FixtureRoster> roster = [];
    private sealed class MenuSink { public int Closes; public void Close() => Closes++; }
    private readonly MenuSink worldMap = new();
    private int attackCancels, approachCancels, selectionsCleared, npcCloses;
    private void CancelClickAttack() => attackCancels++;
    private void CancelNpcApproach() => approachCancels++;
    private void ClearBasicAttackSelection() => selectionsCleared++;
    private void CloseNpc() => npcCloses++;
    private bool TrainingClaimContact() => false;
    private int appearanceRefreshes;
    private void RefreshTrainingEquipmentAppearance(NewTrainingEquipmentClientContext? c)
    {
        if (c != suppliedContext) throw new InvalidDataException("fixture_appearance_context");
        appearanceRefreshes++; // Does not build an Actor or claim cosmetic correctness.
    }
    private bool CanReturnTrainingEquipmentToInventory(NewTrainingEquipmentClientContext? c) => false;
    private void ReturnTrainingEquipmentToInventory() => throw new InvalidOperationException("return_outside_fixture_scope");
    private readonly List<NewTrainingEquipmentRequest> requests = [];
    public IReadOnlyList<NewTrainingEquipmentRequest> TestRequests => requests;
    public NewTrainingEquipmentClientState TestState => trainingEquipment;
    public NewTrainingEquipmentView TestView => trainingEquipmentView ?? throw new InvalidOperationException("view_not_created");
    public NewTrainingEquipmentClientContext TestContext => suppliedContext ?? throw new InvalidOperationException("context_absent");
    public string TestCase { get; private set; } = "";
    public int TestAppearanceRefreshes => appearanceRefreshes;
    public int TestAppearanceRetirements => appearanceRetirements;
    public bool TestAllOpenSinks(int count) => attackCancels == count && approachCancels == count &&
        selectionsCleared == count && npcCloses == count && worldMap.Closes == count &&
        commandRevision is null && queuedMove is null && pendingPortal is null;
    public void TestSetup(string name)
    {
        if (!IsInsideTree() || suppliedContext is not null) throw new InvalidOperationException("fixture_setup_once_in_tree");
        TestCase = name;
        AddChild(status); status.Hide(); AddChild(inventoryCanvas);
        suppliedContext = new(new object(), 1, 1, new("synthetic-unknown-owner", 11, 25, 21, 31, 1));
        RefreshTrainingEquipment(); // Actual authentication path, view not yet present.
    }
    public void TestExplicitOpen() => OpenTrainingEquipment();
    public void TestPump() => RefreshTrainingEquipment();
    public void TestAdvance(long milliseconds) { clock.Advance(milliseconds); RefreshTrainingEquipment(); }
    public void TestRetireAndSupplyNewSession()
    {
        // This is a controlled owner/authentication supplier, not a socket reconnect
        // or an actual player character-selection UI. Real retirement/auth state runs.
        RetireTrainingEquipmentSession();
        suppliedContext = new(new object(), 2, 2, new("synthetic-replacement-owner", 12, 25, 22, 41, 1));
        trainingEquipmentNegotiated = true;
        RefreshTrainingEquipment();
    }
    private void SendTrainingEquipment(NewTrainingEquipmentRequest request)
    {
        // Recorder only; actual codec roundtrip, never a socket or successful server write.
        var decoded = NewTrainingEquipmentProtocol.DecodeRequest(NewTrainingEquipmentProtocol.EncodeRequest(request));
        if (decoded != request) throw new InvalidDataException("request_codec_identity");
        requests.Add(decoded);
        GD.Print("TRAINING_SEND " + JsonSerializer.Serialize(new {
            testCase = TestCase, request.RequestId, operation = request.Operation.ToString(),
            action = request.Action.ToString(), request.Owner.Map, request.Owner.Epoch,
            request.Owner.WorldRevision, request.ExpectedStoreRevision,
            emptyTicket = request.Ticket == Guid.Empty
        }));
    }
    public (bool Visible, bool AcceptedCommit) TestSupplyReply(NewTrainingEquipmentReply reply)
    {
        // Ingress/authentication are controlled suppliers. The real reducer and codec
        // validate this reply; this is NOT the real Main receive dispatcher or Store.
        var decoded = NewTrainingEquipmentProtocol.DecodeReply(NewTrainingEquipmentProtocol.EncodeReply(reply));
        bool visible = trainingEquipment.Receive(decoded, suppliedContext, out bool accepted);
        RefreshTrainingEquipment();
        return (visible, accepted);
    }
}
