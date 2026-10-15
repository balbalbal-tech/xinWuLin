# Actual Player local event storage

This adds the proved fresh-construction members to each actual Metric Player allocation: P+5f70 owns a persistent recovered dual-sentinel list, and P+5fa0 owns a distinct persistent recovered node. The list is not synthesized for an update call. No global save queue, save consumer, checker scheduling or network producer is enabled.

## Source and writes

Original Player constructor calls 4b9cfa at4d91a6 for P+5f70, then4f3598 at4d91b8 for P+5fa0. The former constructs both KNode sentinels before linking head.next to tail and tail.previous to head. The latter calls4f24a4→4b9cc6, sets both links null, writes intermediate KIndexNode vptr and DWORD+18/+1c zero, then final derived vptr. Existing fixed source facts are Player5fa0Facts and the callback-binding study; source ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf.

The exact fresh known union is [P+5f70,P+5fc0), 80 bytes. Symbol identities are 1c20bd0 for sentinels/base, 1c20df0 for intermediate index node and1c20d30 for final event node. They are data identities, never called as native pointers. The existing NEW pool association subsequently writes actual Player slot atP+5fb8. P+5fc0/+5fc4/+5fc8 remain unknown, including the event tag read by the local consumer. Link-byte reads observe the owned recovered objects and exact opaque addresses. No default-zero evidence is added elsewhere.

## Lifetime and current limits

Current Host allocates a new CLR Player for each admission; old business JSON restores business fields only and does not contain a native GS event queue image. This patch represents that fresh allocation, not restoration of original pending events. It does not authorize running4e72c0 or51ec10 on a restored character, or calling a full native Player reset. Any future native-state import must supply an explicit queue restoration policy before those consumers run.

The private objects cannot be mutated through the public read-only inspection API. NEW allocation retirement unlinks/revokes owned managed objects and byte observations; it does not report database completion or replay/drop native pending work. The generic list keeps its existing declared managed node budget and reciprocal-link guards. Future real producers must share this exact node/list ownership and provide tag/counter/global queues rather than constructing replacement empty lists.

GlobalVariable+130a38 is a different globally constructed save queue (4bf2f8). Original4cd16a only inserts a node; current business Store.Save durable JSON writes are not that queue or its database consumer. Original local consumer also requires flags, global+24 counter, event tags, pool lookups and tag-specific mandatory effects. These gates remain unavailable until their actual providers are connected.

Validation: one Debug build (0 warnings/errors) and 29 focused actual two-Player registry allocation checks PASS; driver15118 naturally exited0. No original GS executable or new periodic callback is run.
