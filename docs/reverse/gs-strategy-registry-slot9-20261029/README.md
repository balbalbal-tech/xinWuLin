# Registry slot9 provenance — static original GS only

The missing same-backing SwitchCurrent(9) adapter must not manufacture a strategy or conflate holder baseline with registry construction. Existing OwnershipCore already recovers lookup/setter logic; no second implementation is needed.

* Global constructor slice4BF2A3..4BF2B5 forms owner+1308E8 and calls554678. That body zeroes0xC0 bytes:24 pointer slots, not24 live strategies.
* Startup slice4B0B22..4B0B35 reads the global GOT then forms+1308E8 and calls554718. The complete startup/init function is not reconstructed here.
* Slot9 slice554B99..554C06 requests0xD0 bytes via original operator new[]1355000; calls previously proved Escape constructor566A70; on normal return writes pointer at registry+48; then freshly reads that slot/table+18/function and freshly reads slot again for receiver, invokes with arguments0,9. Exception branch deletes allocation via13543C0 then resumes unwind. No constructor failure is turned into successful registration.
* Cleanup5546B6..554717 visits signed indices0..23. For nonnull slot it rereads the slot, calls delete[]13543C0, then writes that slot0. No holder invalidation/refcount can be inferred from this body alone. No native allocator/deallocator is executed or emulated.

The previously proven Escape constructor/vtable gives type identity. This package does not recover the vtable+18 callee, all registry fill ordering, allocation lifetime, thread safety, every user of a shared strategy, or gameplay configuration selection. It is author narrow semantic analysis with original PT_LOAD bytes/assembly; not independent semantic review yet. No runtime/Host/production behavior changed. No inference that registry cleanup stops movement or that clearing holder targets heals an actor.
