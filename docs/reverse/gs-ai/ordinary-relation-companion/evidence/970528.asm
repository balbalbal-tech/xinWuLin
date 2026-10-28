
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000970528:
  970528:	55                   	push   rbp
  970529:	48 89 e5             	mov    rbp,rsp
  97052c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  970530:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  970534:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  970538:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  97053b:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  97053f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  970542:	48 39 c2             	cmp    rdx,rax
  970545:	0f 94 c0             	sete   al
  970548:	c9                   	leave
  970549:	c3                   	ret
