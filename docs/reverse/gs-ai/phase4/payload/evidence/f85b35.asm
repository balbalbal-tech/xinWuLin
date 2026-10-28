
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000f85b35:
  f85b35:	55                   	push   rbp
  f85b36:	48 89 e5             	mov    rbp,rsp
  f85b39:	48 83 ec 20          	sub    rsp,0x20
  f85b3d:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f85b41:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  f85b45:	89 55 ec             	mov    DWORD PTR [rbp-0x14],edx
  f85b48:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  f85b4b:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  f85b4f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f85b53:	48 89 ce             	mov    rsi,rcx
  f85b56:	48 89 c7             	mov    rdi,rax
  f85b59:	e8 3a c9 00 00       	call   f92498
  f85b5e:	c9                   	leave
  f85b5f:	c3                   	ret
