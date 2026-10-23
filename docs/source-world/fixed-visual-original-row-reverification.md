# Reverify original client rows for the selected fixed NPC body

Status: **original client rows reverified from the user-provided archive on 2026-10-23; zero new production mappings**. This is resource provenance only. `worlddb.bin` is a truncated client table export, not the GS server's authoritative NPC/skill/item configuration.

## Existing evidence and non-equivalence

At original Unity commit `10997606fbcb870f23762487239e6a5fa9f7db72`, the C# table readers define `char_prototype.charTypeId -> modelId` and `auto_resource_model.Id -> strFile`. The pinned reconstructed export `server/data/unity_npcs.json` at xinWuLin `b761e6f320a68d0e44b9b3f3cc6c5291931d9bec` (Git blob `6596c830c0046d7ecbd22cc47f6a33db263fec19`, SHA256 `2baf1987c56ad70e17e33201a828c6d32bf3b6bfb9f10ef9206f152a972c8686`) contains prototype1439 -> model4116 -> `npc_10070`, with `stand_156` idle.

The earlier `tools/gs-fixed-npc-config-display/configuration/selected-body-profiles.v1.json` at commit `93e56125a4088f49cde1eb4aa1a8dbbba1da6b58` explicitly selected this body for GS100 origin `0ed148cda4b45b7b6f216d0b4500d902f2be09a1b3d0bb5fcfbf41a9ef856c1a`, template identity `775256529ece4ae0bff712e1f8c95febec00ea129bf3fd94534038dd17cdc5dc`. It is `SelectedBodyOnlyOffline`, `originalWorldDbReverified=false`, explicitly **NEW**, not a historical cross-version foreign key. Successful row verification below must not change that distinction or automatically activate the offline profile.

## Exact verified bytes

Full `worlddb.bin`: 3,607,550 bytes; SHA256 `53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7`.

Only these two original compressed blocks are needed for the two relevant rows:

- `char_prototype`: file offset 54056, stored length 37298; stored SHA256 `edc1361e2f2884df4ab47ac21e81aaf87bef125053877504a80af1422eecd611`; decoded length 647365, SHA256 `aa7a16f2ee64eb50c2ab9db6d2bf8dddeeecec0b323de32cba5638bdd816990b`; 3376 rows, key `charTypeId`.
- `auto_resource_model`: offset 773803, stored length 10549; stored SHA256 `092d16f1cd8cc275ac6ba9473e4020416335e37b992e749e73feff64870eeb7e`; decoded length 58645, SHA256 `ec7e6815c07839f1f761bd021b6960c693b61197bc486c3192ccea88b85c68ce`; 1679 rows, key `Id`.

Offsets refer to the exact full file above. Two supplied block files must match their stored hashes; their presence alone does not verify the full worlddb hash. No texture, mesh or resource package is needed for this table check.

## Reuse the existing decoder, not a second parser

Existing `tools/decode_unity_worlddb.py` at b761: Git blob `55d4d00c5d26bab549cc598d2a311576e3bec233`, SHA256 `e1b5e2d60ec96977abb032cb53bd9e3e2a8aace813fdde0d7418129f97d4faf5`. It is a Python standard-library schema reader; it does not execute Unity code.

Original reader pins at Unity10997606:

- `Assets/Scripts/Assembly-CSharp/Data/CharPrototype.cs`: blob `7a01d62aff74e2439f63a45b93263b82f53f8f9e`, SHA256 `210fa93af4b135b2e888051d851a97ad55a9332615ae8e42e5a71b14697c98e3`.
- `Assets/Scripts/Assembly-CSharp/Data/ResourceModel.cs`: blob `81ee5372f734c91b4829211c9b202eba88f9c822`, SHA256 `14d16c2ee129bceaf41d3cb4e833849a632dbe3046f37a8eed066a5fe6c08682`.
- The existing `Schemas` loader also reads `Assets/Scripts/Assembly-CSharp/Data/DBMgr.cs` (blob `e8de88bc0e9432e03b8c425c5f8c4f4f3fe02847`) and `Assets/Scripts/Assembly-CSharp/Core/GameTime.cs` (blob `bcd505767b225961ea42928eace2cdd0a2ded9cf`). Preserve their original paths and bytes; do not substitute empty stand-ins.

