
../missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

000000000060dbae <.data+0x20dbae>:
  60dbae:	55                   	push   rbp
  60dbaf:	48 89 e5             	mov    rbp,rsp
  60dbb2:	53                   	push   rbx
  60dbb3:	48 83 ec 58          	sub    rsp,0x58
  60dbb7:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  60dbbb:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60dbbf:	c6 80 d4 0c 00 00 01 	mov    BYTE PTR [rax+0xcd4],0x1
  60dbc6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60dbca:	48 05 98 0a 00 00    	add    rax,0xa98
  60dbd0:	48 89 c7             	mov    rdi,rax
  60dbd3:	e8 d0 47 ee ff       	call   0x4f23a8
  60dbd8:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  60dbdc:	e9 03 01 00 00       	jmp    0x60dce4
  60dbe1:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  60dbe8:	00
  60dbe9:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60dbed:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  60dbf0:	85 c0                	test   eax,eax
  60dbf2:	7e 59                	jle    0x60dc4d
  60dbf4:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60dbf8:	8b 50 28             	mov    edx,DWORD PTR [rax+0x28]
  60dbfb:	48 8b 05 c6 08 88 01 	mov    rax,QWORD PTR [rip+0x18808c6]        # 0x1e8e4c8
  60dc02:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  60dc09:	89 d6                	mov    esi,edx
  60dc0b:	48 89 c7             	mov    rdi,rax
  60dc0e:	e8 1b d8 ea ff       	call   0x4bb42e
  60dc13:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  60dc17:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  60dc1c:	74 1e                	je     0x60dc3c
  60dc1e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60dc22:	48 89 c7             	mov    rdi,rax
  60dc25:	e8 a0 c2 ea ff       	call   0x4b9eca
  60dc2a:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  60dc2e:	8b 52 24             	mov    edx,DWORD PTR [rdx+0x24]
  60dc31:	39 d0                	cmp    eax,edx
  60dc33:	74 07                	je     0x60dc3c
  60dc35:	b8 01 00 00 00       	mov    eax,0x1
  60dc3a:	eb 05                	jmp    0x60dc41
  60dc3c:	b8 00 00 00 00       	mov    eax,0x0
  60dc41:	84 c0                	test   al,al
  60dc43:	74 08                	je     0x60dc4d
  60dc45:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  60dc4c:	00
  60dc4d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60dc51:	0f b6 40 36          	movzx  eax,BYTE PTR [rax+0x36]
  60dc55:	84 c0                	test   al,al
  60dc57:	75 7b                	jne    0x60dcd4
  60dc59:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60dc5d:	c6 40 36 01          	mov    BYTE PTR [rax+0x36],0x1
  60dc61:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60dc65:	8b 58 38             	mov    ebx,DWORD PTR [rax+0x38]
  60dc68:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60dc6c:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  60dc6f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60dc73:	44 8b 40 2c          	mov    r8d,DWORD PTR [rax+0x2c]
  60dc77:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60dc7b:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60dc7e:	89 c7                	mov    edi,eax
  60dc80:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60dc84:	0f b6 40 34          	movzx  eax,BYTE PTR [rax+0x34]
  60dc88:	0f be d0             	movsx  edx,al
  60dc8b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60dc8f:	48 8d 70 3c          	lea    rsi,[rax+0x3c]
  60dc93:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60dc97:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60dc9e:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  60dca5:	00
  60dca6:	89 5c 24 10          	mov    DWORD PTR [rsp+0x10],ebx
  60dcaa:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  60dcae:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  60dcb3:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  60dcb6:	45 89 c1             	mov    r9d,r8d
  60dcb9:	41 89 f8             	mov    r8d,edi
  60dcbc:	89 d1                	mov    ecx,edx
  60dcbe:	48 89 f2             	mov    rdx,rsi
  60dcc1:	48 89 c6             	mov    rsi,rax
  60dcc4:	48 8b 05 1d ed 87 01 	mov    rax,QWORD PTR [rip+0x187ed1d]        # 0x1e8c9e8
  60dccb:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60dccf:	e8 da 1b 10 00       	call   0x70f8ae
  60dcd4:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60dcd8:	48 89 c7             	mov    rdi,rax
  60dcdb:	e8 2c 46 ee ff       	call   0x4f230c
  60dce0:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  60dce4:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  60dce9:	0f 95 c0             	setne  al
  60dcec:	84 c0                	test   al,al
  60dcee:	0f 85 ed fe ff ff    	jne    0x60dbe1
  60dcf4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60dcf8:	48 05 c8 0a 00 00    	add    rax,0xac8
  60dcfe:	48 89 c7             	mov    rdi,rax
  60dd01:	e8 a2 46 ee ff       	call   0x4f23a8
  60dd06:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  60dd0a:	e9 03 01 00 00       	jmp    0x60de12
  60dd0f:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  60dd16:	00
  60dd17:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60dd1b:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  60dd1e:	85 c0                	test   eax,eax
  60dd20:	7e 59                	jle    0x60dd7b
  60dd22:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60dd26:	8b 50 28             	mov    edx,DWORD PTR [rax+0x28]
  60dd29:	48 8b 05 98 07 88 01 	mov    rax,QWORD PTR [rip+0x1880798]        # 0x1e8e4c8
  60dd30:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  60dd37:	89 d6                	mov    esi,edx
  60dd39:	48 89 c7             	mov    rdi,rax
  60dd3c:	e8 ed d6 ea ff       	call   0x4bb42e
  60dd41:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  60dd45:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  60dd4a:	74 1e                	je     0x60dd6a
  60dd4c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  60dd50:	48 89 c7             	mov    rdi,rax
  60dd53:	e8 72 c1 ea ff       	call   0x4b9eca
  60dd58:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  60dd5c:	8b 52 24             	mov    edx,DWORD PTR [rdx+0x24]
  60dd5f:	39 d0                	cmp    eax,edx
  60dd61:	74 07                	je     0x60dd6a
  60dd63:	b8 01 00 00 00       	mov    eax,0x1
  60dd68:	eb 05                	jmp    0x60dd6f
  60dd6a:	b8 00 00 00 00       	mov    eax,0x0
  60dd6f:	84 c0                	test   al,al
  60dd71:	74 08                	je     0x60dd7b
  60dd73:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  60dd7a:	00
  60dd7b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60dd7f:	0f b6 40 36          	movzx  eax,BYTE PTR [rax+0x36]
  60dd83:	84 c0                	test   al,al
  60dd85:	75 7b                	jne    0x60de02
  60dd87:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60dd8b:	c6 40 36 01          	mov    BYTE PTR [rax+0x36],0x1
  60dd8f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60dd93:	8b 58 38             	mov    ebx,DWORD PTR [rax+0x38]
  60dd96:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60dd9a:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  60dd9d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60dda1:	44 8b 40 2c          	mov    r8d,DWORD PTR [rax+0x2c]
  60dda5:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60dda9:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60ddac:	89 c7                	mov    edi,eax
  60ddae:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60ddb2:	0f b6 40 34          	movzx  eax,BYTE PTR [rax+0x34]
  60ddb6:	0f be d0             	movsx  edx,al
  60ddb9:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60ddbd:	48 8d 70 3c          	lea    rsi,[rax+0x3c]
  60ddc1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60ddc5:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60ddcc:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  60ddd3:	00
  60ddd4:	89 5c 24 10          	mov    DWORD PTR [rsp+0x10],ebx
  60ddd8:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  60dddc:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  60dde1:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  60dde4:	45 89 c1             	mov    r9d,r8d
  60dde7:	41 89 f8             	mov    r8d,edi
  60ddea:	89 d1                	mov    ecx,edx
  60ddec:	48 89 f2             	mov    rdx,rsi
  60ddef:	48 89 c6             	mov    rsi,rax
  60ddf2:	48 8b 05 ef eb 87 01 	mov    rax,QWORD PTR [rip+0x187ebef]        # 0x1e8c9e8
  60ddf9:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60ddfd:	e8 ac 1a 10 00       	call   0x70f8ae
  60de02:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60de06:	48 89 c7             	mov    rdi,rax
  60de09:	e8 fe 44 ee ff       	call   0x4f230c
  60de0e:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  60de12:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  60de17:	0f 95 c0             	setne  al
  60de1a:	84 c0                	test   al,al
  60de1c:	0f 85 ed fe ff ff    	jne    0x60dd0f
  60de22:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60de26:	48 05 58 0b 00 00    	add    rax,0xb58
  60de2c:	48 89 c7             	mov    rdi,rax
  60de2f:	e8 74 45 ee ff       	call   0x4f23a8
  60de34:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  60de38:	e9 03 01 00 00       	jmp    0x60df40
  60de3d:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  60de44:	00
  60de45:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60de49:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  60de4c:	85 c0                	test   eax,eax
  60de4e:	7e 59                	jle    0x60dea9
  60de50:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60de54:	8b 50 28             	mov    edx,DWORD PTR [rax+0x28]
  60de57:	48 8b 05 6a 06 88 01 	mov    rax,QWORD PTR [rip+0x188066a]        # 0x1e8e4c8
  60de5e:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  60de65:	89 d6                	mov    esi,edx
  60de67:	48 89 c7             	mov    rdi,rax
  60de6a:	e8 bf d5 ea ff       	call   0x4bb42e
  60de6f:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  60de73:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  60de78:	74 1e                	je     0x60de98
  60de7a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60de7e:	48 89 c7             	mov    rdi,rax
  60de81:	e8 44 c0 ea ff       	call   0x4b9eca
  60de86:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  60de8a:	8b 52 24             	mov    edx,DWORD PTR [rdx+0x24]
  60de8d:	39 d0                	cmp    eax,edx
  60de8f:	74 07                	je     0x60de98
  60de91:	b8 01 00 00 00       	mov    eax,0x1
  60de96:	eb 05                	jmp    0x60de9d
  60de98:	b8 00 00 00 00       	mov    eax,0x0
  60de9d:	84 c0                	test   al,al
  60de9f:	74 08                	je     0x60dea9
  60dea1:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  60dea8:	00
  60dea9:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60dead:	0f b6 40 36          	movzx  eax,BYTE PTR [rax+0x36]
  60deb1:	84 c0                	test   al,al
  60deb3:	75 7b                	jne    0x60df30
  60deb5:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60deb9:	c6 40 36 01          	mov    BYTE PTR [rax+0x36],0x1
  60debd:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60dec1:	8b 58 38             	mov    ebx,DWORD PTR [rax+0x38]
  60dec4:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60dec8:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  60decb:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60decf:	44 8b 40 2c          	mov    r8d,DWORD PTR [rax+0x2c]
  60ded3:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60ded7:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60deda:	89 c7                	mov    edi,eax
  60dedc:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60dee0:	0f b6 40 34          	movzx  eax,BYTE PTR [rax+0x34]
  60dee4:	0f be d0             	movsx  edx,al
  60dee7:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60deeb:	48 8d 70 3c          	lea    rsi,[rax+0x3c]
  60deef:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60def3:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60defa:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  60df01:	00
  60df02:	89 5c 24 10          	mov    DWORD PTR [rsp+0x10],ebx
  60df06:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  60df0a:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  60df0f:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  60df12:	45 89 c1             	mov    r9d,r8d
  60df15:	41 89 f8             	mov    r8d,edi
  60df18:	89 d1                	mov    ecx,edx
  60df1a:	48 89 f2             	mov    rdx,rsi
  60df1d:	48 89 c6             	mov    rsi,rax
  60df20:	48 8b 05 c1 ea 87 01 	mov    rax,QWORD PTR [rip+0x187eac1]        # 0x1e8c9e8
  60df27:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60df2b:	e8 7e 19 10 00       	call   0x70f8ae
  60df30:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60df34:	48 89 c7             	mov    rdi,rax
  60df37:	e8 d0 43 ee ff       	call   0x4f230c
  60df3c:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  60df40:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  60df45:	0f 95 c0             	setne  al
  60df48:	84 c0                	test   al,al
  60df4a:	0f 85 ed fe ff ff    	jne    0x60de3d
  60df50:	48 83 c4 58          	add    rsp,0x58
  60df54:	5b                   	pop    rbx
  60df55:	c9                   	leave
  60df56:	c3                   	ret
