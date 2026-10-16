# Original Say receipt to mobile text menu

This is a NEW cross-version projection of an actual original Say commit. It is not a new Say implementation. `SendMobileOriginalSayMenu` consumes the actual registry's `PlayerIssuedSayMenu`, validates the live Player sender, target and outer RPC request, and pre-encodes the entire 242(clear), 230(name), 229(title), 228(options) sequence before enqueueing it on the captured peer FIFO. Options retain their original zero-based indices. Source callback bytes are never exposed to the client.

The outer actual 241/240 dispatcher must supply its request guard and emit one 41 completion after dispatch; this helper does not complete a request. The combined real-request integration now consumes this helper; installing that explicit test domain remains a separate operation. It is limited to the existing explicit NPC dialogue test and Bounded profile. The real target name and committed title/labels are decoded strictly as GBK; malformed/unrepresentable input fails before any menu frame is enqueued.

A Say with zero choices clears the mobile display but does not clear the original saved-menu slots. Source mutations already committed by Say are not rolled back when projection or a later callback fails. All packet encoding precedes sending, but enqueuing is not proof of remote delivery.

Source basis: pinned GS Say E36A64/E3526A/E36398 and original menu E369B7; the PC packet is not the mobile packet. Existing pinned mobile text menu codecs preserve false text-ID discriminator plus String16, and 228 order. The live core separately owns P875 menu state and saved-record lifecycle. Input, text-ID and formatted parameter paths are outside this plain-text producer subset.

Validation: combined actual Host/facade run 42011 completed naturally with exit 0, Debug 0 warnings/0 errors and 84 checks. Real 241 invokes the original Say, projects its committed receipt through this sender, then completes once with 41. Real 240 exit invokes the original callback and clears the caller menu. The domain is not installed by default; other choice bodies are not established by this result. No standalone sender-only test is claimed.
