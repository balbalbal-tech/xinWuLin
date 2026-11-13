using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;
using ManagedAssemblyEvidence;

internal static class Program
{
    private static readonly List<object> Checks = new();
    private static void Need(bool ok, string label) { if (!ok) throw new InvalidDataException(label); }
    private static void Pass(string label, object? evidence = null) => Checks.Add(new { label, evidence });

    public static int Main(string[] args)
    {
        try
        {
            Need(args.Length == 2, "usage: probe <explicit-new-probe-dll> <fresh-work-directory>");
            string declaredPath = args[0], work = args[1];
            Need(Path.IsPathFullyQualified(declaredPath) && Path.GetFullPath(declaredPath) == declaredPath, "input_path");
            Need(Path.IsPathFullyQualified(work) && Path.GetFullPath(work) == work && !Directory.Exists(work) && !File.Exists(work), "fresh_work");
            byte[] initial = IdentityInspector.ReadBounded(declaredPath);
            Assembly host = typeof(Program).Assembly;
            var raw = IdentityInspector.ReadRaw(initial);
            Need(host.FullName == raw.FullName && host.ManifestModule.ModuleVersionId == raw.Mvid, "host_vs_declared_control");
            string loadInputSha = IdentityInspector.Sha(initial);
            DeclaredFile contract = new(declaredPath, initial.Length, loadInputSha, raw.FullName, raw.Mvid);
            Directory.CreateDirectory(work);
            string copyPath = Path.Combine(work, "declared-copy.dll");
            using (FileStream copy = new(copyPath, FileMode.CreateNew, FileAccess.Write, FileShare.None)) copy.Write(initial);

            AssemblyLoadContext streamContext = new("identity-stream-probe", isCollectible: true);
            AssemblyLoadContext pathContext = new("identity-path-probe", isCollectible: true);
            try
            {
                Assembly streamLoaded;
                using (MemoryStream input = new(initial, writable: false))
                    streamLoaded = streamContext.LoadFromStream(input);
                Assembly pathLoaded = pathContext.LoadFromAssemblyPath(declaredPath);
                Need(streamLoaded.Location == "", "stream_location_is_empty");
                Pass("stream_location_is_empty", new { actual_location = streamLoaded.Location });
                Evidence first = IdentityInspector.Inspect(streamLoaded, contract);
                Need(first.LoadedLocationEmpty && !first.DiskHashIsLoadedMemoryHash && !first.MappedBackingPathProven, "stream_evidence_boundary");
                Pass("stream_loaded_metadata_and_explicit_disk", first);
                Evidence fromPath = IdentityInspector.Inspect(pathLoaded, contract);
                Need(fromPath.LoadedLocation == declaredPath && !fromPath.LoadedLocationEmpty, "path_location");
                Pass("path_loaded_location_matches_explicit_disk", fromPath);
                Evidence fromCopy = IdentityInspector.Inspect(streamLoaded, contract with { Path = copyPath });
                Need(fromCopy.DeclaredFilePath == copyPath && fromCopy.LoadedLocationEmpty, "copy_path_not_guessed");
                Pass("empty_location_requires_explicit_file_not_backing_claim", fromCopy);

                void Reject(string label, Assembly assembly, DeclaredFile bad, string code)
                {
                    try { IdentityInspector.Inspect(assembly, bad); }
                    catch (IdentityFailure error)
                    {
                        Need(error.Code == code, label + "_error_code");
                        Need(error.Evidence.LoadedFullName == assembly.FullName
                            && error.Evidence.LoadedMvid == assembly.ManifestModule.ModuleVersionId
                            && error.Evidence.LoadedLocation == assembly.Location
                            && !error.Evidence.DiskHashIsLoadedMemoryHash, label + "_loaded_facts_preserved");
                        Pass(label, new { code = error.Code, evidence = error.Evidence }); return;
                    }
                    throw new InvalidDataException(label + "_unexpectedly_accepted");
                }
                Reject("wrong_declared_hash", streamLoaded, contract with { Sha256 = new string('0', 64) }, "disk_sha_mismatch");
                Reject("wrong_expected_mvid", streamLoaded, contract with { Mvid = Guid.Empty }, "loaded_mvid_mismatch");
                Reject("wrong_expected_full_name", streamLoaded, contract with { FullName = "Wrong, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null" }, "loaded_full_name_mismatch");
                Reject("nonempty_location_cannot_use_alternate_file", pathLoaded, contract with { Path = copyPath }, "loaded_location_differs");
                Reject("missing_explicit_file", streamLoaded, contract with { Path = Path.Combine(work, "missing.dll") }, "declared_file_unreadable_or_invalid");
                Reject("relative_explicit_path", streamLoaded, contract with { Path = "declared-copy.dll" }, "declared_path_not_absolute");
                Reject("noncanonical_explicit_path", streamLoaded, contract with { Path = work + "/./declared-copy.dll" }, "declared_path_not_canonical");
                Reject("zero_expected_size", streamLoaded, contract with { Bytes = 0 }, "expected_size_bound");
                Reject("too_large_expected_size", streamLoaded, contract with { Bytes = IdentityInspector.MaximumFileBytes + 1L }, "expected_size_bound");
                Reject("wrong_expected_length", streamLoaded, contract with { Bytes = initial.Length + 1L }, "disk_size_mismatch");
                Reject("malformed_expected_sha", streamLoaded, contract with { Sha256 = "not-a-hash" }, "expected_sha_format");

                string invalidPath = Path.Combine(work, "not-a-pe.dll");
                byte[] invalid = new byte[] { 0, 1, 2, 3 };
                using (FileStream file = new(invalidPath, FileMode.CreateNew, FileAccess.Write, FileShare.None)) file.Write(invalid);
                Reject("matching_hash_does_not_make_invalid_pe_valid", streamLoaded,
                    contract with { Path = invalidPath, Bytes = invalid.Length, Sha256 = IdentityInspector.Sha(invalid) },
                    "declared_file_unreadable_or_invalid");

                // The loaded assembly does not change when this independently declared file changes.
                using (FileStream file = new(copyPath, FileMode.Append, FileAccess.Write, FileShare.None)) file.WriteByte(0x42);
                Reject("post_load_disk_change_rejected_by_original_contract", streamLoaded,
                    contract with { Path = copyPath }, "disk_size_mismatch");
                byte[] changed = IdentityInspector.ReadBounded(copyPath);
                Evidence changedAccepted = IdentityInspector.Inspect(streamLoaded,
                    contract with { Path = copyPath, Bytes = changed.Length, Sha256 = IdentityInspector.Sha(changed) });
                Need(changedAccepted.DeclaredFileSha256 != loadInputSha && changedAccepted.LoadedMvid == raw.Mvid
                    && !changedAccepted.DiskHashIsLoadedMemoryHash && !changedAccepted.MappedBackingPathProven,
                    "different_disk_hash_same_metadata_is_not_loaded_image_proof");
                Pass("changed_declared_file_can_match_metadata_without_proving_loaded_bytes", changedAccepted);
                Need(IdentityInspector.Sha(IdentityInspector.ReadBounded(declaredPath)) == loadInputSha
                    && IdentityInspector.Sha(initial) == loadInputSha, "original_and_load_input_unchanged");
                Pass("original_declared_file_and_supplied_stream_bytes_unchanged");
                Need(Checks.Count == 19, "exact_check_count");
                Console.WriteLine(JsonSerializer.Serialize(new
                {
                    schema = "managed-assembly-evidence-checks-v1", status = "PASS", checks = Checks,
                    load_input_sha256 = loadInputSha, load_input_bytes = initial.Length,
                    load_input_hash_is_loaded_memory_hash = false,
                    loaded_memory_image_hash_proven = false, mapped_backing_path_proven = false,
                    native16_or_Godot_executed = false,
                    scope = "new ordinary unsigned managed fixture identity semantics only; not production/native evidence"
                }));
                return 0;
            }
            finally
            {
                streamContext.Unload(); pathContext.Unload();
                // Requesting unload is not a claim of GC collection or native resource cleanup.
            }
        }
        catch (Exception error)
        {
            Console.WriteLine(JsonSerializer.Serialize(new { schema = "managed-assembly-evidence-checks-v1",
                status = "FAIL", checks = Checks, error = error.ToString(), native16_or_Godot_executed = false }));
            return 1;
        }
    }
}
