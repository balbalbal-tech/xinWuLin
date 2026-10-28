
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005d6f4c:
  5d6f4c:	55                   	push   rbp
  5d6f4d:	48 89 e5             	mov    rbp,rsp
  5d6f50:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5d6f54:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  5d6f57:	89 55 f0             	mov    DWORD PTR [rbp-0x10],edx
  5d6f5a:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  5d6f5e:	75 17                	jne    5d6f77
  5d6f60:	8b 55 f0             	mov    edx,DWORD PTR [rbp-0x10]
  5d6f63:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d6f67:	48 63 d2             	movsxd rdx,edx
  5d6f6a:	48 81 c2 60 07 00 00 	add    rdx,0x760
  5d6f71:	8b 44 90 04          	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  5d6f75:	eb 32                	jmp    5d6fa9
  5d6f77:	83 7d f4 01          	cmp    DWORD PTR [rbp-0xc],0x1
  5d6f7b:	75 17                	jne    5d6f94
  5d6f7d:	8b 55 f0             	mov    edx,DWORD PTR [rbp-0x10]
  5d6f80:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d6f84:	48 63 d2             	movsxd rdx,edx
  5d6f87:	48 81 c2 fc 24 00 00 	add    rdx,0x24fc
  5d6f8e:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  5d6f92:	eb 15                	jmp    5d6fa9
  5d6f94:	8b 55 f0             	mov    edx,DWORD PTR [rbp-0x10]
  5d6f97:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d6f9b:	48 63 d2             	movsxd rdx,edx
  5d6f9e:	48 81 c2 98 42 00 00 	add    rdx,0x4298
  5d6fa5:	8b 44 90 0c          	mov    eax,DWORD PTR [rax+rdx*4+0xc]
  5d6fa9:	c9                   	leave
  5d6faa:	c3                   	ret
