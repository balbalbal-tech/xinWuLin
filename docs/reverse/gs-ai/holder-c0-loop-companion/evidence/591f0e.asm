
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000591f0e:
  591f0e:	55                   	push   rbp
  591f0f:	48 89 e5             	mov    rbp,rsp
  591f12:	48 83 ec 10          	sub    rsp,0x10
  591f16:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  591f1a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  591f1e:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  591f22:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  591f26:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  591f2a:	48 83 e8 0c          	sub    rax,0xc
  591f2e:	48 39 c2             	cmp    rdx,rax
  591f31:	74 2d                	je     591f60
  591f33:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  591f37:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  591f3b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  591f3f:	48 89 d6             	mov    rsi,rdx
  591f42:	48 89 c7             	mov    rdi,rax
  591f45:	e8 24 08 00 00       	call   59276e
  591f4a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  591f4e:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  591f52:	48 8d 50 0c          	lea    rdx,[rax+0xc]
  591f56:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  591f5a:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  591f5e:	eb 0c                	jmp    591f6c
  591f60:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  591f64:	48 89 c7             	mov    rdi,rax
  591f67:	e8 20 08 00 00       	call   59278c
  591f6c:	c9                   	leave
  591f6d:	c3                   	ret
