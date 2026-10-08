# Real-time native screen evidence

The first system-clock runs passed both177 and178 branches, each with2 casts,6 authoritative Damage/Hurt results,2 child dispatches,2 completions and1 death. Saving a PNG after every viewport readback reduced those runs to47 FramePostDraw samples in approximately18 seconds. These reports remain evidence of event flow and of the capture bottleneck.

The bounded comparison kept the real scene, authenticated TCP flow and system-clock server, while disabling viewport readback, PNG saving and pixel hashing. It observed266 rendered frames over7.6826 seconds, or34.49fps. An independent X11 recorder captured the existing displayed window continuously. The final recording therefore uses this native wall-clock route.

`tools/record_luohan_native.py` creates a fresh private QA fixture for each branch and starts screen capture only after the real client emits its first post-login FramePostDraw timing record. The server remains the production BusinessHost. Source/destination generation checks, damage, HP, state, child choice, death and completion all come from its real authenticated event stream.

The recorder requests30 screen samples per second and passes actual sample timestamps through the encoder. Render-loop FPS is measured separately and is not inferred from the video's nominal rate. Each video's proof retains the original X11 epoch, native frame PTS, actual server-event epoch timestamps, final ffprobe frame count and hashes.

Delivery removes only OS/window chrome and native frames later than the last actual game FramePostDraw timestamp. It does not synthesize transitions, interpolate frames, duplicate samples or manufacture holds. Pixel inspection must confirm both complete casts, their impacts, terminal death, visible status and absence of login/terminal content before delivery. The capture/timing reports explicitly distinguish the client's timing-only observer from the external video recorder.

The source main animation and verified main effect use the existing binding. Child177/178 remain labeled logical stages and use only verified common target reactions. NEW runtime timing and fixed impact-position compensation remain declared compatibility choices. Fully original-complete active skills remain0.
