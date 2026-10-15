
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005cdf62 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c694>:
  5cdf62:	55                   	push   rbp
  5cdf63:	48 89 e5             	mov    rbp,rsp
  5cdf66:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5cdf6a:	48 8b 05 57 05 8c 01 	mov    rax,QWORD PTR [rip+0x18c0557]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5cdf71:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5cdf74:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5cdf78:	89 90 d8 18 00 00    	mov    DWORD PTR [rax+0x18d8],edx
  5cdf7e:	c9                   	leave
  5cdf7f:	c3                   	ret
