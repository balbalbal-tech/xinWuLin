# NEW mobile equipment preview v1 

Exact opt-in profile: `new-mobile-two-player-equipment-preview-v1`, map25, two independently owned player sessions. The paired implementation passed one normal Host Debug build and real two-account TCP checks; publication is handled separately.

Only newly created characters in this profile receive six persistent appearance-only item instances. They live in a separate mobile preview inventory, not GS combat inventory. Reopening must use this profile; existing characters are not supplemented. Each item stores seven actual wire-prefix fields and its character generation. No combat modifiers, forge, durability, original level-admission behavior, or unknown item attributes are invented. Status0 means those optional wire sections are absent.

Mapping source pins: weapons `unity_items.json` SHA256 6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e; armor source SHA256 250634074a3038d672782c4a73cacfa8c9276a2018e63a82203a3bbc001c48e6.

Fixed display witnesses reuse the previously verified client GS/Unity mapping: type1001 knife5,1010 spear10,2249 sword16,2171 knife16,2177 rod3,7595 blue-whale armor. Weapon wire slot10 and armor wire slot2 are zero-based mobile slots, not GS slot2/1. The six item identities, owners, creators, count1 and positions are durable NEW policy data.

Source contract: GameSessionHandler3297/4632, Player87–99:417 is GUID8 + U16 count + repeated U32 slot/full inst_item_prop; it replaces the whole equipment table. Player82 uses that same list. Hero reads its inventory, so417 alone does not establish ownership. C2S98/100 carry two U32 slot fields. Hero106 swaps actual inventory references;99/101 only notify UI. The source item status bits control optional fields; status0 serializes the seven-U32 prefix.

Mutation executes under the Host gate, checks exact current peer/scope/lease and same stored character generation, clones the store, checks slot ownership, and rechecks authority/state fingerprint immediately before durable replace. Live publication follows persistence.106/ack/417 belong to each recipient's current send authorization. Only observers already knowing this exact source selection receive417; subsequent82 reads current equipment.

First implementation uses initial Hero82 inventory rather than a synthetic runtime102 grant. The real client RequestEquipment API (also used by its UI) and server were paired over TCP. Full Windows UI/rendering was not run in this server check. No gameplay handler or combat state is enabled by this profile.

Validation: final driver12254 naturally exited0 on 2026-10-15; Host Debug had 0 warnings/errors and 27 real TCP checks passed. The test uses public character IDs2/4 versus runtime slots1/2, equips/replaces weapons and armor, unequips, waits for106→99/101→417 completion, verifies a later observer82 and reads the actual durable equipment record. Invalid slot requests are fail-closed by implementation; no exhaustive fault matrix or rendered Windows run is claimed. The first build failed because the isolated tree omitted the existing runtime/MobileMetric project; restoring that dependency required no production workaround.

Paired client inputs: facade c6da98c1f1cd1be0b4b284b912bca19417f304e48aac90fb4bbc09a592e10f47; presentation b42e86dd182691288d182384398e987e3daf5881cd26b9f7db9b2227af35356f; MobileEquipmentCodec1d7558269d02ab1b161b161caca84ebe7ab16eaeca73641f83a616e82546dda7. These dependencies must be published with this server batch. Existing417 codec/remote consumer is also required. No compiler dependency snapshots are included in this payload.
