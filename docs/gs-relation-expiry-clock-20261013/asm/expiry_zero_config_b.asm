
/workspace/scratch/82170c2f696a/gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000957352 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x29067>:
  957352:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  957356:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  95735a:	41 b8 00 00 00 00    	mov    r8d,0x0
  957360:	b9 04 00 00 00       	mov    ecx,0x4
  957365:	48 89 c6             	mov    rsi,rax
  957368:	48 8b 05 59 71 53 01 	mov    rax,QWORD PTR [rip+0x1537159]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  95736f:	48 8d b8 b0 2f 1a 00 	lea    rdi,[rax+0x1a2fb0]
  957376:	e8 15 31 01 00       	call   96a490 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c1a5>
