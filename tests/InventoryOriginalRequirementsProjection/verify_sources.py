from pathlib import Path
import hashlib,json
r=Path('/workspace/scratch/82170c2f696a');t=r/'inventory-source-requirements-validation-20261110';p=r/'inventory-source-requirements-preparation-20261110'
for f,h in json.loads((t/'prepared-inputs.json').read_text()).items():assert hashlib.sha256(Path(f).read_bytes()).hexdigest()==h,f
names=[x.strip() for x in (p/'PlayerCareer.cs.txt').read_text().split('{')[1].split('}')[0].split(',') if x.strip()]
assert names[13]=='kunlunjianzun' and names[21]=='cuiyanwuxian' and names[22]=='cuiyanlingnv'
assert 'public PlayerCareer Career => (PlayerCareer)GetS32Value(25u);' in (p/'Player.cs.txt').read_text()
assert 'return (value & (ulong)(1L << pos)) != 0;' in (p/'Utils.cs.txt').read_text()
item=(r/'inventory-source-slot-preparation-20261110/Item.cs.txt').read_text();assert '!Utils.BIT_ISSET(proto.itemReqCareer, (int)Hero.Instance.Career)' in item
storage=(r/'xinwulin-clean-clone-20261108/docs/mobile-world-protocol-20261014/source-contract/source/ItemStorage.cs').read_text();assert 'pItem.GetItemProto().itemReqCareer == (uint)m_pOwner.Career' in storage
base=(r/'inventory-source-slot-preparation-20261110/Details.candidate.cs.txt').read_bytes();candidate=(p/'Details.candidate.cs.txt').read_bytes();old=b'{NewInventoryOriginalSlotProjection.Describe(key)}\\n{originalDescription}';new=b'{NewInventoryOriginalSlotProjection.Describe(key)}\\n{NewInventoryOriginalRequirementsProjection.Describe(key)}\\n{originalDescription}'
assert base.count(old)==1 and base.replace(old,new)==candidate
print('SOURCE_REQUIREMENTS_PINS_AND_ORIGINAL_BIT_ENUM_OK; original equality differs; Details owner/action bytes unchanged')
