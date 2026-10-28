
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000058b22a:
  58b22a:	55                   	push   rbp
  58b22b:	48 89 e5             	mov    rbp,rsp
  58b22e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  58b232:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  58b236:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  58b23a:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  58b23e:	48 89 90 b8 00 00 00 	mov    QWORD PTR [rax+0xb8],rdx
  58b245:	c9                   	leave
  58b246:	c3                   	ret
