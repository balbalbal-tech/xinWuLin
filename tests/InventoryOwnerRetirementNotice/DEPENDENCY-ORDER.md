# MainInventory source ancestry
Current formal file last changed by published50410ec8e; SHA f2040e26ce51846e0b1c08464cc0929d96cdbc296f24b8a656fd5f753a2792a0.
Owner-retirement candidate derives directly from that file:59af5ad64e38333a0add9800aef84fa91835be6fbd985261238c7461b1d76e9c.
Readout candidate independently derives from same base:0efd54cbafade91e55bc8a250bb115038fe49e5e62929c77882dec83906934fa.
Paused failed refresh candidate extends readout:2628d6b843eba5e0aa681ab243616d0ca1c70b3f4d74a3be05356b8e670143bf.

Retirement does not contain the readout supplier or refresh callback/Receive=true changes. It retains formal existing unconditional RequestTrainingInventoryRead. Its three method bodies pinned for the pending20 test are based on504. No implication that the missing-asset refresh tests have passed.

When publishing readout then retirement, apply only retirement's Tick/helper/Receive-finally hunks, never overwrite the whole file. Readout modifies ConfigureTraining supplier only, so these changes are independent text regions. Compute the merged base/after SHA and validate exact tested method bodies before publication. Reverse ordering is possible if only the readout supplier hunk is applied. Refresh must remain excluded until independently verified; its Receive=true hunk is adjacent to retirement's receive-finally change, requiring explicit merged source review and targeted proof, not an unchecked candidate-file replacement.