Existing full-decoder CLI, when the source-only Unity tree and original file are supplied:

```text
python tools/decode_unity_worlddb.py --source-root UNITY_SOURCE --worlddb INPUT/worlddb.bin --catalogue OUTPUT/catalogue.json --allow-opaque auto_shitu_quest --tables-dir OUTPUT/tables
```

Keep outputs outside the repository. That CLI validates all available table schemas and writes all decoded tables. To limit work/output to the two relevant tables, reuse its public `Schemas`, `indexed_blocks` and `decode_table` functions rather than modify its parser:

```python
from pathlib import Path
import hashlib, json, sys
sys.path.insert(0, str(Path('tools').resolve()))
from decode_unity_worlddb import Schemas, indexed_blocks, decode_table
source = Path('UNITY_SOURCE')
data = Path('INPUT/worlddb.bin').read_bytes()
assert len(data) == 3607550
assert hashlib.sha256(data).hexdigest() == '53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7'
schemas = Schemas(source)
blocks = {b['name']: b for b in indexed_blocks(data)}
expected = {
    'char_prototype': (54056, 37298, 'edc1361e2f2884df4ab47ac21e81aaf87bef125053877504a80af1422eecd611', 'charTypeId', 1439),
    'auto_resource_model': (773803, 10549, '092d16f1cd8cc275ac6ba9473e4020416335e37b992e749e73feff64870eeb7e', 'Id', 4116),
}
result = {}
for table, (offset, size, digest, key, identity) in expected.items():
    block = blocks[table]
    assert block['offset'] == offset and block['length'] == size
    assert hashlib.sha256(block['data']).hexdigest() == digest
    rows, validation = decode_table(block['data'], schemas.tables[table], schemas, table)
    selected = [row for row in rows if row[key] == identity]
    assert len(selected) == 1
    result[table] = {'row': selected[0], 'validation': validation}
assert result['char_prototype']['row']['modelId'] == 4116
assert result['auto_resource_model']['row']['strFile'] == 'npc_10070'
print(json.dumps(result, ensure_ascii=False, indent=2))
```

Verify the listed decoder/reader pins before running. Save this output with verified input hash, source pins, decoded block hashes/counts and the exact two rows. With block-only inputs, use the same `decode_table` on each hash-verified block and explicitly report **full worlddb not supplied/reverified**. Do not claim that full-file provenance was reproduced from isolated blocks.

## Historical search result before the user supplied the archive

No matching original file or block cache was found in the accessible cloud workspace, shared workspace or temporary directory. The original Unity root tree does not contain `persistent/`; its `.gitignore` explicitly excludes that directory as downloaded worlddb/hotfiles. Inspected resource/data directory metadata did not expose an alternate file. Full recursive Assets metadata failed with a transport error, so this is not a whole-repository absence proof. There is no permission-denied read to retry. That search blocker was resolved by the subsequent user-supplied archive; the earlier missing-input report remains historical only.

## Completed original-byte verification

The user supplied `db(1).zip` (3,554,972 bytes; SHA256 `90963a9039399008ec0b5871cb729d64b747465ae602d81db20b6ae9fbca7f0f`). Its five-entry directory expands to 3,670,484 bytes and contained no symbolic links or traversal paths. Only `db/worlddb.bin` was extracted into a dedicated local input directory. No other archive member was executed or extracted.

The full worlddb length/hash, both compressed block offsets/lengths/hashes, all four original reader Git blobs, both primary reader SHA256 values, and the decoder SHA256 above were verified. The existing decoder then parsed both original blocks. Their decoded lengths/hashes and row counts matched; each target row occurred exactly once, with zero duplicate keys and zero unread bytes. The actual client chain is `charTypeId=1439 -> modelId=4116 -> strFile=npc_10070`.

The exact two decoded rows and verification metadata are preserved in `fixed-visual-original-row-evidence.json`. The prototype's client level 80 is not a GS source level and must not become fixed-NPC UI/source attributes. This result does not verify the entire prefab animation collection, rendering resources, or attachments, and does not prove an original GS-to-Unity foreign key. The earlier GS100 choice remains an explicit NEW visual assignment, not an original mapping. Runtime activation requires a separately reviewed complete fixed visual catalog/evidence closure.

The archive and worlddb are local inputs only and are not repository deliverables. No C# build, game run or runtime mapping activation was performed.
