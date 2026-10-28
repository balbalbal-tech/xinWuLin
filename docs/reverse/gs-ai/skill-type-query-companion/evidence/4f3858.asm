
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004f3858:
  4f3858:	55                   	push   rbp
  4f3859:	48 89 e5             	mov    rbp,rsp
  4f385c:	48 83 ec 10          	sub    rsp,0x10
  4f3860:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4f3864:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4f3868:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f386c:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  4f3870:	48 89 d6             	mov    rsi,rdx
  4f3873:	48 89 c7             	mov    rdi,rax
  4f3876:	e8 ef 20 00 00       	call   4f596a
  4f387b:	c9                   	leave
  4f387c:	c3                   	ret
