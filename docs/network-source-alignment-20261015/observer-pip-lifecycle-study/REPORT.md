# KObserver actual creation owner: PiP lifecycle

2026-10-15 static-only follow-up to region-auxiliary-source-study. No Host edits, SDK or ELF execution/loading. Fixed GS SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. extract_static.py verified17 complete FDE bodies/3252 bytes against load-segment bytes; GS_FUNCTIONS.json records ranges and byte hashes. Earlier Region+F8 constructor/append/remove evidence is reused, not reimplemented.

## Proven owner and public trigger

The actual owner is global g_PiPCore, symbol2c0f920 (64 bytes), resolved through GOT1e8d360. Static initialization8140c8..8140f2 constructs it with80dd8c and registers its named KPiPCore destructor80de16. Constructor owns a map at+10, allocates32 bytes and constructs iCoreServerShell at673cb8, storing the shell pointer at+8. Destructor destroys that shell and map. Thus the type is supported by actual global symbol/relocation/constructor/destructor flow, not a nearby disassembler label.

Lua registration records at1e9b910/1e9b920 are exact pointer pairs: SetPiPView→e6cd77 and ClosePiP→e6ceb6. Strings154e635/154e640 and raw table records are in LUA_REGISTRATION.json.

SetPiPView obtains current Player index and resolves the actual Player. It dispatches only when argument count is2 or3:
-2: string argument1 plus numeric argument2 enter80df2e. This scans actual Players, compares NPC name, constructs a77-byte request and may select the Player-follow path.
-3: numeric arguments world/x/y enter80de80, constructing a77-byte request with coordinates.
Both generate a16-byte identity at request+15 through80e0a4 and call80e140. This helper selects674cce when request+29 is nonzero and request+2d begins nonzero, otherwise674c46. Existing source helpers allocate/link the observer as already documented.

Only a positive new observer index proceeds. Both entries read requesting Player+2fc and call80e1ee to associate that link with observer index in KPiPCore+10. If a previous map entry exists, delete its observer through674f70→4cba26 before replacing the map value. Then80e29c sends a25-byte PC0x55 packet to the requesting Player link: opcode,16-byte identity, and two owner DWORDs from+0/+4. Their network endpoint interpretation is not needed to prove ownership and is not invented here.

## Separate observer connection and departure

The request Player link owning the PiP map entry is distinct from the observer's eventual network link+150. Helper674d94→6488d0 validates the supplied link against the global limit, traverses actual observers, requires+150==-1 and exact16-byte identity equality at observer+140, then writes the new link+150 and returns observer index. Actual network caller4884c6 uses this result to set its observer discriminator. Login flow4870d0 calls674dcc, which sends77-byte PC0x58 containing observer ID/location/follow information through that observer link. No normal Player creation is substituted for this identity handshake.

ClosePiP resolves the current Player and calls80e30a. That finds the Player-link key, deletes its observer through674f70→4cba26, then erases the association.67521e and67c778 separately accept a discriminator and take the observer-delete path when nonzero, whereas ordinary Player processing remains separate.4ca26c contains a bulk observer-drain loop after other pool cleanup. These provide explicit removal owners beyond region migration.

## Region and visibility meaning

Creation calls the established Region+F8 append helper when world/region are valid. The existing def9fc follow update runs from the Region auxiliary stage, and migrates its node when the followed Player's NPC changes world/region. It is not ordinary Player observer membership. Existing6d1478 evaluates observer link/enabled and charges its budget independently after ordinary recipients.

674f2a sets enabled+198, but this follow-up found no direct call or raw64 function-pointer reference to that exact address in the fixed ELF. That is bounded negative evidence, not proof that an optimizer/indirect ABI path cannot enable observers. Full observer activation/protocol dispatch closure is still missing. In particular, creation/linking alone does not authorize bypassing enabled or making the auxiliary chain a Player list.

## Integration decision

The newly established lifecycle is a separate PiP view service: script request→observer allocation/Region membership→requesting Player notification→observer identity/link handshake→qualified auxiliary sends→close/replacement/network cleanup. Current finite mobile Host has no PiP session owner, observer transport, PC0x55/0x58 consumers or qualified enabled transition. The fixed mobile GAME_OPCODE/GameSession/GameSessionHandler search has no PiP/observer counterpart by those names; that alone is not exhaustive semantic equivalence proof.

Do not clear DisabledForFiniteAvatarDeployment on this evidence. Doing so would require implementing the actual separate lifecycle and consumer contract, not creating empty observers or guessing distance AOI. The useful closure here is identification of the real global owner and script triggers; no production behavior change is justified yet.

## Archive evidence selection

GS_FUNCTIONS.json records the historical full analysis inventory. This archive includes only the selected assembly files listed in ../INDEX.md, not every FDE named by that inventory or every referenced study. Historical byte verification is not a new verification run of the entire original binary.
