# Original normal-subsystem initialization and live reads

The server owns one normal-subsystem word for the explicit original-NPC test domain. It runs the original fixed `SystemSwitchInitialize` function in a fixed configuration module loader, then supplies the live owner to the actual target VM's IsSubSystemOpen callback. It does not treat the Lua configuration table as current runtime state.

## Exact source

GS source commit5988037fa7f800370581c30c23d3b12a37655a9c, `script/system_switch_config.lua`: blob860467f047e1d1417d237bb230b218ddc4008504,6989 bytes, SHA256e8aba782e0b8e3dff1ef18374d0c37ef51e5c0de6151c321ce139b78ca981eee. The already retained raw resource is reused without conversion or duplication.

- Singleton BABC2C calls constructor BABCCE, which zeroes the four-byte normal word at+18. The separate+1C special-switch word is outside this implementation.
- Startup4B0C86 calls BABD3E, which invokes the actual configuration function through7EDA09/7EDA68.
- SetSubSystemSwitch registration1E9C090→E53416→BABDCE accepts indices1..32. Nonzero signed status sets the bit, zero clears it, invalid index returns0 without mutation.
- IsSubSystemOpen registration1E9C0B0→E53530→BABE9A returns the corresponding live bit as number0/1, or0 for an invalid index. Gather22 is bit21.

The original initializer only invokes setters for rows with status exactly1 and a matching row index. False rows do not clear a previously set bit on repeat initialization. Rows33..36 still invoke the setter and print their real text, but the native1..32 domain rejects those writes. The implementation executes this source logic and preserves these effects; no expected mask is used as initialization data.

## Lifetime and finite boundary

Create validates the raw source and captures the actual original initializer function identity. Initialize runs it through real setter and print callbacks and returns a receipt binding source blob/SHA to the observed word and setter count. The Host retains the sole owner until disposal and borrows the already shared task-global owner without taking ownership of it.

The NEW finite-host readiness check rejects reads before successful initialization, after a failed initializer, or after disposal. Failure preserves an already-applied setter prefix but never marks the owner ready. Native callbacks return across managed frames before raising Lua errors; temporary callback bindings are restored after the protected call. Original startup's ignored failure return is not used to fake feature readiness.

This implements the normal-subsystem component only. It does not restore special switches, general administrative switch commands, or every subsystem's gameplay.

## Verification

Aggregate driver69517 completed naturally: Debug0 warnings/errors and65 checks. The actual original initializer produced29 setter calls, observed word0xfff878ff and its original print output. The actual NPC target callback read Gather22 from that owner and progressed to the explicit missing life-skill owner. This is not a claim that complete target main/dialogue now succeeds.

Publish these leaves with the aggregate's Host lifetime and target-reader consumers. No additional resource copy is required.
