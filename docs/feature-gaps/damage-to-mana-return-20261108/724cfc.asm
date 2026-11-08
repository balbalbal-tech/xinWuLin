  724cfc:	55                   	push   rbp
  724cfd:	48 89 e5             	mov    rbp,rsp
  724d00:	53                   	push   rbx
  724d01:	48 83 ec 28          	sub    rsp,0x28
  724d05:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  724d09:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  724d0c:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  724d10:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  724d13:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  724d17:	74 23                	je     724d3c
  724d19:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  724d1d:	48 05 c0 01 00 00    	add    rax,0x1c0
  724d23:	b9 00 00 00 00       	mov    ecx,0x0
  724d28:	ba 00 00 00 00       	mov    edx,0x0
  724d2d:	be 39 01 00 00       	mov    esi,0x139
  724d32:	48 89 c7             	mov    rdi,rax
  724d35:	e8 a6 5e ee ff       	call   60abe0
  724d3a:	eb 22                	jmp    724d5e
  724d3c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  724d40:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  724d47:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  724d4a:	b9 00 00 00 00       	mov    ecx,0x0
  724d4f:	89 c2                	mov    edx,eax
  724d51:	be 39 01 00 00       	mov    esi,0x139
  724d56:	48 89 df             	mov    rdi,rbx
  724d59:	e8 82 5e ee ff       	call   60abe0
  724d5e:	48 83 c4 28          	add    rsp,0x28
  724d62:	5b                   	pop    rbx
  724d63:	c9                   	leave
  724d64:	c3                   	ret
