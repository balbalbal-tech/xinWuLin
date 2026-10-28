
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005a89e0:
  5a89e0:	55                   	push   rbp
  5a89e1:	48 89 e5             	mov    rbp,rsp
  5a89e4:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5a89e8:	66 0f d6 45 f0       	movq   QWORD PTR [rbp-0x10],xmm0
  5a89ed:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a89f1:	f3 0f 10 00          	movss  xmm0,DWORD PTR [rax]
  5a89f5:	f3 0f 10 4d f0       	movss  xmm1,DWORD PTR [rbp-0x10]
  5a89fa:	0f 2e c1             	ucomiss xmm0,xmm1
  5a89fd:	75 1e                	jne    5a8a1d
  5a89ff:	7a 1c                	jp     5a8a1d
  5a8a01:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a8a05:	f3 0f 10 40 04       	movss  xmm0,DWORD PTR [rax+0x4]
  5a8a0a:	f3 0f 10 4d f4       	movss  xmm1,DWORD PTR [rbp-0xc]
  5a8a0f:	0f 2e c1             	ucomiss xmm0,xmm1
  5a8a12:	75 09                	jne    5a8a1d
  5a8a14:	7a 07                	jp     5a8a1d
  5a8a16:	b8 01 00 00 00       	mov    eax,0x1
  5a8a1b:	eb 05                	jmp    5a8a22
  5a8a1d:	b8 00 00 00 00       	mov    eax,0x0
  5a8a22:	c9                   	leave
  5a8a23:	c3                   	ret
