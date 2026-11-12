using Godot;
using System.Collections.Immutable;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;

// Fresh expanded source candidate. Complete actual View and reducers; no Main/auth/Store.
// Every reply is explicitly synthetic, passed through actual codec/state admission.
public partial class TrainingReadoutAgreementProbe : Node
{
    private int cases, assertions, pointerBytes;
    private string activeCase = "";
    private static string H(char c) => new(c, 64);
    private static void Need(bool value, string why)
    { if (!value) throw new InvalidDataException(why); }
    private void A(bool value, string name)
    { Need(value, name); assertions++; GD.Print("ASSERT " + activeCase + " " + name + " PASS"); }
    private static IEnumerable<Node> Nodes(Node node)
    { yield return node; foreach (Node child in node.GetChildren()) foreach (var n in Nodes(child)) yield return n; }
    private async Task Frames()
    { for (int i = 0; i < 4; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    private bool Eligible(Button button, Vector2 at, bool disabled)
    {
        if (!GodotObject.IsInstanceValid(button) || button.IsQueuedForDeletion() ||
            !button.IsVisibleInTree() || button.Disabled != disabled ||
            button.MouseFilter == Control.MouseFilterEnum.Ignore || !GetViewport().GetVisibleRect().HasPoint(at)) return false;
        var t = button.GetGlobalTransformWithCanvas();
        if (!float.IsFinite(t.Determinant()) || Mathf.Abs(t.Determinant()) < .000001f) return false;
        var local = t.AffineInverse() * at;
        if (!new Rect2(Vector2.Zero, button.Size).HasPoint(local) ||
            button is SourceDepthButton depth && !depth._HasPoint(local)) return false;
        for (Node? n = button.GetParent(); n is not null; n = n.GetParent())
            if (n is Control c && c.ClipContents)
            {
                var transform = c.GetGlobalTransformWithCanvas();
                if (!float.IsFinite(transform.Determinant()) || Mathf.Abs(transform.Determinant()) < .000001f ||
                    !new Rect2(Vector2.Zero, c.Size).HasPoint(transform.AffineInverse() * at)) return false;
            }
        return true;
    }
    private async Task Click(Button button, bool disabled = false, Action? beforePress = null, Action? afterRelease = null)
    {
        var bounds = button.GetGlobalTransformWithCanvas() * new Rect2(Vector2.Zero, button.Size);
        var viewport = GetViewport().GetVisibleRect();
        Need(bounds.Size.X > 0 && bounds.Size.Y > 0 && viewport.Grow(.5f).Encloses(bounds), "full_button_inside_viewport");
        var at = bounds.GetCenter(); Need(Eligible(button, at, disabled), "eligible_before_motion");
        GetViewport().PushInput(new InputEventMouseMotion { Position = at, GlobalPosition = at }, true);
        await Frames();
        Need(ReferenceEquals(GetViewport().GuiGetHoveredControl(), button) && Eligible(button, at, disabled), "actual_exact_hover");
        string record = JsonSerializer.Serialize(new { kind = "readout_pointer", testCase = activeCase,
            target = button.Name.ToString(), disabled, source = button is SourceDepthButton s ? s.SourceView?.SourcePath : null,
            bounds = new[] { bounds.Position.X, bounds.Position.Y, bounds.Size.X, bounds.Size.Y },
            viewport = new[] { viewport.Size.X, viewport.Size.Y }, point = new[] { at.X, at.Y },
            hovered = GetViewport().GuiGetHoveredControl()?.GetPath().ToString() });
        pointerBytes += System.Text.Encoding.UTF8.GetByteCount(record) + 1;
        Need(pointerBytes <= 32768, "pointer_log_32KiB"); GD.Print(record);
        beforePress?.Invoke();
        Need(ReferenceEquals(GetViewport().GuiGetHoveredControl(), button) && Eligible(button, at, disabled), "actual_gate_before_press");
        GetViewport().PushInput(new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = MouseButton.Left, Pressed = true }, true);
        // No frame/Render between supplier withdrawal and complete real click.
        Need(ReferenceEquals(GetViewport().GuiGetHoveredControl(), button) && Eligible(button, at, disabled), "actual_gate_before_release");
        GetViewport().PushInput(new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = MouseButton.Left, Pressed = false }, true);
        afterRelease?.Invoke(); await Frames();
    }
    private sealed class Clock : TimeProvider
    { public override long TimestampFrequency => 1000; public override long GetTimestamp() => 0; }
    private sealed class Fixture
    {
        public readonly NewConfiguredInventoryReadClientState Bag = new(new Clock());
        public readonly NewConfiguredSourceInventoryView View = new();
        public readonly NewInventoryClientOwner Owner;
        public NewInventoryClientOwner CurrentOwner;
        public readonly NewTrainingEquipmentClientContext Context;
        public readonly NewDefault1267Agreement? Expected;
        public NewDefault1267Agreement? Admission;
        public NewTrainingEquipmentClientState Training = new(new Clock());
        public NewTrainingEquipmentClientContext ProjectionContext;
        public NewInventoryReadRequest? Pending;
        public int Opens, ExplicitRefreshes, BagRequests, AgreementReads, ActionAgreementReads;
        public bool Unknown, CapturingAction;
        public long Revision = 7;
        public string Root = H('a');
        public static readonly ImmutableArray<NewInventoryReadRow> Rows = [new(NewTrainingEquipmentProtocol.RawKey, 1)];
        public Fixture(bool schema22)
        {
            Expected = schema22 ? new(1, NewDefault1267Protocol.Mode, 22, NewDefault1267Protocol.Profile, H('d'), H('e')) : null;
            Admission = Expected;
            Owner = new(new object(), 1, 1, new("readout-agreement-fixture", 11, 25, 21, 31));
            Context = new(Owner.Transport, 1, 1, new(Owner.Source.CharacterId, 11, 25, 21, 31, 1)) { Default1267 = Expected };
            ProjectionContext = Context; CurrentOwner = Owner;
        }
        public SourcePrefabView Tip => Nodes(View).OfType<SourcePrefabView>().Single(v =>
            GodotObject.IsInstanceValid(v) && !v.IsQueuedForDeletion() && v.IsVisibleInTree() &&
            v.SourcePath == "Assets/Resources/ItemTips.prefab");
        public Button Row => Nodes(View).OfType<Button>().Single(b => b.Name == "ReadonlyItemDetails0" &&
            GodotObject.IsInstanceValid(b) && !b.IsQueuedForDeletion());
        public Button Action => Tip.At<Button>("$pitchPoint/$btnGrid?/template") ?? throw new InvalidDataException("actual_source_action_missing");
        public string Description
        {
            get
            {
                // Production moves the original Label into scroll content. Resolve only
                // the current source role subtree, never expected text or Text/@Label names.
                var tip = Tip;
                var roles = tip.Objects("$itemDes").Where(n => GodotObject.IsInstanceValid(n) &&
                    !n.IsQueuedForDeletion() && n.IsVisibleInTree() && tip.IsAncestorOf(n)).ToArray();
                Need(roles.Length == 1 && roles[0].HasMeta("unity_name") &&
                    roles[0].GetMeta("unity_name").AsString() == "$itemDes", "unique_current_description_source_role");
                var labels = Nodes(roles[0]).OfType<Label>().Where(n => GodotObject.IsInstanceValid(n) &&
                    !n.IsQueuedForDeletion() && n.IsVisibleInTree()).ToArray();
                Need(labels.Length == 1 && labels[0].GetParent() is Control content &&
                    content.GetParent() is SourceScrollRegion region && ReferenceEquals(region.GetParent(), roles[0]),
                    "unique_real_reparented_description_label");
                return labels[0].Text;
            }
        }
        public bool HasReadout => Description.Contains("该库存根确认的 NEW 训练登记：未装备", StringComparison.Ordinal) &&
            Description.Contains("固定 25", StringComparison.Ordinal) && Description.Contains("存档版本 " + Revision, StringComparison.Ordinal);
        public bool MissingReadout => Description.Contains("尚未与该库存根核验", StringComparison.Ordinal) &&
            !Description.Contains("该库存根确认的 NEW 训练登记", StringComparison.Ordinal);
        public void Setup(TrainingReadoutAgreementProbe host)
        {
            host.AddChild(View); View.Configure(Bag, () => CurrentOwner, RequestBag, () => { });
            if (Expected is null)
                View.ConfigureTraining(() => true, () => Training.OutcomeUnknown || Training.Faulted || Training.MutationPending ? null : Training.Display(ProjectionContext), () => Opens++, () => Unknown || Training.OutcomeUnknown);
            else
                View.ConfigureTraining(() => true, () => Training.OutcomeUnknown || Training.Faulted || Training.MutationPending ? null : Training.Display(ProjectionContext), () => Opens++, () => Unknown || Training.OutcomeUnknown,
                    () => { AgreementReads++; if (CapturingAction) ActionAgreementReads++; return Admission; });
            View.ConfigureTrainingReadRefresh(TrainingInventoryReadBlock, () => { ExplicitRefreshes++; RequestBag(); });
            Bag.Activate(Owner, NewConfiguredInventoryRead.Mode); View.Open(); RequestBag(); DeliverBag(7, H('a'));
            AdmitEquipment(Context, 7, H('a')); View.Render();
        }
        public void RequestBag()
        { Pending = Bag.Refresh(Owner) ?? throw new InvalidDataException("read_request_gate"); BagRequests++; }
        public void DeliverBag(long revision, string root)
        {
            var q = Pending ?? throw new InvalidDataException("missing_pending_read");
            var scope = new NewInventoryReadScope(q.Owner.CharacterId, q.Owner.ConnectionGeneration, q.Owner.MapId,
                q.Owner.MapEpoch, q.Owner.WorldRevision, revision, root, NewConfiguredInventoryRead.InventorySha256(Rows));
            var reply = new NewInventoryReadReply(1, NewConfiguredInventoryRead.Mode, q.RequestId, q.Owner, "Page", "ok", scope, new(1, 0, 1, Rows));
            Need(Bag.Receive(new(Owner.Transport, 1, 1), Owner, true, NewConfiguredInventoryRead.EncodeReply(reply)), "real_bag_ingress");
            Need(Bag.Status == "Confirmed" && Bag.Display(Owner)?.Scope == scope, "real_bag_admitted");
            Pending = null; Revision = revision; Root = root; View.Render();
        }
        public void AdmitEquipment(NewTrainingEquipmentClientContext owner, long revision, string root, bool opened = false)
        {
            // A fresh real reducer with a controlled authenticated-context supplier.
            // Wrong-owner tests supply a separately valid old-owner projection, not a fake current proof.
            Training = new(new Clock()); ProjectionContext = owner;
            Training.Authenticate(owner, NewTrainingEquipmentProtocol.PolicySha256);
            var q = (opened ? Training.Open(owner) : Training.ReadBackground(owner)) ?? throw new InvalidDataException("real_training_read_gate");
            var snapshot = new NewTrainingEquipmentSnapshot(owner.Owner, NewTrainingEquipmentProtocol.SchemaFor(owner.Default1267),
                NewTrainingEquipmentProtocol.ProfileFor(owner.Default1267), NewTrainingEquipmentProtocol.PolicySha256, revision,
                root, NewConfiguredInventoryRead.InventorySha256(Rows), NewTrainingEquipmentProtocol.RawKey, 1009, 1, true, false,
                H('f'), H('b'), NewTrainingEquipmentProtocol.DamagePolicySha256, 25, 25, 25) { Default1267 = owner.Default1267 };
            var reply = new NewTrainingEquipmentReply(1, NewTrainingEquipmentProtocol.ModeFor(owner.Default1267), q.RequestId, true, "state", snapshot, null) { Default1267 = owner.Default1267 };
            var decoded = NewTrainingEquipmentProtocol.DecodeReply(NewTrainingEquipmentProtocol.EncodeReply(reply, owner.Default1267), owner.Default1267);
            Training.Receive(decoded, owner, out bool committed);
            Need(!committed && Training.VerifiedSnapshot?.State == snapshot && Training.Display(owner) == snapshot, "real_training_read_admission");
        }
        // Exact production method below, with explicit context/auth suppliers. This is NOT Main.
        private bool InventoryOpen => Bag.IsOpen;
        private NewInventoryClientOwner? InventoryOwner => CurrentOwner;
        private NewTrainingEquipmentClientContext? TrainingEquipmentContext => Context;
        private readonly bool trainingEquipmentAuthenticated = true, trainingEquipmentNegotiated = true;
        private NewTrainingEquipmentClientState trainingEquipment => Training;
        private NewConfiguredInventoryReadClientState inventoryState => Bag;
 private string TrainingInventoryReadBlock()
 {
  if(!InventoryOpen||InventoryOwner is not{} owner||TrainingEquipmentContext is not{} c||!trainingEquipmentAuthenticated||!trainingEquipmentNegotiated)return "当前角色读取入口未就绪";
  if(!ReferenceEquals(owner.Transport,c.Transport)||owner.LocalGeneration!=c.LocalGeneration||owner.ReceiveGeneration!=c.ReceiveGeneration||owner.Source.CharacterId!=c.Owner.CharacterId||owner.Source.ConnectionGeneration!=c.Owner.Connection||owner.Source.MapId!=c.Owner.Map||owner.Source.MapEpoch!=c.Owner.Epoch||owner.Source.WorldRevision!=c.Owner.WorldRevision)return "角色身份已变化";
  if(trainingEquipment.OutcomeUnknown)return "结果未知，请重新连接核对；不会重试操作";
  if(trainingEquipment.Faulted)return "训练状态异常，请重新连接核对";
  if(trainingEquipment.Pending||trainingEquipment.MutationPending||inventoryState.Loading)return "读取或操作尚未结束，请等待结果";
  if(trainingEquipment.IsOpen)return "请先关闭训练装备页";
  return "";
 }
        public void SeedFault()
        {
            // Controlled correlation failure through real codec+reducer, never Store/authentication.
            var basis = Training.Display(ProjectionContext) ?? throw new InvalidDataException("fault_setup_display");
            var q = Training.ReadBackground(ProjectionContext) ?? throw new InvalidDataException("fault_setup_read");
            var wrong = basis with { Owner = basis.Owner with { CharacterId = "mismatched-reply-owner" } };
            var reply = new NewTrainingEquipmentReply(1, NewTrainingEquipmentProtocol.ModeFor(Expected), q.RequestId, true, "state", wrong, null) { Default1267 = Expected };
            var decoded = NewTrainingEquipmentProtocol.DecodeReply(NewTrainingEquipmentProtocol.EncodeReply(reply, Expected), Expected);
            bool rejected = false;
            try { Training.Receive(decoded, ProjectionContext, out _); }
            catch (InvalidDataException e) when (e.Message == "training_client_snapshot_owner_policy") { rejected = true; }
            Need(rejected && Training.Faulted && !Training.OutcomeUnknown && Training.Display(ProjectionContext) is null,
                "real_faulted_setup_without_unknown");
            GD.Print("CONTROLLED_STATE_SETUP real reducer Faulted from synthetic correlated wrong-owner read; no Store/authentication");
        }
        public void SeedMutationPending()
        {
            // Explicit setup only. The behavior under test remains the actual inventory mouse click.
            // No equipment-button/transport/persistence claim: this Prepare is never sent.
            AdmitEquipment(Context, Revision, Root, opened: true);
            var q = Training.Prepare(Context, NewTrainingEquipmentAction.Equip, false, 0);
            Need(q?.Operation == NewTrainingEquipmentOperation.Prepare && Training.MutationPending &&
                !Training.ConfirmPending && !Training.Faulted && !Training.OutcomeUnknown && Training.Display(Context) is not null,
                "real_mutation_pending_setup_keeps_display_but_supplier_withholds");
            GD.Print("CONTROLLED_STATE_SETUP unsent real reducer Prepare; inventory mouse is tested, not equipment confirmation");
        }
        public void Retire() { View.Close(); View.QueueFree(); }
    }
    private async Task OpenTip(Fixture f)
    {
        if (f.View.DetailOpen) { f.View.CloseTop(); await Frames(); }
        await Click(f.Row); Need(f.View.DetailOpen && f.Tip.SourcePath == "Assets/Resources/ItemTips.prefab", "actual_current_tip");
    }
    private async Task ClickAction(Fixture f, Action? immediatelyBefore = null)
    {
        await Click(f.Action, false, () => { f.CapturingAction = true; immediatelyBefore?.Invoke(); }, () => f.CapturingAction = false);
    }
    private async Task Case(bool schema22)
    {
        activeCase = schema22 ? "schema22_independent_admission_both_view_call_sites" : "schema14_default_supplier_unchanged";
        var f = new Fixture(schema22); int prior = assertions; Exception? failure = null;
        try
        {
            f.Setup(this); await Frames(); await OpenTip(f);
            GD.Print("CONTROLLED_ADMISSION_BOUNDARY synthetic codec replies, real read reducers; independently supplied agreement; no authentication or Store success");
            if (!schema22)
            {
                A(f.HasReadout && f.AgreementReads == 0, "01_legacy14_default_display");
                await ClickAction(f);
                A(f.Opens == 1 && f.ExplicitRefreshes == 0 && !f.Training.MutationPending, "02_legacy14_real_action_opens_no_refresh");
            }
            else
            {
                Need(f.HasReadout && f.AgreementReads > 0, "positive_render_calls_independent_supplier");
                await ClickAction(f);
                A(f.Opens == 1 && f.ExplicitRefreshes == 0 && f.ActionAgreementReads == 1 && f.HasReadout,
                    "01_admitted22_same_root_display_and_action");
                f.Admission = null; f.View.Render(); Need(f.MissingReadout, "null_admission_render_rejected");
                await ClickAction(f);
                A(f.Opens == 1 && f.ExplicitRefreshes == 1 && f.Pending is not null && f.ActionAgreementReads == 2,
                    "02_unadmitted22_display_and_action_rejected");
                f.Admission = f.Expected; f.DeliverBag(7, H('a')); await Frames(); await OpenTip(f);
                f.Admission = f.Expected! with { BindingIdentity = H('c') }; f.View.Render();
                Need(f.MissingReadout, "different_agreement_render_rejected"); await ClickAction(f);
                A(f.Opens == 1 && f.ExplicitRefreshes == 2 && f.Pending is not null,
                    "03_wrong_agreement_display_and_action_rejected");
                f.Admission = f.Expected; f.DeliverBag(7, H('a'));
                f.AdmitEquipment(f.Context with { Owner = f.Context.Owner with { CharacterId = "other-readout-owner" } }, 7, H('a'));
                await Frames(); await OpenTip(f); Need(f.MissingReadout, "wrong_owner_render_rejected"); await ClickAction(f);
                A(f.Opens == 1 && f.ExplicitRefreshes == 3 && f.Pending is not null,
                    "04_other_owner_proof_display_and_action_rejected");
                f.AdmitEquipment(f.Context, 7, H('a')); f.DeliverBag(7, H('a'));
                f.RequestBag(); f.DeliverBag(8, H('b')); await Frames(); await OpenTip(f);
                Need(f.MissingReadout, "different_root_render_rejected"); await ClickAction(f);
                A(f.Opens == 1 && f.ExplicitRefreshes == 4 && f.Pending is not null,
                    "05_different_root_display_and_action_rejected");
                f.DeliverBag(8, H('b')); f.AdmitEquipment(f.Context, 8, H('b')); await Frames(); await OpenTip(f);
                // Unknown latches in the real View. Exercise withdrawal first, before
                // the terminal Unknown check; never clear its notice or fake recovery.
                Need(f.HasReadout && !f.Action.Disabled && !f.Unknown, "current_projection_before_withdrawal");
                int actionReads = f.ActionAgreementReads;
                await ClickAction(f, () => f.Admission = null);
                A(f.ActionAgreementReads == actionReads + 1 && f.Opens == 1 && f.ExplicitRefreshes == 5 && f.Pending is not null,
                    "06_real_click_rechecks_withdrawn_agreement_without_frame");
                // That real action requested the existing explicit readonly bag refresh.
                // Admit its correlated current reply, then reopen details with a real row click.
                // The owner/context and previously admitted equipment projection stay unchanged.
                f.Admission = f.Expected; f.DeliverBag(8, H('b')); await Frames(); await OpenTip(f);
                Need(f.HasReadout && !f.Action.Disabled && f.Pending is null && !f.Unknown,
                    "current_reply_reopened_details_before_unknown");
                f.Unknown = true; f.View.Render(); int signals = 0; var action = f.Action;
                void Observe() => signals++; action.Pressed += Observe;
                try { await Click(action, true); } finally { action.Pressed -= Observe; }
                A(f.MissingReadout && action.Disabled && signals == 0 && f.Opens == 1 && f.ExplicitRefreshes == 5,
                    "07_unknown_supplier_keeps_actual_action_disabled");
            }
        }
        catch (Exception e) { failure = e; }
        finally
        {
            var owned = Nodes(f.View).ToArray(); f.Retire(); await Frames();
            Need(owned.All(n => !GodotObject.IsInstanceValid(n)), "entire_view_tree_freed");
        }
        if (failure is not null) throw failure;
        Need(assertions - prior == (schema22 ? 7 : 2), "case_business_count");
        cases++; GD.Print("CASE " + activeCase + " PASS");
    }
    private async Task BoundaryCase()
    {
        activeCase = "schema22_interruption_and_between_input_changes";
        int prior = assertions;
        foreach (string change in new[] { "fault_render", "mutation_render", "owner_after_hover", "root_after_hover", "unknown_after_hover", "fault_after_hover", "mutation_after_hover" })
        {
            var f = new Fixture(true); Exception? failure = null;
            try
            {
                f.Setup(this); await Frames(); await OpenTip(f);
                Need(f.HasReadout && !f.Action.Disabled, "positive_before_" + change);
                int reads = f.BagRequests, agreementReads = f.ActionAgreementReads;
                if (change == "fault_render" || change == "mutation_render")
                {
                    if (change == "fault_render") f.SeedFault(); else f.SeedMutationPending();
                    f.View.Render(); Need(f.MissingReadout && f.Action.Disabled, "withheld_projection_" + change);
                    int signals = 0; var action = f.Action; void Observe() => signals++; action.Pressed += Observe;
                    try { await Click(action, true); } finally { action.Pressed -= Observe; }
                    Need(signals == 0, "real_disabled_button_no_signal_" + change);
                    if (change == "fault_render")
                        A(f.Training.Faulted && !f.Training.OutcomeUnknown && f.Opens == 0 && f.ExplicitRefreshes == 0 &&
                            f.BagRequests == reads && f.Pending is null && f.ActionAgreementReads == agreementReads,
                            "01_real_faulted_projection_withheld_and_disabled_input_silent");
                    else
                        A(f.Training.MutationPending && !f.Training.OutcomeUnknown && f.Opens == 0 && f.ExplicitRefreshes == 0 &&
                            f.BagRequests == reads && f.Pending is null && f.ActionAgreementReads == agreementReads,
                            "02_real_mutation_projection_withheld_and_disabled_input_silent");
                }
                else
                {
                    int signals = 0; var action = f.Action;
                    void Observe() => signals++; action.Pressed += Observe;
                    try
                    {
                        await ClickAction(f, () =>
                        {
                            GD.Print("BETWEEN_INPUT_CHANGE " + change + " after actual hover; no Render/frame before press/release");
                            switch (change)
                            {
                                case "owner_after_hover": f.CurrentOwner = f.Owner with { Source = f.Owner.Source with { CharacterId = "new-current-bag-owner" } }; break;
                                case "root_after_hover": f.AdmitEquipment(f.Context, 8, H('b')); break;
                                case "unknown_after_hover": f.Unknown = true; break;
                                case "fault_after_hover": f.SeedFault(); break;
                                case "mutation_after_hover": f.SeedMutationPending(); break;
                                default: throw new InvalidDataException("unexpected_boundary");
                            }
                        });
                    }
                    finally { if (GodotObject.IsInstanceValid(action)) action.Pressed -= Observe; }
                    Need(signals == 1, "real_pressed_signal_reached_" + change);
                    switch (change)
                    {
                        case "owner_after_hover":
                            A(f.Opens == 0 && f.ExplicitRefreshes == 0 && f.BagRequests == reads &&
                                f.ActionAgreementReads == agreementReads && !f.Bag.IsOpen && !f.View.DetailOpen,
                                "03_hover_owner_replacement_retires_no_callback_or_request"); break;
                        case "root_after_hover":
                            A(f.Opens == 0 && f.ExplicitRefreshes == 1 && f.BagRequests == reads + 1 &&
                                f.Pending is not null && f.ActionAgreementReads == agreementReads + 1 && !f.View.DetailOpen,
                                "04_hover_root_change_rechecks_and_refreshes_not_open"); break;
                        case "unknown_after_hover":
                            A(f.Opens == 0 && f.ExplicitRefreshes == 0 && f.BagRequests == reads &&
                                f.ActionAgreementReads == agreementReads && f.MissingReadout && f.Action.Disabled,
                                "05_hover_unknown_change_blocks_callback_without_frame"); break;
                        case "fault_after_hover":
                            A(f.Training.Faulted && f.Opens == 0 && f.ExplicitRefreshes == 0 && f.BagRequests == reads &&
                                f.Pending is null && f.ActionAgreementReads == agreementReads + 1 && f.MissingReadout && f.Action.Disabled,
                                "06_hover_fault_change_rechecks_supplier_and_blocks_refresh"); break;
                        case "mutation_after_hover":
                            A(f.Training.MutationPending && f.Opens == 0 && f.ExplicitRefreshes == 0 && f.BagRequests == reads &&
                                f.Pending is null && f.ActionAgreementReads == agreementReads + 1 && f.MissingReadout && f.Action.Disabled,
                                "07_hover_mutation_change_rechecks_supplier_and_blocks_refresh"); break;
                    }
                }
            }
            catch (Exception e) { failure = e; }
            finally
            {
                var owned = Nodes(f.View).ToArray(); f.Retire(); await Frames();
                Need(owned.All(n => !GodotObject.IsInstanceValid(n)), "entire_boundary_view_tree_freed");
            }
            if (failure is not null) throw failure;
        }
        Need(assertions - prior == 7, "boundary_business_count");
        cases++; GD.Print("CASE " + activeCase + " PASS");
    }
    public async Task RunVerified()
    {
        RequireResources(); GetTree().Root.Size = new Vector2I(960, 540); GetTree().Root.ContentScaleSize = Vector2I.Zero;
        await Frames(); Need(GetViewport().GetVisibleRect() == new Rect2(0, 0, 960, 540), "actual_viewport");
        await Case(false); await Case(true); await BoundaryCase();
        Need(cases == 3 && assertions == 16, "exact_three_cases_sixteen_assertions");
        GD.Print("PASS training readout agreement: 3 cases, 16 business assertions; actual View both Join call sites and mouse; controlled admission and replies; no Main/authentication/Host/Store/network proof.");
    }
}
