
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004d6c00:
  4d6c00:	55                   	push   rbp
  4d6c01:	48 89 e5             	mov    rbp,rsp
  4d6c04:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4d6c08:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d6c0c:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  4d6c10:	c9                   	leave
  4d6c11:	c3                   	ret
