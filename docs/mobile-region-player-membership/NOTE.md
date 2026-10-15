# NEW per-sampler Player membership

The current bounded Host now maintains a distinct intrusive Player chain for each actual sampler/registry pair. Each Ready member captures its exact selection, runtime handle, lease, Player wrapper, persistent backing address, registry-local pool index and independently constructed KNode. It never uses receiver-link indices as native global Player indices. Two maps may reuse the same local index without sharing a chain or lifetime.

Ready prepares an identity-checked member, admits the existing subject/receiver, appends the node, then commits Ready. Failure unwinds only this invocation's additions under the Host gate; ordinary detach semantics retain activation/cursor effects. Leave and portal retirement unlink the exact old member before revoking its lease/runtime. Repeated old removal cannot remove a new node. A chain lookup revalidates the current wrapper and lease. Existing crossmap deferred departure publication is preserved.

This is NEW membership for the existing bounded per-map sampler, not proof of native spatial Region assignment or the global1800-slot pool. The original c8 traversal in docs/region-receiver-order requires actual spatial membership and complete Player update dependencies. No4dc0c2 invocation, AOI distance rule, native timing or packets are added. IntrusiveLists is reused through the existing project-reference closure.

Validation uses the actual Host and two TCP accounts: both Ready, one player travels while the other stays, target pending45 has no Player node, then target Ready creates a new node in its own chain. It verifies live identity resolution and preservation of the stationary player's node. Session13882 ended naturally with exit0: actual Host Debug0warnings/errors,30 checks PASS.
