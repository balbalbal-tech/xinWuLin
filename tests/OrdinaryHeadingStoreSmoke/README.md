# Heading-only ordinary target persistence regression

Build `tests/OrdinaryHeadingStoreSmoke/HeadingOnly.csproj` with .NET 8. Run its `bin/Debug/net8.0/HeadingOnly.dll` with an absolute repository root and a nonexistent isolated aggregate-directory path. The repository root must contain `config/new-configured-world`. Optional MSBuild `RepositoryRoot` supports isolated source verification; default is two levels above this test.

20 pure Store/Core checks prove heading-only state changes increment the same-root pose revision while preserving position, life, health, inventory and all other aggregate fields. Same-heading writes are no-ops. Returning to the source heading removes the sparse override. Reopening preserves the heading; a new entry epoch resets to source heading and pose revision 1 without healing. Stale revision, nonfinite heading and denied zero-length geometry are rejected without writes.

This uses controlled test geometry, not actual native navigation, Host scheduling, TCP, original GS behavior, Main or Windows/BAT. The actual near-distance Host must independently demonstrate that its original navigation admits the zero-length segment. No production changes are required by these checks.
