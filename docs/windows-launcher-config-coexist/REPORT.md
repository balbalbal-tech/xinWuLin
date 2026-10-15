# Shared launcher configuration coexistence

The ordinary/combat double-click entry Start-BusinessLocal.ps1 previously rejected
all settings except Maps, Godot and SaveDirectory. The already published mobile
launcher uses the same runtime/business-launcher.local.json and adds two strict
booleans, MobileNpcDialogueTest and MobileNpcDialogue. Setting either valid key
there therefore prevented the ordinary entry from opening.

The ordinary entry now accepts and preserves these two known boolean keys. Their
types remain strict: strings (including "false"), numbers and null reject. Unknown
keys and invalid paths retain rejection. Absent flags do not gain a true/default
entry. Save-LocalConfig writes the same preserved booleans when changing paths or
remembering an actual existing/new save.

A true flag prints a clear notice during config import, before save selection,
probing, building or process launch: it applies only to the mobile EquipmentCrossMap
launcher and does not enable NPC dialogue in this ordinary/combat entry. No mobile
RPC switch or module-loader option is forwarded. Existing save-mode guards remain.

The native Windows builder already has --with-module-loader and probes the separate
DLL. The ordinary/mobile business launchers do not yet consume that module runtime;
this change does not invent a mandatory DLL or a new unused opt-in.

PowerShell 7.6.7 focused test naturally exited 0, 15 checks. It parses the actual
production script and executes its Import-LocalConfig and Save-LocalConfig
functions against temporary JSON files. Covers absent settings, both booleans in
both states, path-write preservation, malformed types/unknown keys, legacy JSON,
and absence of feature forwarding. No Windows DLL, Host, client or SDK was run.

Official Start-BusinessLocal.ps1 preimage Git blob:
365b968e575217f6953636f39e51580416deecbe.
