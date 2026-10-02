# Reconstruction social module (protocol v1)

This is a new, local-server reconstruction ruleset. The 1800–1835 opcodes below are additions, not recovered original-server behavior. Nothing here sends external messages, uses real currency, or connects to a production game service.

## Implemented behavior

- Character-owned, directed friend lists: add/remove by character ID or exact case-insensitive character name; up to 100 friends; offline friends remain visible and survive a server restart. Adding a friend changes only the requesting character's list, not the target's list. Online presence, level and current public map are returned; offline entries omit runtime zone IDs.
- Explicit party invitations, acceptance and rejection; four-character maximum; leader-only invitation/kick; voluntary leave; automatic leader promotion to the oldest remaining member. A party with fewer than two members dissolves. Parties and pending invitations are session state, not persisted state. Disconnecting removes that character; changing a zone retains an established party.
- Private and party chat. Private text goes only to sender and intended online character; party text goes only to the current roster. Neither channel enters the public world-chat queue or save file. Public/private/party messages share the per-character chat cooldown. Text is trimmed, length-limited by server rules, and rejects control characters.
- Two-character item/fictional-gold trade: recipient explicitly accepts an invitation, each side submits an offer, and both explicitly confirm the same current offer revision. Same-account trading is rejected. Both participants must remain online, alive, in the exact same zone (including private instance ID), on the same map, and within six world units.

## Shared wire contract

All DTOs are in `shared/SocialProtocol.cs`, namespace `Jianxia2.Shared`. All requests inherit `Versioned` (`version: 1`, `requestId`). A nonblank request ID is mandatory for every social mutation; IDs are bounded and replay-cached by the core connection protocol. The ordinary `Op.Result` response echoes `requestOpcode` and `requestId`.

| Opcode | Request / event | Payload |
| --- | --- | --- |
| 1800 | `SocialOp.StateRequest` | `EmptyRequest` |
| 1801 | `SocialOp.State` | `SocialState`: self ID, friends, optional party, party invitations, optional active/invited trade |
| 1802 | `SocialOp.FriendChange` | `FriendChangeRequest`: action `add`/`remove`, target ID or name |
| 1810 | `SocialOp.PartyInvite` | `SocialTargetRequest` |
| 1811 | `SocialOp.PartyRespond` | `SocialInvitationResponse`: invitation ID, explicit accept boolean |
| 1812 | `SocialOp.PartyLeave` | `EmptyRequest` |
| 1813 | `SocialOp.PartyKick` | `SocialTargetRequest` |
| 1820 | `SocialOp.ChatSend` | `SocialChatRequest`: channel `private`/`party`, text, optional private target |
| 1821 | `SocialOp.ChatLine` | `SocialChatLine` with sender, channel, target/party and sequence |
| 1830 | `SocialOp.TradeInvite` | `SocialTargetRequest` |
| 1831 | `SocialOp.TradeRespond` | `SocialInvitationResponse`, invitation ID equals trade ID |
| 1832 | `SocialOp.TradeOffer` | `TradeOfferRequest`: trade ID, current revision, gold, item ID/quantity pairs |
| 1833 | `SocialOp.TradeConfirm` | `TradeConfirmRequest`: trade ID and exact current revision |
| 1834 | `SocialOp.TradeCancel` | `TradeCancelRequest`: trade ID |
| 1835 | `SocialOp.TradeUpdate` | `TradeState`: invited/active/completed/cancelled, reason, revision, expiry and both offers |

A nonzero target ID takes precedence over target name. Request a state snapshot after entering a character or opening the social UI. Mutations push personalized full state; presence also refreshes every five seconds. A completed/cancelled trade first produces its terminal `TradeUpdate`; subsequent full state has `trade: null`. Do not retain old confirm buttons after that terminal update.

## Invitations and lifecycle

Party and trade invitations expire after 30 seconds. Invitations share a one-second per-character cooldown. Party invitations are limited to four incoming/four outgoing per character and 128 globally. A party invitation creates membership only when its intended recipient explicitly accepts it. No third character can accept or reject someone else's invitation.

Each character can participate in at most one pending/active trade. Accepted trades expire after two minutes of inactivity; offer edits may extend inactivity expiry but never beyond five minutes after creation. Zone changes, disconnect/session replacement, death, moving out of range, or invalidated item/gold offers cancel the trade without moving anything. Parties persist across zones; pending invitations do not. A private dungeon's distinct zone ID prevents cross-instance trading.

## Trade integrity

