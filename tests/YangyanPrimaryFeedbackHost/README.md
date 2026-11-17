# Current-main Yangyan primary feedback Host/TCP fixture

This is an independent fixture for the current checkout. It builds the Host
from this source tree, then drives the production client Networking code over
loopback TCP. It never checks, edits, or claims to reproduce the catalog20
historical freeze used by `YangyanRootHost`.

Run `bash tests/YangyanPrimaryFeedbackHost/run.sh CHECKOUT ORIGINAL_MAPS
FRESH_PRIVATE_OUTPUT MODERN_LUA_DIR DOTNET`. The output directory must not
already exist. `MODERN_LUA_DIR` must contain the normally built and verified
`libbusiness_lua.so`; no Lua source is changed or patched by this fixture.

The fixture authenticates a synthetic account, creates a fresh role, walks to
the known map25 NPC through the real Host path, equips the source-appropriate
blade, and sends display skill11926/source2458 over the real TCP connection.
It checks the accepted cast, primary damage and committed target HP, then
requires one authoritative 2961 impact witness to agree with the original176
damage packet and durable receipt. These are the server facts required before
the client may show the adjustable NEW Yangyan hit ring. It does not execute
Godot or claim visual pixels, original GS execution, child2465 proc behavior,
or `imme_agggas_point` resource ownership.

Generated accounts, passwords and full saves stay inside the private output
directory. Do not publish them. The run records the source commit, built DLL
hashes and sanitized test log.
