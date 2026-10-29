
recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005e1db8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb04ea>:
  5e1db8:	55                   	push   rbp
  5e1db9:	48 89 e5             	mov    rbp,rsp
  5e1dbc:	48 83 ec 30          	sub    rsp,0x30
  5e1dc0:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5e1dc4:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  5e1dcb:	e9 7b 01 00 00       	jmp    5e1f4b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb067d>
  5e1dd0:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  5e1dd7:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  5e1dda:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5e1dde:	48 63 d2             	movsxd rdx,edx
  5e1de1:	48 83 c2 1c          	add    rdx,0x1c
  5e1de5:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  5e1de9:	85 c0                	test   eax,eax
  5e1deb:	0f 8e 24 01 00 00    	jle    5e1f15 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb0647>
  5e1df1:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  5e1df4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5e1df8:	48 63 d2             	movsxd rdx,edx
  5e1dfb:	48 83 c2 1c          	add    rdx,0x1c
  5e1dff:	8b 54 90 08          	mov    edx,DWORD PTR [rax+rdx*4+0x8]
  5e1e03:	48 8b 05 be c6 8a 01 	mov    rax,QWORD PTR [rip+0x18ac6be]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5e1e0a:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5e1e11:	89 d6                	mov    esi,edx
  5e1e13:	48 89 c7             	mov    rdi,rax
  5e1e16:	e8 13 96 ed ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5e1e1b:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  5e1e1f:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  5e1e24:	0f 84 e4 00 00 00    	je     5e1f0e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb0640>
  5e1e2a:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5e1e2e:	8b 50 74             	mov    edx,DWORD PTR [rax+0x74]
  5e1e31:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5e1e35:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  5e1e3c:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5e1e3f:	39 c2                	cmp    edx,eax
  5e1e41:	75 2a                	jne    5e1e6d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb059f>
  5e1e43:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5e1e47:	be 05 00 00 00       	mov    esi,0x5
  5e1e4c:	48 89 c7             	mov    rdi,rax
  5e1e4f:	e8 b2 2a ef ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  5e1e54:	85 c0                	test   eax,eax
  5e1e56:	75 15                	jne    5e1e6d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb059f>
  5e1e58:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5e1e5c:	be 06 00 00 00       	mov    esi,0x6
  5e1e61:	48 89 c7             	mov    rdi,rax
  5e1e64:	e8 9d 2a ef ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  5e1e69:	85 c0                	test   eax,eax
  5e1e6b:	74 07                	je     5e1e74 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb05a6>
  5e1e6d:	b8 01 00 00 00       	mov    eax,0x1
  5e1e72:	eb 05                	jmp    5e1e79 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb05ab>
  5e1e74:	b8 00 00 00 00       	mov    eax,0x0
  5e1e79:	84 c0                	test   al,al
  5e1e7b:	74 0c                	je     5e1e89 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb05bb>
  5e1e7d:	c7 45 ec 01 00 00 00 	mov    DWORD PTR [rbp-0x14],0x1
  5e1e84:	e9 8c 00 00 00       	jmp    5e1f15 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb0647>
  5e1e89:	48 8b 05 38 c6 8a 01 	mov    rax,QWORD PTR [rip+0x18ac638]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5e1e90:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5e1e93:	8b 4d fc             	mov    ecx,DWORD PTR [rbp-0x4]
  5e1e96:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5e1e9a:	48 63 c9             	movsxd rcx,ecx
  5e1e9d:	48 83 c1 24          	add    rcx,0x24
  5e1ea1:	8b 04 88             	mov    eax,DWORD PTR [rax+rcx*4]
  5e1ea4:	89 d1                	mov    ecx,edx
  5e1ea6:	29 c1                	sub    ecx,eax
  5e1ea8:	89 c8                	mov    eax,ecx
  5e1eaa:	3d 0e 01 00 00       	cmp    eax,0x10e
  5e1eaf:	7e 09                	jle    5e1eba <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb05ec>
  5e1eb1:	c7 45 ec 01 00 00 00 	mov    DWORD PTR [rbp-0x14],0x1
  5e1eb8:	eb 5b                	jmp    5e1f15 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb0647>
  5e1eba:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5e1ebe:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  5e1ec5:	48 89 c7             	mov    rdi,rax
  5e1ec8:	e8 ef 29 ef ff       	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  5e1ecd:	89 c2                	mov    edx,eax
  5e1ecf:	8b 4d fc             	mov    ecx,DWORD PTR [rbp-0x4]
  5e1ed2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5e1ed6:	48 63 c9             	movsxd rcx,ecx
  5e1ed9:	48 83 c1 1c          	add    rcx,0x1c
  5e1edd:	8b 44 88 08          	mov    eax,DWORD PTR [rax+rcx*4+0x8]
  5e1ee1:	89 c6                	mov    esi,eax
  5e1ee3:	48 8b 05 de c5 8a 01 	mov    rax,QWORD PTR [rip+0x18ac5de]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5e1eea:	48 8d 78 28          	lea    rdi,[rax+0x28]
  5e1eee:	e8 b1 81 ee ff       	call   4ca0a4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb02a>
  5e1ef3:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5e1ef6:	81 7d f8 20 03 00 00 	cmp    DWORD PTR [rbp-0x8],0x320
  5e1efd:	7f 06                	jg     5e1f05 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb0637>
  5e1eff:	83 7d f8 00          	cmp    DWORD PTR [rbp-0x8],0x0
  5e1f03:	79 10                	jns    5e1f15 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb0647>
  5e1f05:	c7 45 ec 01 00 00 00 	mov    DWORD PTR [rbp-0x14],0x1
  5e1f0c:	eb 07                	jmp    5e1f15 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb0647>
  5e1f0e:	c7 45 ec 01 00 00 00 	mov    DWORD PTR [rbp-0x14],0x1
  5e1f15:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  5e1f19:	74 2c                	je     5e1f47 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb0679>
  5e1f1b:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  5e1f1e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5e1f22:	48 63 d2             	movsxd rdx,edx
  5e1f25:	48 83 c2 1c          	add    rdx,0x1c
  5e1f29:	c7 44 90 08 00 00 00 	mov    DWORD PTR [rax+rdx*4+0x8],0x0
  5e1f30:	00 
  5e1f31:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  5e1f34:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5e1f38:	48 63 d2             	movsxd rdx,edx
  5e1f3b:	48 83 c2 20          	add    rdx,0x20
  5e1f3f:	c7 44 90 04 00 00 00 	mov    DWORD PTR [rax+rdx*4+0x4],0x0
  5e1f46:	00 
  5e1f47:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  5e1f4b:	83 7d fc 02          	cmp    DWORD PTR [rbp-0x4],0x2
  5e1f4f:	0f 9e c0             	setle  al
  5e1f52:	84 c0                	test   al,al
  5e1f54:	0f 85 76 fe ff ff    	jne    5e1dd0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb0502>
  5e1f5a:	c9                   	leave
  5e1f5b:	c3                   	ret
