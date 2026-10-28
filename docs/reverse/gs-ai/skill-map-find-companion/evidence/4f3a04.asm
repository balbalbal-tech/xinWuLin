
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004f3a04:
  4f3a04:	55                   	push   rbp
  4f3a05:	48 89 e5             	mov    rbp,rsp
  4f3a08:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4f3a0c:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4f3a10:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f3a14:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4f3a17:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4f3a1b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4f3a1e:	48 39 c2             	cmp    rdx,rax
  4f3a21:	0f 94 c0             	sete   al
  4f3a24:	c9                   	leave
  4f3a25:	c3                   	ret
