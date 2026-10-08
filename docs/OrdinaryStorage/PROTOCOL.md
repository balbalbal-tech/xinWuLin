# NEXT storage wire contract (NEW)

These2420–2422 IDs are reconstruction packet IDs, not recovered GS protocol.

Open2420 accepts only Versioned/EmptyRequest fields. Strict deserialization rejects extra fields. Current authenticated owner, original selected keeper contact and all shared safety gates are required. Reply2422 includes a32-hex ephemeral session, character/generation, actor/player revisions, fixed capacity24, actual deposited items and eligible actual bag items. It contains no alternate balances or item ledger.

Transfer2421 requires RequestId, Session, Generation, ExpectedActorRevision, ExpectedPlayerRevision, InstanceId, ItemGeneration, Quantity(1), Deposit(bool). The server determines the existing source slot and first free destination slot. Client cannot provide replacement item metadata, stats, currency, character account or destination coordinates.

Item projection preserves canonical InstanceId/Generation/Name/Weight and exact Genre/Detail/Particular/Quantity/SourceCatalogSha256 so the client can select only verified original icons. It is read-only display data, never accepted back as a grant.

A successful commit increments both revisions once, moves only a location reference and appends a durable receipt. Repeating identical intent never moves again. Durable receipt comparison excludes the ephemeral session, allowing reconnect/cold retry after current identity/contact is reauthorized; a fresh view/session may be returned. Changing request fields conflicts. Failed write-before-replace leaves snapshot and live state unchanged, and the same intent may safely retry.

Leaving/owner switch/other revision changes invalidate prior transfer authority; Open renews it. Close is local and should retire pending display context; a late response must not reopen a dismissed UI. The current controller must keep a single unresolved mutation and reuse exactly the same request bytes for retry rather than creating a new request.

Explicit denial codes include storage_locked, storage_keeper_out_of_range, storage_session_stale, storage_revision_stale, storage_item_not_in_bag, storage_item_not_in_box, storage_item_unsupported, storage_full, storage_bag_full, storage_weight_exceeded, storage_history_capacity, storage_craft_pending, storage_growth_pending, storage_save_pending, storage_save_failed and storage_commit_contract_failed. Host identity/movement/save denials may retain the shared subsystem's existing code.

Finite history: remaining receipts must cover all outstanding withdrawals. A deposit needs two available units of history capacity (one now and one reserved for its future withdrawal). UI should explain storage_history_capacity as no more deposits supported in this temporary history window; already stored items remain withdrawable subject to ordinary bag/range/safety gates. No history reset or receipt deletion endpoint exists.
