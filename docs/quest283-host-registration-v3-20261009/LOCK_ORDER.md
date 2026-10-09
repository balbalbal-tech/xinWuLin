# Task283 ticket publication lock order

The Host gate owns canonical state, selected-owner maps and the ticket dictionary. The writer never enters that gate or reads those dictionaries.

Legal acquisition edges:
- Host gate -> peer send gate, for selection stamp changes and recovery/terminal latches.
- Host gate -> ticket PublicationGate, only in RevokeTicket.
- Peer send gate -> ticket PublicationGate, only to validate the captured ticket and begin a socket write.

RevokeTicket sets Revoked and removes the dictionary entry while holding only the ticket gate beneath the already-held Host gate. It does not call EnterTravelTerminal, Close, Unselect, EnterRecoveryMode, cancellation, socket IO or any method taking a peer send gate. It releases the ticket gate before returning to its caller. There is no ticket gate -> send gate or ticket gate -> Host gate edge. The writer does not await under either gate; Stream.WriteAsync starts the write and its returned ValueTask is awaited after both locks are released. Already-started writes cannot be recalled.

Every ticket removal uses RevokeTicket: ordinary Logout, successful Login replacing the calling socket's old ticket, expired-ticket cleanup in Authenticate, travel-terminal Logout, and safe recovery detach. Unselect alone only changes the calling peer's selection stamp; ordinary socket disconnect or Resume does not revoke an independently valid ticket. A new login creates a new ticket object. Revocation cannot mark any other ticket object, including an independent account or replacement login, revoked.

The real three-socket test pauses the selected actor's writer after its optimistic outbound check, queues a durable Accept or Finish publication, and awaits an already-Resumed, unselected third socket's Logout or Login with a three-second bound before releasing the writer. Both authority-loss actions must complete while the writer remains paused. The control socket also owns a distinct account/ticket and verifies it can still Resume after revocation. Login cases additionally verify the replacement ticket remains valid. After the old actor socket closes, a fresh selected login must observe the unchanged committed receipt without a Host fault. No test hook is added to production for this case; it reuses the existing outbound test pause.
