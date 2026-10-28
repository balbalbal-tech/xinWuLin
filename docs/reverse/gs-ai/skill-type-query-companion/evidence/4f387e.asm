
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004f387e:
  4f387e:	55                   	push   rbp
  4f387f:	48 89 e5             	mov    rbp,rsp
  4f3882:	48 83 ec 10          	sub    rsp,0x10
  4f3886:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4f388a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f388e:	48 89 c7             	mov    rdi,rax
  4f3891:	e8 8a 21 00 00       	call   4f5a20
  4f3896:	c9                   	leave
  4f3897:	c3                   	ret
