
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005e20d2:
  5e20d2:	55                   	push   rbp
  5e20d3:	48 89 e5             	mov    rbp,rsp
  5e20d6:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5e20da:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  5e20e1:	eb 45                	jmp    5e2128
  5e20e3:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  5e20e6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5e20ea:	48 63 d2             	movsxd rdx,edx
  5e20ed:	48 83 c2 1c          	add    rdx,0x1c
  5e20f1:	c7 44 90 08 00 00 00 	mov    DWORD PTR [rax+rdx*4+0x8],0x0
  5e20f8:	00 
  5e20f9:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  5e20fc:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5e2100:	48 63 d2             	movsxd rdx,edx
  5e2103:	48 83 c2 20          	add    rdx,0x20
  5e2107:	c7 44 90 04 00 00 00 	mov    DWORD PTR [rax+rdx*4+0x4],0x0
  5e210e:	00 
  5e210f:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  5e2112:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5e2116:	48 63 d2             	movsxd rdx,edx
  5e2119:	48 83 c2 24          	add    rdx,0x24
  5e211d:	c7 04 90 00 00 00 00 	mov    DWORD PTR [rax+rdx*4],0x0
  5e2124:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  5e2128:	83 7d fc 02          	cmp    DWORD PTR [rbp-0x4],0x2
  5e212c:	0f 9e c0             	setle  al
  5e212f:	84 c0                	test   al,al
  5e2131:	75 b0                	jne    5e20e3
  5e2133:	c9                   	leave
  5e2134:	c3                   	ret
