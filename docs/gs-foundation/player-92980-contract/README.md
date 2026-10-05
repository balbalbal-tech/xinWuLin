# Player +92980: three scalar stores and empty cleanup

This finite static slice proves `4d93d2 → c71398 / Player+92980`, its entire constructor and its actual normal cleanup receiver. It adds no runtime code, prefix factory or startup context. The preceding+91168 runtime member is accepted and published at confirmed main `7f50106408000d6324d92df6ff7268ff60dbed25`. The independent unresolved count is12 (initial members47 and51–61); this static contract reduces it by0. +910d0 original cleanup remains Unknown.

Original ELF SHA256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. The verifier reads its bytes and runs a bounded Python model. It never executes original GS, native code or Lua. Worlddb, both stopped branches and the next member body are excluded.

## Full source and actual receivers

| Role | Full FDE | Bytes | Instructions | SHA256 |
| --- | --- | ---: | ---: | --- |
| Constructor | [c71398,c713c2) | 42 | 11 | 9dc6ce24397e3527e2a3c9f7da5d738f800f81502742543536cc9a3594d5024a |
| Cleanup | [c713c2,c713cc) | 10 | 5 | 101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e |

Neither entry has an exact symbol or a containing nonzero-size symbol. Nearby `KEquipFeed` is not evidence of this member's class. Original class, method names, field names, field types and native sizeof remain Unknown. DWORD store widths do not establish C++ signedness or field declarations.

The constructor caller `[4d93c5,4d93d7)` is18 bytes, SHA `324f9e54ef00d51a53461f5d6def6d0b0836880505a91d50b40673e739a01452`. It supplies actual Player+92980 in rdi. Other argument values are not established and are not read by this constructor. No root pointer is stored in this member.

The complete accepted parent proof is pinned and replayed: five support FDEs, the entire714-instruction cleanup FDE, then the264-instruction/42-jump/52-call returning normal path. It uniquely calls `4da495 → c713c2` on Player+92980, its tenth normal call. Caller `[4da488,4da49a)` has SHA `9891d3cea407cef1f07b5dd7172a516dee769ab04d1d1a2af7328e6eef8b20cb`.

Normal control flow reaches this receiver through `4da467 → 4da488`, then continues through `4da49a → 4da4bb`. Nearby `4da47b → c713c2` is off this returning normal path. The caller at4d9d83 in the constructor FDE is not substituted for normal destruction. The existing pool-release chain and `_ZTV7KPlayer` binding establish the enclosing KPlayer role; they do not name this member.

## Entire constructor and cleanup effects

The actual ordered constructor writes are:

1. Atc713a4, DWORD relative+0 =0
2. Atc713ae, DWORD relative+4 =0
3. Atc713b9, DWORD relative+8 =0xffffffff

All other accesses in the complete constructor are local receiver spills/loads. It performs no object read, function call, branch, global access, allocation or resource registration. No table, script, configuration reader, live host or shared initialization dependency is needed.

The first12 bytes become eight zero bytes followed by four0xff bytes. The all-one DWORD must retain all32 bits; an optional unchecked int projection is-1, without claiming that the original field was declared int. The known state must advance after each real store. Matching final bytes alone does not establish the source order.

The next placement is Player+92998,24 bytes later. Relative `[12,24)` remains12 Unknown bytes. Placement distance is not native sizeof. The next caller `[4d93d7,4d93e9)` is pinned only as the stopping boundary `4d93e4 → c8784e`; its body is not examined.

The complete cleanup is `55 48 89 e5 48 89 7d f8 c9 c3`: frame setup, local receiver spill, leave and return. It has no object/global reads or writes, calls or resource releases. It preserves any actual scalar field contents. This is positive full-body evidence, not an inference from an absent EH call or another member's cleanup. Native constructor EH and other unknown member methods remain unimplemented.

## Minimal managed proposal and sufficient checks

The smallest standalone alias is `Recovered_PlayerChild92980`, holding three actual uint32 bit-pattern fields and their source-write knownness. Its fixed factory would take no invented Player/global/context arguments. No existing production shared file needs to change. Source metadata and a field-copy/view interface can follow the accepted scalar-member conventions without reusing a larger initializer that writes extra fields.

Original empty cleanup and NEW managed lifetime/view invalidation must remain distinct. There is no original scalar clearing or native allocation release to simulate. A NEW constructor-failure rollback must preserve the actual executed prefix and retain the same member if managed cleanup fails. Successful repeated release should be inert; previously copied observations should retain their values. These are implementation requirements, not runtime results.

A sufficient finite test set should target this member's actual risks: A5-poisoned three-write prefixes, exact order and all-one sentinel bits, the12-byte Unknown gap, empty cleanup preserving deliberately changed actual field values, same-member failure/retry and copied-view lifetimes. Failure hooks and any compiled negative variants should be selected for these risks. There is no need to copy the preceding shared-global142-case matrix, repeat unchanged historical component suites or impose a fixed mutant count. The runtime matrix will be fixed before its separately authorized serial build window.

## Reproduction and actual static result

From a source checkout containing this slice and its three exact published proof dependencies:

```sh
python3 -B tools/gs_player_92980_contract/check_whitelist.py
python3 -B tools/gs_player_92980_contract/verify_elf.py --elf /path/to/SO2GameSvrD.unpacked.elf
```

No local recovery index, Git metadata, SDK or PAK input is needed. Actual validation passed two full member FDEs/52 bytes, the existing complete parent proof and84 selected negative cases:

- All52 member byte pins, two missing member FDEs and four invented symbol names
- Six receiver/store semantic changes, one write-order swap preserving final bytes and one nonempty cleanup change
- Six actual caller/next-boundary changes and two changes to this receiver on the complete parent path
- Ten material contract changes covering identities, unknown type/size/gap, write values/order, absence of global dependencies, implementation boundary and scope

The semantic store/order/cleanup negatives bypass full-span hashes. The unchanged full parent proof is reused; its historical52-call mutation matrix is not rerun. No managed build or implementation pass is claimed. The whitelist has seven new documents/tools, three unchanged proof dependencies and itself:11 files, with no original inputs or generated caches.
