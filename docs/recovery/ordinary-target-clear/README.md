# NEW ordinary target clear

Press plain **0** in the ordinary adventure world to clear the local skill/basic target and its highlight. Text entry, modal panels and other gameplay modes do not acquire this shortcut. Existing selection notices show the shortcut. Escape behavior is unchanged.

The operation clears complete local target references and unsent ordinary/rabbit/NPC/ground click gestures. A held left-button release is consumed for that original owner/connection/epoch; every new press, including a GUI-consumed press, retires that release marker. The next valid target click selects again rather than counting as a repeat attack.

Already submitted attacks, casts, movement and NPC approaches continue under their existing pending/reply handlers. No request, server cancellation, receipt deletion, new target authority, reward, Gas or 32-cast change is introduced.

## Verification

NPC and map source reviews covered the revised cross-gesture cancellation and new-press retirement. This is source evidence, not native input-order or rendering verification. The joint Client csc-only check started at 2026-11-15T11:40:20.626010+00:00 and completed in 67.701 seconds with exit 0. All 1860 input pins remained stable and its process group was empty. The joint graph also included the separately packaged journal-detail-focus and crafting-completed-history candidates. Input manifest SHA256: `888fc6516a1a9e659356ec8d7a5d684a710e06da663a3dad4e4d02b7db28c809`; Client DLL SHA256: `5d632f66a40f0abecc7c2c5f6920af77aaf5c57fd7aadf782d5349a9f37d9331`. The DLL was not executed. No Client, Host, Store or native application has run for this change.
