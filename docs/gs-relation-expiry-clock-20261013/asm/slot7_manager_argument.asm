
/workspace/scratch/82170c2f696a/gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000531687 <_ZN16KPlayerSyncCheck21CheckSyncCampRelationEP4KNpc@@Base+0xed>:
  531687:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  53168b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  53168f:	48 89 c6             	mov    rsi,rax
  531692:	48 8b 05 2f ce 95 01 	mov    rax,QWORD PTR [rip+0x195ce2f]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  531699:	48 8d b8 b0 2f 1a 00 	lea    rdi,[rax+0x1a2fb0]
  5316a0:	e8 b3 8c 43 00       	call   96a358 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c06d>
