
/workspace/scratch/82170c2f696a/gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000009572ca <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x28fdf>:
  9572ca:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  9572ce:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  9572d2:	41 b8 00 00 00 00    	mov    r8d,0x0
  9572d8:	b9 08 00 00 00       	mov    ecx,0x8
  9572dd:	48 89 c6             	mov    rsi,rax
  9572e0:	48 8b 05 e1 71 53 01 	mov    rax,QWORD PTR [rip+0x15371e1]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  9572e7:	48 8d b8 b0 2f 1a 00 	lea    rdi,[rax+0x1a2fb0]
  9572ee:	e8 9d 31 01 00       	call   96a490 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c1a5>
