
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005a8c62:
  5a8c62:	55                   	push   rbp
  5a8c63:	48 89 e5             	mov    rbp,rsp
  5a8c66:	48 83 ec 10          	sub    rsp,0x10
  5a8c6a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5a8c6e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a8c72:	48 89 c7             	mov    rdi,rax
  5a8c75:	e8 da 00 00 00       	call   5a8d54
  5a8c7a:	c9                   	leave
  5a8c7b:	c3                   	ret
