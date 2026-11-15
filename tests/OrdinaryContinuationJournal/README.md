# Ordinary continuation journal (NEW read-only projection)

NEW read-only implementation. After the existing root-load/commit integrity chain and the current View local ValidatePlayer checks, projects stored acceptance/completion receipts for 283, 293, 294 and 295, at most one status summary per task, retaining separate acceptance/completion revision and receipt identity. Actual completion XP is the persisted before/after difference, not the requested reward or current balance. Existing Tasks (20) and JournalRewards (17) limits and authority paths are unchanged.

The optional v1 snapshot belongs to the same character, generation and player revision. Missing DTO snapshot means the producer did not provide it, not that the character has no task. A valid empty snapshot only reports no recorded accepted continuation in that snapshot. It does not advertise current acceptance or completion eligibility. Explicit JSON null is currently rejected by the strict shape parser; the real producer omits null through JsonIgnore.WhenWritingNull.

Compatibility is one-way: new clients can accept an older producer that omits the field; old exact-shape clients reject the new field. Client and server must be upgraded together. No bidirectional compatibility claim.

The view appends independent history to existing selected-task detail text. With no selected row, the existing detail panel (and this history) is not visible. No new action, navigation, request, eligibility, filter or save operation is introduced. Existing StarterStory owner/session/epoch retirement and Accepted/Saved handling remain authoritative; none has yet been exercised natively by this batch.

294/295 remain unsuitable to enable until the separately held four-NPC AdventureEnvelope budget fix is authorized and published. This package does not include or bypass it. No original task-stage parity or task296 location is claimed.

Verification performed (see validation record below): full Shared, Client and Online C# type compilation; a small actual producer-method cut to real Shared WireJson and complete StarterStoryEnvelope check, with explicit storage-receipt outer doubles and unused player-boundary facade. These are not Store/Host execution, persistence/replay runtime acceptance, native layout or online lifecycle testing. Receipt digests remain integrity fields, not resource/configuration byte-hash gates.

Final producer gate omits the field for MobileTaskFlow, persistent MobileMetricRecords and MobileRuntimeRecords owners. During commit projection it consults the provided next-root authority state rather than only the previously published root. No complete root receipt revalidation is claimed for each View.

The included check sources compile together with production client/Business/StarterStoryEnvelope.cs against the matching full Shared assembly. They are not a separately executed MSBuild project. GlobalUsings reproduces implicit usings. No test source invokes application startup.

Transport remains FrameCodec.MaxPayload=65531. Conservative new-field increment is at most 1334 ASCII bytes (four completed rows, maximal positive integer widths). The executed small fixture only asserted <65536 and did not print its exact byte count; that is not a precise frame-limit test or proof of all 120-item/dialogue combinations.

## Actual validation record

```json
{
  "shared": {
    "started_utc": "2026-11-15T01:22:22.566744+00:00",
    "exit_code": 0,
    "timeout": false,
    "elapsed": 9.702939473998413,
    "pid": 5,
    "remaining": [],
    "inputs_unchanged": true,
    "output_sha256": "615a42ea41089ab667ad4a524937dbb239c12d9d052c82b0f28e2cb6c5c9beb8",
    "scope": "shared type compile only; output never executed"
  },
  "client": {
    "started_utc": "2026-11-15T01:24:45.271271+00:00",
    "exit_code": 0,
    "timeout": false,
    "elapsed": 60.206883908000236,
    "pid": 5,
    "remaining": [],
    "inputs_unchanged": true,
    "output_sha256": "5b87593f049436bbf888b9ec02f7051b630bac983cb582c69bb72dec4b6466ed",
    "scope": "client type compile only; output never executed"
  },
  "online": {
    "started_utc": "2026-11-15T01:29:34.064689+00:00",
    "exit_code": 0,
    "timeout": false,
    "elapsed": 32.516122699000334,
    "pid": 5,
    "remaining": [],
    "inputs_unchanged": true,
    "output_sha256": "c2bbdfbdcde981b63dba06101aad3361aa595be93cbc0f4d7b082befec551fb8",
    "scope": "online type compile only; output never executed"
  },
  "contract": {
    "started_utc": "2026-11-15T01:29:07.953574+00:00",
    "elapsed_seconds": 1.3952141440004198,
    "stages": [
      {
        "stage": "compile",
        "exit_code": 0,
        "timeout": false,
        "group_remaining": [],
        "leader_reaped": true
      },
      {
        "stage": "pure",
        "exit_code": 0,
        "timeout": false,
        "group_remaining": [],
        "leader_reaped": true
      }
    ],
    "inputs_unchanged": true,
    "scope": "Exact continuation producer method with storage receipt outer doubles; real Shared615a42 DTO/WireJson and full StarterStoryEnvelope plus exact Object helper; unused PlayerValid throws. No BusinessMain/Host/Store/receipt/transaction/Godot execution, no authority or native claim."
  },
  "production_manifest_sha256": "6e23969ae5bf9a09f58e317c298ce40aae4de915b15dbf0f18b9dd0ae8cb8d28",
  "baseline": "92be13e769e07106667810811f86e6b6205363c5",
  "not_verified": [
    "Real Host/Store transactions or saved replay",
    "Native layout and lifecycle/online acceptance",
    "Maximum combined dialogue and inventory packet size",
    "294/295 playable while four-NPC budget fix remains held"
  ],
  "byte_budget": {
    "kind": "static conservative JSON increment upper bound, not runtime test",
    "max_added_bytes": 1334,
    "frame_max_payload": 65531,
    "assumptions": "four completed rows, maximum positive numeric decimal widths, fixed ASCII property names/hash/phase; accepted has shorter phase, no completion hash, zeros. Revisions chosen for width, not legal order. Existing snapshot/dialogue/item maximum not proved.",
    "fixture_exact_bytes": "Not printed by prior pure; do not reconstruct as an observed runtime byte count."
  },
  "pins": {
    "shared": "bf0287196763feb1634cedc38f2eb24a55a4b10a6a70c2ad5cb05e75afc2ff23",
    "client": "3f5462bcc41332dd804dbbeff65ad77012975178d9d9282b4fed854cefe44044",
    "online": "1c0651773f326255aa1d624d5e5ac535606ed5aadf95d2eec74f35d57c9e97b1",
    "contract": "5a5612826d209af5062c4ad151be239f360f040e154921e368f274512dbf06bc"
  }
}
```
