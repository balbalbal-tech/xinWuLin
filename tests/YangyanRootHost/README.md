# Yangyan ordinary TCP acceptance

This is the checked-in copy of the actual catalog20 acceptance fixture. It compiles only this test executable against an already source-built Host snapshot and matching production Networking sources. It does not build or execute an original GS binary.

Run `bash tests/YangyanRootHost/run.sh CHECKOUT MAPS HOST_OUTPUT CLIENT_NETWORKING MODERN_LUA_DIR FRESH_PRIVATE_OUTPUT DOTNET [OLD_SAVE_COPY...]`.

Use absolute paths. The optional final arguments are zero to three private copies of old cloud-test saves. The reported final acceptance used original25, camp10 and catalog19 copies, not user-account saves. They are deliberately not shipped. Without them, only that optional old-save coverage is omitted. Do not present a fresh-only rerun as that old-save test.

The first seven parameters identify a mutually compatible frozen source/Host/client pair, verified original map data, the modern Lua bridge, a fresh output directory and the .NET executable. Record the exact DLL and resource hashes with each result. The fixture creates temporary synthetic accounts and full saves under the private output directory. Never upload or commit those generated directories, authentication frames or credentials. The retained wire capture explicitly filters authentication traffic, while gameplay movement-session/target-life identifiers remain for receipt evidence.

The separate wire-field decoder checks the saved non-authentication packets. The Godot `res://QA/YangyanRootReceiptProbe.tscn` uses synthetic admitted events and tests source animation/receipt behavior; it is not a live TCP-to-pixel test.

The original final candidate passed86 TCP checks,11 decoded-packet checks and23 native presentation checks. These are distinct, overlapping evidence layers, not120 independent end-to-end scenarios. Source entry-point filenames were adapted for repository-relative paths without changing the TCP or decoder logic.
