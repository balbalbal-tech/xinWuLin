# Explicit runtime binding input versions

The portable configuration compiler now accepts the exact pair version 1 / NEW-explicit-source-runtime-map-binding-v1 or version 2 / NEW-explicit-source-runtime-affine-binding-v2. Unknown versions, mismatched policy, duplicate JSON fields, unknown fields, oversized input and a non-null affine on version 1 are rejected. The original binding file bytes continue to determine runtimeBindingConfigurationSha256; the compiler neither normalizes them nor substitutes the existing 624-map manifest pin.

This is input format recognition, not projection approval. The production SourceRuntimeMapBindingCompiler still validates definitions, whitelist, numeric ranges, projection identities and explicit launch opt-in. The Python compiler does not calculate C# plan hashes or authorize runtime activation.

No published map data or launch defaults change. A new binding requires a separately generated catalog with its own exact binding hash. GS100's first preparation envelope may omit the optional population catalog and consume authoritative GS input directly.

Validation: six synthetic Python format tests passed. The complete 693-map v1 compilation using actual recovered fixed input was compared with the unchanged compiler: exact object and canonical-byte equality, 7,536,747 bytes, SHA256 dd517bb7a16fe1649a40455d23924484c6e2024173a42f032541c4ad6826dc25. This does not claim C# execution or game acceptance.
