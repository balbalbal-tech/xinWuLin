# Bounded NEW task configuration consumption

## Reproduced defect

The previous ReadBounded checked FileInfo.Length and then separately opened File.ReadAllBytes. The actual pre-change Host `469107a65a77254250866a78ba914a4ec61bee8163b8780238bc9e1b2bf93c03` returned 4,000,000 bytes from a private concurrently resized configuration file despite its declared 2,000,000-byte maximum. `old-host-overbudget-repro.json` preserves the actual Host observation (992 attempts, 67ms); only the private reader and private file ran, not task services. No race stress was continued after diagnosis.

## Minimal correction

GsTaskSourceCatalog.ReadBounded now opens one FileStream and passes that same opened stream to a private bounded reader. It captures Length once, checks 2..2,000,000, allocates exactly that captured length, calls ReadExactly, and reads one additional byte only to confirm EOF. Later Length values never control allocation. Truncation and observed growth yield `task_configuration_changed`; other IO/access failures retain existing caller handling. Initial size failures retain `task_configuration_budget`.

Both task-runtime-bindings.json and optional task-content-overrides.json use this real consumer. Stable valid bytes, identity construction, row order, references, action/condition values, whole-task admission and original/effective separation are unchanged. This is NEW host configuration safety, not original GS semantics, initialization, reward handling, live migration or Item capability expansion.

The guarantee is bounded consumption and detection of the observed length discrepancy. It is NOT atomicity of same-length concurrent rewrites, proof of unchanged path identity, or a complete cross-platform symbolic-link-race solution.

## Focused verification

Component build: zero warnings/errors. Six file-size boundary cases (0,1,2,1,999,999,2,000,000,2,000,001) match old acceptance and stable bytes. A private controlled MemoryStream exercises one growth and one truncation deterministically through the actual new private stream helper; each verifies exactly one Length observation. This is deliberately not described as an actual concurrent-filesystem check of the new code. Default/valid-override/restored-default full catalog snapshots equal the old Host, including identity, source/effective rows, diagnostics, definition/reserve/action/condition values. Existing optional-directory/access diagnostics are unchanged.

No accept/finish, grant, service, user save, gameplay, Lua or original GS execution occurred. Actual integrated Host build remains parent integration work; historical component/proof packets are not rewritten.

```sh
dotnet build tools/task-bounded-config-read/TaskBoundedConfigRead.csproj -c Release -p:BaselineHostDirectory=/absolute/stable/pre-change/host/output
dotnet tools/task-bounded-config-read/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll /absolute/source/root /absolute/private/fixture/parent
```

The thin check deliberately compiles the changed catalog and three unchanged row helpers, with explicit HintPath-first baseline DLL resolution. `TaskSourceDirectory` can select an isolated four-file source directory. It does not compile ActiveSkills or alter GS35. Generated bin/obj/fixtures are excluded from publication.
