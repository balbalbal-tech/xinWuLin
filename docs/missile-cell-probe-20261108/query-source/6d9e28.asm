Static verified ELF disassembly; nearest-symbol annotations removed.

  6d9e28:	55                   	push   rbp
  6d9e29:	48 89 e5             	mov    rbp,rsp
  6d9e2c:	53                   	push   rbx
  6d9e2d:	48 83 ec 48          	sub    rsp,0x48
  6d9e31:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  6d9e35:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  6d9e38:	89 55 c0             	mov    DWORD PTR [rbp-0x40],edx
  6d9e3b:	89 4d bc             	mov    DWORD PTR [rbp-0x44],ecx
  6d9e3e:	44 89 45 b8          	mov    DWORD PTR [rbp-0x48],r8d
  6d9e42:	44 89 4d b4          	mov    DWORD PTR [rbp-0x4c],r9d
  6d9e46:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6d9e49:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  6d9e4c:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  6d9e4f:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  6d9e52:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6d9e55:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  6d9e58:	8b 45 10             	mov    eax,DWORD PTR [rbp+0x10]
  6d9e5b:	01 45 b8             	add    DWORD PTR [rbp-0x48],eax
  6d9e5e:	8b 45 18             	mov    eax,DWORD PTR [rbp+0x18]
  6d9e61:	01 45 b4             	add    DWORD PTR [rbp-0x4c],eax
  6d9e64:	83 7d b8 00          	cmp    DWORD PTR [rbp-0x48],0x0
  6d9e68:	79 0d                	jns    6d9e77
  6d9e6a:	81 45 b8 00 80 00 00 	add    DWORD PTR [rbp-0x48],0x8000
  6d9e71:	83 6d c0 01          	sub    DWORD PTR [rbp-0x40],0x1
  6d9e75:	eb 14                	jmp    6d9e8b
  6d9e77:	81 7d b8 ff 7f 00 00 	cmp    DWORD PTR [rbp-0x48],0x7fff
  6d9e7e:	7e 0b                	jle    6d9e8b
  6d9e80:	81 6d b8 00 80 00 00 	sub    DWORD PTR [rbp-0x48],0x8000
  6d9e87:	83 45 c0 01          	add    DWORD PTR [rbp-0x40],0x1
  6d9e8b:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  6d9e8f:	79 0d                	jns    6d9e9e
  6d9e91:	81 45 b4 00 80 00 00 	add    DWORD PTR [rbp-0x4c],0x8000
  6d9e98:	83 6d bc 01          	sub    DWORD PTR [rbp-0x44],0x1
  6d9e9c:	eb 14                	jmp    6d9eb2
  6d9e9e:	81 7d b4 ff 7f 00 00 	cmp    DWORD PTR [rbp-0x4c],0x7fff
  6d9ea5:	7e 0b                	jle    6d9eb2
  6d9ea7:	81 6d b4 00 80 00 00 	sub    DWORD PTR [rbp-0x4c],0x8000
  6d9eae:	83 45 bc 01          	add    DWORD PTR [rbp-0x44],0x1
  6d9eb2:	83 7d c0 00          	cmp    DWORD PTR [rbp-0x40],0x0
  6d9eb6:	79 54                	jns    6d9f0c
  6d9eb8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6d9ebc:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6d9ec0:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6d9ec3:	48 98                	cdqe
  6d9ec5:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6d9ecc:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d9ed0:	8b 80 30 01 00 00    	mov    eax,DWORD PTR [rax+0x130]
  6d9ed6:	83 f8 ff             	cmp    eax,0xffffffff
  6d9ed9:	75 0a                	jne    6d9ee5
  6d9edb:	b8 ff ff ff ff       	mov    eax,0xffffffff
  6d9ee0:	e9 71 01 00 00       	jmp    6da056
  6d9ee5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6d9ee9:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6d9eed:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6d9ef0:	48 98                	cdqe
  6d9ef2:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6d9ef9:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d9efd:	8b 80 30 01 00 00    	mov    eax,DWORD PTR [rax+0x130]
  6d9f03:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  6d9f06:	83 45 c0 10          	add    DWORD PTR [rbp-0x40],0x10
  6d9f0a:	eb 58                	jmp    6d9f64
  6d9f0c:	83 7d c0 0f          	cmp    DWORD PTR [rbp-0x40],0xf
  6d9f10:	7e 52                	jle    6d9f64
  6d9f12:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6d9f16:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6d9f1a:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6d9f1d:	48 98                	cdqe
  6d9f1f:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6d9f26:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d9f2a:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  6d9f30:	83 f8 ff             	cmp    eax,0xffffffff
  6d9f33:	75 0a                	jne    6d9f3f
  6d9f35:	b8 ff ff ff ff       	mov    eax,0xffffffff
  6d9f3a:	e9 17 01 00 00       	jmp    6da056
  6d9f3f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6d9f43:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6d9f47:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6d9f4a:	48 98                	cdqe
  6d9f4c:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6d9f53:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d9f57:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  6d9f5d:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  6d9f60:	83 6d c0 10          	sub    DWORD PTR [rbp-0x40],0x10
  6d9f64:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  6d9f68:	79 54                	jns    6d9fbe
  6d9f6a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6d9f6e:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6d9f72:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6d9f75:	48 98                	cdqe
  6d9f77:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6d9f7e:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d9f82:	8b 80 38 01 00 00    	mov    eax,DWORD PTR [rax+0x138]
  6d9f88:	83 f8 ff             	cmp    eax,0xffffffff
  6d9f8b:	75 0a                	jne    6d9f97
  6d9f8d:	b8 ff ff ff ff       	mov    eax,0xffffffff
  6d9f92:	e9 bf 00 00 00       	jmp    6da056
  6d9f97:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6d9f9b:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6d9f9f:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6d9fa2:	48 98                	cdqe
  6d9fa4:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6d9fab:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d9faf:	8b 80 38 01 00 00    	mov    eax,DWORD PTR [rax+0x138]
  6d9fb5:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  6d9fb8:	83 45 bc 20          	add    DWORD PTR [rbp-0x44],0x20
  6d9fbc:	eb 55                	jmp    6da013
  6d9fbe:	83 7d bc 1f          	cmp    DWORD PTR [rbp-0x44],0x1f
  6d9fc2:	7e 4f                	jle    6da013
  6d9fc4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6d9fc8:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6d9fcc:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6d9fcf:	48 98                	cdqe
  6d9fd1:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6d9fd8:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d9fdc:	8b 80 28 01 00 00    	mov    eax,DWORD PTR [rax+0x128]
  6d9fe2:	83 f8 ff             	cmp    eax,0xffffffff
  6d9fe5:	75 07                	jne    6d9fee
  6d9fe7:	b8 ff ff ff ff       	mov    eax,0xffffffff
  6d9fec:	eb 68                	jmp    6da056
  6d9fee:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6d9ff2:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6d9ff6:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6d9ff9:	48 98                	cdqe
  6d9ffb:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6da002:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6da006:	8b 80 28 01 00 00    	mov    eax,DWORD PTR [rax+0x128]
  6da00c:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  6da00f:	83 6d bc 20          	sub    DWORD PTR [rbp-0x44],0x20
  6da013:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  6da016:	c1 f8 0a             	sar    eax,0xa
  6da019:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  6da01c:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  6da01f:	c1 f8 0a             	sar    eax,0xa
  6da022:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  6da025:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6da029:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6da02d:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6da030:	48 98                	cdqe
  6da032:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6da039:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  6da03d:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  6da040:	8b 4d e8             	mov    ecx,DWORD PTR [rbp-0x18]
  6da043:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  6da046:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6da049:	41 89 f0             	mov    r8d,esi
  6da04c:	89 c6                	mov    esi,eax
  6da04e:	48 89 df             	mov    rdi,rbx
  6da051:	e8 c6 56 ff ff       	call   6cf71c
  6da056:	48 83 c4 48          	add    rsp,0x48
  6da05a:	5b                   	pop    rbx
  6da05b:	c9                   	leave
  6da05c:	c3                   	ret
