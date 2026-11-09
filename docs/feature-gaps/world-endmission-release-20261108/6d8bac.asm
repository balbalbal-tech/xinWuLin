  6d8bac:	55                   	push   rbp
  6d8bad:	48 89 e5             	mov    rbp,rsp
  6d8bb0:	53                   	push   rbx
  6d8bb1:	48 83 ec 28          	sub    rsp,0x28
  6d8bb5:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  6d8bb9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8bbd:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  6d8bc1:	48 85 c0             	test   rax,rax
  6d8bc4:	74 6d                	je     6d8c33
  6d8bc6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8bca:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  6d8bce:	48 85 c0             	test   rax,rax
  6d8bd1:	74 54                	je     6d8c27
  6d8bd3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8bd7:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6d8bdb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8bdf:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  6d8be3:	48 83 e8 08          	sub    rax,0x8
  6d8be7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6d8bea:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6d8bf1:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  6d8bf5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8bf9:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  6d8bfd:	48 39 c3             	cmp    rbx,rax
  6d8c00:	74 11                	je     6d8c13
  6d8c02:	48 81 eb 88 1f 00 00 	sub    rbx,0x1f88
  6d8c09:	48 89 df             	mov    rdi,rbx
  6d8c0c:	e8 63 b9 00 00       	call   6e4574
  6d8c11:	eb e2                	jmp    6d8bf5
  6d8c13:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8c17:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  6d8c1b:	48 83 e8 08          	sub    rax,0x8
  6d8c1f:	48 89 c7             	mov    rdi,rax
  6d8c22:	e8 99 b7 c7 00       	call   13543c0
  6d8c27:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8c2b:	48 c7 40 18 00 00 00 	mov    QWORD PTR [rax+0x18],0x0
  6d8c32:	00 
  6d8c33:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8c37:	48 8b 80 c8 0a 00 00 	mov    rax,QWORD PTR [rax+0xac8]
  6d8c3e:	48 85 c0             	test   rax,rax
  6d8c41:	74 22                	je     6d8c65
  6d8c43:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8c47:	48 8b 80 c8 0a 00 00 	mov    rax,QWORD PTR [rax+0xac8]
  6d8c4e:	48 89 c7             	mov    rdi,rax
  6d8c51:	e8 6a b7 c7 00       	call   13543c0
  6d8c56:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8c5a:	48 c7 80 c8 0a 00 00 	mov    QWORD PTR [rax+0xac8],0x0
  6d8c61:	00 00 00 00 
  6d8c65:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8c69:	48 8b 80 e0 0a 00 00 	mov    rax,QWORD PTR [rax+0xae0]
  6d8c70:	48 85 c0             	test   rax,rax
  6d8c73:	74 32                	je     6d8ca7
  6d8c75:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8c79:	48 8b 80 e0 0a 00 00 	mov    rax,QWORD PTR [rax+0xae0]
  6d8c80:	48 85 c0             	test   rax,rax
  6d8c83:	74 13                	je     6d8c98
  6d8c85:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8c89:	48 8b 80 e0 0a 00 00 	mov    rax,QWORD PTR [rax+0xae0]
  6d8c90:	48 89 c7             	mov    rdi,rax
  6d8c93:	e8 28 b7 c7 00       	call   13543c0
  6d8c98:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8c9c:	48 c7 80 e0 0a 00 00 	mov    QWORD PTR [rax+0xae0],0x0
  6d8ca3:	00 00 00 00 
  6d8ca7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8cab:	48 8b 80 e8 0a 00 00 	mov    rax,QWORD PTR [rax+0xae8]
  6d8cb2:	48 85 c0             	test   rax,rax
  6d8cb5:	74 32                	je     6d8ce9
  6d8cb7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8cbb:	48 8b 80 e8 0a 00 00 	mov    rax,QWORD PTR [rax+0xae8]
  6d8cc2:	48 85 c0             	test   rax,rax
  6d8cc5:	74 13                	je     6d8cda
  6d8cc7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8ccb:	48 8b 80 e8 0a 00 00 	mov    rax,QWORD PTR [rax+0xae8]
  6d8cd2:	48 89 c7             	mov    rdi,rax
  6d8cd5:	e8 e6 b6 c7 00       	call   13543c0
  6d8cda:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8cde:	48 c7 80 e8 0a 00 00 	mov    QWORD PTR [rax+0xae8],0x0
  6d8ce5:	00 00 00 00 
  6d8ce9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8ced:	48 8b 80 f0 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf0]
  6d8cf4:	48 85 c0             	test   rax,rax
  6d8cf7:	0f 84 dc 00 00 00    	je     6d8dd9
  6d8cfd:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  6d8d04:	e9 86 00 00 00       	jmp    6d8d8f
  6d8d09:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8d0d:	48 8b 80 f0 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf0]
  6d8d14:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  6d8d17:	48 63 d2             	movsxd rdx,edx
  6d8d1a:	48 c1 e2 03          	shl    rdx,0x3
  6d8d1e:	48 01 d0             	add    rax,rdx
  6d8d21:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6d8d24:	48 85 c0             	test   rax,rax
  6d8d27:	74 62                	je     6d8d8b
  6d8d29:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8d2d:	48 8b 80 f0 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf0]
  6d8d34:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  6d8d37:	48 63 d2             	movsxd rdx,edx
  6d8d3a:	48 c1 e2 03          	shl    rdx,0x3
  6d8d3e:	48 01 d0             	add    rax,rdx
  6d8d41:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6d8d44:	48 85 c0             	test   rax,rax
  6d8d47:	74 23                	je     6d8d6c
  6d8d49:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8d4d:	48 8b 80 f0 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf0]
  6d8d54:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  6d8d57:	48 63 d2             	movsxd rdx,edx
  6d8d5a:	48 c1 e2 03          	shl    rdx,0x3
  6d8d5e:	48 01 d0             	add    rax,rdx
  6d8d61:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6d8d64:	48 89 c7             	mov    rdi,rax
  6d8d67:	e8 54 b6 c7 00       	call   13543c0
  6d8d6c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8d70:	48 8b 80 f0 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf0]
  6d8d77:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  6d8d7a:	48 63 d2             	movsxd rdx,edx
  6d8d7d:	48 c1 e2 03          	shl    rdx,0x3
  6d8d81:	48 01 d0             	add    rax,rdx
  6d8d84:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  6d8d8b:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  6d8d8f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8d93:	8b 80 d8 0a 00 00    	mov    eax,DWORD PTR [rax+0xad8]
  6d8d99:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  6d8d9c:	0f 9f c0             	setg   al
  6d8d9f:	84 c0                	test   al,al
  6d8da1:	0f 85 62 ff ff ff    	jne    6d8d09
  6d8da7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8dab:	48 8b 80 f0 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf0]
  6d8db2:	48 85 c0             	test   rax,rax
  6d8db5:	74 13                	je     6d8dca
  6d8db7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8dbb:	48 8b 80 f0 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf0]
  6d8dc2:	48 89 c7             	mov    rdi,rax
  6d8dc5:	e8 f6 b5 c7 00       	call   13543c0
  6d8dca:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8dce:	48 c7 80 f0 0a 00 00 	mov    QWORD PTR [rax+0xaf0],0x0
  6d8dd5:	00 00 00 00 
  6d8dd9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8ddd:	48 8b 80 f8 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf8]
  6d8de4:	48 85 c0             	test   rax,rax
  6d8de7:	0f 84 dc 00 00 00    	je     6d8ec9
  6d8ded:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  6d8df4:	e9 86 00 00 00       	jmp    6d8e7f
  6d8df9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8dfd:	48 8b 80 f8 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf8]
  6d8e04:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  6d8e07:	48 63 d2             	movsxd rdx,edx
  6d8e0a:	48 c1 e2 03          	shl    rdx,0x3
  6d8e0e:	48 01 d0             	add    rax,rdx
  6d8e11:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6d8e14:	48 85 c0             	test   rax,rax
  6d8e17:	74 62                	je     6d8e7b
  6d8e19:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8e1d:	48 8b 80 f8 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf8]
  6d8e24:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  6d8e27:	48 63 d2             	movsxd rdx,edx
  6d8e2a:	48 c1 e2 03          	shl    rdx,0x3
  6d8e2e:	48 01 d0             	add    rax,rdx
  6d8e31:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6d8e34:	48 85 c0             	test   rax,rax
  6d8e37:	74 23                	je     6d8e5c
  6d8e39:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8e3d:	48 8b 80 f8 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf8]
  6d8e44:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  6d8e47:	48 63 d2             	movsxd rdx,edx
  6d8e4a:	48 c1 e2 03          	shl    rdx,0x3
  6d8e4e:	48 01 d0             	add    rax,rdx
  6d8e51:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6d8e54:	48 89 c7             	mov    rdi,rax
  6d8e57:	e8 64 b5 c7 00       	call   13543c0
  6d8e5c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8e60:	48 8b 80 f8 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf8]
  6d8e67:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  6d8e6a:	48 63 d2             	movsxd rdx,edx
  6d8e6d:	48 c1 e2 03          	shl    rdx,0x3
  6d8e71:	48 01 d0             	add    rax,rdx
  6d8e74:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  6d8e7b:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  6d8e7f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8e83:	8b 80 d8 0a 00 00    	mov    eax,DWORD PTR [rax+0xad8]
  6d8e89:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  6d8e8c:	0f 9f c0             	setg   al
  6d8e8f:	84 c0                	test   al,al
  6d8e91:	0f 85 62 ff ff ff    	jne    6d8df9
  6d8e97:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8e9b:	48 8b 80 f8 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf8]
  6d8ea2:	48 85 c0             	test   rax,rax
  6d8ea5:	74 13                	je     6d8eba
  6d8ea7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8eab:	48 8b 80 f8 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf8]
  6d8eb2:	48 89 c7             	mov    rdi,rax
  6d8eb5:	e8 06 b5 c7 00       	call   13543c0
  6d8eba:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8ebe:	48 c7 80 f8 0a 00 00 	mov    QWORD PTR [rax+0xaf8],0x0
  6d8ec5:	00 00 00 00 
  6d8ec9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8ecd:	c7 40 0c ff ff ff ff 	mov    DWORD PTR [rax+0xc],0xffffffff
  6d8ed4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8ed8:	c7 40 10 ff ff ff ff 	mov    DWORD PTR [rax+0x10],0xffffffff
  6d8edf:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8ee3:	c7 80 bc 0a 00 00 00 	mov    DWORD PTR [rax+0xabc],0x0
  6d8eea:	00 00 00 
  6d8eed:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8ef1:	c7 80 c0 0a 00 00 58 	mov    DWORD PTR [rax+0xac0],0x258
  6d8ef8:	02 00 00 
  6d8efb:	48 83 c4 28          	add    rsp,0x28
  6d8eff:	5b                   	pop    rbx
  6d8f00:	c9                   	leave
  6d8f01:	c3                   	ret
