
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004f5a20:
  4f5a20:	55                   	push   rbp
  4f5a21:	48 89 e5             	mov    rbp,rsp
  4f5a24:	48 83 ec 20          	sub    rsp,0x20
  4f5a28:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4f5a2c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4f5a30:	48 83 c0 08          	add    rax,0x8
  4f5a34:	48 89 c2             	mov    rdx,rax
  4f5a37:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  4f5a3b:	48 89 d6             	mov    rsi,rdx
  4f5a3e:	48 89 c7             	mov    rdi,rax
  4f5a41:	e8 82 3a 00 00       	call   4f94c8
  4f5a46:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4f5a4a:	c9                   	leave
  4f5a4b:	c3                   	ret
