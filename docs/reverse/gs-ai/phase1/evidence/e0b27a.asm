
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e0b27a:
  e0b27a:	55                   	push   rbp
  e0b27b:	48 89 e5             	mov    rbp,rsp
  e0b27e:	53                   	push   rbx
  e0b27f:	48 83 ec 38          	sub    rsp,0x38
  e0b283:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  e0b287:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  e0b28b:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  e0b28f:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  e0b296:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e0b29a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e0b29d:	48 83 c0 68          	add    rax,0x68
  e0b2a1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e0b2a4:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  e0b2a8:	48 8b 5d d0          	mov    rbx,QWORD PTR [rbp-0x30]
  e0b2ac:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  e0b2b0:	48 89 de             	mov    rsi,rbx
  e0b2b3:	48 89 cf             	mov    rdi,rcx
  e0b2b6:	ff d0                	call   rax
  e0b2b8:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  e0b2bb:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  e0b2be:	48 83 c4 38          	add    rsp,0x38
  e0b2c2:	5b                   	pop    rbx
  e0b2c3:	c9                   	leave
  e0b2c4:	c3                   	ret
