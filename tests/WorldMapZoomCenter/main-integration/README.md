# Viewport-center zoom integration

Publicf700741770c31ad50daf69dca58c3cbd5406816a merged onto153022340fa997fe64f188e251cb7d87e473fa72 without conflicts. Only zoom math, explicit-zoom rebuilding and tooltip change in production. The existing entity marker is restored independently; deferred center restoration checks generation, exact scroll instance and tree validity. Existing incoming/filter/current-position draft/distance/locate logic remains intact.

This batch contains no portal-preview5c payload. That separate refused merge was recoverably parked before this merge; no AddPortalPreview or WorldMapPortalPreview source participates. V2 is also still independently stashed.

Original pure helper checks pass (exact count in output), and current complete29-source View compiles with zero warnings/errors. Pins unchanged. Public historical WorldMapInputReview harness changes are preserved as history, but not run here. This is not native scroll/input acceptance, fullClient, login scene or restored travel eligibility.

Pure3.51s/group341920/process190692KiB,479232B<8MiB; View4.27s/409436/252780KiB,884736B<12MiB. Original120s/1024/768 and runtime.lock plus2.25/2.125/2GiB disk thresholds unchanged. No protected target restarted.
