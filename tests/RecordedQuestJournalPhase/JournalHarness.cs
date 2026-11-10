using System.Reflection.Metadata;
using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;

public partial class JournalHarness : Node
{
    NewRecordedQuestJournalView view = null!;
    int checks, navigation, reads;
    bool valid = true;
    static IEnumerable<Node> Nodes(Node node)
    {
        yield return node;
        foreach (var child in node.GetChildren()) foreach (var nested in Nodes(child)) yield return nested;
    }
    Button Button(string name) => Nodes(view).OfType<Button>().Single(b => b.Name == name);
    string Text() => string.Join("\n", Nodes(view).OfType<Label>().Where(x => x.IsVisibleInTree()).Select(x => x.Text));
    void Check(bool ok, string label)
    {
        if (!ok) throw new Exception(label);
        GD.Print($"PASS {++checks}: {label}");
    }
    NewRecordedQuestLogReply Snapshot(params uint[] ids) => new(1, "synthetic-view-fixture", 1, 1, true, "observed-recorded-quests", null,
        ids.Select(id => new NewRecordedQuestLogRow(id, id is 1205 or 1208 ? "Kill" : id is 1206 or 1209 ? "Guide" : "Talk", "Accepted", 0, id is 1205 or 1208 ? 3 : 1, new string('a', 64), false, "fixture")).ToArray());
    void Open() => view.Open(() => valid, id => $"Quest {id}", () => reads++, () => view.Retire(), (_, _) => true, (_, _) => navigation++);
    async Task Frame() { await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    async Task KeyPress(Key key, bool shift = false)
    {
        GetViewport().PushInput(new InputEventKey { Keycode = key, PhysicalKeycode = key, ShiftPressed = shift, Pressed = true }, true);
        await Frame();
        GetViewport().PushInput(new InputEventKey { Keycode = key, PhysicalKeycode = key, ShiftPressed = shift, Pressed = false }, true);
        await Frame();
    }
    public override async void _Ready()
    {
        try
        {
            var fixture = GetType().Assembly;
            Check(typeof(NewRecordedQuestJournalView).Assembly == fixture, "current journal View is compiled in this fixture");
            Check(typeof(Jianxia2.Client.Business.NewRecordedQuestJournalPresentation).Assembly == fixture, "current phase presentation is compiled in this fixture");
            Check(typeof(Jianxia2.Client.Business.NewRecordedQuestJournalSelection).Assembly == fixture, "current selection is compiled in this fixture");
            foreach (var type in new[] { typeof(NewRecordedQuestJournalView), typeof(SourcePrefabView), typeof(SourceScrollRegion), typeof(NewRecordedQuestLogReply) })
            {
                var assembly = type.Assembly;
                using var manifest = System.Text.Json.JsonDocument.Parse(System.IO.File.ReadAllText(System.Environment.GetEnvironmentVariable("JOURNAL_MANIFEST")!));
                var input = manifest.RootElement.GetProperty("runtime_assemblies").GetProperty(assembly.GetName().Name!);
                string file = input.GetProperty("file").GetString()!;
                using var pe = new System.Reflection.PortableExecutable.PEReader(System.IO.File.OpenRead(file));
                var metadata = pe.GetMetadataReader();
                Check(assembly.FullName == System.Reflection.AssemblyName.GetAssemblyName(file).FullName && assembly.ManifestModule.ModuleVersionId == metadata.GetGuid(metadata.GetModuleDefinition().Mvid), "loaded assembly identity matches manifest PE: " + type.Name);
                string hash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.IO.File.ReadAllBytes(file))).ToLowerInvariant();
                if (input.TryGetProperty("sha256", out var pinned)) Check(hash == pinned.GetString(), "fixed dependency SHA matches: " + type.Name);
                using var pdb = System.Reflection.Metadata.MetadataReaderProvider.FromPortablePdbStream(System.IO.File.OpenRead(System.IO.Path.ChangeExtension(file, ".pdb")));
                var documents = pdb.GetMetadataReader();
                var cvEntry = pe.ReadDebugDirectory().Single(e => e.Type == System.Reflection.PortableExecutable.DebugDirectoryEntryType.CodeView);
                var cv = pe.ReadCodeViewDebugDirectoryData(cvEntry); var id = documents.DebugMetadataHeader!.Id;
                Check(cv.Guid == new Guid(id.AsSpan(0, 16)) && cv.Age == 1 && cvEntry.Stamp == System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(id.AsSpan(16, 4)), "manifest PE binds complete PDB ID: " + type.Name);
                var checksum = pe.ReadPdbChecksumDebugDirectoryData(pe.ReadDebugDirectory().Single(e => e.Type == System.Reflection.PortableExecutable.DebugDirectoryEntryType.PdbChecksum));
                var pdbBytes = System.IO.File.ReadAllBytes(System.IO.Path.ChangeExtension(file, ".pdb"));
                pdbBytes.AsSpan(documents.DebugMetadataHeader.IdStartOffset, 20).Clear();
                Check(checksum.AlgorithmName == "SHA256" && checksum.Checksum.SequenceEqual(System.Security.Cryptography.SHA256.HashData(pdbBytes)), "manifest PE binds normalized PDB checksum: " + type.Name);
                if (assembly == fixture)
                    foreach (var property in manifest.RootElement.GetProperty("native_source_documents").EnumerateObject())
                    {
                        var doc = documents.Documents.Select(h => documents.GetDocument(h)).Single(d => documents.GetString(d.Name) == property.Name);
                        Check(Convert.ToHexString(documents.GetBlobBytes(doc.Hash)).ToLowerInvariant() == property.Value.GetString(), "current native source document: " + System.IO.Path.GetFileName(property.Name));
                    }
                GD.Print("LOADED_IDENTITY_MATCH " + type.FullName + " " + file + " SHA256=" + hash + "; runtime MVID matched fixed PE/PDB, not a hash of loaded memory");
            }
            view = new(); AddChild(view); Open();
            view.Present("Confirmed", Snapshot(1204, 1205, 1206), true);
            Button("SourceQuestJournalRow1206").EmitSignal(Godot.Button.SignalName.Pressed);
            Check(Text().Contains("任务 1206 ·"), "explicit row selection drives detail");
            var retiredRow = Button("SourceQuestJournalRow1205");
            view.Present("Loading", null, false);
            Check(!Text().Contains("任务 1206 ·") && Button("SourceQuestJournalNavigate").Disabled, "pending refresh removes stale detail and navigation");
            retiredRow.EmitSignal(Godot.Button.SignalName.Pressed);
            Button("SourceQuestJournalNavigate").EmitSignal(Godot.Button.SignalName.Pressed);
            Check(navigation == 0, "stale row and disabled destination cannot navigate");
            view.Present("Confirmed", Snapshot(1205, 1206, 1204), true);
            Check(Text().Contains("任务 1206 ·"), "confirmed reordered refresh restores selected identity");
            view.Present("Confirmed", Snapshot(1204, 1205), true);
            Check(Text().Contains("任务 1204 ·"), "missing selected identity falls back to first current task");
            view.Present("Confirmed", Snapshot(), true);
            Check(Text().Contains("当前没有已记录任务") && Button("SourceQuestJournalNavigate").Disabled, "confirmed empty has no selection or navigation");
            view.Present("Confirmed", Snapshot(1204, 1206), true);
            Button("SourceQuestJournalRow1206").EmitSignal(Godot.Button.SignalName.Pressed);
            view.Retire(); Open(); view.Present("Confirmed", Snapshot(1204, 1206), true);
            Check(Text().Contains("任务 1204 ·"), "close and reopen clear prior reading preference");
            Check(Button("SourceQuestJournalClose").HasFocus(), "opening initially focuses safe close control");
            await KeyPress(Key.Tab);
            Check(Button("SourceQuestJournalRow1204").HasFocus(), "Tab reaches first confirmed task row");
            Check(!Button("SourceQuestJournalRow1204").HasThemeStyleboxOverride("focus"), "keyboard focus is not hidden by source empty style override");
            await KeyPress(Key.Tab);
            Check(Button("SourceQuestJournalRow1206").HasFocus(), "Tab reaches next confirmed task row");
            Check(Text().Contains("任务 1204 ·") && navigation == 0, "focus traversal alone neither selects nor navigates");
            await KeyPress(Key.Enter);
            Check(Text().Contains("任务 1206 ·") && navigation == 0, "Enter explicitly reads focused task without navigation");
            await KeyPress(Key.Tab);
            Check(Button("SourceQuestJournalNavigate").HasFocus() && navigation == 0, "destination requires a separate explicit activation");
            await KeyPress(Key.Tab);
            Check(Button("SourceQuestJournalRefresh").HasFocus(), "Tab reaches read-only refresh");
            await KeyPress(Key.Enter);
            Check(reads == 1 && navigation == 0, "keyboard refresh invokes exactly one read callback");
            view.Present("Loading", null, false);
            Check(Button("SourceQuestJournalClose").HasFocus(), "pending read keeps keyboard focus on safe close");
            await KeyPress(Key.Tab); await KeyPress(Key.Enter);
            Check(!view.IsOpen && navigation == 0, "pending view has only close in Tab cycle and Enter closes it");
            Open(); view.Present("Confirmed", Snapshot(1204, 1206), true);
            await KeyPress(Key.Tab, true);
            Check(Button("SourceQuestJournalRefresh").HasFocus(), "Shift Tab cycles backward inside journal");
            Button("SourceQuestJournalNavigate").GrabFocus();
            await KeyPress(Key.Enter);
            Check(navigation == 1, "Enter on destination invokes exactly one explicit navigation callback");
            var other = new Button { Text = "Other panel", FocusMode = Control.FocusModeEnum.All };
            AddChild(other); other.GrabFocus();
            view.Present("Confirmed", Snapshot(1204, 1206), true);
            Check(other.HasFocus(), "background refresh does not steal focus from another panel");
            var longSnapshot = Snapshot(1204, 1205);
            longSnapshot.Rows[0] = longSnapshot.Rows[0] with { Reason = new string('读', 500) };
            Check(longSnapshot.Rows.All(NewRecordedQuestLogProtocol.RowShape), "long detail fixture rows satisfy production protocol shape");
            view.Present("Confirmed", longSnapshot, true);
            var detailScroll = Nodes(view).OfType<SourceScrollRegion>().Single(x => x.Name == "SourceQuestJournalDetailScroll");
            detailScroll.RefreshBounds();
            GD.Print($"DETAIL_METRICS height={detailScroll.Size.Y} max={detailScroll.Maximum}");
            Check(detailScroll.Maximum > 0, "protocol-sized reason actually overflows original detail viewport");
            Button("SourceQuestJournalClose").GrabFocus();
            await KeyPress(Key.Pagedown);
            Check(detailScroll.Offset > 0 && detailScroll.Offset <= detailScroll.Maximum && navigation == 1 && reads == 1, "PageDown reads clipped detail locally without navigation or refresh");
            await KeyPress(Key.Pageup);
            Check(detailScroll.Offset == 0, "PageUp returns to start without underscroll");
            await KeyPress(Key.End);
            Check(detailScroll.Offset == detailScroll.Maximum, "End reveals bottom of original task detail");
            await KeyPress(Key.Pagedown);
            Check(detailScroll.Offset == detailScroll.Maximum, "PageDown at end stays within bounds");
            await KeyPress(Key.Home);
            Check(detailScroll.Offset == 0, "Home returns to task detail start");
            await KeyPress(Key.End, true);
            Check(detailScroll.Offset == 0, "modified key does not become a detail scroll");
            other.GrabFocus(); await KeyPress(Key.End);
            Check(detailScroll.Offset == 0, "other panel focus cannot scroll task detail");
            Button("SourceQuestJournalClose").GrabFocus();
            valid = false; await KeyPress(Key.End);
            Check(detailScroll.Offset == 0, "invalid owner cannot scroll retained task details");
            valid = true;
            detailScroll.SetOffset(detailScroll.Maximum);
            Button("SourceQuestJournalRow1205").EmitSignal(Godot.Button.SignalName.Pressed);
            Check(detailScroll.Offset == 0, "switching task opens new detail at the top");
            Button("SourceQuestJournalRow1204").EmitSignal(Godot.Button.SignalName.Pressed);
            detailScroll.SetOffset(100);
            view.Present("Confirmed", longSnapshot, true);
            Check(detailScroll.Offset == 100, "ordinary render preserves same-task reading position");
            Button("SourceQuestJournalRow1204").EmitSignal(Godot.Button.SignalName.Pressed);
            Check(detailScroll.Offset == 100, "reselecting current task does not reset reading position");
            detailScroll.SetOffset(detailScroll.Maximum); float oldMaximum = detailScroll.Maximum;
            view.Present("Confirmed", Snapshot(1204, 1205), true);
            Check(detailScroll.Maximum < oldMaximum && detailScroll.Offset <= detailScroll.Maximum, "shorter refreshed detail clamps prior scroll to current content");
            view.Present("Confirmed", longSnapshot, true);
            Button("SourceQuestJournalClose").GrabFocus();
            detailScroll.Changed += () => view.Retire();
            await KeyPress(Key.End);
            Check(!view.IsOpen && navigation == 1 && reads == 1, "retirement during bounds refresh ends keyboard operation safely");
            Open(); view.Present("Confirmed", Snapshot(1204), true);
            view.Retire();
            string longTitle = new('名', 200);
            view.Open(() => valid, id => id == 1204 ? longTitle : $"Quest {id}", () => reads++, () => view.Retire(), (_, _) => true, (_, _) => navigation++);
            var mixed = Snapshot(1204, 1205, 1206, 1207);
            mixed.Rows[0] = mixed.Rows[0] with { Category = "Completed", Progress = 1, RewardReceiptVerified = true };
            mixed.Rows[2] = mixed.Rows[2] with { Category = "AwaitingSubmit", Progress = 1 };
            mixed.Rows[3] = mixed.Rows[3] with { Category = "UnsupportedOrUnknown", Progress = -1 };
            Check(mixed.Rows.All(NewRecordedQuestLogProtocol.RowShape), "mixed-state fixture satisfies production row shape");
            view.Present("Confirmed", mixed, true);
            var rowOrder = Nodes(view).OfType<Button>().Select(b => b.Name.ToString()).Where(n => n.StartsWith("SourceQuestJournalRow")).ToArray();
            Check(rowOrder.SequenceEqual(new[] { "SourceQuestJournalRow1206", "SourceQuestJournalRow1205", "SourceQuestJournalRow1207", "SourceQuestJournalRow1204" }), "recorded pending and accepted tasks precede unknown and completed history");
            Check(Text().Contains("任务 1206 ·"), "fresh open initially reads highest priority recorded task");
            Check(Text().Contains("[待提交]") && Text().Contains("[已接取]") && Text().Contains("[状态未知]") && Text().Contains("[已完成]"), "original list rows expose distinct recorded state labels");
            var completedLabel = Nodes(view).OfType<Label>().Single(l => l.Text.StartsWith("[已完成]"));
            Check(completedLabel.ClipText && completedLabel.TextOverrunBehavior == TextServer.OverrunBehavior.TrimEllipsis && completedLabel.GetGlobalRect().End.X <= Button("SourceQuestJournalRow1204").GetGlobalRect().End.X + .5f, "long status and title stay inside original row");
            Check(completedLabel.GetThemeFont("font").GetStringSize("[已完成]", fontSize: completedLabel.GetThemeFontSize("font_size")).X <= completedLabel.Size.X, "complete recorded status remains visible before clipped source title");
            Check(Button("SourceQuestJournalRow1204").TooltipText.Contains(longTitle), "full source title remains in original row tooltip");
            Button("SourceQuestJournalRow1204").EmitSignal(Godot.Button.SignalName.Pressed);
            view.Present("Confirmed", mixed with { Rows = mixed.Rows.Reverse().ToArray() }, true);
            Check(Text().Contains("任务 1204 ·"), "explicit completed-task selection survives refreshed priority ordering");
            Check(mixed.Rows.Select(r => r.QuestId).SequenceEqual(new uint[] { 1204, 1205, 1206, 1207 }), "local priority ordering does not mutate confirmed server row order");
            Check(reads == 1 && navigation == 1, "local status sorting and selection never issue requests");
            foreach (var (id, expected) in new[] { (1206u, "条件已记录，待显式提交"), (1205u, "已接取"), (1207u, "状态未知"), (1204u, "已完成（奖励回执已核验）") })
            {
                Button("SourceQuestJournalRow" + id).EmitSignal(Godot.Button.SignalName.Pressed);
                Check(Text().Contains("上次确认状态：" + expected), "detail retains recorded phase alongside navigation: " + id);
            }
            Check(reads == 1 && navigation == 1, "phase display grants no new read or navigation action");
            view.Present("Loading", null, false);
            Check(!Text().Contains("上次确认状态：") && !Text().Contains("奖励回执已核验"), "pending read clears confirmed phase and reward status");
            view.Present("Confirmed", Snapshot(), true);
            Check(!Text().Contains("上次确认状态：") && !Text().Contains("奖励回执已核验"), "empty confirmation creates no task phase or reward");
            view.Present("Confirmed", mixed, true);
            Button("SourceQuestJournalRow1207").EmitSignal(Godot.Button.SignalName.Pressed);
            Check(Text().Contains("上次确认状态：状态未知") && !Text().Contains("上次确认状态：已完成"), "unknown row does not inherit completed detail");
            valid = false; view.Present("Confirmed", Snapshot(1204), true);
            Check(!view.IsOpen && navigation == 1, "owner retirement closes view without side effects");
            await Frame(); GD.Print($"PASS TOTAL {checks}: original journal widgets, synthetic snapshots; no Main/Host acceptance"); GetTree().Quit();
        }
        catch (Exception e) { GD.PrintErr(e); GetTree().Quit(1); }
    }
}
