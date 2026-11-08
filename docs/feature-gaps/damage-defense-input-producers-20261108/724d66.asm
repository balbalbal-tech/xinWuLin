  724d66:	55                   	push   rbp
  724d67:	48 89 e5             	mov    rbp,rsp
  724d6a:	53                   	push   rbx
  724d6b:	48 83 ec 28          	sub    rsp,0x28
  724d6f:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  724d73:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  724d76:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  724d7a:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  724d7d:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  724d81:	74 25                	je     724da8
  724d83:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  724d86:	89 c2                	mov    edx,eax
  724d88:	f7 da                	neg    edx
  724d8a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  724d8e:	48 05 c0 01 00 00    	add    rax,0x1c0
  724d94:	b9 01 00 00 00       	mov    ecx,0x1
  724d99:	be 3a 01 00 00       	mov    esi,0x13a
  724d9e:	48 89 c7             	mov    rdi,rax
  724da1:	e8 3a 5e ee ff       	call   60abe0
  724da6:	eb 22                	jmp    724dca
  724da8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  724dac:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  724db3:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  724db6:	b9 01 00 00 00       	mov    ecx,0x1
  724dbb:	89 c2                	mov    edx,eax
  724dbd:	be 3a 01 00 00       	mov    esi,0x13a
  724dc2:	48 89 df             	mov    rdi,rbx
  724dc5:	e8 16 5e ee ff       	call   60abe0
  724dca:	48 83 c4 28          	add    rsp,0x28
  724dce:	5b                   	pop    rbx
  724dcf:	c9                   	leave
  724dd0:	c3                   	ret
