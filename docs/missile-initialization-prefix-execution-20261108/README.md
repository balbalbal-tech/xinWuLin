# Held missile initialization prefix

Original6a4a92 reached6a4bb7..6a4d55 writes the first six selected fields on the actual managed body already created and registered by MissileCreationSlice. For each field in order, it reads the current skill byte1D78..1D7D; nonzero invokes virtual20 selectors4C..51 with original level/captured caster, otherwise reads template DWORD24..38. Values go to body DWORD08/0C/10 and low-byte14/15/16 respectively. Flags are reread per item, not snapshotted. No other body field, index order or region membership is changed.

This is a reached prefix, NOT a complete6a4a92 constructor or automatic post-allocation entry. Caller must establish original allocation and slot resolution prerequisites. Template and virtual skill data are mandatory dependencies; tests use explicit synthetic observations on an actual finite managed body, not a live NPC/template. Later initialization, caster links, notifications and phase activation remain missing. The existing world registration precedes this stage; it is not repeated here.

NEW safety boundaries: require a held positive identity, prohibit mutation/reentry during dependency callbacks and poison the owner on an interrupted write. No rollback or replay is claimed equivalent to native behavior. No frozen entry or Host integration changed. Full original6a4a92 bytes are freshly verified against the fixed ELF in SOURCE_PINS.

Validation:291checks passed,4.77seconds,exit0,warning-free. Original guard unchanged and not triggered.
