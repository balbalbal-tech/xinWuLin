# Original network LZ4 dependency lookup

Static read-only, 2026-10-15. No binaries executed, loaded or decompiled because no credible original implementation binary was located. No protocol implementation change.

Fixed sources: jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8 and resource repository jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72.

The existing verified jian2Code FULL_INDEX contains2024 files:2022 C# files plus .gitignore and Assembly-CSharp.csproj. It has no DLL. Its csproj references Main, but without the actual type definition/assembly metadata this does not prove that Main owns lz4.

The fixed jianxia2 Assets tree maps Plugins to59f9d2af34267686aef011af847091d4cc9f93db and Scripts to488373e6f5475efb2988b69383a80bc1f48ca657. Complete recursive Plugins has519 entries and Scripts1469 entries (truncated=false). The DLL inventory is recorded in RESOURCE_INVENTORY.json: DOTween/DemiLib, NuGet tooling/framework libraries and XLua platform binaries. There is no Main.dll, Assembly-CSharp.dll or named LZ4 plugin. No claim is made that every opaque library was disassembled.

IMPORTANT: Scripts/Assembly-CSharp/Network/lz4.cs exists at blob5070a3c49f22fb5fe4dc62aa57991d34d822e892. It is a placeholder: constructors return IntPtr1/2, both compression and decompression only Buffer.BlockCopy, flush returns zero bytes and release is empty. This cannot establish original compression framing. The fixed resource version contains this same blob; it is not just an observation about moving main. A text copy is retained for review. The resource project therefore must not be used as a standard-LZ4-frame oracle or as proof of successful native compression support.

Complete recursive OtherAssets1854 entries and Resources10568 entries also have no DLL, APK/IPA/archive or managed-code candidates by path/extension; full extension counts and exact tree identities are recorded. OtherAssets consists of Unity assets/prefabs, images/audio; Resources consists of animation/prefab/font/image/shader/movie assets. Local filename checks across workspace, /tmp and /workspace/shared found no original Main.dll, Assembly-CSharp.dll, LZ4 DLL, APK or IPA. This is bounded resource inventory evidence, not a claim about unavailable external archives.

Result: exact original CompressStream/DecompressStream format remains unresolved. Required next evidence is an original managed/native dependency defining those exports or an original packaged client with static metadata; current resource stub cannot remove that blocker. No guessing standard LZ4 frame, block mode, dictionary lifetime or flush framing.
