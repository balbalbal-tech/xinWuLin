
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005a8c2e:
  5a8c2e:	55                   	push   rbp
  5a8c2f:	48 89 e5             	mov    rbp,rsp
  5a8c32:	48 83 ec 10          	sub    rsp,0x10
  5a8c36:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5a8c3a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a8c3e:	48 89 c7             	mov    rdi,rax
  5a8c41:	e8 b6 00 00 00       	call   5a8cfc
  5a8c46:	c9                   	leave
  5a8c47:	c3                   	ret
