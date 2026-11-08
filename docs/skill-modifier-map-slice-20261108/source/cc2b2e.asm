Static verified ELF disassembly; nearest-symbol annotations removed.

  cc2b2e:	55                   	push   rbp
  cc2b2f:	48 89 e5             	mov    rbp,rsp
  cc2b32:	48 83 ec 20          	sub    rsp,0x20
  cc2b36:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  cc2b3a:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  cc2b3d:	89 55 f0             	mov    DWORD PTR [rbp-0x10],edx
  cc2b40:	89 4d ec             	mov    DWORD PTR [rbp-0x14],ecx
  cc2b43:	83 7d f0 00          	cmp    DWORD PTR [rbp-0x10],0x0
  cc2b47:	78 06                	js     cc2b4f
  cc2b49:	83 7d f0 02          	cmp    DWORD PTR [rbp-0x10],0x2
  cc2b4d:	7e 07                	jle    cc2b56
  cc2b4f:	b8 00 00 00 00       	mov    eax,0x0
  cc2b54:	eb 39                	jmp    cc2b8f
  cc2b56:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  cc2b59:	48 63 d0             	movsxd rdx,eax
  cc2b5c:	48 89 d0             	mov    rax,rdx
  cc2b5f:	48 01 c0             	add    rax,rax
  cc2b62:	48 01 d0             	add    rax,rdx
  cc2b65:	48 83 c0 01          	add    rax,0x1
  cc2b69:	48 c1 e0 04          	shl    rax,0x4
  cc2b6d:	48 03 45 f8          	add    rax,QWORD PTR [rbp-0x8]
  cc2b71:	48 8d 55 f4          	lea    rdx,[rbp-0xc]
  cc2b75:	48 89 d6             	mov    rsi,rdx
  cc2b78:	48 89 c7             	mov    rdi,rax
  cc2b7b:	e8 1a 61 00 00       	call   cc8c9a
  cc2b80:	48 8d 55 ec          	lea    rdx,[rbp-0x14]
  cc2b84:	48 89 d6             	mov    rsi,rdx
  cc2b87:	48 89 c7             	mov    rdi,rax
  cc2b8a:	e8 91 62 00 00       	call   cc8e20
  cc2b8f:	c9                   	leave
  cc2b90:	c3                   	ret
