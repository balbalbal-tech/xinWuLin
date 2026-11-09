# Exact-source integration receipt, no new execution

Base c81699e26214208941256764cada1cb436f294e0 plus the original ff71 Root.cs and Root.RoleMenu.cs changes. The historical third change, TaskSessionLifetime, is already byte-identical in this main and is not reapplied. The historical three-source patch remains provenance.

All351 production Compile files are byte-identical to the original executed352-input fixture (the remaining input is its unchanged Probe). All659 original final-manifest paths, including output PE/PDB, project/configuration, scripts and result logs, still match their pinned hashes. All86 original references,10 embedded resources and7 primary runtime inputs match. Embedded resources also match current main.

The original Store77bf/Corefa41 outputs remain their exact executed bytes. Their50 actual source/project/resource inputs match current main and the later successful donor sources. No cf47/Core1448 DLL substitution has been made. This receipt reuses the original normal95/cancelled94 result, not a new run on main and not a run of the newer donor binaries. The limited historical test scope and original guards remain exactly as documented in the original189 package.

This audit changed neither main nor any executed fixture/output. It only records the current source mapping after the sole main owner applied the two exact Root files. No Actor, additional model, Publisher callback, ordinary Main/login or other new coverage is inferred.
