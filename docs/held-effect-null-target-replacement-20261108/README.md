# Null-target replacement predecessor and continuation

The new reached60bea7 path requires the previously resolved player target to be null. This is an explicit domain, not an inference from kind or a discarded lookup. Native then skips its overlapping40-DWORD cleanup and AF8 erase. A nonnull observation is rejected before callbacks; no40-slot safe-array fiction is introduced.

Execution writes owner9C0=1, reads old Active36, clears it before required710bfe, and passes old items/count with Stack10=(oldSkill!=incomingSkill), source=null and Stack20=0. It still queries old skill Type before the null-target notification gate. Then it continues directly through the previously implemented6164fa in-place copy, CD4 activation,9C0=0 and incoming release. No BE8 recursive removal is inserted into this in-place replacement path.

The incoming Active36 is copied exactly; when CD4 is disabled it is not forced to zero. Tests explicitly cover nonzero incoming Active36 with activation disabled, so a copied flag is not confused with a newly executed callback. Incoming captured source is used only for new application, never substituted into old revocation.

Still preceding this API: original source resolution, mutex processing, B58 matching, same-family/Type25/old33==6 removal and stronger-old decisions. They are not bypassed by an entrypoint claiming full registration. Dispatcher effects, including347's fresh owner/record/level reads, remain mandatory external dependencies; no symmetric-delta or infinite-recursion assumption is made.

Evidence:60b7d0 full3643bytes, specifically60bea7..60c05b→60c1b9. This change imports no frozen script, constructor, rejected commit or Host entry.

Validation:2125 replacement checks plus110 empty-fifth1 and1732 fifth0 regressions passed,3.01+3.01+3.02s under unchanged guard/no trigger. Coverage includes old-active/incoming-active/CD4/same-ID cross product, null revoke source vs captured apply source, copied nonzero active with disabled owner, callback order, retained same held identity and nonnull-target rejection before mutation.
