# Quest1201 OS durability primitives — explicit Windows process-crash scope

Status: .NET 8 compilation and **50/50 Linux + pure lexical/flag checks PASS**. Actual Windows NTFS/native execution: **NOT_RUN**. No user computer, engine, old save, account, service, privilege or system configuration was touched. Fixtures remain isolated and are excluded from publication. This package supplies storage primitives, not an independently proven transaction engine.

## Contract and supported roots

| Actual OS | Hard contract ID | Operation boundary |
|---|---|---|
| Linux | `Linux-dir-fsync-v1` | New file flush(true), no-replace same-directory publication, actual directory fsync. Existing parent store recovery tests are separate. |
| Windows | `Windows-NTFS-process-crash-v1` | New file flush(true), no-replace same-directory MoveFileExW with WRITE_THROUGH. **Only process termination/restart while OS remains running**; no directory-flush/power-loss guarantee. Implementation compiled; native execution not yet tested. |
| Other | rejected | No fallback, OS spoofing, backend override or silent migration. |

Windows roots must be absolute drive-letter paths on a `DRIVE_FIXED` volume whose filesystem reports `NTFS`; UNC, remote/removable/RAM drives, device/extended path namespaces, ADS, dot segments, reserved device components, trailing dot/space, duplicate separators and paths of 260 or more UTF-16 units are rejected. Drive type/filesystem are checked before any root/file ancestor attribute I/O, so a rejected mapped network drive is not traversed first. Every existing root/file ancestor is checked for reparse points; symbolic links, junctions and mounted-folder redirections are rejected. Missing roots may be validated without creation. A failed volume query is fatal, not treated as permission to continue.

The private/trusted **parent directory is a caller prerequisite**. Windows creates using default ACL inheritance; this helper does not inspect whether that ACL is user-private and does not repair or change parent/system ACLs. Linux creates requested directories with owner-only mode and sets the save root to 0700; new files use 0600. Existing parent modes are unchanged. Path preflight checks are not a race-proof sandbox against an attacker concurrently replacing ancestors; neither hard-link attacks nor malicious same-user mutation are covered. The application must keep its save directory under its own trusted control.

## Stable API

Project `QuestStoreDurability.csproj`, namespace `XinWuLin.NewQuest1201.Persistence.Durability`:

```csharp
public static string ContractId { get; }
public static void EnsureSupportedRoot(string root);
public static void PrepareNewDirectory(string root);
public static FileStream OpenFile(string path, FileMode mode,
    FileAccess access, FileShare share, FileOptions options = FileOptions.None);
public static void SyncDirectory(string path);
public static void MoveNoReplace(string src, string dst);
```

- `EnsureSupportedRoot`: validate only; no automatic creation/import.
- `PrepareNewDirectory`: create root with backend permissions. The aggregate store must first enforce fresh/empty and exclusive lease; this helper alone is not that protocol.
- `OpenFile` only accepts `(CreateNew, Write, None)`, `(OpenOrCreate, ReadWrite, None)` for the lease, or `(Open, Read, Read/None)` for recovery. Options are limited to None/WriteThrough/SequentialScan. Destructive Create/Truncate, Append and DeleteOnClose are rejected. The caller must call **Flush(true)** before publication; the helper does not silently claim disposal is equivalent.
- `MoveNoReplace`: requires a source file and same parent directory; refuses same source/destination. Windows flags are exactly `0x8`: no replacement, cross-volume copy, deferred deletion or registry operation. A pre-existing target fails without overwriting either source or target. This method does not promise a directory fsync.
- `SyncDirectory`: Linux opens the actual directory with O_DIRECTORY/O_NOFOLLOW/O_CLOEXEC and calls fsync; failures propagate. Windows validates path and directory then deliberately performs **no directory flush**. Its name is compatibility for the shared algorithm, not a Windows power-loss claim.
- Backend mismatch must be rejected by the store's hard-pinned `durabilityContract` marker. Do not rename a contract or import Linux snapshots on Windows as a migration. Backup bytes remain portable evidence, not automatically openable saves.

Keep the store's fault latch and unknown-commit outcome behavior: an I/O error after publication may have committed; do not return a rollback claim or blindly award again. The helper does not reconcile receipts, allocate XP, mutate inventory, or grant UI execution capabilities.

## Official source facts and explicit inference limit

- [.NET Flush(Boolean)](https://learn.microsoft.com/en-us/dotNet/API/system.io.filestream.flush?view=net-8.0) documents flushing buffered file data, including intermediate buffers, when true. This is not evidence that a later directory rename has its own Windows power-loss durability.
- [MoveFileExW](https://learn.microsoft.com/en-us/windows/win32/api/winbase/nf-winbase-movefileexw) defines WRITE_THROUGH as 8, REPLACE_EXISTING as 1 and COPY_ALLOWED as 2. The detailed flush statement concerns moves performed as copy-and-delete. We **do not infer a same-volume rename power-loss guarantee**, or Windows test success, from this documentation.
- [.NET FileMode](https://learn.microsoft.com/en-us/dotnet/api/system.io.filemode?view=net-7.0) defines CreateNew as refusing an existing destination; Create can overwrite. [FileShare](https://learn.microsoft.com/en-au/dotnet/api/system.io.fileshare?view=net-7.0) defines None as declining sharing.
- [GetDriveTypeW](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-getdrivetypew) distinguishes fixed value 3 from remote value 4; [GetVolumeInformationW](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-getvolumeinformationw) returns the volume filesystem name. These checks deliberately admit a narrower target than all Windows filesystems.
- [File security](https://learn.microsoft.com/en-us/windows/win32/fileio/file-security-and-access-rights) documents default ACL inheritance for new objects, not for rename/move; [reparse points](https://learn.microsoft.com/en-us/windows/win32/fileio/reparse-points) can redirect filesystem behavior. The helper neither changes ACLs nor claims inherited ACLs are necessarily private.
- [UnixCreateMode](https://learn.microsoft.com/en-us/dotnet/api/system.io.filestreamoptions.unixcreatemode?view=net-10.0) is a Unix creation property whose setter is unsupported on Windows. It is set only in the actual Linux branch for creation modes. Linux and Windows native calls are guarded by actual OS checks.

## Reproduce and outstanding Windows acceptance

Linux: `DOTNET=/path/to/dotnet ./run-tests.sh` uses the common parent build lock and isolated retained fixtures. No package download is needed (parent NuGet.Config clears sources). Results: `results/build.log`, `results/tests.json`.

Windows (**not run here**), with .NET 8 already installed and a deliberately chosen new path under a trusted local fixed NTFS parent:

```powershell
dotnet build .\tests\QuestStoreDurability.Tests.csproj --configfile ..\NuGet.Config --nologo -m:1 --disable-build-servers -p:UseSharedCompilation=false
dotnet ..\build-artifacts\bin\QuestStoreDurability.Tests\Debug\net8.0\QuestStoreDurability.Tests.dll 'C:\Users\YOUR_USER\PrivateQuestTests\new-unique-fixture'
```

Do not run concurrent builds in the shared output directory. The generic suite exercises no-replace/CreateNew/exclusive lease/readback on the actual OS; pure Windows lexical checks on Linux are **not native Windows tests**. Still pending on actual Windows: native no-replace/lease execution, denied/remote/non-NTFS/reparse cases, full store+authority crash-point subprocess recovery and the Host loopback restart suite. No Windows acceptance or gameplay claim may be made until those results exist. Power-loss/OS crash/hardware failure are not part of this contract even after such tests pass.
