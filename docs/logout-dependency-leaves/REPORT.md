# Logout dependency leaves

Fixed GS source: `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`.

This batch restores three exact source resources and a finite reader:
`VerifiedLogoutDependencyEntries.Read(directory, exactPath)`.
The directory is `ModernLua/data/player-events/logout-leaves`.
Unknown paths reject. Original byte length and SHA256 are checked before adaptation;
PINS.json also records each verified Git blob. val2str was recovered from the official
connector's UTF-8 projection by reversible CP936 encoding and matched its exact blob.

## Actual construction and wiring

Compose the reader before `VerifiedEquipShopEntries.Read(equipShopDirectory, path)`
and `New_FixedConstructionSources.Read(path)`, as in the committed fixture.
`globaldatasync.lua` actually executes Include(sdb), Import(define), Import(val2str),
Import(define), in that original order. The new val2str entry is consumed by this
Import, not an unused catalog placeholder. Existing sdb includes class, imports
real globalfunctions and mem; class includes tag. Existing verified adapters retain
that graph and the tag/class construction. No new native registration is needed.

The second actual leaf, `missions/nvn/data_mgr.lua`, includes the same sdb and executes
its original `DataMgr()` and `Init(SDBKEY)` calls. Its twelve entries create SDB handle
tables through the existing class/tag implementation. This does not request relay data.

## Explicit Lua version adaptation

The modern harness uses Lua 5.5.1 and preserves exact original resources on disk.
After identity verification only these two single-occurrence Lua4 table iterations
are adapted to modern `pairs`:
- globaldatasync: `for k,v in g_tGushiTask do`.
- val2str: `for k,v in t do` (inside st2).

No Include, Import, function body, option, constant or gameplay branch is removed.
The data_mgr resource is returned byte-for-byte. Existing sdb/class/tag fixed
compatibility remains in VerifiedEquipShopEntries; it is not duplicated here.

## Validation and boundary

Driver 20025 naturally exited 0. Debug build: 0 warnings, 0 errors. Native build
used `-Wall -Wextra -Werror`. All 13 checks passed: real globaldatasync construction,
six captured original functions, real val2str Import and sdb/class/tag order,
real data_mgr top-level construction, cached identity, incomplete-root rejection,
and retirement of VM references.

No relay, logout, award, player-save or cross-server business handler was invoked.
The complete `New_IsolateExternalVmTargets.Prepare(playerlogout)` remains blocked
by other unclosed original dependencies. This batch must not be presented as
working logout execution or a complete 3v3 module.

Official ModuleLoader input blob: ed996f4a7cd7a12d6f00e6b2e97aacf47c9237e6.
Official equip-shop reader: e756138703a2c2d018c7722c08f106d071253b7c.
Official common source reader: 0892f971bdd1c4d48c4fe3c2f664964df7f86a7a.
The existing root .gitattributes blob df182709433e19d18425876043afe46fd85e8f4a
already protects `/server-business/ModernLua/data/player-events/** -text`, including
all three resources; no attributes change is required.
