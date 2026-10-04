#!/usr/bin/env python3
"""Pinned static GS ingress bytes only. Never load or execute original native code."""
import argparse, hashlib, importlib.util, json, os, struct
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
PIN="ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf"
CHECKS={4896261: ('837dcc01', 'setup result must be one before concrete stream construction'), 4896486: ('c745d0ffffffff', 'successful initializer transfers native descriptor out of local cleanup owner'), 4896918: ('c70000008000', 'new event has flag0x800000'), 4896944: ('48895008', 'publish same accepted stream at event+8'), 4896948: ('48c745d800000000', 'clear local after event publication'), 4744430: ('2500008000', 'pump tests new-connection bit'), 4744483: ('83e001', 'pump tests readable bit'), 4834081: ('8d50ff', 'pool one-based allocation to zero-based link ID'), 4834536: ('488902', 'store same accepted stream in link record'), 4834546: ('4883c050', 'native stream link association slot'), 4834058: ('be3f420f00', 'full pool writes999999 sentinel'), 4898898: ('48895050', 'native stream association is a QWORD store at+0x50'), 4898922: ('488b4050', 'native stream association is a QWORD load at+0x50'), 4744584: ('4883c058', 'pump obtains link association from same stream'), 4744604: ('8945b4', 'pump narrows association to32-bit raw link ID'), 4744610: ('3d3f420f00', 'sentinel check before link range and receive'), 4744645: ('4883c010', 'sentinel path releases native stream'), 4744669: ('48c7400800000000', 'sentinel path clears event stream pointer'), 4778301: ('837df4007813', 'native readable range helper rejects signed negative ID'), 4778311: ('8b40083b45f47e07', 'native readable range helper requires ID less than capacity'), 4744749: ('4883c038', 'receive slot selected only after range predicate'), 4744779: ('837dbcfe', 'pump tests no-complete-result code minus2'), 4744789: ('837dbcff', 'pump tests error code minus1'), 4744844: ('837dbcfd', 'pump tests identify failure code minus3'), 4833807: ('488b00488945e0', 'disconnect captures connection before clearing record'), 4833886: ('48c70000000000', 'disconnect clears record connection pointer'), 4833910: ('488b45e0', 'disconnect returns previously captured connection'), 4744214: ('4883c010', 'wrapper chooses returned stream release slot'), 4890964: ('4883c020', 'Async release passes reference count at stream+0x20'), 4864489: ('b8fffffffff00fc101ffc8', 'actual atomic decrement returns decremented count'), 4890979: ('837dfc007405', 'release destruction only when decremented count is zero'), 4892177: ('c74028ffffffff', 'cleanup marks descriptor invalid after close helper')}
CALLS={4896172: 4504616, 4896253: 4880382, 4896314: 4891010, 4896472: 4891338, 4744461: 4833922, 4744694: 4778290, 4744834: 4744164, 4745030: 4744164, 4744191: 4833294, 4833357: 16126094, 4890971: 4864474, 4890997: 4892204, 4892235: 4891918, 4892168: 4878470}
SLOTS={16: 4890948, 56: 4893572, 80: 4898878, 88: 4898910}
RANGES=[(4744286, 4745364, 'd04fa33a8e6a7863e90977c9cc7594d60ceed4ea733f5a0fb19d114a17a17275'), (4833922, 4834642, '83e05485bc18cd7bf3ce76af1215673ea4353995070b1bdf83b28e02dc5cb413'), (4898878, 4898928, 'b8126ac039d9818f4a426f1d2b766b28054d64d5cbc91bbe6ef938ad15e0ba78'), (4778290, 4778336, 'd1bbac4c256057d8048f6c51eb3dcc726a0f4b12a4b29a3e500a5c946a812ea8'), (4895974, 4896650, '15ff8731f9c2c64f5dcf860220c2078fadc38ac05eae14805f0d7dd25a51dde0'), (4896650, 4897230, 'a681f5a179dcae798d6d4f84e43daa502abea8bec231aa04ac3581ff9084bd5f'), (4833294, 4833922, '5a4d97546d72caa0f34eb31c6c75c5978eb69424ec57d8aa2f74b71c8d98f1e9'), (4890948, 4891010, '2874b70f9ce878cb670c56e4acdd6fd893302c35cc1a4ab844c03f15013eb4a2'), (4864474, 4864510, 'd3b6094c9f9f80796b9bc0bda5804fd8dc3c18d893c3bd5cc29d14ce6f744258'), (4891918, 4892284, '2d92b42df3daedbb5d36b547859d34287de729b8bf84c529516aad0c8878a2a0')]

def reader(path):
    spec=importlib.util.spec_from_file_location("gs_ingress_elf_reader",path)
    module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module);return module

def verify(elf):
    def need(ok,why):
        if not ok:raise ValueError(why)
    for address,(code,meaning) in CHECKS.items():need(elf.read(address,len(bytes.fromhex(code))).hex()==code,f"instruction mismatch {address:x}")
    for address,target in CALLS.items():
        code=elf.read(address,5);need(code[0]==0xe8 and address+5+struct.unpack("<i",code[1:])[0]==target,f"call mismatch {address:x}")
    vt=elf.named("_ZTV20KG_AsyncSocketStream");need((vt["address"],vt["size"])==(0x1c20780,128),"Async vtable symbol mismatch")
    for offset,target in SLOTS.items():need(struct.unpack("<Q",elf.read(0x1c20790+offset,8))[0]==target,"Async vtable slot mismatch")
    for start,end,digest in RANGES:need(hashlib.sha256(elf.read(start,end-start)).hexdigest()==digest,f"function hash mismatch {start:x}")
    return dict(elfSha256=PIN,instructionSites=len(CHECKS),directCalls=len(CALLS),asyncSlots=len(SLOTS),boundedFunctionFingerprints=len(RANGES),NativeExecuted=False)

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument("--elf",type=Path,default=os.environ.get("GS_ELF"));p.add_argument("--network-verifier",type=Path,default=os.environ.get("GS_NETWORK_VERIFIER",ROOT/"tools/gs_network/verify_elf.py"));a=p.parse_args()
    if a.elf is None:p.error("--elf or GS_ELF required")
    print(json.dumps(verify(reader(a.network_verifier).Elf(a.elf)),sort_keys=True))
if __name__=="__main__":main()
