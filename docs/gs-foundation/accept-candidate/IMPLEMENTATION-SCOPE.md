# Bounded native accept candidate

Only the existing acceptor class declaration becomes partial, and existing held libc gains accept export preflight. Before hashes are frozen in baseline.json. Public facade and internal locked entry live in new files. Gate covers disposed check, listener SafeHandle retain, actual accept/retry, same-handle Socket wrapper, validation and publication. Candidate then owns its independent connection; acceptor disposal closes listener/epoll only.

Native ABI: private Cdecl int accept(int, ref 16-byte sockaddr_in, ref uint socklen), SetLastError with immediate capture. EINTR4 retries, errno11 maps WouldBlock=-2, other errors map NativeError=-1. Candidate=1 is explicitly NEW prefix publication, not original completed helper success. Each attempt clears16 bytes and resets length16.

One owning invalid SafeSocketHandle is allocated before native acquisition. A real returned descriptor is installed immediately after error capture, before observers or allocation. Subsequent refusal, wrapping or publication failures dispose that same object, with no raw-fd fallback close. No setup, epoll ADD, Async installation, signal mutation, public network, original executable, vendor library, Lua or world/config data inputs.
