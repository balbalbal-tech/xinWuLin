
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000007e6da4 <_ZN17KPlayerTaskConfigD1Ev@@Base+0xa>:
  7e6da4:	55                   	push   rbp
  7e6da5:	48 89 e5             	mov    rbp,rsp
  7e6da8:	41 54                	push   r12
  7e6daa:	53                   	push   rbx
  7e6dab:	48 83 ec 70          	sub    rsp,0x70
  7e6daf:	48 89 7d 88          	mov    QWORD PTR [rbp-0x78],rdi
  7e6db3:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  7e6db7:	48 89 c7             	mov    rdi,rax
  7e6dba:	e8 f5 02 00 00       	call   7e70b4 <_ZN17KPlayerTaskConfigD1Ev@@Base+0x31a>
  7e6dbf:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  7e6dc3:	48 89 c7             	mov    rdi,rax
  7e6dc6:	e8 33 3d cd ff       	call   4baafe <Decrypt@@Base+0xd32f>
  7e6dcb:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  7e6dd2:	ba 00 00 00 00       	mov    edx,0x0
  7e6dd7:	be 00 00 00 00       	mov    esi,0x0
  7e6ddc:	48 8d 3d 35 b0 c1 00 	lea    rdi,[rip+0xc1b035]        # 1401e18 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x16998>
  7e6de3:	e8 ec 32 77 00       	call   f5a0d4 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x120>
  7e6de8:	48 89 c2             	mov    rdx,rax
  7e6deb:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  7e6def:	48 89 d6             	mov    rsi,rdx
  7e6df2:	48 89 c7             	mov    rdi,rax
  7e6df5:	e8 d4 3c cd ff       	call   4baace <Decrypt@@Base+0xd2ff>
  7e6dfa:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  7e6dfe:	48 89 c7             	mov    rdi,rax
  7e6e01:	e8 28 3d cd ff       	call   4bab2e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x1a>
  7e6e06:	84 c0                	test   al,al
  7e6e08:	0f 84 f5 01 00 00    	je     7e7003 <_ZN17KPlayerTaskConfigD1Ev@@Base+0x269>
  7e6e0e:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  7e6e12:	48 89 c7             	mov    rdi,rax
  7e6e15:	e8 2c 3d cd ff       	call   4bab46 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x32>
  7e6e1a:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  7e6e1d:	48 83 c2 28          	add    rdx,0x28
  7e6e21:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  7e6e24:	48 89 c7             	mov    rdi,rax
  7e6e27:	ff d2                	call   rdx
  7e6e29:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  7e6e2c:	c7 45 e4 03 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x3
  7e6e33:	e9 ba 01 00 00       	jmp    7e6ff2 <_ZN17KPlayerTaskConfigD1Ev@@Base+0x258>
  7e6e38:	c7 45 bc 00 00 00 00 	mov    DWORD PTR [rbp-0x44],0x0
  7e6e3f:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  7e6e43:	48 89 c7             	mov    rdi,rax
  7e6e46:	e8 fb 3c cd ff       	call   4bab46 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x32>
  7e6e4b:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  7e6e4e:	48 83 c2 48          	add    rdx,0x48
  7e6e52:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  7e6e55:	48 8d 55 bc          	lea    rdx,[rbp-0x44]
  7e6e59:	8b 75 e4             	mov    esi,DWORD PTR [rbp-0x1c]
  7e6e5c:	41 b9 01 00 00 00    	mov    r9d,0x1
  7e6e62:	49 89 d0             	mov    r8,rdx
  7e6e65:	b9 00 00 00 00       	mov    ecx,0x0
  7e6e6a:	48 8d 15 ca af c1 00 	lea    rdx,[rip+0xc1afca]        # 1401e3b <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x169bb>
  7e6e71:	48 89 c7             	mov    rdi,rax
  7e6e74:	ff d3                	call   rbx
  7e6e76:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  7e6e79:	85 c0                	test   eax,eax
  7e6e7b:	0f 88 6d 01 00 00    	js     7e6fee <_ZN17KPlayerTaskConfigD1Ev@@Base+0x254>
  7e6e81:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  7e6e84:	3d ff ff 00 00       	cmp    eax,0xffff
  7e6e89:	0f 87 5f 01 00 00    	ja     7e6fee <_ZN17KPlayerTaskConfigD1Ev@@Base+0x254>
  7e6e8f:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  7e6e92:	48 98                	cdqe
  7e6e94:	48 c1 e0 03          	shl    rax,0x3
  7e6e98:	48 03 45 88          	add    rax,QWORD PTR [rbp-0x78]
  7e6e9c:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  7e6ea0:	c7 45 b8 00 00 00 00 	mov    DWORD PTR [rbp-0x48],0x0
  7e6ea7:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  7e6eab:	48 89 c7             	mov    rdi,rax
  7e6eae:	e8 93 3c cd ff       	call   4bab46 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x32>
  7e6eb3:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  7e6eb6:	48 83 c2 48          	add    rdx,0x48
  7e6eba:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  7e6ebd:	48 8d 55 b8          	lea    rdx,[rbp-0x48]
  7e6ec1:	8b 75 e4             	mov    esi,DWORD PTR [rbp-0x1c]
  7e6ec4:	41 b9 01 00 00 00    	mov    r9d,0x1
  7e6eca:	49 89 d0             	mov    r8,rdx
  7e6ecd:	b9 00 00 00 00       	mov    ecx,0x0
  7e6ed2:	48 8d 15 69 af c1 00 	lea    rdx,[rip+0xc1af69]        # 1401e42 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x169c2>
  7e6ed9:	48 89 c7             	mov    rdi,rax
  7e6edc:	ff d3                	call   rbx
  7e6ede:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  7e6ee1:	c1 e0 05             	shl    eax,0x5
  7e6ee4:	c1 f8 05             	sar    eax,0x5
  7e6ee7:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  7e6eeb:	89 c1                	mov    ecx,eax
  7e6eed:	81 e1 ff ff ff 07    	and    ecx,0x7ffffff
  7e6ef3:	8b 42 04             	mov    eax,DWORD PTR [rdx+0x4]
  7e6ef6:	25 00 00 00 f8       	and    eax,0xf8000000
  7e6efb:	09 c8                	or     eax,ecx
  7e6efd:	89 42 04             	mov    DWORD PTR [rdx+0x4],eax
  7e6f00:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  7e6f04:	48 89 c7             	mov    rdi,rax
  7e6f07:	e8 3a 3c cd ff       	call   4bab46 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x32>
  7e6f0c:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  7e6f0f:	48 83 c2 48          	add    rdx,0x48
  7e6f13:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  7e6f16:	48 8d 55 b8          	lea    rdx,[rbp-0x48]
  7e6f1a:	8b 75 e4             	mov    esi,DWORD PTR [rbp-0x1c]
  7e6f1d:	41 b9 01 00 00 00    	mov    r9d,0x1
  7e6f23:	49 89 d0             	mov    r8,rdx
  7e6f26:	b9 00 00 00 00       	mov    ecx,0x0
  7e6f2b:	48 8d 15 1f af c1 00 	lea    rdx,[rip+0xc1af1f]        # 1401e51 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x169d1>
  7e6f32:	48 89 c7             	mov    rdi,rax
  7e6f35:	ff d3                	call   rbx
  7e6f37:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  7e6f3a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  7e6f3e:	89 10                	mov    DWORD PTR [rax],edx
  7e6f40:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  7e6f44:	48 89 c7             	mov    rdi,rax
  7e6f47:	e8 fa 3b cd ff       	call   4bab46 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x32>
  7e6f4c:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  7e6f4f:	48 83 c2 48          	add    rdx,0x48
  7e6f53:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  7e6f56:	48 8d 55 b8          	lea    rdx,[rbp-0x48]
  7e6f5a:	8b 75 e4             	mov    esi,DWORD PTR [rbp-0x1c]
  7e6f5d:	41 b9 01 00 00 00    	mov    r9d,0x1
  7e6f63:	49 89 d0             	mov    r8,rdx
  7e6f66:	b9 00 00 00 00       	mov    ecx,0x0
  7e6f6b:	48 8d 15 ea ae c1 00 	lea    rdx,[rip+0xc1aeea]        # 1401e5c <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x169dc>
  7e6f72:	48 89 c7             	mov    rdi,rax
  7e6f75:	ff d3                	call   rbx
  7e6f77:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  7e6f7b:	48 89 c7             	mov    rdi,rax
  7e6f7e:	e8 c3 3b cd ff       	call   4bab46 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x32>
  7e6f83:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  7e6f86:	48 83 c2 48          	add    rdx,0x48
  7e6f8a:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  7e6f8d:	48 8d 55 b8          	lea    rdx,[rbp-0x48]
  7e6f91:	8b 75 e4             	mov    esi,DWORD PTR [rbp-0x1c]
  7e6f94:	41 b9 01 00 00 00    	mov    r9d,0x1
  7e6f9a:	49 89 d0             	mov    r8,rdx
  7e6f9d:	b9 00 00 00 00       	mov    ecx,0x0
  7e6fa2:	48 8d 15 c0 ae c1 00 	lea    rdx,[rip+0xc1aec0]        # 1401e69 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x169e9>
  7e6fa9:	48 89 c7             	mov    rdi,rax
  7e6fac:	ff d3                	call   rbx
  7e6fae:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  7e6fb1:	c1 e0 04             	shl    eax,0x4
  7e6fb4:	c0 f8 04             	sar    al,0x4
  7e6fb7:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  7e6fbb:	83 e0 0f             	and    eax,0xf
  7e6fbe:	8d 0c c5 00 00 00 00 	lea    ecx,[rax*8+0x0]
  7e6fc5:	0f b6 42 07          	movzx  eax,BYTE PTR [rdx+0x7]
  7e6fc9:	83 e0 87             	and    eax,0xffffff87
  7e6fcc:	09 c8                	or     eax,ecx
  7e6fce:	88 42 07             	mov    BYTE PTR [rdx+0x7],al
  7e6fd1:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  7e6fd4:	85 c0                	test   eax,eax
  7e6fd6:	0f 95 c2             	setne  dl
  7e6fd9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  7e6fdd:	89 d1                	mov    ecx,edx
  7e6fdf:	c1 e1 07             	shl    ecx,0x7
  7e6fe2:	0f b6 50 07          	movzx  edx,BYTE PTR [rax+0x7]
  7e6fe6:	83 e2 7f             	and    edx,0x7f
  7e6fe9:	09 ca                	or     edx,ecx
  7e6feb:	88 50 07             	mov    BYTE PTR [rax+0x7],dl
  7e6fee:	83 45 e4 01          	add    DWORD PTR [rbp-0x1c],0x1
  7e6ff2:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  7e6ff5:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  7e6ff8:	0f 9e c0             	setle  al
  7e6ffb:	84 c0                	test   al,al
  7e6ffd:	0f 85 35 fe ff ff    	jne    7e6e38 <_ZN17KPlayerTaskConfigD1Ev@@Base+0x9e>
  7e7003:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  7e7007:	0f 95 c0             	setne  al
  7e700a:	0f b6 d8             	movzx  ebx,al
  7e700d:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  7e7011:	48 89 c7             	mov    rdi,rax
  7e7014:	e8 fb 3a cd ff       	call   4bab14 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base>
  7e7019:	89 d8                	mov    eax,ebx
  7e701b:	48 83 c4 70          	add    rsp,0x70
  7e701f:	5b                   	pop    rbx
  7e7020:	41 5c                	pop    r12
  7e7022:	c9                   	leave
  7e7023:	c3                   	ret
  7e7024:	89 d3                	mov    ebx,edx
  7e7026:	49 89 c4             	mov    r12,rax
  7e7029:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  7e702d:	48 89 c7             	mov    rdi,rax
  7e7030:	e8 df 3a cd ff       	call   4bab14 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base>
  7e7035:	4c 89 e0             	mov    rax,r12
  7e7038:	48 63 d3             	movsxd rdx,ebx
  7e703b:	48 89 c7             	mov    rdi,rax
  7e703e:	e8 e5 47 c6 ff       	call   44b828 <_Unwind_Resume@plt>
  7e7043:	90                   	nop
