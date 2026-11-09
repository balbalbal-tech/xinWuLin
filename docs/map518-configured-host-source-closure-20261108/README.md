# ConfiguredWorld Host source closure

Stacked on `19029e4f6cc3afae0f1846c44a29d2158cc100e5`. No production activation or default availability change.

The earlier audit identified CLR type identity as a blocker: a new Catalog in a test assembly cannot simply be passed to old Host/session binaries. This component compiles every current source file declaring the production `Jianxia2.BusinessHost.ConfiguredWorld` namespace, including the real Host, Entry, Catalog, all catalog-consuming stores, travel, combat, field AI and character-directory classes. It does not trim branches from the Host or replace those classes with mocks. The namespace contains 113 files, about 868 KB and 9,487 lines. One additional real cross-namespace `CombatBridge/ConfiguredWorldHitGeometry.cs` source closes its catalog-typed constructor boundary (114 total). All 816 tracked Online C# files were present when selecting it; no alternate namespace syntax was found.

The existing 86 pinned formal Host dependency DLLs remain references for unchanged types outside this namespace. Intentional source-over-binary CS0436 warnings are suppressed; other warnings remain errors, checked arithmetic remains enabled, analyzers are not disabled, and build uses one MSBuild process with shared compilation disabled. This is a namespace component, not a claim that the full Host project was rebuilt.

After compilation, a metadata/reflection-only program checks that Host, Entry, Catalog, Save and Travel belong to the new assembly. It walks all types in the namespace and their declared fields, constructors, methods, bases, interfaces, and nested generic signature types, rejecting any reference to an old assembly's ConfiguredWorld type. No Host is started, no account/token/save is created and no client engine is run.

The source manifest records each selected file's hash. The selector fails if the known source inventory changes, requiring review at integration time. This guard does not prove behavior of all optional branches, but prevents treating a partial old/new type mixture as a compiled configured-world runtime.

Actual authenticated TCP entry, client Main mount, full project packaging and visual acceptance remain separate gates. 518 remains unavailable. Shared entry/Host/Main changes on other unmerged routes need deliberate integration before producing a unified runnable build.

First compile: 2 CS1503 errors in combat/guide sessions identified the omitted cross-namespace HitGeometry constructor, 4.27 seconds, no guard trigger. Adding that original bridge source corrects the source selection; no production logic or assertions are removed.

Final result: 114 original source files compiled, 0 warnings / 0 errors; 490 runtime types and 6888 declared signatures checked without old ConfiguredWorld type leakage. Unchanged guard 5.27 seconds, group RSS 609780 KiB / single 456608 KiB, no trigger. Host was not started.
