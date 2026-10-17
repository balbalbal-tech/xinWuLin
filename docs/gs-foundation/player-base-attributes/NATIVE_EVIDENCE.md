# Static native evidence

All addresses refer to the original ELF SHA256
ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf.
Function byte ranges and SHA256 are in SOURCE_PINS.json. EH-frame FDE boundaries
were used; misleading nearest-symbol offsets are not function identities.

## Table owner

-4b0b77 loads the relocated g_GlobalVariable pointer;4b0b7e adds0x28 to rdi;
 4b0b82 calls4c77e8.
-4c7e65 references literal1361600: settings/player/faction_bounce.txt.
-4c7e97 row counter=0;4c7ebc passes row+2 and column1 to integer accessor.
-4c7ed5 column counter=0;4c7ef7 passes column+2 and same row+2; default0.
-4c7f11 reads explicit level key.4c7f24..38 computes key*165.
-4c7f42 adds0x64010;4c7f48 stores low byte at+8.
-4c7f4f compares column<=164;4c7f61 compares row<=98.
-Consumer607535/60754a reads signed16 NPCd6 and signed8 NPCd2;
 607554..59 route*5;607568..579 level*165;607583 adds0x64030 and
 607589/58d reads at+10 as signed byte. Effective global offset=0x64040.

## Five prefix

-60746e..6074b9 calculate separate owner+10 and+0c buckets using
 +11999, signed reciprocal division by12000 (not floating point).
-6074d5..6074ed: first cap=min(wrap(NPC182c+999),10000).
-6074fb..607528: first raw1814 times100−10*bucket004, signed /100.
-607593..6075a3: add flat1b0 after source table bonus.
-6075aa..6075e1: keep initial; multiply initial by1c4, signed /100,
 add initial.6075e8..6076cb caps value−bonus;6076d2..e4 clamps>=0.
-Four analogous blocks end607907 (Dexterity),607b2e (Energy),
 607d55 (Vitalty),607f53 (Observe). Their exact offsets are in CONTRACT.
-Observe607d86 sign-extends NPC1822 and adds table/flat directly; it does
 not execute the bucket reduction used in the preceding four blocks.
-After607f53 the same source function begins its separate resource logic;
 this module does not substitute its five outputs for that remaining owner.

## Symbol-backed provenance

Retained dynamic symbols, with actual immediate key and actual calls:
-71c86c KSpecialAttribute::StrengthAdd: key0x6c (byte1b0),
 then60737e and60877c.
-71c8fc DexterityAdd: key0x6d (byte1b4), then60737e/60877c.
-71c9b0 EnergyAdd: key0x70 (byte1c0), then60737e/60877c.
-71ca52 VitaltyAdd: key0x6e (byte1b8), then60737e.
-71cae2 ObserveAdd: key0x6f (byte1bc), then60737e/60877c.
-71d6ac StrengthPercentAdd: key0x71 (byte1c4), full60731c recalculation.
-71d72a DexterityPercentAdd: key0x72 (byte1c8), full60731c recalculation.
-71d826 EnergyPercentAdd: key0x75 (byte1d4), full60731c recalculation.
-715214 AddStrengthToAttackPercent: key0x52 (byte148), then60877c.
-71540c AddEnergyToIAttackPercent: key0x55 (byte154), then60877c.
-60abe0 indexes owner as key*4. The complete generic mutator has further
 effects, so it is evidence here, not a recovered setter implementation.

These close the attribute names and the direction into Attack. They do not
establish the current new mobile character's original raw NPC inputs.
