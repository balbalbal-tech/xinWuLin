
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004fc983:
  4fc983:	55                   	push   rbp
  4fc984:	48 89 e5             	mov    rbp,rsp
  4fc987:	48 83 ec 20          	sub    rsp,0x20
  4fc98b:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4fc98f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4fc993:	48 89 c7             	mov    rdi,rax
  4fc996:	e8 16 1e 00 00       	call   4fe7b1
  4fc99b:	48 89 c2             	mov    rdx,rax
  4fc99e:	48 8d 45 ff          	lea    rax,[rbp-0x1]
  4fc9a2:	48 89 d6             	mov    rsi,rdx
  4fc9a5:	48 89 c7             	mov    rdi,rax
  4fc9a8:	e8 37 fb ff ff       	call   4fc4e4
  4fc9ad:	c9                   	leave
  4fc9ae:	c3                   	ret
