using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.BusinessHost.StarterStory;

// This executable references an already-built Host for immutable configuration
// readers only. It never calls a Host/server/startup/service entry point.
internal static class SourceConfigurationHostReader
{
    private const string Revision = "5988037fa7f800370581c30c23d3b12a37655a9c";
    private const string Runtime = "not-evaluated-not-implied";
    // Exact published source bundle pins, not caller-selected trust anchors.
    private const string NpcManifest = "148cbf3fdc0df715fa1353407b3542b135065af55ea112dc336c4447a6b8ce1d";
    private const string NpcReceipt = "7246f7f2a5a516aa672bdcaf5bc7aecf88b5fde70f7b466ba35134e7004b0468";
    private const string NpcSupplementPath = "source-monster-unlinked/unlinked-components.v1.json.gz";
    private const string NpcReceiptPath = "source-monster-unlinked/unlinked-components.v1.receipt.json";
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() },
        MaxDepth = 64
    };
    public static int Main(string[] args)
    {
        try
        {
            if (args.Length < 2) throw new ArgumentException("expected_entity_and_view");
            object result = args[0] switch
            {
                "item" when args.Length == 5 => Item(args[1], Nonnegative(args[2]), Nonnegative(args[3]), Nonnegative(args[4])),
                "task" when args.Length == 4 => Task(args[1], Positive(args[2]), FullRoot(args[3])),
                "npc" when args.Length == 4 => Npc(args[1], args[2], FullRoot(args[3])),
                "npc-placement" when args.Length == 5 => Placement(args[1], Positive(args[2]), args[3], FullRoot(args[4])),
                _ => throw new ArgumentException("expected_item_view_genre_detail_particular_or_task_view_id_resources_or_npc_view_key_config")
            };
            Console.WriteLine(JsonSerializer.Serialize(result, Json));
            return 0;
        }
        catch (Exception error) when (error is ArgumentException or IOException or InvalidDataException or UnauthorizedAccessException
            or JsonException or InvalidOperationException or KeyNotFoundException or PlatformNotSupportedException)
        {
            Console.WriteLine(JsonSerializer.Serialize(new
            {
                status = error is ArgumentException ? "InvalidQuery" : "ConfigurationIntegrityRejected",
                sourceAvailable = (bool?)null, runtimeAcceptance = Runtime,
                unresolved = new[] { error.Message }, errorType = error.GetType().Name, readerResult = (object?)null
            }, Json));
            return 2;
        }
    }
    private static int Number(string text)
    {
        if (!int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value)
            || value.ToString(CultureInfo.InvariantCulture) != text)
            throw new ArgumentException("expected_canonical_signed_int32");
        return value;
    }
    private static int Nonnegative(string text) => Number(text) is var value && value >= 0
        ? value : throw new ArgumentException("expected_nonnegative_source_key");
    private static int Positive(string text) => Number(text) is var value && value > 0
        ? value : throw new ArgumentException("expected_positive_source_id");
    private static string FullRoot(string path)
    {
        if (!Path.IsPathFullyQualified(path)) throw new ArgumentException("absolute_configuration_root_required");
        return Path.GetFullPath(path);
    }
    private static void View(string view, params string[] allowed)
    {
        if (!allowed.Contains(view, StringComparer.Ordinal)) throw new ArgumentException("unsupported_read_only_view:" + view);
    }
    private static bool DefinitelyAbsent(string path)
    {
        // Exists APIs suppress I/O errors and can hide broken path components.
        // Metadata reports a dangling link as an entry, not optional absence.
        // If a child is missing, inspect its ancestry as well: only a real
        // ordinary directory ancestor establishes absence, never a link/file.
        string requested = Path.TrimEndingDirectorySeparator(path);
        string probe = requested;
        while (true)
        {
            try
            {
                FileAttributes attributes = File.GetAttributes(probe);
                if (probe == requested) return false;
                if ((attributes & FileAttributes.ReparsePoint) != 0)
                    throw new InvalidDataException("missing_configuration_path_has_link_or_reparse_ancestor:" + probe);
                if ((attributes & FileAttributes.Directory) == 0)
                    throw new InvalidDataException("missing_configuration_path_has_non_directory_ancestor:" + probe);
                return true;
            }
            catch (FileNotFoundException) { }
            catch (DirectoryNotFoundException) { }
            // UnauthorizedAccessException and every other I/O failure propagate
            // to ConfigurationIntegrityRejected; they are never optional absence.
            probe = Path.GetDirectoryName(probe)
                ?? throw new InvalidDataException("configuration_path_ancestry_unavailable:" + requested);
        }
    }
    private static object Envelope(string status, bool available, object keys, string view,
        object provenance, IEnumerable<string> unresolved, object? readerResult) => new
        {
            status, sourceAvailable = available, rawKeys = keys, view, provenance,
            unresolved = unresolved.ToArray(), runtimeAcceptance = Runtime, readerResult
        };
    private static object Item(string view, int genre, int detail, int particular)
    {
        View(view, "raw", "restrictions", "native-keys", "native-initial-writes", "usable-initial-writes", "genre2-script-initial-writes");
        var key = new SourceItemKey(genre, detail, particular);
        var source = SourceItemConfiguration.Current;
        var canonical = source.FindAll(key);
        object result;
        bool available;
        if (view == "genre2-script-initial-writes")
        {
            var evidence = SourceNativeItemGenre2ScriptInitialWriteConfiguration.Current;
            var parsed = evidence.Declarations.FindParsedDeclarations(new(genre, detail, particular));
            SourceNativeItemStoredKey? stored = genre <= 255 && detail <= 255 && particular <= 65535
                ? new((byte)genre, (byte)detail, (ushort)particular) : null;
            var storedRows = stored.HasValue ? evidence.Declarations.FindStoredDeclarations(stored.Value)
                : Array.Empty<SourceNativeItemTemplateKeyRow>();
            var parsedWrites = evidence.FindParsedDeclarations(new(genre, detail, particular));
            var storedWrites = stored.HasValue ? evidence.FindStoredDeclarations(stored.Value)
                : Array.Empty<SourceNativeItemGenre2ScriptInitialWriteRow>();
            var excluded = new HashSet<SourceNativeItemTemplateKeyRow>(evidence.ExcludedDeclarations, ReferenceEqualityComparer.Instance);
            var excludedParsed = parsed.Where(excluded.Contains).ToArray();
            var excludedStored = storedRows.Where(excluded.Contains).ToArray();
            bool projectionAvailable = parsedWrites.Count > 0 || storedWrites.Count > 0;
            available = parsed.Count > 0 || storedRows.Count > 0 || canonical.Count > 0;
            result = new
            {
                evidenceScope = SourceNativeItemGenre2ScriptInitialWriteConfiguration.EvidenceScope,
                precondition = SourceNativeItemGenre2ScriptInitialWriteConfiguration.PinnedBytesAndSelectionPrecondition,
                exactParsedInitialWrites = parsedWrites, exactRepresentableStoredKey = stored,
                exactStoredInitialWrites = storedWrites, exactParsedDeclarations = parsed,
                exactStoredDeclarations = storedRows, excludedOutsideGenre2ParsedDeclarations = excludedParsed,
                excludedOutsideGenre2StoredDeclarations = excludedStored, canonicalCandidates = canonical,
                projectionAvailable,
                cohortStatus = projectionAvailable ? "matched-owned-genre2-script-initial-write-evidence"
                    : excludedParsed.Length > 0 || excludedStored.Length > 0 ? "matched-excluded-outside-genre2-source-declaration"
                    : available ? "source-declaration-outside-pinned-native-genre2-projection" : "no-source-candidates-in-pinned-catalog",
                coverage = new { nativeTableCount = evidence.Declarations.Tables.Count,
                    nativeRows = evidence.Declarations.Rows.Count, nativeDeclaredRows = evidence.Declarations.DeclaredRows,
                    unsupportedKeyRows = evidence.Declarations.UnsupportedRows, inDomainRows = evidence.Rows.Count,
                    evidence.CanonicalRows, evidence.NativeOnlyRows, excludedRows = evidence.ExcludedDeclarations.Count },
                corpusIdentityGroups = new
                {
                    scope = "pinned-genre2-cohort-only-not-global-uniqueness-or-native-winner-evidence",
                    rawTextRepeatedGroups = evidence.RawTextDuplicateGroups.Count,
                    templatePayloadRepeatedGroups = evidence.TemplatePayloadDuplicateGroups.Count,
                    initialHashRepeatedGroups = evidence.InitialHashDuplicateGroups.Count,
                    truncationCollisionGroups = evidence.TruncationCollisionGroups.Count,
                    byteFoldAliasGroups = evidence.ByteFoldAliasGroups.Count,
                    hashCollisionGroups = evidence.HashCollisionGroups.Count
                },
                storedComparisonStatus = stored.HasValue ? "exact-raw-tuple-equality-only" : "raw-tuple-not-representable-no-narrowing-performed",
                scriptFileExistence = SourceNativeItemUnprovenOutcome.Unknown,
                scriptRegistrationOrExecution = SourceNativeItemUnprovenOutcome.Unknown,
                laterFinalState = SourceNativeItemUnprovenOutcome.Unknown,
                nativeDuplicateOutcome = SourceNativeItemUnprovenOutcome.Unknown,
                selectedWinner = (object?)null, evidence.RuntimeEnabled,
                interpretation = "authored-script-field-bytes-and-conditional-initial-32-bit-hash-pattern-not-resolved-file-executable-lua-or-signed-script-id"
            };
        }
        else if (view == "usable-initial-writes")
        {
            var evidence = SourceNativeItemUsableInitialWriteConfiguration.Current;
            var parsed = evidence.Declarations.FindParsedDeclarations(new(genre, detail, particular));
            SourceNativeItemStoredKey? stored = genre <= 255 && detail <= 255 && particular <= 65535
                ? new((byte)genre, (byte)detail, (ushort)particular) : null;
            var storedRows = stored.HasValue ? evidence.Declarations.FindStoredDeclarations(stored.Value)
                : Array.Empty<SourceNativeItemTemplateKeyRow>();
            var parsedWrites = evidence.FindParsedDeclarations(new(genre, detail, particular));
            var storedWrites = stored.HasValue ? evidence.FindStoredDeclarations(stored.Value)
                : Array.Empty<SourceNativeItemUsableInitialWriteRow>();
            var excludedParsed = parsed.Where(r => evidence.ExcludedGenre2Declarations.Any(e => ReferenceEquals(e, r))).ToArray();
            var excludedStored = storedRows.Where(r => evidence.ExcludedGenre2Declarations.Any(e => ReferenceEquals(e, r))).ToArray();
            bool projectionAvailable = parsedWrites.Count > 0 || storedWrites.Count > 0;
            available = parsed.Count > 0 || storedRows.Count > 0 || canonical.Count > 0;
            result = new
            {
                evidenceScope = SourceNativeItemUsableInitialWriteConfiguration.EvidenceScope,
                precondition = SourceNativeItemUsableInitialWriteConfiguration.PinnedBytesAndSelectionPrecondition,
                exactParsedInitialWrites = parsedWrites, exactRepresentableStoredKey = stored,
                exactStoredInitialWrites = storedWrites, exactParsedDeclarations = parsed,
                exactStoredDeclarations = storedRows, excludedGenre2ParsedDeclarations = excludedParsed,
                excludedGenre2StoredDeclarations = excludedStored, canonicalCandidates = canonical,
                projectionAvailable,
                cohortStatus = projectionAvailable ? "matched-owned-usable-genre1-initial-write-evidence"
                    : excludedParsed.Length > 0 || excludedStored.Length > 0 ? "matched-excluded-genre2-source-declaration"
                    : available ? "source-declaration-outside-usable-genre1-projection" : "no-source-candidates-in-pinned-catalog",
                coverage = new { sourceTableDeclaredRows = evidence.SourceTable.Rows.Count,
                    inDomainRows = evidence.Rows.Count, excludedGenre2Rows = evidence.ExcludedGenre2Declarations.Count },
                storedComparisonStatus = stored.HasValue ? "exact-raw-tuple-equality-only" : "raw-tuple-not-representable-no-narrowing-performed",
                laterFinalState = SourceNativeItemUnprovenOutcome.Unknown,
                nativeDuplicateOutcome = SourceNativeItemUnprovenOutcome.Unknown,
                selectedWinner = (object?)null, evidence.RuntimeEnabled,
                interpretation = "initial-native-offsets-and-bits-not-gameplay-units-or-enabled-effects"
            };
        }
        else if (view == "native-initial-writes")
        {
            var evidence = SourceNativeItemBaseScalarInitialWriteConfiguration.Current;
            var native = evidence.Declarations;
            var parsed = native.FindParsedDeclarations(new(genre, detail, particular));
            SourceNativeItemStoredKey? stored = genre is >= 0 and <= 255 && detail is >= 0 and <= 255
                && particular is >= 0 and <= 65535 ? new((byte)genre, (byte)detail, (ushort)particular) : null;
            var storedRows = stored.HasValue ? native.FindStoredDeclarations(stored.Value)
                : Array.Empty<SourceNativeItemTemplateKeyRow>();
            result = new
            {
                evidenceScope = SourceNativeItemBaseScalarInitialWriteConfiguration.EvidenceScope,
                integerDomain = SourceNativeItemBaseScalarInitialWriteConfiguration.SupportedIntegerDomain,
                precondition = SourceNativeItemBaseScalarInitialWriteConfiguration.PinnedBytesAndSelectionPrecondition,
                exactParsedDeclarationWrites = parsed.Select(evidence.ForDeclaration).ToArray(),
                exactRepresentableStoredKey = stored,
                exactStoredDeclarationWrites = storedRows.Select(evidence.ForDeclaration).ToArray(),
                canonicalCandidates = canonical,
                coverage = new { tableCount = evidence.Tables.Count, declarationRows = evidence.Rows.Count,
                    evidence.InitialWriteRows, evidence.CanonicalInitialWriteRows, evidence.NativeOnlyInitialWriteRows,
                    evidence.UnsupportedKeyRows,
                    unsupportedKeyMeaning = "retained-by-owner-with-null-fields-not-queryable-by-a-valid-tuple" },
                storedComparisonStatus = stored.HasValue ? "exact-raw-tuple-equality-only" : "raw-tuple-not-representable-no-narrowing-performed",
                laterFamilyHelperPreservation = SourceNativeItemUnprovenOutcome.Unknown,
                nativeDuplicateOutcome = SourceNativeItemUnprovenOutcome.Unknown,
                itemAvailability = SourceNativeItemUnprovenOutcome.Unknown,
                selectedWinner = (object?)null, evidence.RuntimeEnabled,
                scalarMeaning = "conditional-initial-source-derived-writes-not-final-price-weight-or-item-state"
            };
            available = parsed.Count > 0 || storedRows.Count > 0 || canonical.Count > 0;
        }
        else if (view == "native-keys")
        {
            var native = SourceNativeItemTemplateKeyConfiguration.Current;
            var parsed = native.FindParsedDeclarations(new(genre, detail, particular));
            SourceNativeItemStoredKey? stored = genre is >= 0 and <= 255 && detail is >= 0 and <= 255
                && particular is >= 0 and <= 65535 ? new((byte)genre, (byte)detail, (ushort)particular) : null;
            var storedRows = stored.HasValue ? native.FindStoredDeclarations(stored.Value)
                : Array.Empty<SourceNativeItemTemplateKeyRow>();
            result = new
            {
                exactParsedDeclarations = parsed, exactRepresentableStoredKey = stored,
                exactStoredDeclarations = storedRows, canonicalCandidates = canonical,
                storedComparisonStatus = stored.HasValue ? "exact-raw-tuple-equality-only" : "raw-tuple-not-representable-no-narrowing-performed",
                nativeDuplicateOutcome = "Unknown", itemAvailability = "Unknown", selectedWinner = (object?)null
            };
            available = parsed.Count > 0 || storedRows.Count > 0 || canonical.Count > 0;
        }
        else
        {
            result = view == "raw" ? canonical : source.Restrictions.FindAll(key);
            available = canonical.Count > 0;
        }
        return Envelope(available ? "SourceDataAvailable" : "NotFoundInPinnedScope", available,
            new { genre, detail, particular }, view,
            new { sourceRepository = "balbalbal-tech/gs", sourceRevision = Revision,
                canonicalExpandedSha256 = SourceItemConfiguration.TrustedRawSha256,
                artifact = "config/item-configuration/all-source-items.v1.parts.json",
                embeddedResource = SourceItemConfiguration.ResourceName,
                coverage = source.Document.GetProperty("coverage") },
            new[] { "source-candidates-not-item-instances-or-availability", "no-native-duplicate-winner-selected",
                "equipment-use-grant-and-live-admission-not-evaluated" }, result);
    }
    private static object Task(string view, int id, string root)
    {
        View(view, "raw", "references", "finish-plan", "finish-item-links", "prize-targets", "scalar-prizes", "progress-declarations");
        var keys = new { table = "main", sourceTaskId = id };
        var provenance = new { sourceRepository = "balbalbal-tech/gs", sourceRevision = Revision,
            scope = "StarterStorySourceCatalogOriginalTablesOnlyNotAllGameTasks",
            resources = root, manifestSha256 = StarterStoryCatalog.ManifestSha256,
            artifact = "server-business/Online/StarterStory/Resources/source-task-configuration.v1.json.gz" };
        if (DefinitelyAbsent(root))
            return Envelope("BundleUnavailable", false, keys, view, provenance,
                new[] { "starter-story-resource-directory-absent" }, null);
        // Load verifies manifest, original bytes, row equality and source configuration.
        // Compile constructs descriptors only; returned admission definitions are not queried.
        var catalog = StarterStoryCatalog.Load(root).SourceAdmission
            ?? throw new InvalidDataException("starter_story_source_catalog_unavailable");
        var rows = catalog.SourceReferences.FindRows("main", id);
        object result;
        IEnumerable<string> diagnostics = new[] { "actor-task-state-inventory-experience-and-completion-unknown",
            "read-only-source-views-never-transaction-or-task-admission" };
        if (view == "raw") result = rows;
        else if (view == "references")
            result = catalog.SourceReferences.Tasks.Where(x => x.MainRow.Id == id).Select(x => new
            {
                x.MainRow, x.DialogRows,
                expressions = x.Expressions.Select(e => new { e.Phase, e.TargetTable, e.RawExpression,
                    e.SyntaxStatus, e.Tokens, e.SourceColumn, e.SyntaxTree }).ToArray()
            }).ToArray();
        else if (view == "progress-declarations")
        {
            // The cached catalog.ProgressSources uses EffectiveTables. Rebuild
            // only the immutable index from ORIGINAL Tables, never NEW overrides.
            var kill = GsKillTriggerCatalog.LoadFile(Path.Combine(root, "source-kill-trigger.v1.json"));
            var progress = new GsTaskProgressSourceIndex(catalog.Tables, kill);
            var tasks = catalog.SourceReferences.Tasks.Where(t => t.MainRow.Id == id).Select(t => new
            {
                t.MainRow,
                expressions = t.Expressions.Where(e => e.SourceColumn is 5 or 6 or 7 or 8).Select(e => new
                {
                    e.Phase, e.SourceColumn, e.TargetTable, e.RawExpression, syntax = e.SyntaxTree,
                    references = e.Tokens.Select((token, ordinal) => new
                    {
                        ordinal, sourceReference = token,
                        triggerDeclarations = e.TargetTable == "prize" ? token.CandidateRows.SelectMany(row =>
                            progress.TriggerReferences.Where(d => ReferenceEquals(d.PrizeRow, row))).ToArray()
                            : Array.Empty<GsTaskTriggerReference>(),
                        killerDeclarations = e.TargetTable == "condition" ? token.CandidateRows.SelectMany(row =>
                            progress.KillerConditions.Where(d => ReferenceEquals(d.ConditionRow, row))).ToArray()
                            : Array.Empty<GsTaskKillerSource>(),
                        selectedKillDefinition = (object?)null
                    }).ToArray()
                }).ToArray()
            }).ToArray();
            result = new
            {
                sourceTables = "original-pinned-Tables-not-EffectiveTables-or-runtime-progress",
                mainDocumentSha256 = GsTaskFinishSourceEvidence.MainSha256,
                conditionDocumentSha256 = GsTaskFinishSourceEvidence.ConditionSha256,
                prizeDocumentSha256 = GsTaskItemPrizeDeclarationIndex.SourceSha256,
                handlerDocumentSha256 = GsTaskPrizeTargetSourceIndex.HeadSha256,
                killSourceSha256 = GsKillTriggerCatalog.SourceSha256, killSourceGitBlob = GsKillTriggerCatalog.SourceGitBlob,
                tasks, catalogCounts = new { triggerDeclarations = progress.TriggerReferences.Count,
                    killerDeclarations = progress.KillerConditions.Count, killDefinitions = kill.Definitions.Count,
                    typeZeroTriggers = progress.TriggerReferences.Count(t => t.Type.Value == 0),
                    uniqueDefinitionLinks = progress.TriggerReferences.Count(t => t.Candidates.Count == 1),
                    ambiguousDefinitionLinks = progress.TriggerReferences.Count(t => t.Candidates.Count > 1),
                    unsupportedTypeTokens = progress.TriggerReferences.Count(t => t.Type.Value is null) },
                runtimeEnabled = false, transactionAuthority = false, currentProgressAvailable = false,
                referenceMeaning = "lexical-declarations-not-trigger-registration-kill-receipts-or-completion"
            };
            diagnostics = diagnostics.Concat(new[] { "no-NPC-scene-name-join-or-native-definition-winner",
                "no-task-temp-counter-state-read-or-runtime-trigger-ID",
                "check_kill-constant-return-is-not-kill-or-completion-proof" });
        }
        else if (view == "scalar-prizes")
        {
            var scalar = GsTaskScalarPrizeSourceIndex.Pinned(SourceBytes(root, "main"), SourceBytes(root, "prize"),
                BoundedTaskBytes(Path.Combine(root, "original", "script", "task", "global_task", "gtask_head.lua")),
                BoundedTaskBytes(Path.Combine(root, "original", "script", "lib", "globalfunctions.lua")),
                catalog.Tables["prize"]);
            result = new
            {
                scalar.MainDocumentSha256, scalar.PrizeDocumentSha256, scalar.HandlerDocumentSha256,
                scalar.HelperDocumentSha256, scalar.AmountDomain, scalar.DispatchReturnMeaning,
                scalar.RuntimeEnabled, scalar.TransactionAuthority, scalar.SyntheticFixture,
                tasks = scalar.FindTask(id), catalogDeclarationCount = scalar.Declarations.Count,
                catalogDeclarationScope = "five-scalar-prize-kinds-in-pinned-catalog-not-all-rewards"
            };
            diagnostics = diagnostics.Concat(new[] { "conditional-source-calls-not-awards-or-transactions",
                "Activity-no-active-grant-and-level-dependent-expressions-remain-explicit" });
        }
        else if (view == "prize-targets")
        {
            var targets = GsTaskPrizeTargetSourceIndex.Pinned(SourceBytes(root, "main"), SourceBytes(root, "prize"),
                BoundedTaskBytes(Path.Combine(root, "original", "script", "task", "global_task", "gtask_head.lua")));
            var tasks = targets.FindTask(id);
            result = new
            {
                targets.MainDocumentSha256, targets.PrizeDocumentSha256, targets.HandlerDocumentSha256,
                targets.RuntimeEnabled, targets.TransactionAuthority, targets.SyntheticFixture,
                targets.MissingTargetMeaning, tasks,
                catalogDeclarationCount = targets.Declarations.Count,
                catalogDeclarationScope = "all-TaskNext-and-Rand-prize-rows-in-pinned-catalog-not-all-task-chains"
            };
            diagnostics = diagnostics.Concat(new[] { "lexical-target-declarations-not-branch-reachability-or-task-acceptance",
                "no-random-draw-target-selection-or-probability-claim" })
                .Concat(tasks.SelectMany(t => t.Expressions).SelectMany(e => e.References)
                    .SelectMany(r => r.TargetDeclarations).SelectMany(d => d.Diagnostics));
        }
        else
        {
            var evidence = GsTaskFinishSourceEvidence.Pinned(SourceBytes(root, "main"), SourceBytes(root, "condition"));
            var plans = rows.Select(r => GsTaskFinishConsumptionPlan.Compile(r, catalog.SourceReferences, evidence)).ToArray();
            diagnostics = diagnostics.Concat(plans.SelectMany(p => p.Diagnostics));
            if (view == "finish-plan") result = plans.Select(Plan).ToArray();
            else
            {
                var prizes = GsTaskItemPrizeDeclarationIndex.Pinned(SourceBytes(root, "prize"), catalog.Tables["prize"]);
                result = plans.Select(p => Links(GsTaskFinishItemSourceLinks.Read(p, prizes))).ToArray();
            }
        }
        return Envelope(rows.Count == 0 ? "NotFoundInPinnedScope" : "SourceDataAvailable",
            rows.Count > 0, keys, view, provenance, diagnostics, result);
    }
    private static byte[] SourceBytes(string root, string table)
    {
        // The parent loader has authenticated these files. The finish readers also
        // authenticate their own complete bytes; never use fixture mode.
        string path = Path.Combine(root, "original", "settings", "gtask", "gtask_" + table + ".txt");
        return BoundedTaskBytes(path);
    }
    private static byte[] BoundedTaskBytes(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (stream.Length is < 1 or > GsTaskFinishSourceEvidence.MaximumSourceBytes)
            throw new InvalidDataException("task_finish_source_byte_budget");
        byte[] bytes = new byte[(int)stream.Length]; stream.ReadExactly(bytes);
        if (stream.ReadByte() != -1) throw new InvalidDataException("task_finish_source_bytes_changed");
        return bytes;
    }
    private static object Plan(GsTaskFinishConsumptionPlan plan) => new
    {
        plan.MainRow, plan.RawExpression, root = Node(plan.Root), plan.Occurrences,
        plan.Diagnostics, plan.Supported, plan.RuntimeEnabled, plan.TransactionAuthority
    };
    private static object? Node(GsTaskFinishNode? node) => node switch
    {
        null => null,
        GsTaskFinishEmptyTrue => new { kind = nameof(GsTaskFinishEmptyTrue) },
        GsTaskFinishLeaf leaf => new { kind = nameof(GsTaskFinishLeaf), leaf.Occurrence },
        GsTaskFinishBinary binary => new { kind = nameof(GsTaskFinishBinary), binary.IsAnd,
            left = Node(binary.Left), right = Node(binary.Right) },
        _ => throw new InvalidDataException("unknown_finish_plan_node")
    };
    private static object Links(GsTaskFinishItemSourceLinks links) => new
    {
        sourcePlan = Plan(links.SourcePlan), links.ItemCorpus, links.RuntimeEnabled, links.TransactionAuthority,
        links.MissingCanonicalMeaning, links.MissingNativeMeaning, links.MissingPrizeMeaning,
        prizeDeclarations = new { links.PrizeDeclarations.DocumentSha256, links.PrizeDeclarations.SyntheticFixture,
            links.PrizeDeclarations.RuntimeEnabled, links.PrizeDeclarations.TransactionAuthority,
            totalCount = links.PrizeDeclarations.Declarations.Count,
            links.PrizeDeclarations.UnsupportedDeclarations },
        items = links.Items.Select(x => new { x.SourceOccurrence, x.RawTuple, x.ExactCanonicalCandidates,
            x.ExactParsedInitializerDeclarations, x.ExactRawToStoredComparisonKey, x.ExactRawToStoredInitializerDeclarations,
            matchingPrizeSourceDeclarations = x.MatchingPrizeSourceDeclarations.Select(p => new { p.SourceRow,
                p.RawArguments, p.RawArgumentTokens, p.RawTail, p.Status, p.RawTuple, p.DeclaredQuantity, p.Reason,
                p.RuntimeEnabled, p.TransactionAuthority, p.Availability }).ToArray(),
            x.CanonicalCardinality, x.NativeParsedCardinality, x.NativeStoredEqualityCardinality, x.PrizeDeclarationCardinality,
            x.StoredEqualityMeaning, x.RuntimeEnabled, x.TransactionAuthority, x.ActualAvailability }).ToArray()
    };
    private static object Npc(string view, string key, string root)
    {
        View(view, "raw", "behavior", "skill-references", "signed-slots", "native-seeds", "combat-seeds", "motion-seeds", "lifecycle-seeds", "script-initial-hash");
        if (!System.Text.RegularExpressions.Regex.IsMatch(key, @"\Anpcs:[0-9a-f]{64}:[1-9][0-9]{0,9}:[0-9a-f]{64}\z", System.Text.RegularExpressions.RegexOptions.CultureInvariant)
            || !int.TryParse(key.Split(':')[2], NumberStyles.None, CultureInfo.InvariantCulture, out int line) || line < 2)
            throw new ArgumentException("expected_exact_npcs_source_row_key");
        var keys = new { sourceRowId = key };
        var provenance = new { sourceRepository = "balbalbal-tech/gs", sourceRevision = Revision,
            scope = "SourceNpcTemplatesNotCombatEnemyClassification", configRoot = root,
            manifestPath = "source-monster-authoring/manifest.json", manifestSha256 = NpcManifest,
            supplementPath = NpcSupplementPath, supplementReceiptPath = NpcReceiptPath, supplementReceiptSha256 = NpcReceipt };
        string directory = Path.Combine(root, "source-monster-authoring");
        if (DefinitelyAbsent(directory)
            && DefinitelyAbsent(Path.Combine(root, NpcSupplementPath)) && DefinitelyAbsent(Path.Combine(root, NpcReceiptPath)))
            return Envelope("BundleUnavailable", false, keys, view, provenance,
                new[] { "npc-authoring-and-supplement-bundle-absent" }, null);
        var catalog = SourceMonsterConfiguration.Load(new(Path.Combine(directory, "manifest.json"), NpcManifest,
            Path.Combine(root, NpcSupplementPath), Path.Combine(root, NpcReceiptPath), NpcReceipt));
        if (!catalog.Templates.ContainsKey(key))
            return Envelope("NotFoundInPinnedScope", false, keys, view, provenance,
                new[] { "source-row-key-not-in-pinned-template-catalog" }, null);
        object result = view switch
        {
            "raw" => catalog.RequireTemplate(key),
            "behavior" => catalog.ReadBehavior(key),
            "skill-references" => catalog.ReadTemplateSkills(key),
            "signed-slots" => SourceMonsterSkillSelectionProjection.ReadTemplate(catalog, key),
            "native-seeds" => SourceMonsterTemplateSeeds.ReadTemplate(catalog, key),
            "combat-seeds" => SourceMonsterCombatSeeds.ReadTemplate(catalog, key),
            "motion-seeds" => SourceMonsterMotionSeeds.ReadTemplate(catalog, key),
            "lifecycle-seeds" => SourceMonsterLifecycleSeeds.ReadTemplate(catalog, key),
            "script-initial-hash" => SourceMonsterScriptInitialHash.ReadTemplate(catalog, key),
            _ => throw new ArgumentException("unsupported_read_only_view")
        };
        return Envelope("SourceDataAvailable", true, keys, view, provenance,
            new[] { "source-npc-row-not-combat-enemy-classification", "current-actor-state-and-ownership-unknown",
                "no-selection-rng-cast-or-live-admission-evaluated" }, result);
    }
    private static object Placement(string view, int mapId, string originKey, string root)
    {
        View(view, "raw", "script");
        var match = System.Text.RegularExpressions.Regex.Match(originKey,
            @"\Ags:([1-9][0-9]{0,9}):[0-9a-f]{64}:[0-9a-f]{64}:(0|[1-9][0-9]{0,9}):(0|[1-9][0-9]{0,9})\z",
            System.Text.RegularExpressions.RegexOptions.CultureInvariant);
        if (!match.Success || Number(match.Groups[1].Value) != mapId)
            throw new ArgumentException("expected_exact_gs_placement_origin_key_and_matching_map_id");
        _ = Nonnegative(match.Groups[2].Value); _ = Nonnegative(match.Groups[3].Value);
        var keys = new { sourceGsMapId = mapId, originKey };
        var provenance = new { sourceRepository = "balbalbal-tech/gs", sourceRevision = Revision,
            scope = "SourceNpcPlacementNotRuntimeSpawnOrCombatEnemy", configRoot = root,
            manifestPath = "source-monster-authoring/manifest.json", manifestSha256 = NpcManifest,
            supplementPath = NpcSupplementPath, supplementReceiptPath = NpcReceiptPath, supplementReceiptSha256 = NpcReceipt };
        string directory = Path.Combine(root, "source-monster-authoring");
        if (DefinitelyAbsent(directory)
            && DefinitelyAbsent(Path.Combine(root, NpcSupplementPath)) && DefinitelyAbsent(Path.Combine(root, NpcReceiptPath)))
            return Envelope("BundleUnavailable", false, keys, view, provenance,
                new[] { "npc-authoring-and-supplement-bundle-absent" }, null);
        var catalog = SourceMonsterConfiguration.Load(new(Path.Combine(directory, "manifest.json"), NpcManifest,
            Path.Combine(root, NpcSupplementPath), Path.Combine(root, NpcReceiptPath), NpcReceipt));
        SourceMonsterPlacementConfiguration? placement = catalog.Maps.TryGetValue(mapId, out var map)
            ? map.Placements.SingleOrDefault(p => p.OriginKey == originKey) : null;
        if (placement is null)
            return Envelope("NotFoundInPinnedScope", false, keys, view, provenance,
                new[] { "source-placement-origin-not-in-pinned-map-catalog" }, null);
        object result = view == "raw" ? placement : catalog.ReadPlacementScript(mapId, originKey);
        return Envelope("SourceDataAvailable", true, keys, view, provenance,
            new[] { "source-placement-not-runtime-spawn-or-combat-enemy", "source-placement-status-and-template-candidates-retained",
                "script-reference-not-script-execution", "current-world-and-live-admission-not-evaluated" }, result);
    }

}
