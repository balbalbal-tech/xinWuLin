#!/usr/bin/env python3
"""Bounded cached-ELF proof; does not execute original code or reread the whole ELF.
The whole-file identity is inherited from prior authenticated packets. Every
consumed code span, containing producer/constructor FDE, pointer and literal is
independently checked here against exact expected bytes or SHA256.
"""
import hashlib,json,re,struct,subprocess,sys
from pathlib import Path
elf,out=map(Path,sys.argv[1:3]);sha=lambda b:hashlib.sha256(b).hexdigest()
f=elf.open('rb')
def file_bytes(offset,size):
 f.seek(offset);b=f.read(size);assert len(b)==size;return b
h=file_bytes(0,64);assert h[:6]==b'\x7fELF\x02\x01';ph=struct.unpack_from('<Q',h,32)[0];sz,n=struct.unpack_from('<HH',h,54)
segments=[struct.unpack('<IIQQQQQQ',file_bytes(ph+i*sz,56))for i in range(n)]
def raw(a,z):
 p=next(p for p in segments if p[0]==1 and p[3]<=a<z<=p[3]+p[5]);return file_bytes(p[2]+a-p[3],z-a)
groups={
 'string-getter-and-copy':[(0xf5add4,0xf5ae5b,'3ab6c01a18be3248d5856cb3d121dbd34f5bd6c820c9715a53c2b63d31530e60'),(0xf5b6f0,0xf5b7f3,'4e12a091a715dd7905a38a313a9b22742e664f7204f7846815f6814145d39a4c'),(0x4bab46,0x4bab57,'5b2ce8485dd07c9ef4ec52fe9ab9cb6129232901c9a37493ecd132a3c33db2db')],
 'byte-hash':[(0xf5680b,0xf568b7,'83133aebd124986af9543a6f5900bd562ccb7e6072056c2ea3bf1f5036b3d8bf')],
 'name-and-script-producers':[(0x5f6fc6,0x5f70e1,'9967235a797899412b518a139687cb67251bd45eb25f823c62ad64a4b76f85ea'),(0x5f7c60,0x5f7cc9,'09521322befcc51d45ad9d43479e5bc9631edd18d7824a755a8f35b2fed842b4')],
 'conditional-script-call':[(0x5ae395,0x5ae3ed,None),(0x4b9edc,0x4b9eed,'5f96364033028853ba0094e21e567125dfb68a91bdf7c4cca962a477657bb1f1'),(0x7edc15,0x7ede4b,'8b23078c7a09b99872c18b16a1cefd65ebd397049f6acb01c0cb6df16fda1687')],
 'bodyradius-boundary':[(0x5f7962,0x5f7af0,'d8d4188c6795b025912498940ecb140eb5bcf22ba8b50b2db9c34edafee9e461'),(0x5ae2c4,0x5ae3ed,'478b5de1f31959dc34326dfee41f554e1f139455afeccf709f5d7a7a5631573e')]
}
containing=[(0x5f6eec,0x5f7db2,'71f714d98c70ee44ea1181dba031cb11cbed7d602a1816581de4065fdb02ef38'),(0x5ad3f6,0x5ae3ed,'71eb395a150cd678a7a3f65fbb1aef6506eb96c49368830cab7e91020e730767')]
for a,z,s in containing:assert sha(raw(a,z))==s
# The subwindow without an independent preexisting digest is fully covered by
# both the exact pinned consumer window and complete constructor above.
out.mkdir(parents=True,exist_ok=True);windows=[]
for group,spans in groups.items():
 texts=[]
 for a,z,expected in spans:
  b=raw(a,z)
  if expected:assert sha(b)==expected,(hex(a),sha(b))
  else:assert 0x5ae2c4<=a<z<=0x5ae3ed
  windows.append(dict(group=group,start=hex(a),endExclusive=hex(z),bytes=len(b),sha256=sha(b)))
  t=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(elf)],text=True)
  texts.append(re.sub(r' <[^>]+>','',t).replace(str(elf),'bounded-byte-verified-cached-ELF'))
 (out/(group+'.asm')).write_text('\n'.join(texts))
checks={0xf5adfd:'8d70ff',0xf5ae03:'8d58ff',0x5f7c83:'41b950000000',0x5f7c93:'ba35000000',0x5f7cb2:'e854eb9500',0x5f7cb7:'898594fbffff',0x5f7cbf:'c78594fbffff00000000',0x5ae399:'8b8054010000',0x5ae3a1:'743a',0x5ae3b5:'8b8054010000',0x5ae3bb:'41b800000000',0x5ae3d8:'e838f82300',0x5ae3dd:'b801000000'}
for pc,expected in checks.items():assert raw(pc,pc+len(expected)//2).hex()==expected
assert struct.unpack('<Q',raw(0x1c269b0+0x38,0x1c269b0+0x40))[0]==0xf5add4
literals={0x13876e4:b'd\0',0x13876e6:b'OnCreate\0',0x1399a18:b'\0'}
for pc,value in literals.items():assert raw(pc,pc+len(value))==value
r=dict(status='PASS',sourceRevision='5988037fa7f800370581c30c23d3b12a37655a9c',cachedDerivedElfSha256='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf',wholeElfIdentityReusedFromPriorAuthenticatedPackets=True,wholeElfReread=False,originalExecuted=False,windows=windows,containingFdes=[dict(start=hex(a),endExclusive=hex(z),sha256=s)for a,z,s in containing],exactInstructions=[dict(pc=hex(k),hex=v)for k,v in checks.items()],vtable=dict(addressPoint='0x1c269b0',slot='0x38',target='0xf5add4'),literals=[dict(pc=hex(k),bytesHex=v.hex())for k,v in literals.items()],templateOffsetProof='rbp-0x46c minus local base rbp-0x5c0 = +0x154',indexProof='native columns subtract1 before zero-based cell-copy; 53=>52 and48=>47',unknown=['native template loading/selection','both actual template DWORD reads','actual actor DWORD+0c','registry/cache/lookup outcome','Lua state and callback registration/execution/outcome','AI eligibility','model/radius interpretation'])
(out/'native-pins.json').write_text(json.dumps(r,indent=2)+'\n');print(json.dumps(dict(status='PASS',outputFiles=6,windows=len(windows),exactInstructionChecks=len(checks),completeContainingFdeChecks=2,originalExecuted=False,wholeElfReread=False)))
