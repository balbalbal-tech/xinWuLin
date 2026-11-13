# Standalone cost-point2 protocol foundation

NEW isolated protocol foundation, not a life-skill UI or server feature. One new production file encodes/decodes standalone opcode603 mask2 requests and decodes exactly24 body bytes (four uint counters and opaque ulong NextRecoverTime). No request is sent, no UI consumes it, and no crafting/gathering/claim permission is added. SkillInfo4 is unchanged; query30 remains unsupported.

Actual validation at fixed f11ef9e2:31 unchanged protocol sources, one codec, Program and explicit GlobalUsings compiled together with163 net8 reference assemblies. 2026-11-13 16:48:48–16:48:50 UTC, whole1.698s, csc1.307s, checks0.103s; both stages exit0 and process groups closed. Six groups/80 assertions passed;0 compiler diagnostics. The prior v1 compile failed CS0246 because the fixture omitted System.IO. No v1 checks executed. Its failure is retained; v2 changes only fixture implicit namespaces, not codec/test semantics.

`python3 -B tests/MobileLifeSkillCostPoint2.Checks/verify_saved.py` verifies saved logs, fields, file hashes and negative record models. It does not rerun C# or independently inspect PE/PDB. Add `--repo .` to require the exact31 baseline sources and candidate in this checkout. This fixed-source gate may fail on later legitimate changes; do not weaken historical identities.

The normal SDK recipe is provided but was not run: `dotnet run --project tests/MobileLifeSkillCostPoint2.Checks`. The recorded actual used direct csc, not MSBuild. No SDK/binary artifacts are committed. The prior baseline contains authentication schema declarations; this fixture never invokes authentication, creation, selection, Store or server workflows.

Original source provenance is fixed jian2Code28a9. Original callback/server timing, endianness and live replies were not observed. RPC error/EOF/ownership/freshness policy belongs to a future caller; envelope tests do not establish endpoint acceptance. NextRecoverTime is never converted to a clock or eligibility conclusion. No native, network, server or full-client acceptance is claimed.
