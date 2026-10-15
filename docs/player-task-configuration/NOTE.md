# Actual Player task configuration

Metric Host construction now loads and owns one configuration instance using the existing recovered `7e6d76` constructor, `7e6da4` loader and `KTabFile` named integer parser. It is retained across selections and retired during Host disposal. It does not populate Player tasks, run setters, bypass other pre-checker providers or schedule Player callbacks.

The embedded plain-byte table is `settings/player/taskid_status.txt` from the project-authorized GS source `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`. Exact 139423 bytes, SHA256 `703bb89236cf50c6eca0d72a5ed34180d9c9630925aed6c1c1244820ea66cbcd`. GBK remarks are retained byte-for-byte; only the original ASCII column names and integer cells are parsed. This is a fixed-resource adapter for the exact source path/options, not a general archive/VFS implementation.

The original loader zero return is normal. Success is the actual completed-with-table phase. Its FF reset, rows 3 through height, 5900 defined keys, 248 nonzero access values, missing-key -1 values and actual ClearFlag packing are preserved. Table metadata is not Player task data.

NEW host policy loads the fixed table once at construction completion, before listening. Missing/corrupt resource or parsing failure throws. The loader releases its table; the owner disposes its partial configuration. Host initialization then releases all already-owned mobile registries/NPC state and existing disposable business resources, preserving any cleanup faults alongside the initial error. Normal shutdown disposes the same configuration; no selection creates a second configuration. Earlier Host failures occur before this configuration is allocated.

Validation: session 65207 naturally exited 0; one Debug build, 0 warnings/errors, and 15 fixed-table/actual-Host ownership checks passed. No old GS executable is run. Player update and checker sends remain pending the other required source providers.
