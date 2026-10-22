# Validation scope and source identity

The original production-linked gate was actually executed with .NET SDK 8.0.426. Its small build completed with zero warnings and errors; 182 C# checks and seven Python extraction-bridge checks passed. Four actual production source leaves and seven existing resource leaves matched their frozen byte lengths and SHA256 values before and after execution. These results are separate from the older 178-check standalone candidate.

This archive preserves nine executed inputs without edits: two source-directory helpers, the C# probe, its project, NuGet configuration, both Python bridge files, and the source-table schema and pin. Repository-relative SOURCE_PINS.json is derived from the original execution manifest without changing any expected source/resource hash. README and run.py provide a new invocation/layout layer rather than modifying the measured test logic.

Every execution of the new runner must produce its own RESULT.json, exit files and logs outside the source tree. A publication receipt or commit message may record that rerun after it completes. The original 182+7 outcome must never be presented as evidence for an unexecuted runner. Original private run paths and raw process logs are intentionally not part of this source archive.

Catalog, Pins and Models are actual linked production code. Policy participation is limited to SHA-checked literal declarations used by Models. Grant/Equip/Use behavior, full Host integration, GUI behavior and item capability activation are not validated here.
