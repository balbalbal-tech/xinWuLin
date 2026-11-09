# Original linear emission control

Restores full6a3ef4 control and integer arithmetic with required NPC lookup, skill selector/level fields, direction-table and emission dependencies. This does not implement6a3714's outer dispatch or turn6a4a92/6a5590 into dummy success callbacks in production. Explicit tests use fixtures.

Lookup precedes selector3F, which receives the resolved object even when null. Ordinary spacing is level field1A0; nonzero special byte forces32. Field1A4 is always read. Zero axis adds16 to direction and subtracts64 at most once when signed result>63, not modulo. Initial offset is wrap32(-spacing*trunc(count/2)). Each iteration performs both direction reads and DWORD multiply then arithmetic shift10, with wrapping position addition. Negative position advances ordinal but DOES NOT advance offset. Successful positive leaf return advances offset; nonpositive stops. Ordinary leaf receives original direction, both extra arguments and ordinal; special leaf receives its distinct argument list. No success return is invented from the native routine's unspecified final register.

The component can execute original distribution decisions against a supplied actual owner/leaf implementation, but tests do not establish a live NPC, missile allocation/activation, delivery, damage or Host integration. No frozen entry changed. No arbitrary iteration cap or rejection of native negative/large direction inputs was added.

Validation:12 checks. Initial3.01seconds passed with one test-field initialization warning retained in build.txt; explicit zero initialization removed it. Final2.76seconds exit0 warning-free. Original120-second/1024MiB/768MiB guard unchanged and not triggered.
