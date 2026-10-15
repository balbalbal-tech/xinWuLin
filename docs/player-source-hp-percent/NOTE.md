# Player source-sample HP arithmetic correction

The Metric and Idle Player sample readers incorrectly used `HP*255/maximum`. Both now call the same pure arithmetic leaf for the source PC25 HP byte.

Static source: `64a2f2..64a3d9` in the pinned GS ELF. Signed maximum>10000 uses HP/(maximum/100). For 0<maximum<=10000 the multiplication HP*100 wraps to signed32 before signed division. The result is reduced to its low8 bits, with no clamp to100. If maximum<=0 the initialized HP field remains0. The packet modifier64a6a0 changes relation bits at offset13, not HP at offset11.

The helper accepts already captured stable attribute values. It does not claim to reproduce the native callback getter's repeated-read ordering. Metric capture reads the actual authority's attributes2/1 as current HP/maximum; Idle reads the same root attributes at0x1c8/0x1c4. Existing source eligibility, cursor, recipients and pre-NPC-update opportunity are unchanged. NPC inlined arithmetic is unchanged.

This batch enables no new observer85 packet, health UI, combat rule or absolute-resource publication. Tests cover the10000/10001 branch, signed overflow/truncation, low8 reduction and values above100 without clamping.
