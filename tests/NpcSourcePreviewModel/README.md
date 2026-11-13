# SourcePreview Model paging: two recorded checks

Test-only coverage, with no production change or asserted bug fix. The whole published Model is copied byte-for-byte from commit de33811062d6742238868eb204fc007ee06fbf55. The same Model identity was checked at 24bd730a. Its DTOs are synthetic; its protocol file is whole real source, while TalkFamily is only an exact constant-declaration slice with complete provenance.

## Recorded result
Two groups passed in 1.408 seconds:
1. First/middle/last Preview page rows; exact previous/next key and page; Back to empty key/page zero; repeat and alternative reads blocked while Pending; subsequent Menu replaces Preview body and navigation.
2. A synthetic valid render with fewer pages and a new choice key removes obsolete rows/text. Retained generations and absent current rows reject; current Back/Next work. Three invalid page shapes throw without changing existing Model state.

These do not demonstrate that a service response changing Pages is accepted. Normal client acceptance checks request page and exact catalog content, including Pages. The synthetic replacement tests only presentation contracts. Back is a fresh read intent, not offline cached navigation. Invalid Show preservation is a Model result, not a claim about the View's separate rebuild path.

The compiler emitted its complete 129-byte banner, with no diagnostics; model stdout is exactly two CHECK lines plus PASS (143 bytes). Both stderr files are empty. SDK 8.0.428 / runtime and BCL 8.0.34, five C# sources, 163 BCL references and 431 pinned inputs were used in one csc30/model15/whole90 window. The unchanged runner closed both same-window process groups. This is not an OS/RSS/disk quota or a historical global PID/start-identity proof.

## Recheck the recorded stage
From the repository root:
python3 -B tests/NpcSourcePreviewModel/verify_evidence.py

The reader checks copied fixture identities, original source blob identities, complete log bytes, result/scope metadata and six negative metadata cases. It does not execute C#, parse omitted PE/PDB embedded sources or replay original execution tools. Binary hashes identify the original products, not a promise of identical relocated builds.

The fixture intentionally stays at its historical source identity. A pass here is not a claim that a later production Model has been tested. Future production changes need their own source binding and new execution. Existing Close1/Footer8/native Keyboard/catalog pagination evidence remains separate and is not relabeled as these groups.

## Prepare only
python3 -B tests/NpcSourcePreviewModel/prepare.py --sdk /path/to/dotnet-8.0.428 --output /fresh/output

The recipe checks pinned inputs and writes response/runtime/environment/command files. It never starts a process. Only preparation was checked during packaging; no extra C# run occurred. Execute the generated commands only under separately chosen supervision with stage/whole deadlines, log caps and process-group cleanup. The csproj describes inputs and is not evidence of an MSBuild run.

No View, native keyboard/event ordering, Main, real catalog dataset, network or server authority was executed. No original task transition, permission or settlement is added. Historical fullClient session 89156 remains UNKNOWN_AFTER_ENVIRONMENT_LOSS.
