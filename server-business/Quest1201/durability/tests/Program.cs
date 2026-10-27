using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using XinWuLin.NewQuest1201.Persistence.Durability;

if (args.Length != 1) throw new ArgumentException("One new isolated fixture directory is required.");
string root = Path.GetFullPath(args[0]);
if (Directory.Exists(root)) throw new InvalidOperationException("No fixture reuse; preserve evidence.");
QuestStoreDurability.EnsureSupportedRoot(root);
Directory.CreateDirectory(root);
var rows = new List<object>(); int count = 0, failed = 0;
void Test(string name, Action action) { count++; try { action(); rows.Add(new { name, status = "PASS" }); } catch (Exception ex) { failed++; rows.Add(new { name, status = "FAIL", detail = ex.ToString() }); } }
void Check(bool value, string message = "assertion_failed") { if (!value) throw new Exception(message); }
void Reject(Action action) { bool rejected = false; try { action(); } catch (Exception ex) when (ex is IOException or InvalidDataException or ArgumentException or PlatformNotSupportedException) { rejected = true; } Check(rejected, "expected_rejection"); }
void Write(string path, string text) { using var f = QuestStoreDurability.OpenFile(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, FileOptions.WriteThrough); f.Write(Encoding.UTF8.GetBytes(text)); f.Flush(true); }
Test("contract_actual_OS_only", () => Check(QuestStoreDurability.ContractId == (OperatingSystem.IsLinux() ? QuestStoreDurability.LinuxContractId : QuestStoreDurability.WindowsContractId)));
Test("Windows_flags_exactly_write_through_no_replace_no_copy", () => Check(QuestStoreDurability.WindowsMoveFlags == 8 && (QuestStoreDurability.WindowsMoveFlags & 7) == 0));
string[] valid = { @"C:\Users\Example\Quest1201", @"c:\新侠客\fresh", @"Z:\", @"D:\file.with.dots\normal.json" };
foreach (string path in valid) Test("Windows_lexical_accept_" + path, () => QuestStoreDurability.ValidateWindowsLexicalPath(path));
string[] invalid = { "", "relative", @"C:relative", @"\\server\share\save", @"\\?\C:\save", @"\\.\C:\save", "C:/save", @"C:\save:stream", @"C:\save\..\escape", @"C:\save\.\child", @"C:\save\\child", @"C:\save\", "C:\\save.", "C:\\save ", @"C:\NUL", @"C:\con.txt", @"C:\COM1", @"C:\LPT9.log", @"C:\COM¹", "C:\\save\0", "C:\\" + new string('a', 257) };
foreach (string path in invalid) Test("Windows_lexical_reject_" + path, () => Reject(() => QuestStoreDurability.ValidateWindowsLexicalPath(path)));
Test("relative_root_rejected", () => Reject(() => QuestStoreDurability.EnsureSupportedRoot("relative")));
Test("filesystem_root_rejected", () => Reject(() => QuestStoreDurability.EnsureSupportedRoot(Path.GetPathRoot(root)!)));
string profile = Path.Combine(root, "fresh");
Test("prepare_new_root", () => { QuestStoreDurability.PrepareNewDirectory(profile); Check(Directory.Exists(profile)); });
Test("ensure_does_not_create_missing_root", () => { var p = Path.Combine(root, "not-created"); QuestStoreDurability.EnsureSupportedRoot(p); Check(!Directory.Exists(p)); });
Test("sync_existing_directory", () => QuestStoreDurability.SyncDirectory(profile));
Test("sync_missing_directory_rejected", () => Reject(() => QuestStoreDurability.SyncDirectory(Path.Combine(root, "missing"))));
string file = Path.Combine(profile, "state.json");
Test("create_new_flush_read_exact", () => { Write(file, "frozen source bytes"); using var read = QuestStoreDurability.OpenFile(file, FileMode.Open, FileAccess.Read, FileShare.Read); using var reader = new StreamReader(read); Check(reader.ReadToEnd() == "frozen source bytes"); });
Test("CreateNew_existing_rejected_preserves_bytes", () => { Reject(() => Write(file, "BAD")); Check(File.ReadAllText(file) == "frozen source bytes"); });
Test("destructive_Create_rejected", () => { Reject(() => QuestStoreDurability.OpenFile(file, FileMode.Create, FileAccess.Write, FileShare.None).Dispose()); Check(File.ReadAllText(file) == "frozen source bytes"); });
Test("DeleteOnClose_rejected", () => { Reject(() => QuestStoreDurability.OpenFile(file, FileMode.Open, FileAccess.Read, FileShare.Read, FileOptions.DeleteOnClose).Dispose()); Check(File.Exists(file)); });
Test("exclusive_lease_second_handle_rejected", () => { string path = Path.Combine(profile, "quest1201.lease"); using var lease = QuestStoreDurability.OpenFile(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None); Reject(() => QuestStoreDurability.OpenFile(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None).Dispose()); });
Test("move_same_dir_preserves_bytes", () => { string src = Path.Combine(profile, "pending-a"), dst = Path.Combine(profile, "commit-a"); Write(src, "commit-a-value"); QuestStoreDurability.MoveNoReplace(src, dst); QuestStoreDurability.SyncDirectory(profile); Check(!File.Exists(src) && File.ReadAllText(dst) == "commit-a-value"); });
Test("move_no_replace_preserves_both", () => { string src = Path.Combine(profile, "pending-b"), dst = Path.Combine(profile, "commit-b"); Write(src, "new"); Write(dst, "old"); Reject(() => QuestStoreDurability.MoveNoReplace(src, dst)); Check(File.ReadAllText(src) == "new" && File.ReadAllText(dst) == "old"); });
Test("move_same_path_rejected", () => { Reject(() => QuestStoreDurability.MoveNoReplace(file, file)); Check(File.ReadAllText(file) == "frozen source bytes"); });
Test("move_other_directory_rejected", () => { string dst = Path.Combine(root, "wrong-parent.json"); Reject(() => QuestStoreDurability.MoveNoReplace(file, dst)); Check(File.Exists(file) && !File.Exists(dst)); });
Test("directory_as_source_rejected", () => Reject(() => QuestStoreDurability.MoveNoReplace(profile, Path.Combine(root, "moved-dir"))));
Test("root_is_file_rejected", () => Reject(() => QuestStoreDurability.EnsureSupportedRoot(file)));
if (OperatingSystem.IsLinux())
{
    Test("Linux_new_root_0700", () => Check(File.GetUnixFileMode(profile) == (UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute)));
    Test("Linux_new_file_0600", () => Check(File.GetUnixFileMode(file) == (UnixFileMode.UserRead | UnixFileMode.UserWrite)));
    Test("Linux_ancestor_symlink_rejected", () => { string link = Path.Combine(root, "ancestor-link"); Directory.CreateSymbolicLink(link, profile); Reject(() => QuestStoreDurability.EnsureSupportedRoot(Path.Combine(link, "save"))); });
    Test("Linux_file_symlink_rejected", () => { string link = Path.Combine(profile, "state-link"); File.CreateSymbolicLink(link, file); Reject(() => QuestStoreDurability.OpenFile(link, FileMode.Open, FileAccess.Read, FileShare.Read).Dispose()); });
    Test("Linux_dangling_symlink_rejected", () => { string link = Path.Combine(root, "dangling-link"); File.CreateSymbolicLink(link, Path.Combine(root, "missing-target")); Reject(() => QuestStoreDurability.PrepareNewDirectory(link)); Check(new FileInfo(link).LinkTarget is not null); });
    Test("Linux_destination_symlink_rejected", () => { string src = Path.Combine(profile, "pending-c"), dst = Path.Combine(profile, "commit-link"); Write(src, "new"); File.CreateSymbolicLink(dst, file); Reject(() => QuestStoreDurability.MoveNoReplace(src, dst)); Check(File.Exists(src) && File.ReadAllText(file) == "frozen source bytes"); });
}
Console.WriteLine(JsonSerializer.Serialize(new { schemaVersion = 1, actualOS = RuntimeInformation.OSDescription, actualContract = QuestStoreDurability.ContractId, windowsNativeExecution = OperatingSystem.IsWindows() ? "EXECUTED_ONLY_ON_THIS_REAL_WINDOWS_OS" : "NOT_RUN", powerLossTesting = "NOT_RUN_NOT_CLAIMED", passed = count - failed, failed, fixtureDirectory = root, tests = rows }, new JsonSerializerOptions { WriteIndented = true }));
return failed == 0 ? 0 : 1;