All simulation commands, trade checks, and commit operations execute under the server's existing `_gate` lock.

1. Only the owning participant may replace their own offer. At most eight distinct positive-quantity item stacks can be offered. Items must currently be owned and unequipped; gold must be nonnegative and available. Client-supplied item definitions, stats and prices are never accepted.
2. Every successful offer edit increments the revision and clears **both** confirmations. A stale offer or confirm is rejected with `trade_revision_changed` and the current trade is pushed again.
3. The second confirmation revalidates both participants, ownership, quantity, gold and the original offered item's metadata. Equipping or upgrading an offered item invalidates it. Having additional units of an unchanged stack does not increase the offered quantity.
4. Commit calculates both new inventories and both new gold balances before mutating either character. Gold arithmetic uses 64-bit intermediates and rejects results beyond signed 32-bit limits. Final inventories must satisfy the core inventory-capacity limit, currently 100 slots.
5. Whole stacks preserve their instance IDs; split stacks receive new globally unused instance IDs. New-ID allocation checks for wrap/exhaustion and does not merge or silently discard item metadata. There is no client-directed duplication or minted gold.
6. Both inventories, both balances and the item-ID counter are saved in one atomic whole-state replacement. Completion is reported only after that save succeeds. If persistence throws an I/O or permission error, in-memory preimages are restored and the server stops accepting work/terminates peer connections rather than continuing on ambiguous disk state.
7. Completed trades leave the active-session indexes before any subsequent command can commit them again. Repeating a confirm, with a replayed or new request ID, never applies a second transfer.

The protocol does not reserve offered assets: ordinary gameplay may change inventory/gold before confirmation. The trade is revalidated before commit and invalid offers cancel. There is no auction house, guild, mail, offline-trade escrow or cross-server exchange in this module.

## Persistence and core integration

Friend lists live in `SaveState.SocialState` as JSON arrays under `social_friends_v1:<characterId>`. Trade outcomes are persisted as ordinary character inventory/gold plus `NextItemId`; parties/invitations/in-progress trades intentionally do not survive restart. Their ephemeral IDs never grant ownership after a reconnect.

Core integration hooks:

- `HandleSocial(Peer, Packet, long now, string requestId)` after authentication and before generic character dispatch
- `TickSocial(long now)` once per simulation tick under `_gate`
- `OnSocialDisconnect(Peer)` before clearing/removing/replacing that session's character
- `OnSocialZoneChange(uint characterId)` before an actual travel/dungeon zone transition
- `GetPartyMembers(uint)` returns the roster, or the character itself if solo, for group dungeon checks
- `IsPartyLeader(uint)` returns true for a party leader or solo character

The social module reads `RuntimePlayer.ZoneId`, `CharacterRecord.MapId`, `InventoryCapacity`, and `SavePersistentState()`. It does not hold a mutable world-context pointer across operations. Core dungeon admission remains responsible for checking the entire party's eligibility and moving an authorized group together.

## Important error codes

- Friends: `invalid_friend_action`, `invalid_social_target`, `friend_limit`
- Parties: `target_not_online`, `target_already_in_party`, `party_full`, `party_leader_required`, `invitation_pending`, `invitation_limit`, `invitation_rate_limited`, `invitation_not_found`, `invitation_expired`, `already_in_party`, `party_changed`, `not_in_party`, `party_member_missing`
- Chat: `invalid_chat`, `invalid_chat_channel`, `chat_rate_limited`, `target_not_online`, `not_in_party`
- Trade: `trade_same_account`, `trade_busy`, `trade_player_dead`, `trade_different_zone`, `trade_out_of_range`, `trade_player_disconnected`, `trade_zone_changed`, `trade_expired`, `trade_not_found`, `trade_not_accepted`, `trade_response_not_allowed`, `trade_revision_changed`, `invalid_trade_items`, `trade_item_unavailable`, `trade_item_changed`, `trade_insufficient_gold`, `trade_gold_overflow`, `trade_inventory_full`, `trade_duplicate_item_id`, `item_id_exhausted`, `empty_trade`

## Verification scope

The shared/server build must remain warning-free. Network integration tests should independently verify recipient-only invitation responses, party limit/leader actions, private/party routing isolation, friend restart persistence, stale revisions, offer-reset confirmation, malformed offers, equipped/foreign ownership rejection, partial-stack identity conservation, full-inventory/coin-overflow rejection, duplicate final-confirm replay, and timeout/disconnect/death/zone cleanup. Build success alone is not proof of these behaviors.
