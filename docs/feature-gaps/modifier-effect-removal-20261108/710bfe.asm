  710bfe:	55                   	push   rbp
  710bff:	48 89 e5             	mov    rbp,rsp
  710c02:	53                   	push   rbx
  710c03:	48 83 ec 58          	sub    rsp,0x58
  710c07:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  710c0b:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  710c0f:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  710c13:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  710c16:	44 89 45 c0          	mov    DWORD PTR [rbp-0x40],r8d
  710c1a:	44 89 4d bc          	mov    DWORD PTR [rbp-0x44],r9d
  710c1e:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  710c23:	0f 84 f0 02 00 00    	je     710f19
  710c29:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  710c2d:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  710c34:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  710c37:	b9 00 00 00 00       	mov    ecx,0x0
  710c3c:	89 c2                	mov    edx,eax
  710c3e:	be 27 01 00 00       	mov    esi,0x127
  710c43:	48 89 df             	mov    rdi,rbx
  710c46:	e8 95 9f ef ff       	call   60abe0
  710c4b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  710c4f:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  710c56:	8b 45 20             	mov    eax,DWORD PTR [rbp+0x20]
  710c59:	b9 00 00 00 00       	mov    ecx,0x0
  710c5e:	89 c2                	mov    edx,eax
  710c60:	be 28 01 00 00       	mov    esi,0x128
  710c65:	48 89 df             	mov    rdi,rbx
  710c68:	e8 73 9f ef ff       	call   60abe0
  710c6d:	48 83 7d 18 00       	cmp    QWORD PTR [rbp+0x18],0x0
  710c72:	74 0e                	je     710c82
  710c74:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  710c78:	48 89 c7             	mov    rdi,rax
  710c7b:	e8 3c 3c dc ff       	call   4d48bc
  710c80:	eb 05                	jmp    710c87
  710c82:	b8 00 00 00 00       	mov    eax,0x0
  710c87:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  710c8b:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  710c92:	b9 00 00 00 00       	mov    ecx,0x0
  710c97:	89 c2                	mov    edx,eax
  710c99:	be 2a 01 00 00       	mov    esi,0x12a
  710c9e:	48 89 df             	mov    rdi,rbx
  710ca1:	e8 3a 9f ef ff       	call   60abe0
  710ca6:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  710cad:	e9 b1 01 00 00       	jmp    710e63
  710cb2:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  710cb5:	48 98                	cdqe
  710cb7:	48 c1 e0 03          	shl    rax,0x3
  710cbb:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  710cbf:	0f b7 00             	movzx  eax,WORD PTR [rax]
  710cc2:	66 85 c0             	test   ax,ax
  710cc5:	0f 8e 94 01 00 00    	jle    710e5f
  710ccb:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  710cce:	48 98                	cdqe
  710cd0:	48 c1 e0 03          	shl    rax,0x3
  710cd4:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  710cd8:	0f b7 00             	movzx  eax,WORD PTR [rax]
  710cdb:	66 3d 81 02          	cmp    ax,0x281
  710cdf:	0f 8f 7a 01 00 00    	jg     710e5f
  710ce5:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  710ce8:	48 98                	cdqe
  710cea:	48 c1 e0 03          	shl    rax,0x3
  710cee:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  710cf2:	0f b7 00             	movzx  eax,WORD PTR [rax]
  710cf5:	0f bf d0             	movsx  edx,ax
  710cf8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  710cfc:	48 63 d2             	movsxd rdx,edx
  710cff:	48 83 c2 01          	add    rdx,0x1
  710d03:	48 c1 e2 04          	shl    rdx,0x4
  710d07:	48 01 d0             	add    rax,rdx
  710d0a:	48 83 c0 08          	add    rax,0x8
  710d0e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  710d11:	48 85 c0             	test   rax,rax
  710d14:	0f 84 45 01 00 00    	je     710e5f
  710d1a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  710d1e:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  710d25:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  710d28:	b9 00 00 00 00       	mov    ecx,0x0
  710d2d:	89 c2                	mov    edx,eax
  710d2f:	be 2b 01 00 00       	mov    esi,0x12b
  710d34:	48 89 df             	mov    rdi,rbx
  710d37:	e8 a4 9e ef ff       	call   60abe0
  710d3c:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  710d3f:	48 98                	cdqe
  710d41:	48 c1 e0 03          	shl    rax,0x3
  710d45:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  710d49:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  710d4c:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  710d4f:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  710d52:	48 98                	cdqe
  710d54:	48 c1 e0 03          	shl    rax,0x3
  710d58:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  710d5c:	0f b7 00             	movzx  eax,WORD PTR [rax]
  710d5f:	0f bf d0             	movsx  edx,ax
  710d62:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  710d66:	48 63 d2             	movsxd rdx,edx
  710d69:	48 83 c2 01          	add    rdx,0x1
  710d6d:	48 c1 e2 04          	shl    rdx,0x4
  710d71:	48 01 d0             	add    rax,rdx
  710d74:	48 83 c0 08          	add    rax,0x8
  710d78:	48 8b 00             	mov    rax,QWORD PTR [rax]
  710d7b:	83 e0 01             	and    eax,0x1
  710d7e:	84 c0                	test   al,al
  710d80:	74 6c                	je     710dee
  710d82:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  710d85:	48 98                	cdqe
  710d87:	48 c1 e0 03          	shl    rax,0x3
  710d8b:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  710d8f:	0f b7 00             	movzx  eax,WORD PTR [rax]
  710d92:	0f bf d0             	movsx  edx,ax
  710d95:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  710d99:	48 63 d2             	movsxd rdx,edx
  710d9c:	48 83 c2 01          	add    rdx,0x1
  710da0:	48 c1 e2 04          	shl    rdx,0x4
  710da4:	48 01 d0             	add    rax,rdx
  710da7:	48 83 c0 10          	add    rax,0x10
  710dab:	48 8b 00             	mov    rax,QWORD PTR [rax]
  710dae:	48 03 45 d8          	add    rax,QWORD PTR [rbp-0x28]
  710db2:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  710db5:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  710db8:	48 98                	cdqe
  710dba:	48 c1 e0 03          	shl    rax,0x3
  710dbe:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  710dc2:	0f b7 00             	movzx  eax,WORD PTR [rax]
  710dc5:	0f bf c8             	movsx  ecx,ax
  710dc8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  710dcc:	48 63 c9             	movsxd rcx,ecx
  710dcf:	48 83 c1 01          	add    rcx,0x1
  710dd3:	48 c1 e1 04          	shl    rcx,0x4
  710dd7:	48 01 c8             	add    rax,rcx
  710dda:	48 83 c0 08          	add    rax,0x8
  710dde:	48 8b 00             	mov    rax,QWORD PTR [rax]
  710de1:	48 83 e8 01          	sub    rax,0x1
  710de5:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  710de9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  710dec:	eb 2c                	jmp    710e1a
  710dee:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  710df1:	48 98                	cdqe
  710df3:	48 c1 e0 03          	shl    rax,0x3
  710df7:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  710dfb:	0f b7 00             	movzx  eax,WORD PTR [rax]
  710dfe:	0f bf d0             	movsx  edx,ax
  710e01:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  710e05:	48 63 d2             	movsxd rdx,edx
  710e08:	48 83 c2 01          	add    rdx,0x1
  710e0c:	48 c1 e2 04          	shl    rdx,0x4
  710e10:	48 01 d0             	add    rax,rdx
  710e13:	48 83 c0 08          	add    rax,0x8
  710e17:	48 8b 00             	mov    rax,QWORD PTR [rax]
  710e1a:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  710e1d:	48 63 d2             	movsxd rdx,edx
  710e20:	48 c1 e2 03          	shl    rdx,0x3
  710e24:	48 03 55 c8          	add    rdx,QWORD PTR [rbp-0x38]
  710e28:	0f b7 12             	movzx  edx,WORD PTR [rdx]
  710e2b:	0f bf ca             	movsx  ecx,dx
  710e2e:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  710e32:	48 63 c9             	movsxd rcx,ecx
  710e35:	48 83 c1 01          	add    rcx,0x1
  710e39:	48 c1 e1 04          	shl    rcx,0x4
  710e3d:	48 01 ca             	add    rdx,rcx
  710e40:	48 83 c2 10          	add    rdx,0x10
  710e44:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  710e47:	48 89 d3             	mov    rbx,rdx
  710e4a:	48 03 5d d8          	add    rbx,QWORD PTR [rbp-0x28]
  710e4e:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  710e52:	8b 75 e4             	mov    esi,DWORD PTR [rbp-0x1c]
  710e55:	b9 01 00 00 00       	mov    ecx,0x1
  710e5a:	48 89 df             	mov    rdi,rbx
  710e5d:	ff d0                	call   rax
  710e5f:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  710e63:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  710e66:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  710e69:	0f 9c c0             	setl   al
  710e6c:	84 c0                	test   al,al
  710e6e:	0f 85 3e fe ff ff    	jne    710cb2
  710e74:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  710e77:	89 c6                	mov    esi,eax
  710e79:	48 8b 05 a0 ca 77 01 	mov    rax,QWORD PTR [rip+0x177caa0]        # 1e8d920
  710e80:	48 89 c7             	mov    rdi,rax
  710e83:	e8 86 65 ec ff       	call   5d740e
  710e88:	85 c0                	test   eax,eax
  710e8a:	0f 95 c0             	setne  al
  710e8d:	84 c0                	test   al,al
  710e8f:	74 6e                	je     710eff
  710e91:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  710e95:	48 89 c7             	mov    rdi,rax
  710e98:	e8 f7 ec ee ff       	call   5ffb94
  710e9d:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  710ea1:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  710ea6:	74 20                	je     710ec8
  710ea8:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  710eac:	8b 5d c0             	mov    ebx,DWORD PTR [rbp-0x40]
  710eaf:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  710eb3:	41 b8 00 00 00 00    	mov    r8d,0x0
  710eb9:	b9 00 00 00 00       	mov    ecx,0x0
  710ebe:	89 de                	mov    esi,ebx
  710ec0:	48 89 c7             	mov    rdi,rax
  710ec3:	e8 d8 e8 ff ff       	call   70f7a0
  710ec8:	83 7d 10 00          	cmp    DWORD PTR [rbp+0x10],0x0
  710ecc:	74 31                	je     710eff
  710ece:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  710ed1:	48 98                	cdqe
  710ed3:	48 89 c2             	mov    rdx,rax
  710ed6:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  710eda:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  710ee1:	41 b9 01 00 00 00    	mov    r9d,0x1
  710ee7:	41 b8 00 00 00 00    	mov    r8d,0x0
  710eed:	b9 00 00 00 00       	mov    ecx,0x0
  710ef2:	be 0b 00 00 00       	mov    esi,0xb
  710ef7:	48 89 c7             	mov    rdi,rax
  710efa:	e8 b1 a2 e9 ff       	call   5ab1b0
  710eff:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  710f03:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  710f06:	89 c6                	mov    esi,eax
  710f08:	48 8b 05 11 ca 77 01 	mov    rax,QWORD PTR [rip+0x177ca11]        # 1e8d920
  710f0f:	48 89 c7             	mov    rdi,rax
  710f12:	e8 4b 1b fb ff       	call   6c2a62
  710f17:	eb 01                	jmp    710f1a
  710f19:	90                   	nop
  710f1a:	48 83 c4 58          	add    rsp,0x58
  710f1e:	5b                   	pop    rbx
  710f1f:	c9                   	leave
  710f20:	c3                   	ret
