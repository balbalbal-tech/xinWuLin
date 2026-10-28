
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000591ee4:
  591ee4:	55                   	push   rbp
  591ee5:	48 89 e5             	mov    rbp,rsp
  591ee8:	48 83 ec 10          	sub    rsp,0x10
  591eec:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  591ef0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  591ef4:	48 8d 50 10          	lea    rdx,[rax+0x10]
  591ef8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  591efc:	48 83 c0 30          	add    rax,0x30
  591f00:	48 89 d6             	mov    rsi,rdx
  591f03:	48 89 c7             	mov    rdi,rax
  591f06:	e8 a8 07 00 00       	call   5926b3
  591f0b:	c9                   	leave
  591f0c:	c3                   	ret
