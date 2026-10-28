
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000591eb0:
  591eb0:	55                   	push   rbp
  591eb1:	48 89 e5             	mov    rbp,rsp
  591eb4:	48 83 ec 10          	sub    rsp,0x10
  591eb8:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  591ebc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  591ec0:	48 89 c7             	mov    rdi,rax
  591ec3:	e8 94 07 00 00       	call   59265c
  591ec8:	c9                   	leave
  591ec9:	c3                   	ret
