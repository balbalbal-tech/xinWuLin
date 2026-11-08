# Opt-in schema16 wire Join and equipment movement

Historical v1 movement-only slice. The later explicit fixed-item claim mode v2
is documented in ../CombinedBagNative/CLAIM-V2.md; no silent v1 fallback exists.

Fixed dependencies: map entrye71a72d7947a38e028b73a160daedb31ea75176c and
NPC shared Store CAS01f06ffae7fa37e971b1acf814fab12f9e213def. No Store source
is modified here. Default Host and UI are not enabled or changed.

NewCombinedEquipmentProtocol has its own mode, canonical strict codecs and
opcodes63132/63133 for Join,63134/63135 for movement. Old15 codecs, identities
and opcodes are unchanged. A mode or policy identity is not a credential.

CombinedSelectedFrameRoute runs only after the actual combined lobby returns
its selected root and opaque authorization. Join binds the combined map-entry
identity and the independent Store equipment policy. It constructs the actual
map session, returns the committed root/owned instance view, then handles only
Prepare/Confirm/Cancel movement. It has one Join reader per stream,15-second
Join timeout and one request reader at a time. Entered failures or uncertain
writes report Unknown, never automatic retry; failed writes are not resent.

CombinedEquipmentService uses the same gate and actual map-lifecycle capability.
Prepare captures root/instance/action for a server-generated10-second ticket.
Confirm accepts only that ticket and monotonic request ID, checks exact current
root and invokes the real Combined Store equip/unequip method under the same
gate and live map-owner check. No client claim/reward or direct action on Confirm
is accepted. Claim remains a trusted server operation, not a network opcode.

Verification:84 PASS lines, including27 wire checks, the existing41 factory
checks, actual map entry, combined gateway and unchanged old15 gateway scenarios.
The disposable fixture uses an actual authorized first map entry to issue one
source-bound training weapon on the server, then retires it and reconnects via
real TCP lobby authentication/selection. The second session uses the new Join
and movement frames to equip, reject ticket replay and stale root, unequip,
conserve instance identity, and cold-reopen the real stored moves. Other quest
partitions and XP remain unchanged. There is no fake Host or map geometry.

All affected sources compile in the same real-source component closure. The
unchanged120/1024/768 guard reports exit0,17.81seconds, group peak735396KiB,
process peak549128KiB. See wire-verified.log and wire-guard-result.json. The
inherited final factory summary means default gameplay registration is off;
the explicit optional route above is exercised by WireChecks. Full Host/Client,
Godot UI, and graphical gameplay were not tested in this slice.
