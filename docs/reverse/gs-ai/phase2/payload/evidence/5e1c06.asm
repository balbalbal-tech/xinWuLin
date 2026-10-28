
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005e1c06:
  5e1c06:	55                   	push   rbp
  5e1c07:	48 89 e5             	mov    rbp,rsp
  5e1c0a:	53                   	push   rbx
  5e1c0b:	48 83 ec 38          	sub    rsp,0x38
  5e1c0f:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5e1c13:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  5e1c17:	89 55 cc             	mov    DWORD PTR [rbp-0x34],edx
  5e1c1a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5e1c1e:	48 89 c7             	mov    rdi,rax
  5e1c21:	e8 c8 82 ed ff       	call   4b9eee
  5e1c26:	85 c0                	test   eax,eax
  5e1c28:	0f 95 c0             	setne  al
  5e1c2b:	84 c0                	test   al,al
  5e1c2d:	0f 84 7d 01 00 00    	je     5e1db0
  5e1c33:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5e1c37:	48 89 c7             	mov    rdi,rax
  5e1c3a:	e8 55 df 01 00       	call   5ffb94
  5e1c3f:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5e1c43:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  5e1c48:	0f 84 62 01 00 00    	je     5e1db0
  5e1c4e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5e1c52:	48 05 28 5f 00 00    	add    rax,0x5f28
  5e1c58:	48 89 c7             	mov    rdi,rax
  5e1c5b:	e8 02 86 f5 ff       	call   53a262
  5e1c60:	83 f8 01             	cmp    eax,0x1
  5e1c63:	0f 94 c0             	sete   al
  5e1c66:	84 c0                	test   al,al
  5e1c68:	74 34                	je     5e1c9e
  5e1c6a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5e1c6e:	48 8b 98 a8 00 00 00 	mov    rbx,QWORD PTR [rax+0xa8]
  5e1c75:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5e1c79:	48 89 c7             	mov    rdi,rax
  5e1c7c:	e8 73 b2 ef ff       	call   4dcef4
  5e1c81:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  5e1c85:	48 8d ba 28 5f 00 00 	lea    rdi,[rdx+0x5f28]
  5e1c8c:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  5e1c8f:	48 89 d9             	mov    rcx,rbx
  5e1c92:	89 c6                	mov    esi,eax
  5e1c94:	e8 1f 93 f5 ff       	call   53afb8
  5e1c99:	e9 12 01 00 00       	jmp    5e1db0
  5e1c9e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5e1ca2:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  5e1ca9:	be 00 40 00 00       	mov    esi,0x4000
  5e1cae:	48 89 c7             	mov    rdi,rax
  5e1cb1:	e8 2c 2c ef ff       	call   4d48e2
  5e1cb6:	85 c0                	test   eax,eax
  5e1cb8:	0f 95 c0             	setne  al
  5e1cbb:	84 c0                	test   al,al
  5e1cbd:	74 08                	je     5e1cc7
  5e1cbf:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  5e1cc2:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5e1cc5:	eb 5d                	jmp    5e1d24
  5e1cc7:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5e1ccb:	8b 88 74 68 00 00    	mov    ecx,DWORD PTR [rax+0x6874]
  5e1cd1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5e1cd5:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  5e1cdc:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5e1ce3:	0f bf d0             	movsx  edx,ax
  5e1ce6:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5e1cea:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5e1cf1:	98                   	cwde
  5e1cf2:	89 c6                	mov    esi,eax
  5e1cf4:	48 8b 05 cd c7 8a 01 	mov    rax,QWORD PTR [rip+0x18ac7cd]        # 1e8e4c8
  5e1cfb:	48 8d 78 28          	lea    rdi,[rax+0x28]
  5e1cff:	e8 e4 bf ee ff       	call   4cdce8
  5e1d04:	89 c1                	mov    ecx,eax
  5e1d06:	0f af 4d cc          	imul   ecx,DWORD PTR [rbp-0x34]
  5e1d0a:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5e1d0f:	89 c8                	mov    eax,ecx
  5e1d11:	f7 ea                	imul   edx
  5e1d13:	c1 fa 05             	sar    edx,0x5
  5e1d16:	89 c8                	mov    eax,ecx
  5e1d18:	c1 f8 1f             	sar    eax,0x1f
  5e1d1b:	89 d1                	mov    ecx,edx
  5e1d1d:	29 c1                	sub    ecx,eax
  5e1d1f:	89 c8                	mov    eax,ecx
  5e1d21:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5e1d24:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5e1d28:	48 05 38 68 00 00    	add    rax,0x6838
  5e1d2e:	48 89 c7             	mov    rdi,rax
  5e1d31:	e8 e6 83 4c 00       	call   aaa11c
  5e1d36:	85 c0                	test   eax,eax
  5e1d38:	0f 95 c0             	setne  al
  5e1d3b:	84 c0                	test   al,al
  5e1d3d:	75 71                	jne    5e1db0
  5e1d3f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5e1d43:	48 05 38 68 00 00    	add    rax,0x6838
  5e1d49:	48 89 c7             	mov    rdi,rax
  5e1d4c:	e8 97 83 4c 00       	call   aaa0e8
  5e1d51:	85 c0                	test   eax,eax
  5e1d53:	0f 95 c0             	setne  al
  5e1d56:	84 c0                	test   al,al
  5e1d58:	74 34                	je     5e1d8e
  5e1d5a:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5e1d5d:	89 c2                	mov    edx,eax
  5e1d5f:	c1 ea 1f             	shr    edx,0x1f
  5e1d62:	8d 04 02             	lea    eax,[rdx+rax*1]
  5e1d65:	d1 f8                	sar    eax,1
  5e1d67:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5e1d6a:	b8 01 00 00 00       	mov    eax,0x1
  5e1d6f:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  5e1d73:	89 c1                	mov    ecx,eax
  5e1d75:	0f 4f 4d ec          	cmovg  ecx,DWORD PTR [rbp-0x14]
  5e1d79:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5e1d7d:	ba 01 00 00 00       	mov    edx,0x1
  5e1d82:	89 ce                	mov    esi,ecx
  5e1d84:	48 89 c7             	mov    rdi,rax
  5e1d87:	e8 ba 15 fe ff       	call   5c3346
  5e1d8c:	eb 22                	jmp    5e1db0
  5e1d8e:	b8 01 00 00 00       	mov    eax,0x1
  5e1d93:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  5e1d97:	89 c1                	mov    ecx,eax
  5e1d99:	0f 4f 4d ec          	cmovg  ecx,DWORD PTR [rbp-0x14]
  5e1d9d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5e1da1:	ba 01 00 00 00       	mov    edx,0x1
  5e1da6:	89 ce                	mov    esi,ecx
  5e1da8:	48 89 c7             	mov    rdi,rax
  5e1dab:	e8 96 15 fe ff       	call   5c3346
  5e1db0:	48 83 c4 38          	add    rsp,0x38
  5e1db4:	5b                   	pop    rbx
  5e1db5:	c9                   	leave
  5e1db6:	c3                   	ret
