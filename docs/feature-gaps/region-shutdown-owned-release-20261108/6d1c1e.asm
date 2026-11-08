  6d1c1e:	55                   	push   rbp
  6d1c1f:	48 89 e5             	mov    rbp,rsp
  6d1c22:	48 83 ec 30          	sub    rsp,0x30
  6d1c26:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  6d1c2a:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  6d1c31:	00
  6d1c32:	48 c7 45 f0 00 00 00 	mov    QWORD PTR [rbp-0x10],0x0
  6d1c39:	00
  6d1c3a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d1c3e:	48 05 70 11 00 00    	add    rax,0x1170
  6d1c44:	ba 00 02 00 00       	mov    edx,0x200
  6d1c49:	be 00 00 00 00       	mov    esi,0x0
  6d1c4e:	48 89 c7             	mov    rdi,rax
  6d1c51:	e8 12 96 d7 ff       	call   44b268
  6d1c56:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d1c5a:	48 05 70 13 00 00    	add    rax,0x1370
  6d1c60:	ba 00 02 00 00       	mov    edx,0x200
  6d1c65:	be 00 00 00 00       	mov    esi,0x0
  6d1c6a:	48 89 c7             	mov    rdi,rax
  6d1c6d:	e8 f6 95 d7 ff       	call   44b268
  6d1c72:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d1c76:	48 05 70 15 00 00    	add    rax,0x1570
  6d1c7c:	ba 00 02 00 00       	mov    edx,0x200
  6d1c81:	be 00 00 00 00       	mov    esi,0x0
  6d1c86:	48 89 c7             	mov    rdi,rax
  6d1c89:	e8 da 95 d7 ff       	call   44b268
  6d1c8e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d1c92:	48 05 70 17 00 00    	add    rax,0x1770
  6d1c98:	ba 00 08 00 00       	mov    edx,0x800
  6d1c9d:	be 00 00 00 00       	mov    esi,0x0
  6d1ca2:	48 89 c7             	mov    rdi,rax
  6d1ca5:	e8 be 95 d7 ff       	call   44b268
  6d1caa:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d1cae:	c7 80 7c 1f 00 00 00 	mov    DWORD PTR [rax+0x1f7c],0x0
  6d1cb5:	00 00 00
  6d1cb8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d1cbc:	48 83 c0 08          	add    rax,0x8
  6d1cc0:	48 89 c7             	mov    rdi,rax
  6d1cc3:	e8 e0 06 e2 ff       	call   4f23a8
  6d1cc8:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6d1ccc:	eb 53                	jmp    6d1d21
  6d1cce:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d1cd2:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  6d1cd6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d1cda:	48 89 c7             	mov    rdi,rax
  6d1cdd:	e8 2a 06 e2 ff       	call   4f230c
  6d1ce2:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6d1ce6:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6d1cea:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  6d1ced:	48 8b 05 d4 c7 7b 01 	mov    rax,QWORD PTR [rip+0x17bc7d4]        # 1e8e4c8
  6d1cf4:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6d1cfb:	89 d6                	mov    esi,edx
  6d1cfd:	48 89 c7             	mov    rdi,rax
  6d1d00:	e8 29 97 de ff       	call   4bb42e
  6d1d05:	c7 40 7c ff ff ff ff 	mov    DWORD PTR [rax+0x7c],0xffffffff
  6d1d0c:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6d1d10:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  6d1d13:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d1d17:	89 d6                	mov    esi,edx
  6d1d19:	48 89 c7             	mov    rdi,rax
  6d1d1c:	e8 b1 d3 ff ff       	call   6cf0d2
  6d1d21:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  6d1d26:	0f 95 c0             	setne  al
  6d1d29:	84 c0                	test   al,al
  6d1d2b:	75 a1                	jne    6d1cce
  6d1d2d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d1d31:	48 83 c0 38          	add    rax,0x38
  6d1d35:	48 89 c7             	mov    rdi,rax
  6d1d38:	e8 6b 06 e2 ff       	call   4f23a8
  6d1d3d:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6d1d41:	eb 53                	jmp    6d1d96
  6d1d43:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d1d47:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  6d1d4b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d1d4f:	48 89 c7             	mov    rdi,rax
  6d1d52:	e8 b5 05 e2 ff       	call   4f230c
  6d1d57:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6d1d5b:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6d1d5f:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  6d1d62:	48 8b 05 5f c7 7b 01 	mov    rax,QWORD PTR [rip+0x17bc75f]        # 1e8e4c8
  6d1d69:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6d1d70:	89 d6                	mov    esi,edx
  6d1d72:	48 89 c7             	mov    rdi,rax
  6d1d75:	e8 b4 96 de ff       	call   4bb42e
  6d1d7a:	c7 40 7c ff ff ff ff 	mov    DWORD PTR [rax+0x7c],0xffffffff
  6d1d81:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6d1d85:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  6d1d88:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d1d8c:	89 d6                	mov    esi,edx
  6d1d8e:	48 89 c7             	mov    rdi,rax
  6d1d91:	e8 3c d3 ff ff       	call   6cf0d2
  6d1d96:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  6d1d9b:	0f 95 c0             	setne  al
  6d1d9e:	84 c0                	test   al,al
  6d1da0:	75 a1                	jne    6d1d43
  6d1da2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d1da6:	48 05 98 00 00 00    	add    rax,0x98
  6d1dac:	48 89 c7             	mov    rdi,rax
  6d1daf:	e8 f4 05 e2 ff       	call   4f23a8
  6d1db4:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6d1db8:	eb 30                	jmp    6d1dea
  6d1dba:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d1dbe:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  6d1dc2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d1dc6:	48 89 c7             	mov    rdi,rax
  6d1dc9:	e8 3e 05 e2 ff       	call   4f230c
  6d1dce:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6d1dd2:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6d1dd6:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6d1dd9:	89 c6                	mov    esi,eax
  6d1ddb:	48 8b 05 1e c2 7b 01 	mov    rax,QWORD PTR [rip+0x17bc21e]        # 1e8e000
  6d1de2:	48 89 c7             	mov    rdi,rax
  6d1de5:	e8 86 39 fc ff       	call   695770
  6d1dea:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  6d1def:	0f 95 c0             	setne  al
  6d1df2:	84 c0                	test   al,al
  6d1df4:	75 c4                	jne    6d1dba
  6d1df6:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  6d1dfd:	eb 1d                	jmp    6d1e1c
  6d1dff:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d1e03:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6d1e06:	ba 01 00 00 00       	mov    edx,0x1
  6d1e0b:	89 c6                	mov    esi,eax
  6d1e0d:	48 8b 05 0c a5 7b 01 	mov    rax,QWORD PTR [rip+0x17ba50c]        # 1e8c320
  6d1e14:	48 89 c7             	mov    rdi,rax
  6d1e17:	e8 04 17 0e 00       	call   7b3520
  6d1e1c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d1e20:	48 83 c0 68          	add    rax,0x68
  6d1e24:	48 89 c7             	mov    rdi,rax
  6d1e27:	e8 7c 05 e2 ff       	call   4f23a8
  6d1e2c:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6d1e30:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  6d1e35:	0f 95 c0             	setne  al
  6d1e38:	84 c0                	test   al,al
  6d1e3a:	75 c3                	jne    6d1dff
  6d1e3c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d1e40:	48 05 c8 00 00 00    	add    rax,0xc8
  6d1e46:	48 89 c7             	mov    rdi,rax
  6d1e49:	e8 5a 05 e2 ff       	call   4f23a8
  6d1e4e:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6d1e52:	eb 30                	jmp    6d1e84
  6d1e54:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d1e58:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  6d1e5c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d1e60:	48 89 c7             	mov    rdi,rax
  6d1e63:	e8 a4 04 e2 ff       	call   4f230c
  6d1e68:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6d1e6c:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6d1e70:	48 89 c7             	mov    rdi,rax
  6d1e73:	e8 cc 04 e2 ff       	call   4f2344
  6d1e78:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6d1e7c:	48 89 c7             	mov    rdi,rax
  6d1e7f:	e8 28 67 00 00       	call   6d85ac
  6d1e84:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  6d1e89:	0f 95 c0             	setne  al
  6d1e8c:	84 c0                	test   al,al
  6d1e8e:	75 c4                	jne    6d1e54
  6d1e90:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d1e94:	48 05 f8 00 00 00    	add    rax,0xf8
  6d1e9a:	48 89 c7             	mov    rdi,rax
  6d1e9d:	e8 06 05 e2 ff       	call   4f23a8
  6d1ea2:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6d1ea6:	eb 30                	jmp    6d1ed8
  6d1ea8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d1eac:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  6d1eb0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d1eb4:	48 89 c7             	mov    rdi,rax
  6d1eb7:	e8 50 04 e2 ff       	call   4f230c
  6d1ebc:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6d1ec0:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6d1ec4:	48 89 c7             	mov    rdi,rax
  6d1ec7:	e8 78 04 e2 ff       	call   4f2344
  6d1ecc:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6d1ed0:	48 89 c7             	mov    rdi,rax
  6d1ed3:	e8 d4 66 00 00       	call   6d85ac
  6d1ed8:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  6d1edd:	0f 95 c0             	setne  al
  6d1ee0:	84 c0                	test   al,al
  6d1ee2:	75 c4                	jne    6d1ea8
  6d1ee4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d1ee8:	c7 40 04 ff ff ff ff 	mov    DWORD PTR [rax+0x4],0xffffffff
  6d1eef:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d1ef3:	c7 00 ff ff ff ff    	mov    DWORD PTR [rax],0xffffffff
  6d1ef9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d1efd:	c7 80 80 1f 00 00 00 	mov    DWORD PTR [rax+0x1f80],0x0
  6d1f04:	00 00 00
  6d1f07:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d1f0b:	48 05 28 01 00 00    	add    rax,0x128
  6d1f11:	ba 20 00 00 00       	mov    edx,0x20
  6d1f16:	be ff ff ff ff       	mov    esi,0xffffffff
  6d1f1b:	48 89 c7             	mov    rdi,rax
  6d1f1e:	e8 45 93 d7 ff       	call   44b268
  6d1f23:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d1f27:	48 05 48 01 00 00    	add    rax,0x148
  6d1f2d:	ba 20 00 00 00       	mov    edx,0x20
  6d1f32:	be ff ff ff ff       	mov    esi,0xffffffff
  6d1f37:	48 89 c7             	mov    rdi,rax
  6d1f3a:	e8 29 93 d7 ff       	call   44b268
  6d1f3f:	c9                   	leave
  6d1f40:	c3                   	ret
