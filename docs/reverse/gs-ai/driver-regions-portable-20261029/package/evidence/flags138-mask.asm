
exact-original-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005d6ebe <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa55f0>:
  5d6ebe:	55                   	push   rbp
  5d6ebf:	48 89 e5             	mov    rbp,rsp
  5d6ec2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5d6ec6:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  5d6ec9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d6ecd:	8b 90 38 01 00 00    	mov    edx,DWORD PTR [rax+0x138]
  5d6ed3:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  5d6ed6:	21 d0                	and    eax,edx
  5d6ed8:	c9                   	leave
  5d6ed9:	c3                   	ret
