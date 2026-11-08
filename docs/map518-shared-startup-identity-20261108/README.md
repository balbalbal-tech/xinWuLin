# Shared explicit-source startup identity

Depends on `4d75babb42d41a8bb2a97ed2167a8e3eebfa80d6`; not merged or activated.

`NewConfiguredMapSourceContracts.CatalogIdentity(configuration, navigationIdentities)` now supplies the common client/server identity recipe. The server's explicit-contract compiler calls this shared implementation after its existing navigation validation. The legacy compiler and both default launch paths remain unchanged.

The recipe snapshots the configuration and supplied digest dictionary, checks the source contract/catalog association, rejects duplicate map IDs and experimental-road selections, and requires exactly the native-ready map IDs. Disabled 518 must not appear in the supplied navigation identity dictionary. Digests must be lowercase 64-character hexadecimal. The result domain-binds the semantic configuration, native navigation identities, and explicit source contract. Text formatting changes preserve identity; a changed loaded navigation digest changes it.

The client can call the same shared API after computing `NewConfiguredJsonInput.NavigationIdentity` from each actual navigation snapshot. This API is an identity precondition, not a complete resource validator or a peer handshake. It does not trust a supplied digest as evidence that a file was loaded, does not inspect all rendering/ground assets, and does not authorize entry. The server still performs its actual source/payload/mesh validation first. No wire format, default startup flags, persistence schema, All31 registry or availability row changes.

Tests execute the actual server catalog against independently prepared shared-side identities for disabled and isolated in-memory candidate configurations. They cover extra/missing/empty identity sets, malformed and noncanonical digests, duplicate rows, semantic formatting, differing loaded resources, and all prior file/provenance/admission tests. No Host, full Client, engine, network or save is used. Visual acceptance remains blocked and 518 remains closed.

Result: 80 contract/identity checks and 11 existing boundary checks passed; both builds 0 warnings / 0 errors. Original guard 7.27 seconds, peak group 323156 KiB / single 171128 KiB, no trigger.
