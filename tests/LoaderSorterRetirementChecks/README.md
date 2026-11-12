# Loader/sorter retirement evidence

Six ordered checks passed in one controlled native run using four empty MeshInstance3D nodes. Real production UnloadMap frees the old owner children. The successor sorter is invoked directly via _Process(0), prunes invalid IDs and reranks the two survivors. A second direct call is stable; finally the ten owned node objects are invalid and Entries is empty. No map, PNG, mesh resource, collision or material is loaded.

OwnWorld3D does not isolate the static table. Initial Entries must be empty. Private reflection reads only IDs; it never removes them. No Forget is called before the retirement observation. Public Forget is used for surviving fixture nodes only after observations. Lazy retention characterizes current implementation, not a requirement that future eager cleanup would violate.

Production Loader/sorter MVID is observed at runtime; its PE/PDB hashes are externally pinned. Probe MVID is static PE evidence, not a separate loaded observation. Final node invalidity is not global resource-release proof. Failure paths make no complete cleanup claim. No Main, player entry, GPU result, Auth, Store or network execution.

Run `python3 -B validate.py` here to validate published bytes and actual report/logs without compiling or launching Godot. The optional reconstruction recipe below has not been executed and does not reproduce historical process supervision.

## Optional reconstruction, not executed
Use the four exact C# files in this directory, Godot 4.6.3 Mono and its source generator, .NET 8 reference assemblies, the hash-pinned FiniteMap25Loader production DLL and its Shared/Godot dependencies identified by the existing Map25 finite-loader evidence. Historical binaries are not included. The observer intentionally requires production MVID 3bbb23be-f568-40b0-a9fe-2abece979213; a rebuilt production DLL must not silently substitute for it.

Compile a MapRetirementChecks assembly with assembly and target framework attribute generation disabled, the supplied AssemblyInfo/TargetFramework sources, nullable enabled and portable embedded-source PDB. The actual analyzerconfig arguments must all resolve to the intended configuration: ProjectDir, GodotProjectDir and decoded GodotProjectDirBase64 must equal the new project root, and the generated ScriptPath must be exactly res://RetirementProbe.cs. Confirm raw type/ScriptPath and PDB source identity before any engine run. Place the resulting assembly and dependencies under .godot/mono/temp/bin/Debug, use the supplied project.godot/scene, set RETIREMENT_REPORT to a fresh absolute report path, and use headless dummy rendering. This recipe is guidance, not a newly executed build or portable supervision guard; separate local bounds and process cleanup are necessary.
