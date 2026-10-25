
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e09e1c:
  e09e1c:	55                   	push   rbp
  e09e1d:	48 89 e5             	mov    rbp,rsp
  e09e20:	53                   	push   rbx
  e09e21:	48 81 ec d8 00 00 00 	sub    rsp,0xd8
  e09e28:	48 89 bd 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rdi
  e09e2f:	48 89 b5 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rsi
  e09e36:	48 89 95 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rdx
  e09e3d:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  e09e44:	48 c7 45 c8 00 00 00 	mov    QWORD PTR [rbp-0x38],0x0
  e09e4b:	00 
  e09e4c:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  e09e53:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e09e5a:	48 8d 88 f8 0e 00 00 	lea    rcx,[rax+0xef8]
  e09e61:	48 8d 55 bc          	lea    rdx,[rbp-0x44]
  e09e65:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  e09e69:	48 89 c6             	mov    rsi,rax
  e09e6c:	48 89 cf             	mov    rdi,rcx
  e09e6f:	e8 ce 15 78 ff       	call   58b442
  e09e74:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
