
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005a8c48:
  5a8c48:	55                   	push   rbp
  5a8c49:	48 89 e5             	mov    rbp,rsp
  5a8c4c:	48 83 ec 10          	sub    rsp,0x10
  5a8c50:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5a8c54:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a8c58:	48 89 c7             	mov    rdi,rax
  5a8c5b:	e8 c6 00 00 00       	call   5a8d26
  5a8c60:	c9                   	leave
  5a8c61:	c3                   	ret
