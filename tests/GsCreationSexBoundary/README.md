# Existing authoritative creation-sex policy boundary

This test compiles the actual unchanged `AdventureInitialPolicy.cs`, using pinned previously verified Host DLL types (SHA2569a563c34657eff7dd46b8fcf36e5cb5bad6f617175cbc5270f2550f69d3060be). Only the intentional duplicate overlay type diagnosticCS0436 is suppressed. No analyzers, resource guards or compiler checks are disabled.

It exercises existing NEW fresh identity policy, not an invented sex-from-career mapping:
-Canonical male uses appearance1011, sourceSex1, policyv1/hash; canonical female uses appearance10212, sourceSex2, policyv2/hash.
-Actual NewPlayer produces explicit identity, generation1, zero task progress and no items. ProfileValid and request/presentation gates reject cross-sex appearance, policy/hash/version mismatch and aliases. NewPlayer alone is an unchecked lower-level constructor; it is NOT admission. The tests explicitly show invalid constructor inputs remain unadmitted.
-In-memory JSON roundtrip retains identity. It is not an actual Store cold-open test or authenticated creation flow.
-Request digest binds explicit gender and appearance. No inference from career, equipment, name, body or selected NPC is allowed. Existing policy explicitly says appearance is cosmetic, not original GS birth/default/sect/body data.

No runtime code or existing policies are changed. This evidence supplies reuse requirements for a future fresh-only same-root GS profile: persist and validate character generation, explicit canonical gender/sourceSex, creation policy/hash and presentation together before evaluating original Sex1/2 conditions. Existing Adventure uint character IDs/long item IDs and progress are not transferable to schema16's64hex identity; no migration or live ownership is established here. A separate new manifest, explicit user creation choice, authentication, lease/CAS and cold-open validation are still required. Existing schema16 creation has no gender field and remains unchanged.

Original task admission stays closed. The weapon262 binding is available at18f18ff78; original package2/96/1 already has grant/bag-only metadata in SourceItemCatalog. Neither is granted by this test. No original hook is assumed.

Run with existing lock and unchanged120s/1024MiB group/768MiB process guard:
`dotnet run --project tests/GsCreationSexBoundary/Test.csproj -p:HostAssemblyDirectory=<verified-host-output> -p:UseSharedCompilation=false -p:BuildInParallel=false -- "$PWD"`
No Host/Client/Godot, network, new save or full acceptance run.
