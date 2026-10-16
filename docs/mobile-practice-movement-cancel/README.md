# Practice movement cancellation

The actual accepted C2S47 enqueue now calls the Host practice movement marker. This only increments the authenticated peer's local serial; it does not save within the source callback. The paired Host cast consumer captures that serial and checks it before the impact deadline, so a short movement followed by stop cannot retain a previous cast just because the final position is unchanged.

The single production change preserves existing straight-segment admission, source FIFO and49 behavior. Its paired Host retirement clears session/context while leaving any durable charged pending receipt for explicit cancellation under a subsequent actual lease. Existing target scope/creation checks remain required.

Exact input was included in combined driver34305, Debug0/0, natural exit0 and52 actual combat TCP checks. These checks exercised the normal learning/cast/damage/death flow; a dedicated short-move cancellation timing test is not claimed.
