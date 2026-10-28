
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005d7e3c:
  5d7e3c:	55                   	push   rbp
  5d7e3d:	48 89 e5             	mov    rbp,rsp
  5d7e40:	48 83 ec 10          	sub    rsp,0x10
  5d7e44:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5d7e48:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  5d7e4c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d7e50:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  5d7e54:	48 89 d6             	mov    rsi,rdx
  5d7e57:	48 89 c7             	mov    rdi,rax
  5d7e5a:	e8 d1 09 00 00       	call   5d8830
  5d7e5f:	c9                   	leave
  5d7e60:	c3                   	ret
