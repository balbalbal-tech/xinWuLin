
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000566c42:
  566c42:	55                   	push   rbp
  566c43:	48 89 e5             	mov    rbp,rsp
  566c46:	53                   	push   rbx
  566c47:	48 83 ec 68          	sub    rsp,0x68
  566c4b:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  566c4f:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  566c53:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  566c57:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  566c5e:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  566c62:	48 05 f8 0e 00 00    	add    rax,0xef8
  566c68:	48 89 c7             	mov    rdi,rax
  566c6b:	e8 9e 51 02 00       	call   58be0e
  566c70:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  566c74:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  566c79:	75 0a                	jne    566c85
  566c7b:	b8 00 00 00 00       	mov    eax,0x0
  566c80:	e9 7a 01 00 00       	jmp    566dff
  566c85:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  566c89:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  566c8c:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  566c8f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  566c93:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  566c96:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  566c99:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  566c9d:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  566ca1:	48 8d 4d d8          	lea    rcx,[rbp-0x28]
  566ca5:	48 89 ce             	mov    rsi,rcx
  566ca8:	48 89 c7             	mov    rdi,rax
  566cab:	e8 da 8f 09 00       	call   5ffc8a
  566cb0:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  566cb3:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  566cb6:	29 c2                	sub    edx,eax
  566cb8:	89 d0                	mov    eax,edx
  566cba:	c1 f8 1f             	sar    eax,0x1f
  566cbd:	31 c2                	xor    edx,eax
  566cbf:	29 c2                	sub    edx,eax
  566cc1:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  566cc4:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  566cc7:	89 cb                	mov    ebx,ecx
  566cc9:	29 c3                	sub    ebx,eax
  566ccb:	89 d8                	mov    eax,ebx
  566ccd:	89 c1                	mov    ecx,eax
  566ccf:	c1 f9 1f             	sar    ecx,0x1f
  566cd2:	31 c8                	xor    eax,ecx
  566cd4:	29 c8                	sub    eax,ecx
  566cd6:	8d 04 02             	lea    eax,[rdx+rax*1]
  566cd9:	83 f8 60             	cmp    eax,0x60
  566cdc:	0f 8f b0 00 00 00    	jg     566d92
  566ce2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  566ce6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  566ce9:	48 83 c0 20          	add    rax,0x20
  566ced:	48 8b 00             	mov    rax,QWORD PTR [rax]
  566cf0:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  566cf4:	be 00 00 00 00       	mov    esi,0x0
  566cf9:	48 89 d7             	mov    rdi,rdx
  566cfc:	ff d0                	call   rax
  566cfe:	83 f8 13             	cmp    eax,0x13
  566d01:	0f 94 c0             	sete   al
  566d04:	84 c0                	test   al,al
  566d06:	74 3d                	je     566d45
  566d08:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  566d0c:	8b 78 10             	mov    edi,DWORD PTR [rax+0x10]
  566d0f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  566d13:	8b 70 0c             	mov    esi,DWORD PTR [rax+0xc]
  566d16:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  566d1a:	8b 48 08             	mov    ecx,DWORD PTR [rax+0x8]
  566d1d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  566d21:	8b 50 04             	mov    edx,DWORD PTR [rax+0x4]
  566d24:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  566d28:	8b 00                	mov    eax,DWORD PTR [rax]
  566d2a:	48 8b 5d c0          	mov    rbx,QWORD PTR [rbp-0x40]
  566d2e:	48 81 c3 f8 0e 00 00 	add    rbx,0xef8
  566d35:	41 89 f9             	mov    r9d,edi
  566d38:	41 89 f0             	mov    r8d,esi
  566d3b:	89 c6                	mov    esi,eax
  566d3d:	48 89 df             	mov    rdi,rbx
  566d40:	e8 31 50 02 00       	call   58bd76
  566d45:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  566d49:	48 05 f8 0e 00 00    	add    rax,0xef8
  566d4f:	48 89 c7             	mov    rdi,rax
  566d52:	e8 97 50 02 00       	call   58bdee
  566d57:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  566d5b:	48 05 f8 0e 00 00    	add    rax,0xef8
  566d61:	48 89 c7             	mov    rdi,rax
  566d64:	e8 a5 50 02 00       	call   58be0e
  566d69:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  566d6d:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  566d72:	75 0a                	jne    566d7e
  566d74:	b8 00 00 00 00       	mov    eax,0x0
  566d79:	e9 81 00 00 00       	jmp    566dff
  566d7e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  566d82:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  566d85:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  566d88:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  566d8c:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  566d8f:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  566d92:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  566d95:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  566d98:	48 8d 5d dc          	lea    rbx,[rbp-0x24]
  566d9c:	48 8d 4d e0          	lea    rcx,[rbp-0x20]
  566da0:	41 b9 60 00 00 00    	mov    r9d,0x60
  566da6:	49 89 d8             	mov    r8,rbx
  566da9:	89 c6                	mov    esi,eax
  566dab:	48 8b 05 36 5c 92 01 	mov    rax,QWORD PTR [rip+0x1925c36]        # 1e8c9e8
  566db2:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  566db9:	e8 f6 a4 0d 00       	call   6412b4
  566dbe:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  566dc2:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  566dc5:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  566dc8:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  566dcb:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  566dcf:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  566dd6:	00 
  566dd7:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  566dde:	00 
  566ddf:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  566de6:	41 b9 00 00 00 00    	mov    r9d,0x0
  566dec:	41 89 d8             	mov    r8d,ebx
  566def:	be 02 00 00 00       	mov    esi,0x2
  566df4:	48 89 c7             	mov    rdi,rax
  566df7:	e8 56 5c 04 00       	call   5aca52
  566dfc:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  566dff:	48 83 c4 68          	add    rsp,0x68
  566e03:	5b                   	pop    rbx
  566e04:	c9                   	leave
  566e05:	c3                   	ret
