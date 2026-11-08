# Cancel transient reviewed task evidence

Actual schema16 Store/Core test: complete1207, reach the original1267 NPC, cancel a prepared contact twice, reject its confirmation, then freshly prepare and accept. Upgrade through the actual ledger and move to original landmark8, reject cancellation with an old snapshot, cancel a prepared visit, reject that visit, then freshly prepare and complete the visit. Both cancellations leave the exact root hash unchanged. Byte-exact cold history, original independent recovery boundary and source-root corruption negatives remain covered.

CancelReviewedGuide1267 follows the combined chain's existing shared confirm naming: it cancels the single pending reviewed task interaction, including1268/1269 when those are current. It does not abandon or delete an accepted task. No client UI route is installed by this component.

Build links actual Store/Core/source-binding code and pinned formal dependencies. See docs/qa/task-guide-cancel. No fullHost/Client execution or previously protected test is included.
