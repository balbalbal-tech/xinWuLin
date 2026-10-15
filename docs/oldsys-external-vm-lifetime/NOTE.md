# External VM lifetime and explicit construction Player context

Requires the fixed-module loader/shared-Ini baseline. Existing default Host startup does not load this optional DLL. Rebuild the optional `fixed_module_lua` library before using these new APIs; the Windows builder includes its existing C file, and the automatic probe resolves all nine current managed imports without invoking parameterized exports. Windows execution was not tested here.

## Actual state and boundary

Each oldSys target gets a separate real loader VM. `Prepare` loads the complete root, captures the required actual Lua functions in registry references, and only then returns a receipt tied to owner/VM/module/path. Each use rechecks function identity with `rawequal`. Shared Global/Ini/config providers belong to the outer construction owner, not individual VMs. Failed preparation revokes its target set and disposes owned VMs; disposal is idempotent.

The fixed YP player module has no construction-time dependencies. Its complete original 221 bytes are included in the test (SHA256 `ddd2c61ca2d691daa9c579b2703470b9234079cc816d65d3ac7bff7f29c4dd81`). Both real handlers are retained but never invoked. One prepared target cannot authorize oldSys registration: all eight roots and nine function references are required. The original nine-watch sequence still starts with autoexec; YP preparation does not skip earlier targets. This batch does not register watches, complete oldSys, or enable general Fire.

## No-Player construction calls

`EnableInitializationWithoutPlayer(context)` explicitly installs GetTask/SetTask before the first root load. The shared context may be revoked; existing callers acquire no implicit fallback. No current account or selected character is substituted.

Original GetTask `E3B51D` resolves the Player index before converting the task key. No Player produces exactly one nil, without converting the key. SetTask `E3B60B` parses index, converts key/value/optional access, then checks index/pool; absent Player returns zero Lua values, not a numeric zero. Implicit `PlayerIndex` uses the real dynamic-module lookup. Valid implicit or positive explicit indices require a real runtime Player provider and fail here. Future business invocation must bind that provider rather than reuse this construction phase.

Numeric conversion follows masked x86 `cvttsd2si` truncation/indefinite-result behavior. This leaf does not prove every Lua 4 numeric-string spelling equivalent to Lua 5 parsing.

## Check

Driver 54807: native zero diagnostics, Debug zero warnings/errors, 22 actual Lua checks passed. Packaging-only test relocation then passed the same 22 checks in driver 32439 with Debug zero warnings/errors; production and native binary were unchanged. Checks cover actual YP function references, cross-owner/retired rejection, incomplete target-set refusal, true nil/zero-result arity, dynamic PlayerIndex gates, shared context and revocation. Other seven dependency closures and business handler execution remain outside this result.

Run the test project with the built optional native library on the process library path, passing `tests/ExternalVmReferences/resources` as its single argument. No original GS executable is run.
