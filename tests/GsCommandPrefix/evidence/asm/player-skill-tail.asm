
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006b4afe:
  6b4afe:	55                   	push   rbp
  6b4aff:	48 89 e5             	mov    rbp,rsp
  6b4b02:	53                   	push   rbx
  6b4b03:	48 83 ec 38          	sub    rsp,0x38
  6b4b07:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  6b4b0b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6b4b0f:	8b 10                	mov    edx,DWORD PTR [rax]
  6b4b11:	48 8b 05 b0 99 7d 01 	mov    rax,QWORD PTR [rip+0x17d99b0]        # 1e8e4c8
  6b4b18:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6b4b1f:	89 d6                	mov    esi,edx
  6b4b21:	48 89 c7             	mov    rdi,rax
  6b4b24:	e8 05 69 e0 ff       	call   4bb42e
  6b4b29:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  6b4b2d:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  6b4b32:	0f 84 71 01 00 00    	je     6b4ca9
  6b4b38:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6b4b3c:	48 89 c7             	mov    rdi,rax
  6b4b3f:	e8 aa 53 e0 ff       	call   4b9eee
  6b4b44:	85 c0                	test   eax,eax
  6b4b46:	0f 95 c0             	setne  al
  6b4b49:	84 c0                	test   al,al
  6b4b4b:	74 3b                	je     6b4b88
  6b4b4d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6b4b51:	48 89 c7             	mov    rdi,rax
  6b4b54:	e8 3b b0 f4 ff       	call   5ffb94
  6b4b59:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  6b4b5d:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  6b4b62:	74 10                	je     6b4b74
  6b4b64:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6b4b68:	48 89 c7             	mov    rdi,rax
  6b4b6b:	e8 84 83 e2 ff       	call   4dcef4
  6b4b70:	85 c0                	test   eax,eax
  6b4b72:	75 07                	jne    6b4b7b
  6b4b74:	b8 01 00 00 00       	mov    eax,0x1
  6b4b79:	eb 05                	jmp    6b4b80
  6b4b7b:	b8 00 00 00 00       	mov    eax,0x0
  6b4b80:	84 c0                	test   al,al
  6b4b82:	0f 85 24 01 00 00    	jne    6b4cac
  6b4b88:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6b4b8c:	8b 80 d8 02 00 00    	mov    eax,DWORD PTR [rax+0x2d8]
  6b4b92:	85 c0                	test   eax,eax
  6b4b94:	0f 84 15 01 00 00    	je     6b4caf
  6b4b9a:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  6b4ba1:	e9 e4 00 00 00       	jmp    6b4c8a
  6b4ba6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6b4baa:	48 8d 90 38 02 00 00 	lea    rdx,[rax+0x238]
  6b4bb1:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6b4bb4:	89 c6                	mov    esi,eax
  6b4bb6:	48 89 d7             	mov    rdi,rdx
  6b4bb9:	e8 70 c7 8a 00       	call   f6132e
  6b4bbe:	85 c0                	test   eax,eax
  6b4bc0:	74 2f                	je     6b4bf1
  6b4bc2:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  6b4bc5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6b4bc9:	48 63 d2             	movsxd rdx,edx
  6b4bcc:	48 83 c2 06          	add    rdx,0x6
  6b4bd0:	8b 44 d0 04          	mov    eax,DWORD PTR [rax+rdx*8+0x4]
  6b4bd4:	89 c6                	mov    esi,eax
  6b4bd6:	48 8b 05 43 8d 7d 01 	mov    rax,QWORD PTR [rip+0x17d8d43]        # 1e8d920
  6b4bdd:	48 89 c7             	mov    rdi,rax
  6b4be0:	e8 6b 26 f2 ff       	call   5d7250
  6b4be5:	83 f8 03             	cmp    eax,0x3
  6b4be8:	75 07                	jne    6b4bf1
  6b4bea:	b8 01 00 00 00       	mov    eax,0x1
  6b4bef:	eb 05                	jmp    6b4bf6
  6b4bf1:	b8 00 00 00 00       	mov    eax,0x0
  6b4bf6:	84 c0                	test   al,al
  6b4bf8:	0f 84 88 00 00 00    	je     6b4c86
  6b4bfe:	8b 4d e0             	mov    ecx,DWORD PTR [rbp-0x20]
  6b4c01:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6b4c05:	ba 01 00 00 00       	mov    edx,0x1
  6b4c0a:	89 ce                	mov    esi,ecx
  6b4c0c:	48 89 c7             	mov    rdi,rax
  6b4c0f:	e8 0a 7a e7 ff       	call   52c61e
  6b4c14:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  6b4c17:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  6b4c1a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6b4c1e:	48 63 d2             	movsxd rdx,edx
  6b4c21:	48 83 c2 06          	add    rdx,0x6
  6b4c25:	8b 44 d0 04          	mov    eax,DWORD PTR [rax+rdx*8+0x4]
  6b4c29:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  6b4c2c:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  6b4c32:	b9 00 00 00 00       	mov    ecx,0x0
  6b4c37:	89 c6                	mov    esi,eax
  6b4c39:	48 8b 05 e0 8c 7d 01 	mov    rax,QWORD PTR [rip+0x17d8ce0]        # 1e8d920
  6b4c40:	48 89 c7             	mov    rdi,rax
  6b4c43:	e8 f8 b4 00 00       	call   6c0140
  6b4c48:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6b4c4c:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  6b4c51:	74 33                	je     6b4c86
  6b4c53:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6b4c57:	48 89 c7             	mov    rdi,rax
  6b4c5a:	e8 6b 52 e0 ff       	call   4b9eca
  6b4c5f:	89 c1                	mov    ecx,eax
  6b4c61:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6b4c65:	8b 18                	mov    ebx,DWORD PTR [rax]
  6b4c67:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  6b4c6a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6b4c6e:	41 b9 00 00 00 00    	mov    r9d,0x0
  6b4c74:	41 89 c8             	mov    r8d,ecx
  6b4c77:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  6b4c7c:	89 de                	mov    esi,ebx
  6b4c7e:	48 89 c7             	mov    rdi,rax
  6b4c81:	e8 7e db fe ff       	call   6a2804
  6b4c86:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  6b4c8a:	83 7d e0 3f          	cmp    DWORD PTR [rbp-0x20],0x3f
  6b4c8e:	0f 9e c0             	setle  al
  6b4c91:	84 c0                	test   al,al
  6b4c93:	0f 85 0d ff ff ff    	jne    6b4ba6
  6b4c99:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6b4c9d:	c7 80 d8 02 00 00 00 	mov    DWORD PTR [rax+0x2d8],0x0
  6b4ca4:	00 00 00 
  6b4ca7:	eb 07                	jmp    6b4cb0
  6b4ca9:	90                   	nop
  6b4caa:	eb 04                	jmp    6b4cb0
  6b4cac:	90                   	nop
  6b4cad:	eb 01                	jmp    6b4cb0
  6b4caf:	90                   	nop
  6b4cb0:	48 83 c4 38          	add    rsp,0x38
  6b4cb4:	5b                   	pop    rbx
  6b4cb5:	c9                   	leave
  6b4cb6:	c3                   	ret
  6b4cb7:	90                   	nop
