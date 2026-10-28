
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004f94c8:
  4f94c8:	55                   	push   rbp
  4f94c9:	48 89 e5             	mov    rbp,rsp
  4f94cc:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4f94d0:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4f94d4:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  4f94d8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f94dc:	48 89 10             	mov    QWORD PTR [rax],rdx
  4f94df:	c9                   	leave
  4f94e0:	c3                   	ret
