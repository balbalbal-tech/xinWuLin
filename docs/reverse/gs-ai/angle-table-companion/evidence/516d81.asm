
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000516d81:
  516d81:	55                   	push   rbp
  516d82:	48 89 e5             	mov    rbp,rsp
  516d85:	53                   	push   rbx
  516d86:	48 83 ec 38          	sub    rsp,0x38
  516d8a:	89 7d cc             	mov    DWORD PTR [rbp-0x34],edi
  516d8d:	89 75 c8             	mov    DWORD PTR [rbp-0x38],esi
  516d90:	89 55 c4             	mov    DWORD PTR [rbp-0x3c],edx
  516d93:	89 4d c0             	mov    DWORD PTR [rbp-0x40],ecx
  516d96:	c7 45 d4 ff ff ff ff 	mov    DWORD PTR [rbp-0x2c],0xffffffff
  516d9d:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  516da0:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  516da3:	75 12                	jne    516db7
  516da5:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  516da8:	3b 45 c0             	cmp    eax,DWORD PTR [rbp-0x40]
  516dab:	75 0a                	jne    516db7
  516dad:	b8 ff ff ff ff       	mov    eax,0xffffffff
  516db2:	e9 1d 01 00 00       	jmp    516ed4
  516db7:	8b 4d c0             	mov    ecx,DWORD PTR [rbp-0x40]
  516dba:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  516dbd:	8b 5d c8             	mov    ebx,DWORD PTR [rbp-0x38]
  516dc0:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  516dc3:	89 de                	mov    esi,ebx
  516dc5:	89 c7                	mov    edi,eax
  516dc7:	e8 4c f3 fe ff       	call   506118
  516dcc:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  516dcf:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  516dd3:	75 0a                	jne    516ddf
  516dd5:	b8 ff ff ff ff       	mov    eax,0xffffffff
  516dda:	e9 f5 00 00 00       	jmp    516ed4
  516ddf:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  516de2:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  516de5:	89 d1                	mov    ecx,edx
  516de7:	29 c1                	sub    ecx,eax
  516de9:	89 c8                	mov    eax,ecx
  516deb:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  516dee:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  516df1:	c1 e0 0a             	shl    eax,0xa
  516df4:	89 c2                	mov    edx,eax
  516df6:	c1 fa 1f             	sar    edx,0x1f
  516df9:	f7 7d d8             	idiv   DWORD PTR [rbp-0x28]
  516dfc:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  516dff:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  516e06:	eb 28                	jmp    516e30
  516e08:	48 8b 05 a1 3a 97 01 	mov    rax,QWORD PTR [rip+0x1973aa1]        # 1e8a8b0
  516e0f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  516e12:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  516e15:	48 63 d2             	movsxd rdx,edx
  516e18:	48 c1 e2 02          	shl    rdx,0x2
  516e1c:	48 01 d0             	add    rax,rdx
  516e1f:	8b 00                	mov    eax,DWORD PTR [rax]
  516e21:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  516e24:	7c 17                	jl     516e3d
  516e26:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  516e29:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  516e2c:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  516e30:	83 7d ec 1f          	cmp    DWORD PTR [rbp-0x14],0x1f
  516e34:	0f 9e c0             	setle  al
  516e37:	84 c0                	test   al,al
  516e39:	75 cd                	jne    516e08
  516e3b:	eb 01                	jmp    516e3e
  516e3d:	90                   	nop
  516e3e:	48 8b 05 6b 3a 97 01 	mov    rax,QWORD PTR [rip+0x1973a6b]        # 1e8a8b0
  516e45:	48 8b 00             	mov    rax,QWORD PTR [rax]
  516e48:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  516e4b:	48 63 d2             	movsxd rdx,edx
  516e4e:	48 c1 e2 02          	shl    rdx,0x2
  516e52:	48 01 d0             	add    rax,rdx
  516e55:	8b 00                	mov    eax,DWORD PTR [rax]
  516e57:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  516e5a:	74 54                	je     516eb0
  516e5c:	48 8b 05 4d 3a 97 01 	mov    rax,QWORD PTR [rip+0x1973a4d]        # 1e8a8b0
  516e63:	48 8b 00             	mov    rax,QWORD PTR [rax]
  516e66:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  516e69:	48 63 d2             	movsxd rdx,edx
  516e6c:	48 c1 e2 02          	shl    rdx,0x2
  516e70:	48 01 d0             	add    rax,rdx
  516e73:	8b 00                	mov    eax,DWORD PTR [rax]
  516e75:	2b 45 e0             	sub    eax,DWORD PTR [rbp-0x20]
  516e78:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  516e7b:	48 8b 05 2e 3a 97 01 	mov    rax,QWORD PTR [rip+0x1973a2e]        # 1e8a8b0
  516e82:	48 8b 00             	mov    rax,QWORD PTR [rax]
  516e85:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  516e88:	48 63 d2             	movsxd rdx,edx
  516e8b:	48 83 c2 01          	add    rdx,0x1
  516e8f:	48 c1 e2 02          	shl    rdx,0x2
  516e93:	48 01 d0             	add    rax,rdx
  516e96:	8b 00                	mov    eax,DWORD PTR [rax]
  516e98:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  516e9b:	89 d1                	mov    ecx,edx
  516e9d:	29 c1                	sub    ecx,eax
  516e9f:	89 c8                	mov    eax,ecx
  516ea1:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  516ea4:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  516ea7:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  516eaa:	7e 04                	jle    516eb0
  516eac:	83 45 d4 01          	add    DWORD PTR [rbp-0x2c],0x1
  516eb0:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  516eb3:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  516eb6:	89 d1                	mov    ecx,edx
  516eb8:	29 c1                	sub    ecx,eax
  516eba:	89 c8                	mov    eax,ecx
  516ebc:	85 c0                	test   eax,eax
  516ebe:	78 11                	js     516ed1
  516ec0:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  516ec4:	74 0b                	je     516ed1
  516ec6:	b8 40 00 00 00       	mov    eax,0x40
  516ecb:	2b 45 d4             	sub    eax,DWORD PTR [rbp-0x2c]
  516ece:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  516ed1:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  516ed4:	48 83 c4 38          	add    rsp,0x38
  516ed8:	5b                   	pop    rbx
  516ed9:	c9                   	leave
  516eda:	c3                   	ret
