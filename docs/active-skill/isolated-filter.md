# Isolated nearest-mip compatibility correction

This candidate corrects the confirmed trilinear setting mismatch locally for the Luohan effect. It is not certified identical to the recovered Unity renderer or retail game. Original geometry, curves, texture bytes, white shader behavior, anchor, compositor policy and server timing are unchanged. The previous candidate and video remain preserved.

The original PNG metadata requests Bilinear with mipmaps, anisotropy 1 and mip bias 0. The production project still has use_nearest_mipmap_filter=false. Compatibility treats its project mip bias as zero. Only this shader selects an integer mip and retains bilinear filtering within that level.

Godot 4.6.3 Compatibility rejected textureQueryLod: “only supported on high-end platforms”. That failed first attempt is retained in filter-component-r1. The working implementation is explicitly NEW: derive an isotropic footprint from final atlas/V-flipped UV derivatives, compute log2(rho), select the nearest integer and clamp to the available full mip chain. The source has zero bias and no anisotropy. The calculation is not a claim of identical driver implicit LOD, and other rendering backends have not been accepted.

The r2 component run passed 322 checks, including 32 fixed-age cases (eight ages, two scales, two camera angles), unchanged particle samples across filter A/B, and nine colored-mipmap probes spanning magnification, n+0.5 ±0.01 thresholds and the highest level. A separate QA project/process uses Godot's native nearest-mipmap setting and implicit texture sampling, with the same DLL and frozen geometry. Production settings never change.

The native Godot reference also passed 322 checks and all nine probe colors agree. Exact effect pixels do not always agree: in the mask of pixels changed by the production filter A/B, mean absolute byte differences range from 0 to 0.011944/255, with a maximum channel difference of 24/255 at one particle-edge pixel (angle -75, size 11, age .30, x672/y427). That outlier is not an actor pixel. It is consistent with a possible LOD boundary difference, but the cause is not proven. Other per-case maxima are 0–3/255. All 32 masks are closer to native nearest than the old trilinear output. The mask is a filtered-pixel subset, not the complete particle silhouette; full-frame data is retained too. No background-diluted metric establishes parity.

Original alpha-is-transparency processing, platform texture compression, native mip bytes, particle integrator details, message branch, full source timing and a matching Unity framebuffer remain unverified. Source GS35/Unity11069 mapping, hit schedule, sorting dispatch and clip endpoint retain their documented NEW boundaries. Complete original active skills remains 0.

References: https://docs.godotengine.org/en/stable/classes/class_projectsettings.html#class-projectsettings-property-rendering-textures-default-filters-use-nearest-mipmap-filter and https://docs.godotengine.org/en/stable/tutorials/shaders/shader_reference/shader_functions.html . Raw source metadata and independently fetched hashes remain in the earlier source closure.

## Final clean demonstration (r3)

The r3 DLL changes one QA-only file to add explicit ACTIVE_SKILL_DEMO_ONLY=1, mutually exclusive with fault mode. All production source hashes match r2. The r3 engine component run passed322 checks and its clean authenticated three-cast run passed18 checks, with 3Cast/3Damage/3Hurt/1Death, no Saved=false prefix, durable targetHP0 and gas7. The r2 normal/fault and native-sampler A/B reports retain their original DLL identity.

The32 fixed-age A/B cases cover atlas frames2,5,8 only; they do not exhaust every sheet frame or driver. In the reference test, filenames containing previous-trilinear describe the control-code variant, but the isolated reference global setting is nearest=true, so those reference images are also native nearest filtering. Comparisons use production previous-trilinear images as the actual trilinear baseline.

The sole final main video is deliverables/filter-r3/luohan-three-clean-casts.mp4. Its203 decoded frames correspond to raw demo-r3 frames216–418 (PTS7.201–13.935s), duration6.767s, preserving every source timestamp after a constant offset. Source MKV and raw microsecond capture timestamps are retained. No interpolation or constructed repeated frames are added. Metadata duration gives the final sample its nominal33ms hold. Other intermediate clips are historical QA evidence, not the final main delivery.
