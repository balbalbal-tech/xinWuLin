
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005d7f3c:
  5d7f3c:	55                   	push   rbp
  5d7f3d:	48 89 e5             	mov    rbp,rsp
  5d7f40:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5d7f44:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d7f48:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5d7f4b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d7f4f:	48 39 c2             	cmp    rdx,rax
  5d7f52:	0f 94 c0             	sete   al
  5d7f55:	c9                   	leave
  5d7f56:	c3                   	ret
  5d7f57:	90                   	nop
