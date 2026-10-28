
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005d88e6:
  5d88e6:	55                   	push   rbp
  5d88e7:	48 89 e5             	mov    rbp,rsp
  5d88ea:	48 83 ec 20          	sub    rsp,0x20
  5d88ee:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5d88f2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d88f6:	48 83 c0 08          	add    rax,0x8
  5d88fa:	48 89 c2             	mov    rdx,rax
  5d88fd:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  5d8901:	48 89 d6             	mov    rsi,rdx
  5d8904:	48 89 c7             	mov    rdi,rax
  5d8907:	e8 68 0b 00 00       	call   5d9474
  5d890c:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5d8910:	c9                   	leave
  5d8911:	c3                   	ret
