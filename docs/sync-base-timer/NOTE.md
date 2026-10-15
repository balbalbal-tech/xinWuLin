# Finite ISyncSvr timing and dirty notifications

Fixed GS ELF: SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. Static inspection only. This standalone batch has no dependency on the paused SyncSysManager batch and does not attach to Host.

## Exact source boundary

f4ae40..f4aee8 is the ISyncSvr construction layer, not the whole ISyncBase: its base f4acd6 constructs two 48-byte maps and stores pointers at +08/+10; ISyncSvr constructs the listener map at +18 and dirty integer set at +48, then writes DWORD +78=0 and +7c=1000. This module owns only that known timer/dirty state; it does not impersonate the full native object, derive a fake NVNHall, or fabricate either external map.

c3b2fc..c3b33f inserts the signed key in the dirty set. c3a856..c3a894 (62B) compares unsigned (now-lastTick) >= interval; it commits lastTick before c3a520. This is deliberately different from SyncSysManager's strict >1000 threshold and first-call initialization.

c3a520..c3a640 (288B) walks dirty keys in signed ascending order. For each key it freshly loads +08 and calls find, then freshly loads +08 again and obtains end. If iterator differs, it reads value pointer at pair+08 and calls c3abd2(listener collection,key,value). Otherwise c3ad04 constructs exactly 8 little-endian bytes {int32 key,int32 8} and calls the same notification routine. Only normal completion of the entire loop clears the dirty set. Any lookup/read/notification exception preserves all dirty keys, including already-notified keys; the lastTick write remains committed. No immediate retry or rollback is added.

c3abd2..c3ad04 iterates actual listener map entries and checks each listener's subscription set: wildcard -1 or exact key qualifies, then listener virtual+10 receives the payload. The actual listener pointer ordering, bindings, serialization and delivery are deliberately mandatory through IExternal_SyncBaseBindings. Neither no-op sinks nor a pretend empty listener graph is supplied. These eight bytes are an internal deletion record, not a claimed mobile or native network packet.

## Bounded managed policy

Serialized calls and stable dirty membership during callbacks are required. NEW mutation/reentry guards reject before changing the set; original std::set insertion-during-traversal behavior is not claimed. Interval is the actual supported constructor value1000; unknown later interval writes are not guessed. Map and iterator tokens are opaque real identities supplied by the caller, including both fresh +08 loads, and source equality/nonnull decisions are not replaced with default dictionary values. The provider must keep the original pointer lifetime valid for synchronous notification. No global registration, Host update, network producer, implicit serializer or derived-room business logic is enabled.

Validation: driver33681 naturally exited0; Debug build zero warnings/errors and 13 focused checks passed.
