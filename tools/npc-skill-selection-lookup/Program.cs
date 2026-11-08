using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Server.GS.SkillLookupAdmission;
using Recovered.GS.Configuration;

if (args.Length != 1) throw new ArgumentException("Usage: repository-root");
int checks = 0;
void Check(bool condition, string name) { checks++; if (!condition) throw new InvalidDataException(name); }
string Sha(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
byte[] npc = File.ReadAllBytes(Path.Combine(args[0], "server-business/Online/CombatTestMap/Resources/npcs.original.txt"));
byte[] skill = File.ReadAllBytes(Path.Combine(args[0], "config/runtime-skill-sources/native/skills.txt"));
Check(Sha(npc) == "914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47" &&
    Sha(skill) == "6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5", "exact source pair");
var metadata = Recovered_Mode0ManagerMetadata.Read(skill, Recovered_TableInputForm.ConfirmedPlainBytes);
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var lines = Encoding.GetEncoding(936).GetString(npc).Split("\r\n");
string[] headers = lines[0].Split('\t');
SourceMonsterSkillSelectionProjection Project(string[] cells, int line)
{
    string key = "line:" + line;
    var fields = cells.Select((text, index) => new SourceMonsterFieldConfiguration(key+":cell:"+index,
        index, headers[index], text, SourceMonsterValueState.Opaque, null)).ToArray();
    SourceMonsterReferenceConfiguration Ref(int i) => new(fields[i].SourceKey, cells[i], null,
        SourceMonsterReferenceState.UnresolvedSourceReference, "not evaluated by probe");
    var behavior = new SourceMonsterBehaviorConfiguration("5988037fa7f800370581c30c23d3b12a37655a9c",
        key, Array.AsReadOnly(fields), fields[9], fields[23], fields[24], fields[38], Ref(37), Ref(46), Ref(52));
    return SourceMonsterSkillSelectionProjection.ReadLexical(behavior);
}
const SourceMonsterSkillSelectionState assumed = SourceMonsterSkillSelectionState.AssumeInitialTemplateAssignmentsUnchanged;
int rows = 0, nonpositiveRows = 0, successWitnesses = 0, fallbackWitnesses = 0;
var selected = new HashSet<(int Line, int Slot)>();
var allOver = new List<(int Line, int Slot, string Name, int Id, int Level, int Weight, int Maximum)>();
var diagnostics = new List<object>();
var dispositionCounts = new Dictionary<Mode0SkillLookupDisposition,int>();
var riskKeys = new HashSet<(int Line,int Slot)>();
var negativeWeights = new List<object>();
for (int line = 2; line <= lines.Length; line++)
{
    string raw = lines[line-1]; if (raw.Length == 0) continue;
    string[] cells = raw.Split('\t'); Check(cells.Length == 54, "NPC width"); rows++;
    var projection = Project(cells, line);
    Check(!projection.ImportedRowOwnershipChecked && !projection.RuntimeEnabled &&
        SourceMonsterSkillSelectionPolicy.Evaluate(projection).Disposition == SourceMonsterSkillSelectionDisposition.ActorStateUnavailable,
        "lexical projection remains unavailable without explicit state assumption");
    int[] weights = projection.Slots.Select(s => s.InitialActorWeight ?? throw new InvalidDataException("unsupported weight")).ToArray();
    int total = projection.InitialSignedWeightTotal ?? throw new InvalidDataException("unsupported total");
    for (int slot = 0; slot < 4; slot++)
    {
        var s = projection.Slots[slot]; int id = s.InitialActorId!.Value, level = s.InitialActorLevel!.Value;
        if (metadata.TryResolve(id,out var record) && level > record.MaxExpandAt30)
            allOver.Add((line, slot, cells[0], id, level, weights[slot], record.MaxExpandAt30));
        if (weights[slot] < 0) negativeWeights.Add(new { line, slot=slot+1, id, level, weight=weights[slot], total });
    }
    if (total <= 0)
    {
        var empty = SourceMonsterSkillSelectionPolicy.Evaluate(projection, assumed);
        Check(empty.Disposition == SourceMonsterSkillSelectionDisposition.NonPositiveTotal && empty.Attempts.Count == 0,
            "nonpositive totals consume no observations");
        nonpositiveRows++; continue;
    }
    var prefix = new List<int?>();
    for (int slot = 0; slot < 4; slot++)
    {
        if (weights[slot] > 0)
        {
            int?[] draws = prefix.Append((int?)0).ToArray();
            var result = SourceMonsterSkillSelectionPolicy.Evaluate(projection, assumed, draws);
            Check(result.Disposition == SourceMonsterSkillSelectionDisposition.FirstStrictSuccess && result.NativeIndex == slot &&
                result.Attempts.Count == draws.Length, "explicit first-success witness through actual selector");
            Check(result.Attempts.Take(slot).All(a => !a.StrictSuccess) && result.Attempts[slot].StrictSuccess,
                "all earlier attempts actually fail");
            Observe(result, draws); successWitnesses++;
        }
        // For nonnegative EAX, remainder spans 0..T-1. Failure needs remainder
        // >= weight. If weight>=T no failure witness exists in this domain.
        if (weights[slot] >= total) break;
        prefix.Add(Math.Max(weights[slot], 0));
        if (slot == 3)
        {
            var draws = prefix.ToArray();
            var result = SourceMonsterSkillSelectionPolicy.Evaluate(projection, assumed, draws);
            int earliestLargest = Array.IndexOf(weights, weights.Max());
            Check(result.Disposition == SourceMonsterSkillSelectionDisposition.EarliestLargestFallback &&
                result.NativeIndex == earliestLargest && result.Attempts.Count == 4 && result.Attempts.All(a => !a.StrictSuccess),
                "explicit fallback witness through actual selector");
            Observe(result, draws); fallbackWitnesses++;
        }
    }
    void Observe(SourceMonsterSkillSelectionResult result, int?[] draws)
    {
        int slot = result.NativeIndex!.Value;
        var s = projection.Slots[slot];
        Check(result.OutputId == s.InitialActorId && result.OutputLevel == s.InitialActorLevel && !result.RuntimeEnabled,
            "selected signed output pair, not fabricated master lookup");
        Check(draws.All(d => d.HasValue && d.Value >= 0 && d.Value < total), "bounded explicit EAX witness, not RNG");
        selected.Add((line,slot));
        // Intervening current-skill, distance, boss and caller gates are NOT
        // executed. This is a separate conditional selected-pair mode0 query.
        var lookup = metadata.EvaluateUnchangedSnapshot(result.OutputId!.Value, result.OutputLevel!.Value, true);
        Check(!lookup.GrantsRuntimeAuthority, "lookup boundary grants nothing");
        dispositionCounts[lookup.Disposition] = dispositionCounts.GetValueOrDefault(lookup.Disposition)+1;
        if (lookup.Disposition != Mode0SkillLookupDisposition.CacheLookupBoundary && riskKeys.Add((line,slot)))
            diagnostics.Add(new { line, name=cells[0], slot=slot+1, id=result.OutputId, level=result.OutputLevel,
                weights, total, explicitEaxWitness=draws, selection=result.Disposition.ToString(),
                lookup=lookup.Disposition.ToString(), sourcePc=lookup.SourcePc });
    }
}
var unselectedOver = allOver.Where(s => !selected.Contains((s.Line,s.Slot)))
    .Select(s => new { line=s.Line, name=s.Name, slot=s.Slot+1, id=s.Id, level=s.Level, weight=s.Weight, maximum=s.Maximum }).ToArray();
Check(rows == 4952 && nonpositiveRows == 1826 && allOver.Count == 108, "full source accounting");
Check(selected.Count == 5682 && unselectedOver.Length == 102 && diagnostics.Count == 25,
    "conditional witness coverage narrows source anomalies");
var assembly = typeof(SourceMonsterSkillSelectionPolicy).Assembly;
Console.WriteLine(JsonSerializer.Serialize(new { status="PASS", checks, rows, nonpositiveRows,
    successWitnesses, fallbackWitnesses, distinctSelectedSlots=selected.Count,
    selectedOverMaximumSlots=allOver.Count-unselectedOver.Length, selectedMissingOrOverMaximumSlots=diagnostics.Count,
    witnessLookupDispositions=dispositionCounts, diagnostics, unselectedOverMaximum=unselectedOver, negativeWeights,
    selectorAssemblySha256=Sha(File.ReadAllBytes(assembly.Location)), npcSha256=Sha(npc), skillSha256=Sha(skill),
    scope="Conditional unchanged initial assignments and manager snapshot. Explicit nonnegative EAX witnesses, not actual libc draws or probabilities. Actual C# selector is called; caller gates, live AI, casts and original executable are not." },
    new JsonSerializerOptions { WriteIndented=true }));
