# Ordinary crafting basic-tab ownership

The existing basic-skills tab now rejects callbacks from a retired, replaced, hidden, detached or deletion-queued crafting panel. It uses the same current-panel gate as the neighboring life-skills tab. A valid current tab invokes the same event once. No crafting request, cancellation, quantity or eligibility policy changes.

Fixed source: `fd565cb52c926a388e45db8056653a6bcf654d1d`; original UI blob `105d6f152712f8a1b0223b3d462c913e276bbe1b`. `BusinessMain.OrdinaryCombat.OpenOrdinarySkills` toggles an already-open skills window closed, so a retired UI callback is not harmless.

Run `python3 tests/OrdinaryCraftingBasicTabOwner/check.py` from the repository root for exact-hunk and gate-reuse verification. The complete modified partial compiled against real GodotSharp 4.6.3 and .NET 8 reference assemblies with narrow business/SourcePrefab facades. Direct-csc `/noconfig` exited 0; the only warning was CS0067 for an event unused by the isolated facade graph. No DLL or engine was executed. Native interaction acceptance remains pending; these checks do not prove native event ordering.
