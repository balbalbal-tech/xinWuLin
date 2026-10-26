# Count-clarity source checks

Run from the repository root:

```sh
python tools/qa/world-map-count-clarity-20261026/verify_text_patch.py --root .
dotnet run --project tools/qa/world-map-count-clarity-20261026/SourceTextCheck.csproj -- \
  tools/qa/world-map-count-clarity-20261026/change-contract.json .
```

These read product source files; they do not load a product assembly, engine, listener or save. The second command builds only the small Roslyn checker using the installed .NET SDK's compiler assemblies, with no Godot dependency. Its build outputs are test artifacts, not product binaries.

The contract pins the exact six preimages at `8179136d6127e47f326f85884f06a3086d5dfeb4`. It requires every byte outside the listed display/document replacements to remain identical. This intentionally fails after unrelated later edits until a reviewer explicitly rebases the contract; do not weaken it to accept drift. The C# checker parses both preimage and patched text, keeps interpolation expressions and all non-string tokens equal, and rejects syntax errors.

This is source/text evidence, not native PowerShell execution, a full client semantic build, visual layout acceptance, or a repeat of the earlier 29-map engine traversal. Counts `29` and `189` in launcher documentation describe this delivery snapshot; the HUD continues to use the existing live counters.
