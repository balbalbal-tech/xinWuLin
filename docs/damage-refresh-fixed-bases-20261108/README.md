# Original refresh base settings

The immutable fixed-source owner requires the exact 977-byte original player_setting.ini Git blob ca6cc4d142ec05e42b1287c4857b6dca71f17cc0. It represents the domain in which the original loader successfully consumed this source. It is not a general INI parser, fallback loader, or a claim about current Host globals.

Fresh ELF comparison verifies the complete 4affe1 and 4c77e8 bodies (9275 bytes). The caller passes global+0x28; loader fields this+0x639C8 and this+0x639CC therefore become global+0x639F0 (Walk=5) and global+0x639F4 (Run=14). The original per-key default 8 is not substituted for a failed load or invented for another source.

The executable test passes these source-backed values into the existing original 60a824 formulas. Kind 5 produces 9A=14 and 99=5 with zero modifiers. A linked kind-7 owner then reads the actual resulting parent 9A and computes its own 99=21 with explicit 18E=50. Modified percentage/cap cases and corrupted/truncated source rejection are also tested.

Validation: 22 checks, exit 0, 3.01 seconds, no compiler warning/error and no guard trigger. Shared lock and original 120s / 1024MiB group / 768MiB process limits retained.

NPC kinds, identities and modifier fields remain explicit observations. NPC template D5 production is not established by this change; no field is guessed from a similarly named template column. Live NPC pool binding, real observer installation and full 695 receiver execution remain separate missing integration steps. No frozen entry, Host launch or network send was changed.
