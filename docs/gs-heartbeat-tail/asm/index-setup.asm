
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005ae3ee:
  5ae3ee:	55                   	push   rbp
  5ae3ef:	48 89 e5             	mov    rbp,rsp
  5ae3f2:	48 83 ec 10          	sub    rsp,0x10
  5ae3f6:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5ae3fa:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  5ae3fd:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ae401:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  5ae404:	89 50 0c             	mov    DWORD PTR [rax+0xc],edx
  5ae407:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ae40b:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  5ae40e:	89 90 08 01 00 00    	mov    DWORD PTR [rax+0x108],edx
  5ae414:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ae418:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  5ae41c:	48 81 c2 18 01 00 00 	add    rdx,0x118
  5ae423:	48 89 c6             	mov    rsi,rax
  5ae426:	48 89 d7             	mov    rdi,rdx
  5ae429:	e8 1a ba 03 00       	call   5e9e48
  5ae42e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ae432:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  5ae435:	89 90 d8 14 00 00    	mov    DWORD PTR [rax+0x14d8],edx
  5ae43b:	c9                   	leave
  5ae43c:	c3                   	ret
  5ae43d:	90                   	nop
