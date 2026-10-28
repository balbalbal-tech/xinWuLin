
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005d7e62:
  5d7e62:	55                   	push   rbp
  5d7e63:	48 89 e5             	mov    rbp,rsp
  5d7e66:	48 83 ec 10          	sub    rsp,0x10
  5d7e6a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5d7e6e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d7e72:	48 89 c7             	mov    rdi,rax
  5d7e75:	e8 6c 0a 00 00       	call   5d88e6
  5d7e7a:	c9                   	leave
  5d7e7b:	c3                   	ret
