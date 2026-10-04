# Pending validation; none of these draft tests has run

1. Obtain the approved SDK/runtime in the selected environment; verify its
   version and hashes. Compile the isolated exact patch in Debug and Release
   using serial builds, no shared compilation, and the agreed memory/CPU limit.
   Establish a new independently named FormalAccept test assembly. Check all
   nullable/accessibility/warnings; Python checks do not establish compilation.
2. Real own-loopback EAGAIN returns-2 with no owner; real success sends the exact
   setup envelope, constructs the real body, ADDs that same body, performs actual
   Init, preserves peer16 and state parameters, and only then publishes. Compare
   actual F_GETFL changes with the accepted blocking-candidate prefix. Label
   unforced EINTR/fatal accept errors as model/static only.
3. Force a real first setup failure through an owned socket boundary, then accept
   and install a second own client in the same helper invocation. Check actual
   close and retry, state/RNG effects, and absence of fabricated setup/accept
   returns. Do not claim a failed connection transmitted zero bytes unless the
   peer actually measured that result.
4. Exercise real ADD failure where feasible using only owned epoll/socket
   resources; verify original direct cleanup and no successful output. Preserve
   separate Init0 and exception prefixes. If a rare actual Init0/syscall failure
   is not exercised, report static/model coverage explicitly instead of injecting
   a production success/failure callback or claiming a native observation.
5. Verify every fixed precommit boundary: before accept, after setup/construction,
   after ADD, after real Init, and before transfer. Real Init1 pretransfer failure
   must use actual UnInit then direct Destructor/Drop with count1. Inject failure
   after UnInit returns, retry, and count that call exactly once. Also distinguish
   an UnInit that throws after writing Phase.Uninitialized; its return journal
   must remain unset so partial cleanup follows the existing retry policy.
6. In an actual controlled ownership fixture, keep the original body session,
   candidate access and registration session across joint transfer. Show ordinary
   operations fail before unlocking while Dispose still succeeds. Check old
   candidate/arena public close refuses and physical arena membership remains.
   The old arena knownness-copy entry must also refuse. After successful
   out, assert no registration epilogue DEL or direct-destructor cleanup occurred.
7. Installed Dispose must decrement the same actual source reference1->0 once,
   run real UnInit/Destructor/Drop, and restore actual buffer budgets. Test
   repeated/concurrent Dispose, partial zero-count cleanup and explicit pending
   retry. A failed cleanup must retain its reserved slot and real prefix. Never
   retry a bare fd or reread dropped source fields for repeated NEW completion.
8. Close the actual acceptor first, then dispose the installed owner through its
   matching cleanup-only session. Test concurrent shutdown, unrelated owner and
   candidate refusal, late/copied/foreign keys, and naturally reused fd integers.
   Success DEL never recycles keys. Preserve uncertain records and actual close
   observations; model rare native close errors if they cannot safely be forced.
9. Exercise actual 32-slot owner retention and the separate epoll/buffer budgets,
   including cleanup failure. Do not reset process key counters or pretend the
   2MiB backing budget holds32 maximum65536-byte buffers. Losing a wrapper before
   Dispose is a documented explicit-lifecycle limit, not a passed cleanup test.
10. Run bounded affected old suites before/current for Candidate, Unpublished
    Async, Async Init/Release, Epoll Registration and startup shutdown guards as
    justified by the five shared deltas. Preserve exact fixture pins. Use a
    finite set of compiled mutants only after a passing runtime baseline, and
    report cleanup-refusal terminal failures accurately. Finish a source-only
    latest-main server build with the exact five-DLL/CompileRemove graph and
    unsafe=false. Parent independently accepts and integrates only afterward.

Batch APIs at0x4ab78a/0x4abb42, event reading/dispatch, actual Encode/Decode/Verify
execution and authentication remain unfinished. Original GS/vendor/Lua inputs
are static data only. World database, paused column16 and security/signal changes
are outside this draft.
