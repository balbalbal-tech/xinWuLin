
/workspace/scratch/82170c2f696a/gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000e612da <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x55a56>:
  e612da:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  e612de:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e612e2:	8b 4d fc             	mov    ecx,DWORD PTR [rbp-0x4]
  e612e5:	41 b8 00 00 00 00    	mov    r8d,0x0
  e612eb:	48 89 c6             	mov    rsi,rax
  e612ee:	48 8b 05 d3 d1 02 01 	mov    rax,QWORD PTR [rip+0x102d1d3]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e612f5:	48 8d b8 b0 2f 1a 00 	lea    rdi,[rax+0x1a2fb0]
  e612fc:	e8 8f 91 b0 ff       	call   96a490 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c1a5>
