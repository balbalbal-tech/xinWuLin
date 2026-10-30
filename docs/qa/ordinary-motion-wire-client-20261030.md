# Ordinary motion client wire candidate

Scope: four production source files, portable helper smoke and offline QA. Based on frozen ui-normal-kill stage (normalKill main 8927943 lineage), frozen motion-lifecycle five sources, and server-owned motion-wire WorldContract. No changes to frozen sources.

Internal paired QA creates actual NewConfiguredWorldMain { RequestOrdinaryMotion = true } before AddChild. Default false retains old request/behavior; no user BAT/CLI. Bootstrap bypasses only BusinessMain configuration dispatch. Explicit opt-in to old strict servers is NOT supported. Same-version exact NEW-ordinary-motion-lifecycle-v1 echo is mandatory. Frame 63058, version 1, unchanged lifecycle DTO.

Full actual client build passed 109.04s, 0 warnings/errors. Portable repository-relative helper smoke built and ran 39 checks in 2.76s. This is NOT actual Main/TCP acceptance. That paired verification is pending; default remains false. Source assets and prior component 10768 evidence are dependencies, not repeated proof.

Observe (read only): Main ordinaryMotionWire.Negotiated/Owner/Actor, ordinaryMotionActor; Actor _authoritativeMotion exposes Owner, WorldRevision, CommandSequence, RouteActive, HoldRun, Terminal, Invalidated, with private last DTO and sequence. Actual positions come exclusively from State raw doubles, never Active frame XY or extrapolation. A 500ms phase lease may hold run with no new positions, not move the character.

Full local receive transport reference, generation, receive lease, authenticated server connection, map/epoch, world revision fence precede lifecycle consumption. Full alive roster ACK before installation. Same-owner Actor replacement/rebind is rejected; death/reentry/disconnect retire. WorldRevision may have multiple valid tick positions. Once terminal matched, same-revision changed point fails; a new command needs authoritative lifecycle/revision order. Life HP0 arrives before Died and immediately retires the Actor: following Died may be EntryUnavailable, correctly ignored, not evidence that Actor directly consumed Died. Road modes remain legacy with zero server motion frames.

Paired Host: 557c97180faee897f6275c645d2e49cc5177bd640ad4b91388aeea4ad8192bd1. Candidate Client: 5234d72164c459edcb4532dcba969ccfd9c1a64175fb34e56d6a68ce23968609. Shared: 3f65bbcca25ab538c830d8d994b937e066140f6a391ae36f015474a62d1e8584.
