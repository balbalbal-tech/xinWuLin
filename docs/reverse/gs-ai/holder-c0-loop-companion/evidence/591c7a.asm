
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000591c7a:
  591c7a:	55                   	push   rbp
  591c7b:	48 89 e5             	mov    rbp,rsp
  591c7e:	48 83 ec 10          	sub    rsp,0x10
  591c82:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  591c86:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  591c8a:	48 89 c7             	mov    rdi,rax
  591c8d:	e8 52 02 00 00       	call   591ee4
  591c92:	c9                   	leave
  591c93:	c3                   	ret
