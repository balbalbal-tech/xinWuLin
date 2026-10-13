
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>:
  4d4f3c:	55                                              	push   rbp
  4d4f3d:	48 89 e5                                        	mov    rbp,rsp
  4d4f40:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  4d4f44:	89 75 f4                                        	mov    DWORD PTR [rbp-0xc],esi
  4d4f47:	83 7d f4 00                                     	cmp    DWORD PTR [rbp-0xc],0x0
  4d4f4b:	78 25                                           	js     4d4f72 <_ZN9KBlueBossD1Ev@@Base+0x48c>
  4d4f4d:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  4d4f51:	8b 40 08                                        	mov    eax,DWORD PTR [rax+0x8]
  4d4f54:	3b 45 f4                                        	cmp    eax,DWORD PTR [rbp-0xc]
  4d4f57:	7e 19                                           	jle    4d4f72 <_ZN9KBlueBossD1Ev@@Base+0x48c>
  4d4f59:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  4d4f5d:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  4d4f60:	8b 55 f4                                        	mov    edx,DWORD PTR [rbp-0xc]
  4d4f63:	48 63 d2                                        	movsxd rdx,edx
  4d4f66:	48 c1 e2 03                                     	shl    rdx,0x3
  4d4f6a:	48 01 d0                                        	add    rax,rdx
  4d4f6d:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  4d4f70:	eb 05                                           	jmp    4d4f77 <_ZN9KBlueBossD1Ev@@Base+0x491>
  4d4f72:	b8 00 00 00 00                                  	mov    eax,0x0
  4d4f77:	c9                                              	leave
  4d4f78:	c3                                              	ret
