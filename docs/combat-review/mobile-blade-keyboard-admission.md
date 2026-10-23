# Root skill keyboard admission

Recovered against the immutable Client checkpoint b761e6f320a68d0e44b9b3f3cc6c5291931d9bec, not main. The root dispatcher omitted modifier admission present in the adjacent practice-skill handler; it also selected a panel slot before checking window focus.

The complete keyboard branch is extracted into BusinessMain.MobileTumoKeyboardInput.cs. Disabled, unfocused, text-focused, released and echo events are rejected before any action. Escape preserves local close behavior, including modifiers. Modified K/1–6 return unhandled, preserving other owners such as movement. Ordinary K/1–6, the one-slot action demo, and gesture retirement remain unchanged. Mouse processing and network admission are untouched.

The standalone MobileBladeKeyboardInput test links the complete production dispatcher. Headless Godot event/UI seams cover 336 conditions: every modifier combination across K/1–6 and both panel states, all input gates, normal slots, panel selection without casting, no replay after readiness recovery, Escape, K, Shift movement, non-key input and demo slot bounds. This does not constitute a full Godot build or real GUI event acceptance.

The previous cloud workspace and its test logs were lost. This candidate was reconstructed from conversation evidence and freshly fetched checkpoint source. Current execution results are recorded separately; prior test results are historical, not a substitute for rerunning. No source GS scripts, runtime skill data or gameplay capabilities are changed.
