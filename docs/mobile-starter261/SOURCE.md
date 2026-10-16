# Earned EXP for the first mobile level

The existing recovered finite task261 is the smallest non-combat producer:
original gtask_main line216 names 拜见野叟, with 野叟 as both giver and receiver.
Admission requires level>=1, task3359==0 and an unchosen route, plus original
room/weight3/50 checks. Action241 increments3359. Reward243 is Exp10 and
964 records MainTask_New1B. No money or item is awarded for261. Tasks262/263
are outside this proposed mobile domain.

Existing StarterStoryService.Accept and Finish preserve the task active slots,
clear four offset slots on finish, set3016 bit12, add exactly10 EXP and retain
the completion bit as the replay barrier. Each action uses whole-state staging,
source-rule validation, actual owner/revision rechecks, durable CommitStarterStory
and only then publication into the existing held Player/Actor identities.
The two actual actions are required; this is not an EXP grant endpoint.

Original uplevel.txt row2 requires10 EXP and awards3 potential. Its full100-row
file is now locally available at experience-resources/settings/uplevel.txt:
1383 bytes, SHA48253d936e687e54cc4c52d7e2f0ece05809a68f249178680cab5e43f8eb8511,
Git blob5bfe179827e1549ff43eb6aa71668dfb56fab64d. The official decoded projection
was strictly encoded toGBK and accepted only after both exact original hashes
matched. No numbers or source bytes were invented. OrdinaryExperienceCatalog
can read this directory unchanged.

source-resources contains all10 exact originals required by the existing
StarterStoryCatalog.Load plus its exact manifest/contract. Four gtask tables
came from the verified current ModernLua resource closure, weapon.txt from an
existing verified Host resource tree, and the five scripts from the uploaded
original GS script folder. All lengths and SHA256 values match the original
manifest. RESOURCE_CHECK.json records their local origins.

growth-resources contains all7 originals actually required by
VerifiedPlayerGrowthEntry, not merely the two entry Lua files. Five scripts
are from the original upload; trigger/time.txt and static_script/lib/item_define.lua
were retrieved from fixed GS5988037 and restored only after exact SHA/blob
matching. GROWTH_RESOURCE_CHECK.json records all seven pinned identities.

The planned network adapter must remain explicitly NEW: the existing2100-series
StarterStory JSON intent is not an original jian2Code quest packet or original
GS NPC event execution. It must resolve actual live/known24849 and current
Player lease, enforce same instance/contact/standing state, and retire menus
across connection/selection/NPC creation changes. It must not reuse the
Li Fengshou script identity or bypass the real task transaction.

Mobile idle resource saves increment Player revision without changing Actor
business revision. A mobile menu therefore needs a separately stated revision
contract rather than blindly copying the legacy menu's Player revision check;
the transaction itself must still receive and recheck the fresh actual revision.
No producer has been installed by this source/resource preparation alone.

## Actual mobile adapter (NEW)

The independent Host partial uses existing versioned JSON opcodes 2100/2101/2102/2103/2106 and reply2107. Only task261 and the actual known/live ordinary24849 are admitted. It requires the current selection/paired-player lease, actual shared-pool NPC root and creation identity, the same loaded map, an idle metric actor, empty pending FIFO/no active route, a 2-mobile-metre contact radius, and exact canonical/store position mirror. This contact adaptation is not the original GS NPC script/event protocol.

A real State request near this NPC captures an expiring owner/task/actor/position proof and its issued player revision. Open consumes that proof. The menu separately captures the same identity proof. Open/Accept/Finish compare the client's issued revision, then permit a fresh transaction revision only when all identities, the complete task dictionary, actor revision and actual position remain unchanged. This separates metric bookkeeping saves from the menu receipt without turning arbitrary stale requests into fresh mutations. Close and selection retirement clear both proof stores. Cached requests rebuild current state without replaying any service mutation or effects.

Accept and Finish invoke the existing service under the Host's captured-lease whole-transaction wrapper. The existing source service selects the first empty2968..2977 slot and stores261 directly; fresh domain therefore uses2968. Acceptance increments3359. Completion clears2968/2978/2988/2998, ORs the existing finite completion mask1<<12 into3016, then applies original reward243 with10EXP. The original source bit ordinal13 is represented by the already recovered NEW low-bit mask; this is not a claim of native GS task-memory encoding. Other slots and2956/3378 remain unchanged. Combined production compiled successfully. Actual261 acceptance/completion,10EXP, level2, original timer and cold-login paths have passed in the combined batch. Final negative-fixture completion is tracked by the integrating batch; this document does not claim an unobserved final count.

## Live task backing after whole publication

Fixed official `xinWuLin@b2ea9805` reads confirm `BusinessServer.MobilePlayerTasks.cs` blob3591b8399d005d9911819c750eeda8c0d4a91584 captures only initial key enumeration; each value delegate resolves the current Store player and its current Tasks dictionary. `NewMobileRuntimeRegistry.TaskStorage.cs` blob9c882c812f3a744b1903aa16917eab1ff487cee4 invokes that delegate on every current-value read, guarded by the same live connection registration. Therefore StarterStory's heldPlayer.Tasks replacement is already visible to live Player reads; no refresh or second mutation is required. Runtime regression should compare2968/3359/3016 after actual Accept/Finish. The MainTask_New1B statistic964 is the existing bounded projection of the completion bit, not a new stored counter or independently replayable reward.

## Growth publication review

The combined Host publication validator first validates the ordinary mobile lease before acquiring the Store hold; inside the unpublished hold it validates the captured peer/selection/epoch/lease, exact live player and actor references plus their pre-commit revisions, and actual registry registration/backing. It does not re-enter the generic authority gate while the Store is intentionally unpublished.

The live NPC `GetLevel` adaptation rereads the complete actual LearningActor snapshot twice per named callback, so a successful ordinary upgrade is visible without a copied-level refresh. Life-skill6094 projection likewise uses a fresh actor revision and unchanged authoritative Skills. Native paired NPC+D6 is still outside this recovered load domain. A separate known limitation is remote observers: current growth publication sends own84; an already known remote hero retains its prior displayed level until a new82. The new82 producer already reads the current actor level. This is a future actual observer-broadcast producer, not an EXP transaction defect.
