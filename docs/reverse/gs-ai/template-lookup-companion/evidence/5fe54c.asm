
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005fe54c:
  5fe54c:	55                   	push   rbp
  5fe54d:	48 89 e5             	mov    rbp,rsp
  5fe550:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5fe554:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5fe558:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5fe55b:	48 83 c0 20          	add    rax,0x20
  5fe55f:	c9                   	leave
  5fe560:	c3                   	ret
