from pathlib import Path
import hashlib,json,zlib,struct,re
r=Path('/workspace/scratch/82170c2f696a'); t=r/'inventory-source-slot-validation-20261110'; p=r/'inventory-source-slot-preparation-20261110'
for name,h in json.loads((t/'prepared-inputs.json').read_text()).items():
 assert hashlib.sha256(Path(name).read_bytes()).hexdigest()==h,name
print('SLOT_INPUT_PINS_OK')
b=(r/'feature-source-inputs-20261110/worlddb.bin').read_bytes()
assert hashlib.sha256(b).hexdigest()=='53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7'
s=b[3203927:3203927+389];assert hashlib.sha256(s).hexdigest()=='582829b1897e3b1208315bbaa06ccaa4e897c331d06e234a1786c43721f79652'
z=zlib.decompressobj(-15);d=z.decompress(s,1142);assert z.eof and not z.unused_data and not z.unconsumed_tail
assert len(d)==1141 and hashlib.sha256(d).hexdigest()=='0f35986fe83973e8dd9fad5142a439a90ba95ade949fd172129ed9d799f158fb'
assert d[0]==57
rows=[dict(zip(['id','itemClass','itemSubClass','item3rdClass','attachtype'],struct.unpack_from('<IIIII',d,1+i*20))) for i in range(57)]
assert len({x['id'] for x in rows})==57 and rows==json.loads((p/'column-rows.json').read_text())
helper=(p/'NewInventoryOriginalSlotProjection.cs').read_text()
literals={int(k):int(v) for k,v in re.findall(r'\[(\d+)u\]=(\d+)u',helper)}
assert literals=={x['id']:x['attachtype'] for x in rows}
source=(p/'Item.cs.txt').read_text(); start=source.index('public static ItemEquipAttachType GetItemAttachType'); stop=source.index('public uint GetRegenerateType',start); body=source[start:stop]
expressions=['proto.itemClass * 100000 + proto.itemSubClass * 1000 + proto.item3rdClass','proto.itemClass * 100000 + proto.itemSubClass * 1000','proto.itemClass * 100000']
assert len(re.findall('GetEntry',body))==3
calls=re.findall(r'GetEntry\(([^)]+)\)',body);assert calls==expressions
assert 'return (ItemEquipAttachType)(entry?.attachtype ?? 0);' in body
assert 'return GetItemAttachType(proto) != ItemEquipAttachType.None;' in source
enums=[x.strip() for x in (p/'ItemEquipAttachType.cs.txt').read_text().split('{')[1].split('}')[0].split(',') if x.strip()]
assert enums[11]=='Weapon' and enums[12]=='Weapon_Sub' and enums[24]=='Mount'
reader=(p/'ItemColumnPrototype.cs.txt').read_text().split('public virtual void LoadFromBuffer')[1].split('public virtual void SaveToBuffer')[0]
assert re.findall(r'ReadFromBuffer\(out (\w+), buffer\)',reader)==['id','itemClass','itemSubClass','item3rdClass','attachtype']
base=(r/'inventory-training-root-readout-preparation-20261110/Details.candidate.cs.txt').read_bytes()
after=(p/'Details.candidate.cs.txt').read_bytes()
old=b'{row.SourceDescription}\\n{originalDescription}';new=b'{row.SourceDescription}\\n{NewInventoryOriginalSlotProjection.Describe(key)}\\n{originalDescription}'
assert base.count(old)==1 and base.replace(old,new)==after
print('SLOT_SOURCE_CHECKS_OK: exact57 table; original 3-tier rule; 5uint reader layout; enum11/12/24; Details sole interpolation; all owner/action code byte-identical')
