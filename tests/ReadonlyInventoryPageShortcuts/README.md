# NEW read-only inventory paging shortcuts

While a live enabled button inside the visible main bag owns keyboard focus:

- Page Up / Page Down activate the existing previous / next page button.
- Ctrl+Home / Ctrl+End activate the existing first / last page button.

Text inputs, the item-details view, hidden/retired controls, disabled endpoints, modified Page Up/Down, repeated keys and already-handled events do not use these shortcuts. The current admitted inventory snapshot must still exist. This is display navigation only: it does not refresh, move, arrange, split or grant items, and does not make a last-confirmed snapshot live. Existing paging callbacks and their checks remain unchanged. No focus is restored after the callback.

From the repository root, run `python3 -B tests/ReadonlyInventoryPageShortcuts/check.py` for a small source contract and four deliberately rejected source mutations. This is not a C# compilation, native input simulation, resource construction or full inventory/owner acceptance test. The new partial is intended to join the normal client build; native Page Up/Down, Home/End propagation and layout remain for concentrated later acceptance.

The existing Ctrl+F search and ordinary Home/End text editing remain unchanged. This feature does not modify the item-details callback code.

Actual joint source-overlay client API compilation also passed on the same production bytes (35.01 seconds; 0 warnings/errors, 12 informational diagnostics). Inputs were unchanged and the compiler process group closed. This was not a complete MSBuild/resource build: ten project embedded resources were omitted. Native layout/input, real resource construction, script registration completeness and live-server acceptance remain unverified.
