# Explicit practice death/revive startup

`MobileCombatRevive` is a strict JSON boolean, default false. The repeated launcher accepts `-MobileCombatRevive` (including explicit `:$false`) and forwards `--mobile-combat-revive true` to both client and server only when enabled. Its immediate prerequisite is `MobileCombatRetaliation`; all existing practice prerequisites still apply. Field and Second remain independent and are preserved.

The ordinary launcher imports and saves the boolean without activating mobile modes. Strings, numbers, null, arrays, and objects are rejected rather than truth-coerced. Explicit command-line switches take precedence over saved booleans.

This enables the explicitly NEW practice death policy: retaliation can reach HP 0, and the current dead player may request original default revive type 2. The paired server consumer restores HP to 50/100 in place while preserving MP/AP. The launcher does not grant life, write saves, or bypass the accepted-capability handshake. The old nonlethal startup notice is suppressed when revive mode is enabled.

## Evidence

Both modified script preimages were fetched as base64 from `balbalbal-tech/xinWuLin@415bd48de7316603442350bdd584f23e3fe54d10` and verified against returned Git blob IDs. `BEFORE.json` records exact hashes; no historical candidate metadata was used as the baseline.

PowerShell 7.6.7 focused test executes the actual production argument, import, save and boolean-reader functions: natural exit 0, FINALPASS 144. It checks both endpoint flags, defaults, strict types, prerequisite failure, explicit-switch precedence, preservation, and Field/Second coexistence. No SDK, native build, game process, or Windows machine was launched. First invocation failed before test execution because the default PowerShell cache location was read-only; using isolated writable HOME/XDG directories resolved that environment problem. Windows interactive startup remains untested.
