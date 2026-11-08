  6c3d30:	55                   	push   rbp
  6c3d31:	48 89 e5             	mov    rbp,rsp
  6c3d34:	53                   	push   rbx
  6c3d35:	48 83 ec 38          	sub    rsp,0x38
  6c3d39:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  6c3d3d:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  6c3d40:	89 55 c0             	mov    DWORD PTR [rbp-0x40],edx
  6c3d43:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6c3d46:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c3d4a:	89 d6                	mov    esi,edx
  6c3d4c:	48 89 c7             	mov    rdi,rax
  6c3d4f:	e8 ba 36 f1 ff       	call   5d740e
  6c3d54:	85 c0                	test   eax,eax
  6c3d56:	74 06                	je     6c3d5e
  6c3d58:	83 7d c0 00          	cmp    DWORD PTR [rbp-0x40],0x0
  6c3d5c:	79 07                	jns    6c3d65
  6c3d5e:	b8 01 00 00 00       	mov    eax,0x1
  6c3d63:	eb 05                	jmp    6c3d6a
  6c3d65:	b8 00 00 00 00       	mov    eax,0x0
  6c3d6a:	84 c0                	test   al,al
  6c3d6c:	74 0a                	je     6c3d78
  6c3d6e:	b8 00 00 00 00       	mov    eax,0x0
  6c3d73:	e9 f7 00 00 00       	jmp    6c3e6f
  6c3d78:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6c3d7b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c3d7f:	89 d6                	mov    esi,edx
  6c3d81:	48 89 c7             	mov    rdi,rax
  6c3d84:	e8 c7 34 f1 ff       	call   5d7250
  6c3d89:	83 f8 0a             	cmp    eax,0xa
  6c3d8c:	0f 94 c0             	sete   al
  6c3d8f:	84 c0                	test   al,al
  6c3d91:	74 16                	je     6c3da9
  6c3d93:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6c3d96:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c3d9a:	89 d6                	mov    esi,edx
  6c3d9c:	48 89 c7             	mov    rdi,rax
  6c3d9f:	e8 f8 35 f1 ff       	call   5d739c
  6c3da4:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  6c3da7:	eb 14                	jmp    6c3dbd
  6c3da9:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6c3dac:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c3db0:	89 d6                	mov    esi,edx
  6c3db2:	48 89 c7             	mov    rdi,rax
  6c3db5:	e8 20 29 f5 ff       	call   6166da
  6c3dba:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  6c3dbd:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c3dc1:	48 05 88 02 00 00    	add    rax,0x288
  6c3dc7:	48 89 c7             	mov    rdi,rax
  6c3dca:	e8 9b 14 e3 ff       	call   4f526a
  6c3dcf:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  6c3dd3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c3dd7:	48 8d 90 88 02 00 00 	lea    rdx,[rax+0x288]
  6c3dde:	48 8d 45 c4          	lea    rax,[rbp-0x3c]
  6c3de2:	48 89 c6             	mov    rsi,rax
  6c3de5:	48 89 d7             	mov    rdi,rdx
  6c3de8:	e8 57 14 e3 ff       	call   4f5244
  6c3ded:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6c3df1:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  6c3df5:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6c3df9:	48 89 d6             	mov    rsi,rdx
  6c3dfc:	48 89 c7             	mov    rdi,rax
  6c3dff:	e8 80 14 e3 ff       	call   4f5284
  6c3e04:	84 c0                	test   al,al
  6c3e06:	74 07                	je     6c3e0f
  6c3e08:	b8 00 00 00 00       	mov    eax,0x0
  6c3e0d:	eb 60                	jmp    6c3e6f
  6c3e0f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c3e13:	48 8d 90 88 02 00 00 	lea    rdx,[rax+0x288]
  6c3e1a:	48 8d 45 c4          	lea    rax,[rbp-0x3c]
  6c3e1e:	48 89 c6             	mov    rsi,rax
  6c3e21:	48 89 d7             	mov    rdi,rdx
  6c3e24:	e8 a9 12 e3 ff       	call   4f50d2
  6c3e29:	48 89 c7             	mov    rdi,rax
  6c3e2c:	e8 87 0f e1 ff       	call   4d4db8
  6c3e31:	3b 45 c0             	cmp    eax,DWORD PTR [rbp-0x40]
  6c3e34:	0f 9e c0             	setle  al
  6c3e37:	84 c0                	test   al,al
  6c3e39:	74 07                	je     6c3e42
  6c3e3b:	b8 00 00 00 00       	mov    eax,0x0
  6c3e40:	eb 2d                	jmp    6c3e6f
  6c3e42:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6c3e45:	48 63 d8             	movsxd rbx,eax
  6c3e48:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c3e4c:	48 8d 90 88 02 00 00 	lea    rdx,[rax+0x288]
  6c3e53:	48 8d 45 c4          	lea    rax,[rbp-0x3c]
  6c3e57:	48 89 c6             	mov    rsi,rax
  6c3e5a:	48 89 d7             	mov    rdi,rdx
  6c3e5d:	e8 70 12 e3 ff       	call   4f50d2
  6c3e62:	48 89 de             	mov    rsi,rbx
  6c3e65:	48 89 c7             	mov    rdi,rax
  6c3e68:	e8 75 0f e1 ff       	call   4d4de2
  6c3e6d:	8b 00                	mov    eax,DWORD PTR [rax]
  6c3e6f:	48 83 c4 38          	add    rsp,0x38
  6c3e73:	5b                   	pop    rbx
  6c3e74:	c9                   	leave
  6c3e75:	c3                   	ret
