# Correction to cache-accounting wording

The original RESULTS.md statement that all writable XDG paths were target-local is too broad. run.sh explicitly set HOME, DOTNET_CLI_HOME, NUGET_PACKAGES/HTTP/SCRATCH/PLUGINS, XDG_DATA_HOME, XDG_CONFIG_HOME, XDG_CACHE_HOME and TMPDIR inside the target. However sourced cloud-toolchain env.sh also sets XDG_RUNTIME_DIR to the existing external toolchain runtime directory, and this target did not override or verify it. A .NET runtime named-mutex directory may therefore remain outside the target-output accounting.

There was no before-run snapshot for that directory, so this evidence cannot establish zero external new bytes. The reported962560-byte peak is the monitored target allocation only, not a proof of every auxiliary runtime-file allocation. Global filesystem free-space guard still ran. The10083 assertions, compiled PE/PDB/source identity, process/time guard results and exact retained histories are unchanged. No claim of fully isolated writable runtime environment is made.

This correction supersedes only the broad cache wording; it does not rerun, alter, discard or relabel the frozen successful test or earlier unrun drafts. A future new native target must set and verify XDG_RUNTIME_DIR inside its own budgeted target too. The original RESULTS.md and original manifest are retained unchanged for transparent provenance.
