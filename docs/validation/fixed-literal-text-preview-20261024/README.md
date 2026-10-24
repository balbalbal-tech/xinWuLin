# NEW fixed literal text preview

This is an explicitly configured, read-only interpretation of one complete literal `main` / `Talk(1, "", body)` script shape. It is not the original Talk VM, original opcode 28, a SetNpcScript binding, a task, callback, or transaction implementation. Existing learning-NPC behavior is unchanged.

## Source and consumer

GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`, `script/江南区/泉州/npc/衙门卫兵.lua`, exact 87 GBK bytes, SHA-256 `69f0752db0da4fe9fcc9f0f46fef5e3c8ab11e32ed6f784fcec53821e379956f`. The two configured original fixed-record identities are rebound to their actual source script paths. The body hash is UTF-8 of strict GBK-decoded literal text. Raw scripts/tables/packages are not included. Unknown source models remain unmapped and use the existing explicit shared placeholder.

`attach_text_preview_input.py` attaches the relative-source spec to a fixed preparation envelope. Formal PrepareBundle exports `public-contract.json.text-preview.json`; normal Load/Revalidate repeats source and identity checks. Client opt-in is `--mobile-text-preview-mode same-version-read-only-v1 --mobile-text-preview-contract <absolute file> --mobile-text-preview-pin <SHA256>`, alongside the existing fixed/source contract options. Absence preserves the default route.

The distinct NEW wire uses 2995–2999. Host Open/Close consumes the actual authenticated player lease, current dual rosters, world/selection/instance epoch, receipt, creation/root/FIFO identity, runtime UID/generation, native shared membership, alive/idle state, navigation and existing NEW 2m contact budget. A shared-region root is validated with the same formal session.RequireMembership used at commit; private-region roots retain their private-owner check, and unknown membership profiles fail closed. No ownership check or distance check is removed.

The production protocol facade validates its exact current owner/target and the pinned body digest. Godot presentation uses `Label.Text`, so source color markup remains literal. The only UI action closes the preview locally. Both authority flags are always false.

## Reproduction and scope

Build `tests/SourceFixedTextPreview/SourceFixedTextPreview.csproj` and `tests/SourceFixedTextPreviewHost/SourceFixedTextPreviewHost.csproj` in Release, with `-m:1 -p:UseSharedCompilation=false`. The preparation test accepts envelope, maps package, map25 navigation, nonexistent output directory, exact source script. The live test accepts launch, maps package, map25 navigation, map8 navigation, validated existing bootstrap projection, business-data directory and nonexistent fresh save directory. It never reads a user save or starts a listener. The native business Lua library must be available as for ordinary reconstructed Host tests; the guard script itself is never executed.

The internal Stream facade entry shares TCP reset/generation/keepalive logic and accepts no business identity. The internal offline Core entry is single-shot, restricted to the existing GS100/client25 shared source/text profile, and forbids subsequent listener start. A future single-map merge must explicitly reject its activation mode here; this candidate contains no B1/C1/C2 single-map activation. Actual Core.Init and existing PollMobileBootstrapOnce are used, with an injected test clock, not an invented scheduler or identity. Faulted Init cannot poll, reinitialize, start a listener or admit a transport.

The default live test uses bounded in-memory duplex streams only. Optional `--once-localhost-zero` performs exactly one localhost:0 failed-connect probe to hold an old TCP continuation; it must not be used to scan other ports. The recorded probe really remained pending and could not close its replacement.

Results: 41 formal-source/wire/pure-client checks; 14 helper-input checks; 52 real Host/facade/lifecycle checks. The live chain uses genuine registration, character creation, selection44/ready45, fixed rosters and actual82 consumers, original-nav47/49 movement, far rejection/near literal delivery, identity/epoch/UID/generation/origin/menu/replay refusals, disconnect/login and old-owner token rejection. No fake Peer, reflection authentication or identity injection is used.

Host/test builds and the full Godot.NET.Sdk 4.6.3 client compile succeeded with zero warnings/errors. No Godot GUI/render acceptance, original GS executable, native Talk state machine, deployment, original script callback, task grant or trade is claimed. Existing shop handler is intentionally unchanged; its separate shared-contact issue is not hidden by these text results.
