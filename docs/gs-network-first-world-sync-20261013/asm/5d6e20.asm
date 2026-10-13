
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005d6e20:
  5d6e20:	55                   	push   rbp
  5d6e21:	48 89 e5             	mov    rbp,rsp
  5d6e24:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5d6e28:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d6e2c:	8b 80 80 1f 00 00    	mov    eax,DWORD PTR [rax+0x1f80]
  5d6e32:	83 f8 12             	cmp    eax,0x12
  5d6e35:	7f 10                	jg     5d6e47
  5d6e37:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d6e3b:	c7 80 80 1f 00 00 13 	mov    DWORD PTR [rax+0x1f80],0x13
  5d6e42:	00 00 00 
  5d6e45:	eb 17                	jmp    5d6e5e
  5d6e47:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d6e4b:	8b 80 80 1f 00 00    	mov    eax,DWORD PTR [rax+0x1f80]
  5d6e51:	8d 50 01             	lea    edx,[rax+0x1]
  5d6e54:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d6e58:	89 90 80 1f 00 00    	mov    DWORD PTR [rax+0x1f80],edx
  5d6e5e:	c9                   	leave
  5d6e5f:	c3                   	ret
