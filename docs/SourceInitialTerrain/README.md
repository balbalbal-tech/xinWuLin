# Initial-creation terrain leaf (not the movement barrier)

This independent library implements the finite original 0x6da50a -> 0x6cf71c path. It does not change the existing movement barrier (0x6cf854), wire a Host, load actors, replace the NEW round-robin planner, or establish RNG provenance.

Query uses the existing Recovered_RegionGrid.LocateGsPoint and EvaluateStaticBarrier. Original 0x6d9ade truncates signed coordinates toward zero for region X/512 and Y/1024 (conditional correction before SAR); it does not floor negative coordinates. Local cells are /32, and the remainder is stored <<10 then read >>10 by 0x6da50a. Our managed finite domain rejects negative within-cell positions/unsafe indices instead of letting unsafe original pointers escape. Out-of-map is original byte 255; unsafe/unsupported coordinates are not fabricated as byte255 or zero. Source coordinates are not divided by32 before this API.

The original low-nibble static code uses high-nibble shapes: 2 clears for x+y>32; 3 clears for x<y; 4 clears for x>y; 5 clears for x+y<=31. After shape evaluation, nonzero returns immediately without occupancy reads. Zero then reads overlay+1570: nonzero returns5; otherwise overlay+1170 nonzero returns4; otherwise0. Unknown data remains Unknown, with no implicit zero. Unexpected provider exceptions propagate. Unlike movement's 0x6cf854, raw nonzero low bits that the shape masks to zero DO continue to occupancy.

## Actual tests and limitations

Build tests/SourceInitialTerrain/SourceInitialTerrain.csproj with .NET8 and -m:1. Execute its DLL with one absolute directory containing the four pinned local Region_S files listed by Program.cs. No raw source is distributed. Tests pin each2100-byte input before the real Recovered_MapInputs.ParseRegion/RegionGrid.DescribePresent consumption. These are exact decoded maps_s.pak members; this test does not establish their production loose-overlay precedence or the complete GS105 map inventory.

The real static layer checks are separate from synthetic occupancy: 4 region files and all512 cells each give2052 checks. The empty prior trap/static arrays supplied to Apply are explicit test inputs; replacement static section is asserted before its contents are used. Occupancy is deliberately UNKNOWN in all real-region cases. A zero static result therefore stays Unknown instead of being promoted to free ground.

262158 synthetic assertions cover all16 shapes ×16 low codes ×32×32 sub-cell positions, occupancy ordering/short-circuit/unknown states, positive boundaries and signed truncation/unsafe negative domains. They do not validate actual live occupancy. No claim is made that source spawn positions are now ready or that all anchors are traversable. A first white-rabbit anchor member was absent from the package lookup; absence is not converted into empty terrain or proof of full open failure.

## Local provenance

Original ELF SHA ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf; inspected statically only. proof.json records instruction ranges and hashes, not original instruction bytes. Direction/source selector work is a separate library and release. This batch deliberately avoids requiring that new selector to build, so the exact terrain leaf can be reviewed independently.

Still needed before any production placement: qualified real region inventory/loose precedence, source occupancy ownership and creation-time updates, shared RNG seed/lifecycle, ordered attempt and join semantics, planner/Host adapters. Unity navigation is not a substitute for this query.
