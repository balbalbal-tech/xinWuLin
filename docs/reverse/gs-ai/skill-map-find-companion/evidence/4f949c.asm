
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004f949c:
  4f949c:	55                   	push   rbp
  4f949d:	48 89 e5             	mov    rbp,rsp
  4f94a0:	48 83 ec 20          	sub    rsp,0x20
  4f94a4:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4f94a8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4f94ac:	48 89 c7             	mov    rdi,rax
  4f94af:	e8 fb 34 00 00       	call   4fc9af
  4f94b4:	48 89 c2             	mov    rdx,rax
  4f94b7:	48 8d 45 ff          	lea    rax,[rbp-0x1]
  4f94bb:	48 89 d6             	mov    rsi,rdx
  4f94be:	48 89 c7             	mov    rdi,rax
  4f94c1:	e8 1e 30 00 00       	call   4fc4e4
  4f94c6:	c9                   	leave
  4f94c7:	c3                   	ret
