
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005da9e8:
  5da9e8:	55                   	push   rbp
  5da9e9:	48 89 e5             	mov    rbp,rsp
  5da9ec:	48 83 ec 10          	sub    rsp,0x10
  5da9f0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5da9f4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5da9f8:	48 89 c7             	mov    rdi,rax
  5da9fb:	e8 2a 01 00 00       	call   5dab2a
  5daa00:	c9                   	leave
  5daa01:	c3                   	ret
