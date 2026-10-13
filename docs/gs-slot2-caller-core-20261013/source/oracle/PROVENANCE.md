# Oracle freeze provenance

Frozen at 2026-10-13 17:42:00 UTC by the source-research worker, before this worker read any slot2 production implementation. Sources were the exact pinned ELF, complete objdump/bytes, the prior helper/init closures, and this directory's independently reviewed raw contract. No production candidate output or runtime helper code was imported into the independent specification.

The model is a separately authored pure Python raw-memory specification, not original ELF execution, binary lifting or instruction emulation. Scripted source callbacks are a NEW test abstraction of raw reads. They are not claimed to be named calls in the original GS.

The implementation worker received source facts, fixture format and hashes while its own candidate was developed separately. The source-research worker has not opened that production source as of this freeze. It may now perform a separate static implementation review; any later changes to oracle expectations require an explicit source-backed correction record, a new manifest and complete re-verification.

Frozen 223-call fixture: source_scenarios.json SHA256 22a29f590d1c19b218f54f019bf75ccdc36dc15cc82c44788d189a8da23cf17c.
Frozen16 linked two-call sequences: linked_scenarios.json SHA256 3439079008f41a01621c90542ddd096fc07abcc844e03fc65a51c813c53473c5.

The223 fixtures received a second read-only review/recalculation. All16 linked sequences received independent-spec self-consistency checks; they were added after the second review. No production/SDK execution or network integration has been performed by this source worker.
