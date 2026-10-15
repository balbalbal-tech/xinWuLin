# Visible transport-close reason

Ordinary Business login now appends one of nine fixed local transport reason codes after a transport closure. Detailed existing console diagnostics remain available; automatic travel recovery still takes its original branch before this UI update. No server text, payload, identity or credential is appended. Mobile diagnostics and transport policies are unchanged.

This improves the next local disconnect report; it does not establish or fix the reported outdoor-map disconnect root cause. Inspection found no demonstrated framing/cancellation defect: existing ushort total-length framing remains unchanged.
