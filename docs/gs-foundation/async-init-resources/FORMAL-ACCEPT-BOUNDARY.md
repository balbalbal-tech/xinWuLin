# Formal accept remains a separate caller integration

This internal fixture supplies real Init/UnInit semantics. It does not install a parallel unregistered production accept route or assert an outer accept return1.

The source caller at 0x4ab4e6 must preserve these branches:

- Native accept EINTR retries; errno11 means the proved would-block branch; other errors remain distinct
- Setup result other than1 closes that candidate at 0x4ab616, writes local fd=-1 at 0x4ab61b, then 0x4ab622→0x4ab6fe→0x4ab57f accepts again. Segment SendOnce0 is not the full caller's return
- Successful setup precedes actual body construction, then real epoll ADD at 0x4ab68f, then Init at 0x4ab6d8
- ADD/Init failure reaches the direct-destructor/deallocation/caller-close chain. Init's internal buffer cleanup has already preserved its own partial field prefix
- Only complete Init success writes caller local fd=-1 and initialized flag1 at 0x4ab6e6/0x4ab6ed. Source scalar stores and NEW real ownership transfer must remain separate

Before exposing a formal accepted-resource owner, the epoll identity lifecycle must be implemented and tested. The proposed NEW representation is a nonzero process-unique key, never reused in that process, bound before ADD to the same actual body and the actual epoll generation/owner. Kernel userdata must not be zero, an old ELF address or an unbound readiness token. A successful actual ADD, not a supplied bool, establishes registration.

Source cleanup has no DEL call. Any DEL added for managed resource safety is explicitly NEW. Even successful DEL does not revoke events already copied by epoll_wait, so neither keys nor body associations may be recycled for another connection. Owner/generation checks and never-reused keys must reject stale and foreign-owner events. DEL failure must retain a bounded retired record with the actual failure result, not silently free/reassign the identity. Unknown native close outcomes cannot be treated as proof that a kernel registration disappeared.

The existing epoll-before-listener close order must remain actual. A connection-long DangerousAddRef on epoll would defer that close and is therefore excluded. Future registration syscalls borrow only during the call under the proper owner lock. Acceptor shutdown, connection shutdown, late copied events, natural fd reuse and unregister failure require explicit tests before the formal integration is opened.

No epoll_ctl, event lookup/dispatch, retry-loop placeholder, callable cipher replacement or formal success API is implemented in this slice. The future integration must at least demonstrate failed first setup followed by successful next connection, and distinguish later ADD versus Init failure cleanup/return behavior.
