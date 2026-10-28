
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000591e70:
  591e70:	55                   	push   rbp
  591e71:	48 89 e5             	mov    rbp,rsp
  591e74:	48 83 ec 10          	sub    rsp,0x10
  591e78:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  591e7c:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  591e80:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  591e84:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  591e88:	48 89 d6             	mov    rsi,rdx
  591e8b:	48 89 c7             	mov    rdi,rax
  591e8e:	e8 f9 06 00 00       	call   59258c
  591e93:	c9                   	leave
  591e94:	c3                   	ret
