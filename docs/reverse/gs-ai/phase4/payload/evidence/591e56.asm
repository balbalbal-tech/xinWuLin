
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000591e56:
  591e56:	55                   	push   rbp
  591e57:	48 89 e5             	mov    rbp,rsp
  591e5a:	48 83 ec 10          	sub    rsp,0x10
  591e5e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  591e62:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  591e66:	48 89 c7             	mov    rdi,rax
  591e69:	e8 f4 06 00 00       	call   592562
  591e6e:	c9                   	leave
  591e6f:	c3                   	ret
