
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005b6bfe <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85330>:
  5b6bfe:	55                   	push   rbp
  5b6bff:	48 89 e5             	mov    rbp,rsp
  5b6c02:	41 56                	push   r14
  5b6c04:	41 55                	push   r13
  5b6c06:	41 54                	push   r12
  5b6c08:	53                   	push   rbx
  5b6c09:	48 81 ec 60 01 00 00 	sub    rsp,0x160
  5b6c10:	48 89 bd b8 fe ff ff 	mov    QWORD PTR [rbp-0x148],rdi
  5b6c17:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6c1e:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  5b6c21:	85 c0                	test   eax,eax
  5b6c23:	79 19                	jns    5b6c3e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85370>
  5b6c25:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6c2c:	48 89 c7             	mov    rdi,rax
  5b6c2f:	e8 42 f6 ff ff       	call   5b6276 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x849a8>
  5b6c34:	b8 00 00 00 00       	mov    eax,0x0
  5b6c39:	e9 be 1b 00 00       	jmp    5b87fc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86f2e>
  5b6c3e:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6c45:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5b6c4b:	89 85 0c ff ff ff    	mov    DWORD PTR [rbp-0xf4],eax
  5b6c51:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6c58:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b6c5e:	be 64 01 00 00       	mov    esi,0x164
  5b6c63:	48 89 c7             	mov    rdi,rax
  5b6c66:	e8 cf db f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b6c6b:	85 c0                	test   eax,eax
  5b6c6d:	0f 95 c0             	setne  al
  5b6c70:	84 c0                	test   al,al
  5b6c72:	0f 84 e2 01 00 00    	je     5b6e5a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8558c>
  5b6c78:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6c7f:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b6c85:	be 64 01 00 00       	mov    esi,0x164
  5b6c8a:	48 89 c7             	mov    rdi,rax
  5b6c8d:	e8 a8 db f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b6c92:	c1 e8 10             	shr    eax,0x10
  5b6c95:	89 85 20 ff ff ff    	mov    DWORD PTR [rbp-0xe0],eax
  5b6c9b:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6ca2:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b6ca8:	be 64 01 00 00       	mov    esi,0x164
  5b6cad:	48 89 c7             	mov    rdi,rax
  5b6cb0:	e8 85 db f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b6cb5:	25 ff ff 00 00       	and    eax,0xffff
  5b6cba:	89 85 24 ff ff ff    	mov    DWORD PTR [rbp-0xdc],eax
  5b6cc0:	8b 95 24 ff ff ff    	mov    edx,DWORD PTR [rbp-0xdc]
  5b6cc6:	8b 85 20 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe0]
  5b6ccc:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5b6cd2:	b9 00 00 00 00       	mov    ecx,0x0
  5b6cd7:	89 c6                	mov    esi,eax
  5b6cd9:	48 8b 05 40 6c 8d 01 	mov    rax,QWORD PTR [rip+0x18d6c40]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5b6ce0:	48 89 c7             	mov    rdi,rax
  5b6ce3:	e8 58 94 10 00       	call   6c0140 <_ZN13KSkillManagerD1Ev@@Base+0x1e44>
  5b6ce8:	48 89 85 28 ff ff ff 	mov    QWORD PTR [rbp-0xd8],rax
  5b6cef:	48 83 bd 28 ff ff ff 	cmp    QWORD PTR [rbp-0xd8],0x0
  5b6cf6:	00 
  5b6cf7:	74 2e                	je     5b6d27 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85459>
  5b6cf9:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5b6d00:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b6d03:	48 83 c0 10          	add    rax,0x10
  5b6d07:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b6d0a:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  5b6d11:	be 04 00 00 00       	mov    esi,0x4
  5b6d16:	48 89 d7             	mov    rdi,rdx
  5b6d19:	ff d0                	call   rax
  5b6d1b:	83 f8 01             	cmp    eax,0x1
  5b6d1e:	75 07                	jne    5b6d27 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85459>
  5b6d20:	b8 01 00 00 00       	mov    eax,0x1
  5b6d25:	eb 05                	jmp    5b6d2c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8545e>
  5b6d27:	b8 00 00 00 00       	mov    eax,0x0
  5b6d2c:	84 c0                	test   al,al
  5b6d2e:	0f 84 26 01 00 00    	je     5b6e5a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8558c>
  5b6d34:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6d3b:	48 8d 95 04 ff ff ff 	lea    rdx,[rbp-0xfc]
  5b6d42:	48 8d 8d 08 ff ff ff 	lea    rcx,[rbp-0xf8]
  5b6d49:	48 89 ce             	mov    rsi,rcx
  5b6d4c:	48 89 c7             	mov    rdi,rax
  5b6d4f:	e8 36 8f 04 00       	call   5ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>
  5b6d54:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6d5b:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b6d61:	83 f8 0d             	cmp    eax,0xd
  5b6d64:	0f 85 ae 00 00 00    	jne    5b6e18 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8554a>
  5b6d6a:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6d71:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  5b6d77:	48 8b 05 4a 77 8d 01 	mov    rax,QWORD PTR [rip+0x18d774a]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b6d7e:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b6d85:	89 d6                	mov    esi,edx
  5b6d87:	48 89 c7             	mov    rdi,rax
  5b6d8a:	e8 9f 46 f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b6d8f:	48 89 85 30 ff ff ff 	mov    QWORD PTR [rbp-0xd0],rax
  5b6d96:	48 83 bd 30 ff ff ff 	cmp    QWORD PTR [rbp-0xd0],0x0
  5b6d9d:	00 
  5b6d9e:	74 27                	je     5b6dc7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x854f9>
  5b6da0:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  5b6da7:	48 89 c7             	mov    rdi,rax
  5b6daa:	e8 1b 31 f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b6daf:	48 8b 95 b8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x148]
  5b6db6:	8b 92 ec 00 00 00    	mov    edx,DWORD PTR [rdx+0xec]
  5b6dbc:	39 d0                	cmp    eax,edx
  5b6dbe:	75 07                	jne    5b6dc7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x854f9>
  5b6dc0:	b8 01 00 00 00       	mov    eax,0x1
  5b6dc5:	eb 05                	jmp    5b6dcc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x854fe>
  5b6dc7:	b8 00 00 00 00       	mov    eax,0x0
  5b6dcc:	84 c0                	test   al,al
  5b6dce:	0f 84 86 00 00 00    	je     5b6e5a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8558c>
  5b6dd4:	44 8b ad 04 ff ff ff 	mov    r13d,DWORD PTR [rbp-0xfc]
  5b6ddb:	44 8b a5 08 ff ff ff 	mov    r12d,DWORD PTR [rbp-0xf8]
  5b6de2:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  5b6de9:	48 89 c7             	mov    rdi,rax
  5b6dec:	e8 cb da f1 ff       	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  5b6df1:	89 c3                	mov    ebx,eax
  5b6df3:	8b 95 24 ff ff ff    	mov    edx,DWORD PTR [rbp-0xdc]
  5b6df9:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5b6e00:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b6e06:	45 89 e8             	mov    r8d,r13d
  5b6e09:	44 89 e1             	mov    ecx,r12d
  5b6e0c:	89 de                	mov    esi,ebx
  5b6e0e:	48 89 c7             	mov    rdi,rax
  5b6e11:	e8 ee b9 0e 00       	call   6a2804 <_ZN10KMissleSetD1Ev@@Base+0xd512>
  5b6e16:	eb 42                	jmp    5b6e5a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8558c>
  5b6e18:	44 8b ad 04 ff ff ff 	mov    r13d,DWORD PTR [rbp-0xfc]
  5b6e1f:	44 8b a5 08 ff ff ff 	mov    r12d,DWORD PTR [rbp-0xf8]
  5b6e26:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6e2d:	48 89 c7             	mov    rdi,rax
  5b6e30:	e8 87 da f1 ff       	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  5b6e35:	89 c3                	mov    ebx,eax
  5b6e37:	8b 95 24 ff ff ff    	mov    edx,DWORD PTR [rbp-0xdc]
  5b6e3d:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5b6e44:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b6e4a:	45 89 e8             	mov    r8d,r13d
  5b6e4d:	44 89 e1             	mov    ecx,r12d
  5b6e50:	89 de                	mov    esi,ebx
  5b6e52:	48 89 c7             	mov    rdi,rax
  5b6e55:	e8 aa b9 0e 00       	call   6a2804 <_ZN10KMissleSetD1Ev@@Base+0xd512>
  5b6e5a:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6e61:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b6e67:	83 f8 0d             	cmp    eax,0xd
  5b6e6a:	75 1b                	jne    5b6e87 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x855b9>
  5b6e6c:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6e73:	c7 80 40 18 00 00 00 	mov    DWORD PTR [rax+0x1840],0x0
  5b6e7a:	00 00 00 
  5b6e7d:	b8 01 00 00 00       	mov    eax,0x1
  5b6e82:	e9 75 19 00 00       	jmp    5b87fc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86f2e>
  5b6e87:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6e8e:	66 c7 80 8c 13 00 00 	mov    WORD PTR [rax+0x138c],0x0
  5b6e95:	00 00 
  5b6e97:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6e9e:	c6 80 8e 13 00 00 00 	mov    BYTE PTR [rax+0x138e],0x0
  5b6ea5:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6eac:	ba 01 00 00 00       	mov    edx,0x1
  5b6eb1:	be 02 00 00 00       	mov    esi,0x2
  5b6eb6:	48 89 c7             	mov    rdi,rax
  5b6eb9:	e8 80 8d 04 00       	call   5ffc3e <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6aa>
  5b6ebe:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6ec5:	ba 01 00 00 00       	mov    edx,0x1
  5b6eca:	be 80 00 00 00       	mov    esi,0x80
  5b6ecf:	48 89 c7             	mov    rdi,rax
  5b6ed2:	e8 c1 24 ff ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  5b6ed7:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6ede:	be 05 00 00 00       	mov    esi,0x5
  5b6ee3:	48 89 c7             	mov    rdi,rax
  5b6ee6:	e8 db 3f ff ff       	call   5aaec6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795f8>
  5b6eeb:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6ef2:	c7 80 fc 0e 00 00 00 	mov    DWORD PTR [rax+0xefc],0x0
  5b6ef9:	00 00 00 
  5b6efc:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6f03:	c7 80 00 0f 00 00 00 	mov    DWORD PTR [rax+0xf00],0x0
  5b6f0a:	00 00 00 
  5b6f0d:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6f14:	c7 80 04 0f 00 00 00 	mov    DWORD PTR [rax+0xf04],0x0
  5b6f1b:	00 00 00 
  5b6f1e:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6f25:	c7 80 08 0f 00 00 00 	mov    DWORD PTR [rax+0xf08],0x0
  5b6f2c:	00 00 00 
  5b6f2f:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6f36:	c7 80 20 0f 00 00 00 	mov    DWORD PTR [rax+0xf20],0x0
  5b6f3d:	00 00 00 
  5b6f40:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6f47:	c7 80 60 0f 00 00 00 	mov    DWORD PTR [rax+0xf60],0x0
  5b6f4e:	00 00 00 
  5b6f51:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6f58:	c7 80 64 0f 00 00 00 	mov    DWORD PTR [rax+0xf64],0x0
  5b6f5f:	00 00 00 
  5b6f62:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6f69:	c7 80 1c 0f 00 00 00 	mov    DWORD PTR [rax+0xf1c],0x0
  5b6f70:	00 00 00 
  5b6f73:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6f7a:	c7 80 24 0f 00 00 00 	mov    DWORD PTR [rax+0xf24],0x0
  5b6f81:	00 00 00 
  5b6f84:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6f8b:	c7 80 68 0f 00 00 00 	mov    DWORD PTR [rax+0xf68],0x0
  5b6f92:	00 00 00 
  5b6f95:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6f9c:	48 05 6c 0f 00 00    	add    rax,0xf6c
  5b6fa2:	ba 1c 00 00 00       	mov    edx,0x1c
  5b6fa7:	be 00 00 00 00       	mov    esi,0x0
  5b6fac:	48 89 c7             	mov    rdi,rax
  5b6faf:	e8 b4 42 e9 ff       	call   44b268 <memset@plt>
  5b6fb4:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6fbb:	48 89 c7             	mov    rdi,rax
  5b6fbe:	e8 2b 2f f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5b6fc3:	85 c0                	test   eax,eax
  5b6fc5:	0f 95 c0             	setne  al
  5b6fc8:	84 c0                	test   al,al
  5b6fca:	0f 84 e4 00 00 00    	je     5b70b4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x857e6>
  5b6fd0:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b6fd7:	48 89 c7             	mov    rdi,rax
  5b6fda:	e8 b5 8b 04 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5b6fdf:	48 89 85 38 ff ff ff 	mov    QWORD PTR [rbp-0xc8],rax
  5b6fe6:	48 83 bd 38 ff ff ff 	cmp    QWORD PTR [rbp-0xc8],0x0
  5b6fed:	00 
  5b6fee:	75 0a                	jne    5b6ffa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8572c>
  5b6ff0:	b8 00 00 00 00       	mov    eax,0x0
  5b6ff5:	e9 02 18 00 00       	jmp    5b87fc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86f2e>
  5b6ffa:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  5b7001:	8b 90 e8 68 00 00    	mov    edx,DWORD PTR [rax+0x68e8]
  5b7007:	48 8b 05 ba 74 8d 01 	mov    rax,QWORD PTR [rip+0x18d74ba]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b700e:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b7015:	89 d6                	mov    esi,edx
  5b7017:	48 89 c7             	mov    rdi,rax
  5b701a:	e8 0f 44 f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b701f:	48 89 85 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],rax
  5b7026:	48 83 bd 40 ff ff ff 	cmp    QWORD PTR [rbp-0xc0],0x0
  5b702d:	00 
  5b702e:	74 27                	je     5b7057 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85789>
  5b7030:	48 8b 85 40 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc0]
  5b7037:	48 89 c7             	mov    rdi,rax
  5b703a:	e8 8b 2e f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b703f:	48 8b 95 38 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xc8]
  5b7046:	8b 92 ec 68 00 00    	mov    edx,DWORD PTR [rdx+0x68ec]
  5b704c:	39 d0                	cmp    eax,edx
  5b704e:	75 07                	jne    5b7057 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85789>
  5b7050:	b8 01 00 00 00       	mov    eax,0x1
  5b7055:	eb 05                	jmp    5b705c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8578e>
  5b7057:	b8 00 00 00 00       	mov    eax,0x0
  5b705c:	84 c0                	test   al,al
  5b705e:	74 32                	je     5b7092 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x857c4>
  5b7060:	48 8b 85 40 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc0]
  5b7067:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b706d:	be 5a 01 00 00       	mov    esi,0x15a
  5b7072:	48 89 c7             	mov    rdi,rax
  5b7075:	e8 62 76 05 00       	call   60e6dc <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xf148>
  5b707a:	48 8b 95 40 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xc0]
  5b7081:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5b7088:	89 c6                	mov    esi,eax
  5b708a:	48 89 d7             	mov    rdi,rdx
  5b708d:	e8 3a 45 05 00       	call   60b5cc <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xc038>
  5b7092:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  5b7099:	c7 80 e8 68 00 00 00 	mov    DWORD PTR [rax+0x68e8],0x0
  5b70a0:	00 00 00 
  5b70a3:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  5b70aa:	c7 80 ec 68 00 00 00 	mov    DWORD PTR [rax+0x68ec],0x0
  5b70b1:	00 00 00 
  5b70b4:	c7 85 10 ff ff ff 00 	mov    DWORD PTR [rbp-0xf0],0x0
  5b70bb:	00 00 00 
  5b70be:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b70c5:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b70cb:	83 f8 05             	cmp    eax,0x5
  5b70ce:	74 1b                	je     5b70eb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8581d>
  5b70d0:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b70d7:	48 05 40 12 00 00    	add    rax,0x1240
  5b70dd:	48 89 c7             	mov    rdi,rax
  5b70e0:	e8 8f a6 02 00       	call   5e1774 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xafea6>
  5b70e5:	89 85 10 ff ff ff    	mov    DWORD PTR [rbp-0xf0],eax
  5b70eb:	c7 85 14 ff ff ff ff 	mov    DWORD PTR [rbp-0xec],0xffffffff
  5b70f2:	ff ff ff 
  5b70f5:	c7 85 18 ff ff ff 00 	mov    DWORD PTR [rbp-0xe8],0x0
  5b70fc:	00 00 00 
  5b70ff:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7106:	48 89 c7             	mov    rdi,rax
  5b7109:	e8 e0 2d f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5b710e:	85 c0                	test   eax,eax
  5b7110:	0f 95 c0             	setne  al
  5b7113:	84 c0                	test   al,al
  5b7115:	0f 84 22 02 00 00    	je     5b733d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85a6f>
  5b711b:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7122:	48 89 c7             	mov    rdi,rax
  5b7125:	e8 6a 8a 04 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5b712a:	48 89 85 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rax
  5b7131:	48 83 bd 48 ff ff ff 	cmp    QWORD PTR [rbp-0xb8],0x0
  5b7138:	00 
  5b7139:	0f 84 fe 01 00 00    	je     5b733d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85a6f>
  5b713f:	48 8d 3d f2 06 dd 00 	lea    rdi,[rip+0xdd06f2]        # 1387838 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x24338>
  5b7146:	e8 c0 f6 99 00       	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  5b714b:	89 85 50 ff ff ff    	mov    DWORD PTR [rbp-0xb0],eax
  5b7151:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b7158:	8b 95 50 ff ff ff    	mov    edx,DWORD PTR [rbp-0xb0]
  5b715e:	41 b9 01 00 00 00    	mov    r9d,0x1
  5b7164:	4c 8d 05 85 04 dd 00 	lea    r8,[rip+0xdd0485]        # 13875f0 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x240f0>
  5b716b:	48 8d 0d ed 06 dd 00 	lea    rcx,[rip+0xdd06ed]        # 138785f <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x2435f>
  5b7172:	48 89 c6             	mov    rsi,rax
  5b7175:	48 8b 05 6c 58 8d 01 	mov    rax,QWORD PTR [rip+0x18d586c]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b717c:	48 89 c7             	mov    rdi,rax
  5b717f:	e8 88 a5 ef ff       	call   4b170c <Decrypt@@Base+0x3f3d>
  5b7184:	85 c0                	test   eax,eax
  5b7186:	74 19                	je     5b71a1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x858d3>
  5b7188:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b718f:	8b 80 10 11 00 00    	mov    eax,DWORD PTR [rax+0x1110]
  5b7195:	83 f8 01             	cmp    eax,0x1
  5b7198:	75 07                	jne    5b71a1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x858d3>
  5b719a:	b8 01 00 00 00       	mov    eax,0x1
  5b719f:	eb 05                	jmp    5b71a6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x858d8>
  5b71a1:	b8 00 00 00 00       	mov    eax,0x0
  5b71a6:	84 c0                	test   al,al
  5b71a8:	0f 84 8f 01 00 00    	je     5b733d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85a6f>
  5b71ae:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b71b5:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b71bb:	be 76 01 00 00       	mov    esi,0x176
  5b71c0:	48 89 c7             	mov    rdi,rax
  5b71c3:	e8 72 d6 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b71c8:	89 85 54 ff ff ff    	mov    DWORD PTR [rbp-0xac],eax
  5b71ce:	83 bd 54 ff ff ff 00 	cmp    DWORD PTR [rbp-0xac],0x0
  5b71d5:	0f 8e 32 01 00 00    	jle    5b730d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85a3f>
  5b71db:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b71e2:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b71e8:	b9 00 00 00 00       	mov    ecx,0x0
  5b71ed:	ba 00 00 00 00       	mov    edx,0x0
  5b71f2:	be 76 01 00 00       	mov    esi,0x176
  5b71f7:	48 89 c7             	mov    rdi,rax
  5b71fa:	e8 e1 39 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b71ff:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7206:	48 89 c7             	mov    rdi,rax
  5b7209:	e8 86 89 04 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5b720e:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b7214:	b9 00 00 00 00       	mov    ecx,0x0
  5b7219:	ba 95 00 00 00       	mov    edx,0x95
  5b721e:	48 89 c6             	mov    rsi,rax
  5b7221:	48 8b 05 c0 57 8d 01 	mov    rax,QWORD PTR [rip+0x18d57c0]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b7228:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5b722f:	e8 be 52 09 00       	call   64c4f2 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x19d2>
  5b7234:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b723b:	8b 80 68 71 08 00    	mov    eax,DWORD PTR [rax+0x87168]
  5b7241:	c1 e8 18             	shr    eax,0x18
  5b7244:	89 85 58 ff ff ff    	mov    DWORD PTR [rbp-0xa8],eax
  5b724a:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b7251:	8b 80 68 71 08 00    	mov    eax,DWORD PTR [rax+0x87168]
  5b7257:	c1 f8 10             	sar    eax,0x10
  5b725a:	25 ff 00 00 00       	and    eax,0xff
  5b725f:	89 85 5c ff ff ff    	mov    DWORD PTR [rbp-0xa4],eax
  5b7265:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b726c:	8b 80 68 71 08 00    	mov    eax,DWORD PTR [rax+0x87168]
  5b7272:	25 ff ff 00 00       	and    eax,0xffff
  5b7277:	89 85 60 ff ff ff    	mov    DWORD PTR [rbp-0xa0],eax
  5b727d:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b7284:	48 8d 98 a8 03 00 00 	lea    rbx,[rax+0x3a8]
  5b728b:	8b 8d 60 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xa0]
  5b7291:	8b 95 5c ff ff ff    	mov    edx,DWORD PTR [rbp-0xa4]
  5b7297:	8b 85 58 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa8]
  5b729d:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b72a4:	41 b9 01 00 00 00    	mov    r9d,0x1
  5b72aa:	41 89 c8             	mov    r8d,ecx
  5b72ad:	89 d1                	mov    ecx,edx
  5b72af:	89 c2                	mov    edx,eax
  5b72b1:	be 02 00 00 00       	mov    esi,0x2
  5b72b6:	48 89 df             	mov    rdi,rbx
  5b72b9:	e8 60 30 1b 00       	call   76a31e <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x3a74a>
  5b72be:	85 c0                	test   eax,eax
  5b72c0:	0f 95 c0             	setne  al
  5b72c3:	84 c0                	test   al,al
  5b72c5:	74 76                	je     5b733d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85a6f>
  5b72c7:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b72ce:	48 89 c7             	mov    rdi,rax
  5b72d1:	e8 4e c2 f2 ff       	call   4e3524 <_ZN12KNpcTemplateD1Ev@@Base+0xad7a>
  5b72d6:	89 85 18 ff ff ff    	mov    DWORD PTR [rbp-0xe8],eax
  5b72dc:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b72e3:	c7 80 64 71 08 00 3c 	mov    DWORD PTR [rax+0x87164],0x153c
  5b72ea:	15 00 00 
  5b72ed:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b72f4:	be 00 00 00 00       	mov    esi,0x0
  5b72f9:	48 89 c7             	mov    rdi,rax
  5b72fc:	e8 09 c2 f2 ff       	call   4e350a <_ZN12KNpcTemplateD1Ev@@Base+0xad60>
  5b7301:	c7 85 14 ff ff ff 00 	mov    DWORD PTR [rbp-0xec],0x0
  5b7308:	00 00 00 
  5b730b:	eb 30                	jmp    5b733d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85a6f>
  5b730d:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b7314:	48 89 c7             	mov    rdi,rax
  5b7317:	e8 08 c2 f2 ff       	call   4e3524 <_ZN12KNpcTemplateD1Ev@@Base+0xad7a>
  5b731c:	89 85 18 ff ff ff    	mov    DWORD PTR [rbp-0xe8],eax
  5b7322:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b7329:	c7 80 64 71 08 00 3c 	mov    DWORD PTR [rax+0x87164],0x153c
  5b7330:	15 00 00 
  5b7333:	c7 85 14 ff ff ff 01 	mov    DWORD PTR [rbp-0xec],0x1
  5b733a:	00 00 00 
  5b733d:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7344:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b734a:	be 00 00 00 00       	mov    esi,0x0
  5b734f:	48 89 c7             	mov    rdi,rax
  5b7352:	e8 01 6c 05 00       	call   60df58 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xe9c4>
  5b7357:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b735e:	48 89 c7             	mov    rdi,rax
  5b7361:	e8 88 2b f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5b7366:	85 c0                	test   eax,eax
  5b7368:	0f 95 c0             	setne  al
  5b736b:	84 c0                	test   al,al
  5b736d:	0f 84 23 0d 00 00    	je     5b8096 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x867c8>
  5b7373:	c7 85 64 ff ff ff 01 	mov    DWORD PTR [rbp-0x9c],0x1
  5b737a:	00 00 00 
  5b737d:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7384:	48 89 c7             	mov    rdi,rax
  5b7387:	e8 08 88 04 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5b738c:	48 89 85 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rax
  5b7393:	48 83 bd 68 ff ff ff 	cmp    QWORD PTR [rbp-0x98],0x0
  5b739a:	00 
  5b739b:	75 0a                	jne    5b73a7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85ad9>
  5b739d:	b8 00 00 00 00       	mov    eax,0x0
  5b73a2:	e9 55 14 00 00       	jmp    5b87fc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86f2e>
  5b73a7:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b73ae:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5b73b4:	83 e0 08             	and    eax,0x8
  5b73b7:	85 c0                	test   eax,eax
  5b73b9:	74 29                	je     5b73e4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85b16>
  5b73bb:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b73c2:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b73c8:	b9 00 00 00 00       	mov    ecx,0x0
  5b73cd:	ba 01 00 00 00       	mov    edx,0x1
  5b73d2:	be 02 00 00 00       	mov    esi,0x2
  5b73d7:	48 89 c7             	mov    rdi,rax
  5b73da:	e8 01 38 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b73df:	e9 ca 13 00 00       	jmp    5b87ae <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86ee0>
  5b73e4:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b73eb:	48 05 48 51 00 00    	add    rax,0x5148
  5b73f1:	48 89 c7             	mov    rdi,rax
  5b73f4:	e8 ef d4 f8 ff       	call   5448e8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1301a>
  5b73f9:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b7400:	48 05 20 5b 00 00    	add    rax,0x5b20
  5b7406:	48 89 c7             	mov    rdi,rax
  5b7409:	e8 a6 99 f5 ff       	call   510db4 <_ZN15KPlayerEventManD1Ev@@Base+0xd5e>
  5b740e:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b7415:	48 05 f8 50 00 00    	add    rax,0x50f8
  5b741b:	be 90 7e 00 00       	mov    esi,0x7e90
  5b7420:	48 89 c7             	mov    rdi,rax
  5b7423:	e8 5a b1 40 00       	call   9c2582 <_ZN11KAffairDataD1Ev@@Base+0x7e44>
  5b7428:	c6 85 77 ff ff ff 00 	mov    BYTE PTR [rbp-0x89],0x0
  5b742f:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7436:	8b 80 40 12 00 00    	mov    eax,DWORD PTR [rax+0x1240]
  5b743c:	85 c0                	test   eax,eax
  5b743e:	0f 8e eb 07 00 00    	jle    5b7c2f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86361>
  5b7444:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b744b:	8b 90 40 12 00 00    	mov    edx,DWORD PTR [rax+0x1240]
  5b7451:	48 8b 05 70 70 8d 01 	mov    rax,QWORD PTR [rip+0x18d7070]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b7458:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b745f:	89 d6                	mov    esi,edx
  5b7461:	48 89 c7             	mov    rdi,rax
  5b7464:	e8 c5 3f f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b7469:	48 89 85 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],rax
  5b7470:	48 83 bd 78 ff ff ff 	cmp    QWORD PTR [rbp-0x88],0x0
  5b7477:	00 
  5b7478:	74 11                	je     5b748b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85bbd>
  5b747a:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b7481:	48 89 c7             	mov    rdi,rax
  5b7484:	e8 03 97 01 00       	call   5d0b8c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f2be>
  5b7489:	eb 07                	jmp    5b7492 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85bc4>
  5b748b:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b7492:	48 89 85 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],rax
  5b7499:	48 83 bd 78 ff ff ff 	cmp    QWORD PTR [rbp-0x88],0x0
  5b74a0:	00 
  5b74a1:	74 2d                	je     5b74d0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85c02>
  5b74a3:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b74aa:	48 89 c7             	mov    rdi,rax
  5b74ad:	e8 3c 2a f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5b74b2:	85 c0                	test   eax,eax
  5b74b4:	74 1a                	je     5b74d0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85c02>
  5b74b6:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b74bd:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5b74c4:	66 85 c0             	test   ax,ax
  5b74c7:	7e 07                	jle    5b74d0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85c02>
  5b74c9:	b8 01 00 00 00       	mov    eax,0x1
  5b74ce:	eb 05                	jmp    5b74d5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85c07>
  5b74d0:	b8 00 00 00 00       	mov    eax,0x0
  5b74d5:	84 c0                	test   al,al
  5b74d7:	0f 84 52 07 00 00    	je     5b7c2f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86361>
  5b74dd:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b74e4:	48 89 c7             	mov    rdi,rax
  5b74e7:	e8 a8 86 04 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5b74ec:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  5b74f0:	48 83 7d 80 00       	cmp    QWORD PTR [rbp-0x80],0x0
  5b74f5:	0f 84 d7 06 00 00    	je     5b7bd2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86304>
  5b74fb:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b74ff:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b7505:	48 89 c7             	mov    rdi,rax
  5b7508:	e8 69 0f f6 ff       	call   518476 <_ZN15KPlayerEventManD1Ev@@Base+0x8420>
  5b750d:	85 c0                	test   eax,eax
  5b750f:	74 44                	je     5b7555 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85c87>
  5b7511:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b7515:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b751b:	48 89 c7             	mov    rdi,rax
  5b751e:	e8 c1 f8 01 00       	call   5d6de4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5516>
  5b7523:	85 c0                	test   eax,eax
  5b7525:	74 2e                	je     5b7555 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85c87>
  5b7527:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b752b:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b7531:	48 89 c7             	mov    rdi,rax
  5b7534:	e8 4f 0f f6 ff       	call   518488 <_ZN15KPlayerEventManD1Ev@@Base+0x8432>
  5b7539:	89 c3                	mov    ebx,eax
  5b753b:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b7542:	48 89 c7             	mov    rdi,rax
  5b7545:	e8 aa 59 f2 ff       	call   4dcef4 <_ZN12KNpcTemplateD1Ev@@Base+0x474a>
  5b754a:	39 c3                	cmp    ebx,eax
  5b754c:	75 07                	jne    5b7555 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85c87>
  5b754e:	b8 01 00 00 00       	mov    eax,0x1
  5b7553:	eb 05                	jmp    5b755a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85c8c>
  5b7555:	b8 00 00 00 00       	mov    eax,0x0
  5b755a:	84 c0                	test   al,al
  5b755c:	74 3a                	je     5b7598 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85cca>
  5b755e:	c6 85 77 ff ff ff 01 	mov    BYTE PTR [rbp-0x89],0x1
  5b7565:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b7569:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b756f:	be 01 00 00 00       	mov    esi,0x1
  5b7574:	48 89 c7             	mov    rdi,rax
  5b7577:	e8 7c 00 f6 ff       	call   5175f8 <_ZN15KPlayerEventManD1Ev@@Base+0x75a2>
  5b757c:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b7580:	48 05 f8 50 00 00    	add    rax,0x50f8
  5b7586:	be 90 7e 00 00       	mov    esi,0x7e90
  5b758b:	48 89 c7             	mov    rdi,rax
  5b758e:	e8 ef af 40 00       	call   9c2582 <_ZN11KAffairDataD1Ev@@Base+0x7e44>
  5b7593:	e9 9e 00 00 00       	jmp    5b7636 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85d68>
  5b7598:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b759c:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b75a2:	48 89 c7             	mov    rdi,rax
  5b75a5:	e8 cc 0e f6 ff       	call   518476 <_ZN15KPlayerEventManD1Ev@@Base+0x8420>
  5b75aa:	85 c0                	test   eax,eax
  5b75ac:	74 47                	je     5b75f5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85d27>
  5b75ae:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b75b5:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b75bb:	48 89 c7             	mov    rdi,rax
  5b75be:	e8 21 f8 01 00       	call   5d6de4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5516>
  5b75c3:	85 c0                	test   eax,eax
  5b75c5:	74 2e                	je     5b75f5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85d27>
  5b75c7:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b75ce:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b75d4:	48 89 c7             	mov    rdi,rax
  5b75d7:	e8 ac 0e f6 ff       	call   518488 <_ZN15KPlayerEventManD1Ev@@Base+0x8432>
  5b75dc:	89 c3                	mov    ebx,eax
  5b75de:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b75e2:	48 89 c7             	mov    rdi,rax
  5b75e5:	e8 0a 59 f2 ff       	call   4dcef4 <_ZN12KNpcTemplateD1Ev@@Base+0x474a>
  5b75ea:	39 c3                	cmp    ebx,eax
  5b75ec:	75 07                	jne    5b75f5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85d27>
  5b75ee:	b8 01 00 00 00       	mov    eax,0x1
  5b75f3:	eb 05                	jmp    5b75fa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85d2c>
  5b75f5:	b8 00 00 00 00       	mov    eax,0x0
  5b75fa:	84 c0                	test   al,al
  5b75fc:	74 38                	je     5b7636 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85d68>
  5b75fe:	c6 85 77 ff ff ff 01 	mov    BYTE PTR [rbp-0x89],0x1
  5b7605:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b760c:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b7612:	be 02 00 00 00       	mov    esi,0x2
  5b7617:	48 89 c7             	mov    rdi,rax
  5b761a:	e8 d9 ff f5 ff       	call   5175f8 <_ZN15KPlayerEventManD1Ev@@Base+0x75a2>
  5b761f:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b7623:	48 05 f8 50 00 00    	add    rax,0x50f8
  5b7629:	be 90 7e 00 00       	mov    esi,0x7e90
  5b762e:	48 89 c7             	mov    rdi,rax
  5b7631:	e8 4c af 40 00       	call   9c2582 <_ZN11KAffairDataD1Ev@@Base+0x7e44>
  5b7636:	0f b6 85 77 ff ff ff 	movzx  eax,BYTE PTR [rbp-0x89]
  5b763d:	83 f0 01             	xor    eax,0x1
  5b7640:	84 c0                	test   al,al
  5b7642:	0f 84 76 05 00 00    	je     5b7bbe <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x862f0>
  5b7648:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b764f:	48 89 c7             	mov    rdi,rax
  5b7652:	e8 cd be f2 ff       	call   4e3524 <_ZN12KNpcTemplateD1Ev@@Base+0xad7a>
  5b7657:	85 c0                	test   eax,eax
  5b7659:	0f 95 c0             	setne  al
  5b765c:	84 c0                	test   al,al
  5b765e:	74 72                	je     5b76d2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85e04>
  5b7660:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b7667:	48 8d 90 ac 00 00 00 	lea    rdx,[rax+0xac]
  5b766e:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7675:	48 05 ac 00 00 00    	add    rax,0xac
  5b767b:	48 89 d1             	mov    rcx,rdx
  5b767e:	48 89 c2             	mov    rdx,rax
  5b7681:	be 04 00 00 00       	mov    esi,0x4
  5b7686:	48 8b 05 5b 53 8d 01 	mov    rax,QWORD PTR [rip+0x18d535b]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b768d:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5b7694:	e8 27 74 09 00       	call   64eac0 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3fa0>
  5b7699:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b76a0:	48 8d 90 ac 00 00 00 	lea    rdx,[rax+0xac]
  5b76a7:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b76ae:	48 05 ac 00 00 00    	add    rax,0xac
  5b76b4:	48 89 d1             	mov    rcx,rdx
  5b76b7:	48 89 c2             	mov    rdx,rax
  5b76ba:	be ce ff ff ff       	mov    esi,0xffffffce
  5b76bf:	48 8b 05 22 53 8d 01 	mov    rax,QWORD PTR [rip+0x18d5322]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b76c6:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5b76cd:	e8 96 7a 09 00       	call   64f168 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x4648>
  5b76d2:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b76d9:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b76df:	48 89 c7             	mov    rdi,rax
  5b76e2:	e8 d3 11 f6 ff       	call   5188ba <_ZN15KPlayerEventManD1Ev@@Base+0x8864>
  5b76e7:	83 f8 03             	cmp    eax,0x3
  5b76ea:	7f 1a                	jg     5b7706 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85e38>
  5b76ec:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b76f3:	48 89 c7             	mov    rdi,rax
  5b76f6:	e8 29 be f2 ff       	call   4e3524 <_ZN12KNpcTemplateD1Ev@@Base+0xad7a>
  5b76fb:	85 c0                	test   eax,eax
  5b76fd:	74 07                	je     5b7706 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85e38>
  5b76ff:	b8 01 00 00 00       	mov    eax,0x1
  5b7704:	eb 05                	jmp    5b770b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85e3d>
  5b7706:	b8 00 00 00 00       	mov    eax,0x0
  5b770b:	84 c0                	test   al,al
  5b770d:	0f 84 ca 03 00 00    	je     5b7add <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8620f>
  5b7713:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b7717:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b771d:	48 89 c7             	mov    rdi,rax
  5b7720:	e8 c1 fe f5 ff       	call   5175e6 <_ZN15KPlayerEventManD1Ev@@Base+0x7590>
  5b7725:	83 f8 01             	cmp    eax,0x1
  5b7728:	0f 94 c0             	sete   al
  5b772b:	84 c0                	test   al,al
  5b772d:	0f 84 c5 00 00 00    	je     5b77f8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85f2a>
  5b7733:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b773a:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b7740:	48 89 c7             	mov    rdi,rax
  5b7743:	e8 9e fe f5 ff       	call   5175e6 <_ZN15KPlayerEventManD1Ev@@Base+0x7590>
  5b7748:	85 c0                	test   eax,eax
  5b774a:	75 2a                	jne    5b7776 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85ea8>
  5b774c:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b7750:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b7756:	48 89 c7             	mov    rdi,rax
  5b7759:	e8 5c 11 f6 ff       	call   5188ba <_ZN15KPlayerEventManD1Ev@@Base+0x8864>
  5b775e:	48 8b 15 63 6d 8d 01 	mov    rdx,QWORD PTR [rip+0x18d6d63]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b7765:	8b 92 04 3a 06 00    	mov    edx,DWORD PTR [rdx+0x63a04]
  5b776b:	39 d0                	cmp    eax,edx
  5b776d:	7d 07                	jge    5b7776 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85ea8>
  5b776f:	b8 01 00 00 00       	mov    eax,0x1
  5b7774:	eb 05                	jmp    5b777b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85ead>
  5b7776:	b8 00 00 00 00       	mov    eax,0x0
  5b777b:	84 c0                	test   al,al
  5b777d:	0f 84 5a 03 00 00    	je     5b7add <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8620f>
  5b7783:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b7787:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b778d:	ba 01 00 00 00       	mov    edx,0x1
  5b7792:	be a0 8c 00 00       	mov    esi,0x8ca0
  5b7797:	48 89 c7             	mov    rdi,rax
  5b779a:	e8 43 11 f6 ff       	call   5188e2 <_ZN15KPlayerEventManD1Ev@@Base+0x888c>
  5b779f:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b77a6:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5b77ad:	98                   	cwde
  5b77ae:	8d 0c 00             	lea    ecx,[rax+rax*1]
  5b77b1:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b77b8:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5b77bf:	98                   	cwde
  5b77c0:	89 85 ac fe ff ff    	mov    DWORD PTR [rbp-0x154],eax
  5b77c6:	89 ca                	mov    edx,ecx
  5b77c8:	89 d0                	mov    eax,edx
  5b77ca:	c1 fa 1f             	sar    edx,0x1f
  5b77cd:	f7 bd ac fe ff ff    	idiv   DWORD PTR [rbp-0x154]
  5b77d3:	83 f8 02             	cmp    eax,0x2
  5b77d6:	0f 8e 01 03 00 00    	jle    5b7add <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8620f>
  5b77dc:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b77e0:	8b 80 20 68 00 00    	mov    eax,DWORD PTR [rax+0x6820]
  5b77e6:	8d 50 f6             	lea    edx,[rax-0xa]
  5b77e9:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b77ed:	89 90 20 68 00 00    	mov    DWORD PTR [rax+0x6820],edx
  5b77f3:	e9 e5 02 00 00       	jmp    5b7add <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8620f>
  5b77f8:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b77fc:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b7802:	48 89 c7             	mov    rdi,rax
  5b7805:	e8 dc fd f5 ff       	call   5175e6 <_ZN15KPlayerEventManD1Ev@@Base+0x7590>
  5b780a:	83 f8 02             	cmp    eax,0x2
  5b780d:	0f 94 c0             	sete   al
  5b7810:	84 c0                	test   al,al
  5b7812:	0f 84 ed 01 00 00    	je     5b7a05 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86137>
  5b7818:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b781f:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b7825:	48 89 c7             	mov    rdi,rax
  5b7828:	e8 b9 fd f5 ff       	call   5175e6 <_ZN15KPlayerEventManD1Ev@@Base+0x7590>
  5b782d:	85 c0                	test   eax,eax
  5b782f:	75 2a                	jne    5b785b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85f8d>
  5b7831:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b7835:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b783b:	48 89 c7             	mov    rdi,rax
  5b783e:	e8 77 10 f6 ff       	call   5188ba <_ZN15KPlayerEventManD1Ev@@Base+0x8864>
  5b7843:	48 8b 15 7e 6c 8d 01 	mov    rdx,QWORD PTR [rip+0x18d6c7e]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b784a:	8b 92 04 3a 06 00    	mov    edx,DWORD PTR [rdx+0x63a04]
  5b7850:	39 d0                	cmp    eax,edx
  5b7852:	7d 07                	jge    5b785b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85f8d>
  5b7854:	b8 01 00 00 00       	mov    eax,0x1
  5b7859:	eb 05                	jmp    5b7860 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85f92>
  5b785b:	b8 00 00 00 00       	mov    eax,0x0
  5b7860:	84 c0                	test   al,al
  5b7862:	0f 84 b3 00 00 00    	je     5b791b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8604d>
  5b7868:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b786f:	0f b6 90 d3 00 00 00 	movzx  edx,BYTE PTR [rax+0xd3]
  5b7876:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b787d:	0f b6 80 d3 00 00 00 	movzx  eax,BYTE PTR [rax+0xd3]
  5b7884:	38 c2                	cmp    dl,al
  5b7886:	74 1e                	je     5b78a6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85fd8>
  5b7888:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b788c:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b7892:	ba 01 00 00 00       	mov    edx,0x1
  5b7897:	be a0 8c 00 00       	mov    esi,0x8ca0
  5b789c:	48 89 c7             	mov    rdi,rax
  5b789f:	e8 3e 10 f6 ff       	call   5188e2 <_ZN15KPlayerEventManD1Ev@@Base+0x888c>
  5b78a4:	eb 1c                	jmp    5b78c2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85ff4>
  5b78a6:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b78aa:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b78b0:	ba 01 00 00 00       	mov    edx,0x1
  5b78b5:	be 40 19 01 00       	mov    esi,0x11940
  5b78ba:	48 89 c7             	mov    rdi,rax
  5b78bd:	e8 20 10 f6 ff       	call   5188e2 <_ZN15KPlayerEventManD1Ev@@Base+0x888c>
  5b78c2:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b78c9:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5b78d0:	98                   	cwde
  5b78d1:	8d 0c 00             	lea    ecx,[rax+rax*1]
  5b78d4:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b78db:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5b78e2:	98                   	cwde
  5b78e3:	89 85 ac fe ff ff    	mov    DWORD PTR [rbp-0x154],eax
  5b78e9:	89 ca                	mov    edx,ecx
  5b78eb:	89 d0                	mov    eax,edx
  5b78ed:	c1 fa 1f             	sar    edx,0x1f
  5b78f0:	f7 bd ac fe ff ff    	idiv   DWORD PTR [rbp-0x154]
  5b78f6:	83 f8 02             	cmp    eax,0x2
  5b78f9:	0f 8e de 01 00 00    	jle    5b7add <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8620f>
  5b78ff:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b7903:	8b 80 20 68 00 00    	mov    eax,DWORD PTR [rax+0x6820]
  5b7909:	8d 50 f6             	lea    edx,[rax-0xa]
  5b790c:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b7910:	89 90 20 68 00 00    	mov    DWORD PTR [rax+0x6820],edx
  5b7916:	e9 c2 01 00 00       	jmp    5b7add <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8620f>
  5b791b:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b7922:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b7928:	48 89 c7             	mov    rdi,rax
  5b792b:	e8 b6 fc f5 ff       	call   5175e6 <_ZN15KPlayerEventManD1Ev@@Base+0x7590>
  5b7930:	83 f8 01             	cmp    eax,0x1
  5b7933:	75 2a                	jne    5b795f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86091>
  5b7935:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b7939:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b793f:	48 89 c7             	mov    rdi,rax
  5b7942:	e8 73 0f f6 ff       	call   5188ba <_ZN15KPlayerEventManD1Ev@@Base+0x8864>
  5b7947:	48 8b 15 7a 6b 8d 01 	mov    rdx,QWORD PTR [rip+0x18d6b7a]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b794e:	8b 92 04 3a 06 00    	mov    edx,DWORD PTR [rdx+0x63a04]
  5b7954:	39 d0                	cmp    eax,edx
  5b7956:	7d 07                	jge    5b795f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86091>
  5b7958:	b8 01 00 00 00       	mov    eax,0x1
  5b795d:	eb 05                	jmp    5b7964 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86096>
  5b795f:	b8 00 00 00 00       	mov    eax,0x0
  5b7964:	84 c0                	test   al,al
  5b7966:	0f 84 71 01 00 00    	je     5b7add <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8620f>
  5b796c:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7973:	0f b6 90 d3 00 00 00 	movzx  edx,BYTE PTR [rax+0xd3]
  5b797a:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b7981:	0f b6 80 d3 00 00 00 	movzx  eax,BYTE PTR [rax+0xd3]
  5b7988:	38 c2                	cmp    dl,al
  5b798a:	0f 85 4d 01 00 00    	jne    5b7add <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8620f>
  5b7990:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b7994:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b799a:	ba 01 00 00 00       	mov    edx,0x1
  5b799f:	be 40 19 01 00       	mov    esi,0x11940
  5b79a4:	48 89 c7             	mov    rdi,rax
  5b79a7:	e8 36 0f f6 ff       	call   5188e2 <_ZN15KPlayerEventManD1Ev@@Base+0x888c>
  5b79ac:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b79b3:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5b79ba:	98                   	cwde
  5b79bb:	8d 0c 00             	lea    ecx,[rax+rax*1]
  5b79be:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b79c5:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5b79cc:	98                   	cwde
  5b79cd:	89 85 ac fe ff ff    	mov    DWORD PTR [rbp-0x154],eax
  5b79d3:	89 ca                	mov    edx,ecx
  5b79d5:	89 d0                	mov    eax,edx
  5b79d7:	c1 fa 1f             	sar    edx,0x1f
  5b79da:	f7 bd ac fe ff ff    	idiv   DWORD PTR [rbp-0x154]
  5b79e0:	83 f8 02             	cmp    eax,0x2
  5b79e3:	0f 8e f4 00 00 00    	jle    5b7add <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8620f>
  5b79e9:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b79ed:	8b 80 20 68 00 00    	mov    eax,DWORD PTR [rax+0x6820]
  5b79f3:	8d 50 f6             	lea    edx,[rax-0xa]
  5b79f6:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b79fa:	89 90 20 68 00 00    	mov    DWORD PTR [rax+0x6820],edx
  5b7a00:	e9 d8 00 00 00       	jmp    5b7add <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8620f>
  5b7a05:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b7a09:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b7a0f:	48 89 c7             	mov    rdi,rax
  5b7a12:	e8 cf fb f5 ff       	call   5175e6 <_ZN15KPlayerEventManD1Ev@@Base+0x7590>
  5b7a17:	83 f8 03             	cmp    eax,0x3
  5b7a1a:	0f 94 c0             	sete   al
  5b7a1d:	84 c0                	test   al,al
  5b7a1f:	0f 84 b8 00 00 00    	je     5b7add <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8620f>
  5b7a25:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b7a2c:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b7a32:	48 89 c7             	mov    rdi,rax
  5b7a35:	e8 ac fb f5 ff       	call   5175e6 <_ZN15KPlayerEventManD1Ev@@Base+0x7590>
  5b7a3a:	85 c0                	test   eax,eax
  5b7a3c:	75 2a                	jne    5b7a68 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8619a>
  5b7a3e:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b7a42:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b7a48:	48 89 c7             	mov    rdi,rax
  5b7a4b:	e8 6a 0e f6 ff       	call   5188ba <_ZN15KPlayerEventManD1Ev@@Base+0x8864>
  5b7a50:	48 8b 15 71 6a 8d 01 	mov    rdx,QWORD PTR [rip+0x18d6a71]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b7a57:	8b 92 04 3a 06 00    	mov    edx,DWORD PTR [rdx+0x63a04]
  5b7a5d:	39 d0                	cmp    eax,edx
  5b7a5f:	7d 07                	jge    5b7a68 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8619a>
  5b7a61:	b8 01 00 00 00       	mov    eax,0x1
  5b7a66:	eb 05                	jmp    5b7a6d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8619f>
  5b7a68:	b8 00 00 00 00       	mov    eax,0x0
  5b7a6d:	84 c0                	test   al,al
  5b7a6f:	74 6c                	je     5b7add <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8620f>
  5b7a71:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b7a75:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b7a7b:	ba 01 00 00 00       	mov    edx,0x1
  5b7a80:	be a0 8c 00 00       	mov    esi,0x8ca0
  5b7a85:	48 89 c7             	mov    rdi,rax
  5b7a88:	e8 55 0e f6 ff       	call   5188e2 <_ZN15KPlayerEventManD1Ev@@Base+0x888c>
  5b7a8d:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b7a94:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5b7a9b:	98                   	cwde
  5b7a9c:	8d 0c 00             	lea    ecx,[rax+rax*1]
  5b7a9f:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7aa6:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5b7aad:	98                   	cwde
  5b7aae:	89 85 ac fe ff ff    	mov    DWORD PTR [rbp-0x154],eax
  5b7ab4:	89 ca                	mov    edx,ecx
  5b7ab6:	89 d0                	mov    eax,edx
  5b7ab8:	c1 fa 1f             	sar    edx,0x1f
  5b7abb:	f7 bd ac fe ff ff    	idiv   DWORD PTR [rbp-0x154]
  5b7ac1:	83 f8 02             	cmp    eax,0x2
  5b7ac4:	7e 17                	jle    5b7add <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8620f>
  5b7ac6:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b7aca:	8b 80 20 68 00 00    	mov    eax,DWORD PTR [rax+0x6820]
  5b7ad0:	8d 50 f6             	lea    edx,[rax-0xa]
  5b7ad3:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b7ad7:	89 90 20 68 00 00    	mov    DWORD PTR [rax+0x6820],edx
  5b7add:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b7ae4:	48 89 c7             	mov    rdi,rax
  5b7ae7:	e8 38 ba f2 ff       	call   4e3524 <_ZN12KNpcTemplateD1Ev@@Base+0xad7a>
  5b7aec:	85 c0                	test   eax,eax
  5b7aee:	74 34                	je     5b7b24 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86256>
  5b7af0:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b7af7:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b7afd:	48 89 c7             	mov    rdi,rax
  5b7b00:	e8 b5 0d f6 ff       	call   5188ba <_ZN15KPlayerEventManD1Ev@@Base+0x8864>
  5b7b05:	85 c0                	test   eax,eax
  5b7b07:	7e 1b                	jle    5b7b24 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86256>
  5b7b09:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b7b0d:	8b 80 d8 0b 09 00    	mov    eax,DWORD PTR [rax+0x90bd8]
  5b7b13:	25 ff ff 00 00       	and    eax,0xffff
  5b7b18:	83 f8 02             	cmp    eax,0x2
  5b7b1b:	75 07                	jne    5b7b24 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86256>
  5b7b1d:	b8 01 00 00 00       	mov    eax,0x1
  5b7b22:	eb 05                	jmp    5b7b29 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8625b>
  5b7b24:	b8 00 00 00 00       	mov    eax,0x0
  5b7b29:	84 c0                	test   al,al
  5b7b2b:	74 56                	je     5b7b83 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x862b5>
  5b7b2d:	48 8d 3d 3c fd dc 00 	lea    rdi,[rip+0xdcfd3c]        # 1387870 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x24370>
  5b7b34:	e8 d2 ec 99 00       	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  5b7b39:	89 45 8c             	mov    DWORD PTR [rbp-0x74],eax
  5b7b3c:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b7b43:	48 89 c7             	mov    rdi,rax
  5b7b46:	e8 91 23 f0 ff       	call   4b9edc <Decrypt@@Base+0xc70d>
  5b7b4b:	48 8b 9d 68 ff ff ff 	mov    rbx,QWORD PTR [rbp-0x98]
  5b7b52:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  5b7b55:	89 04 24             	mov    DWORD PTR [rsp],eax
  5b7b58:	4c 8d 0d 85 fb dc 00 	lea    r9,[rip+0xdcfb85]        # 13876e4 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x241e4>
  5b7b5f:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b7b65:	48 8d 0d 32 fd dc 00 	lea    rcx,[rip+0xdcfd32]        # 138789e <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x2439e>
  5b7b6c:	48 89 de             	mov    rsi,rbx
  5b7b6f:	48 8b 05 72 4e 8d 01 	mov    rax,QWORD PTR [rip+0x18d4e72]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b7b76:	48 89 c7             	mov    rdi,rax
  5b7b79:	b8 00 00 00 00       	mov    eax,0x0
  5b7b7e:	e8 b7 a6 ef ff       	call   4b223a <Decrypt@@Base+0x4a6b>
  5b7b83:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b7b87:	48 05 a8 71 08 00    	add    rax,0x871a8
  5b7b8d:	ba 00 00 00 00       	mov    edx,0x0
  5b7b92:	be 00 00 00 00       	mov    esi,0x0
  5b7b97:	48 89 c7             	mov    rdi,rax
  5b7b9a:	e8 4b 62 4d 00       	call   a8ddea <_ZN22KMasterPrenticeProcess18_dragon_boat_pointERi@@Base+0x9da0>
  5b7b9f:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b7ba6:	48 05 a8 71 08 00    	add    rax,0x871a8
  5b7bac:	ba 00 00 00 00       	mov    edx,0x0
  5b7bb1:	be 01 00 00 00       	mov    esi,0x1
  5b7bb6:	48 89 c7             	mov    rdi,rax
  5b7bb9:	e8 2c 62 4d 00       	call   a8ddea <_ZN22KMasterPrenticeProcess18_dragon_boat_pointERi@@Base+0x9da0>
  5b7bbe:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b7bc2:	48 05 f8 50 00 00    	add    rax,0x50f8
  5b7bc8:	48 89 c7             	mov    rdi,rax
  5b7bcb:	e8 e2 a8 40 00       	call   9c24b2 <_ZN11KAffairDataD1Ev@@Base+0x7d74>
  5b7bd0:	eb 5d                	jmp    5b7c2f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86361>
  5b7bd2:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b7bd9:	be 00 40 00 00       	mov    esi,0x4000
  5b7bde:	48 89 c7             	mov    rdi,rax
  5b7be1:	e8 fc cc f1 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  5b7be6:	85 c0                	test   eax,eax
  5b7be8:	0f 95 c0             	setne  al
  5b7beb:	84 c0                	test   al,al
  5b7bed:	74 21                	je     5b7c10 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86342>
  5b7bef:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b7bf6:	48 05 a8 71 08 00    	add    rax,0x871a8
  5b7bfc:	ba 02 00 00 00       	mov    edx,0x2
  5b7c01:	be 01 00 00 00       	mov    esi,0x1
  5b7c06:	48 89 c7             	mov    rdi,rax
  5b7c09:	e8 dc 61 4d 00       	call   a8ddea <_ZN22KMasterPrenticeProcess18_dragon_boat_pointERi@@Base+0x9da0>
  5b7c0e:	eb 1f                	jmp    5b7c2f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86361>
  5b7c10:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b7c17:	48 05 a8 71 08 00    	add    rax,0x871a8
  5b7c1d:	ba 01 00 00 00       	mov    edx,0x1
  5b7c22:	be 01 00 00 00       	mov    esi,0x1
  5b7c27:	48 89 c7             	mov    rdi,rax
  5b7c2a:	e8 bb 61 4d 00       	call   a8ddea <_ZN22KMasterPrenticeProcess18_dragon_boat_pointERi@@Base+0x9da0>
  5b7c2f:	0f b6 85 77 ff ff ff 	movzx  eax,BYTE PTR [rbp-0x89]
  5b7c36:	83 f0 01             	xor    eax,0x1
  5b7c39:	84 c0                	test   al,al
  5b7c3b:	74 29                	je     5b7c66 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86398>
  5b7c3d:	8b 95 10 ff ff ff    	mov    edx,DWORD PTR [rbp-0xf0]
  5b7c43:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7c4a:	89 d1                	mov    ecx,edx
  5b7c4c:	ba 00 00 00 00       	mov    edx,0x0
  5b7c51:	48 89 c6             	mov    rsi,rax
  5b7c54:	48 8b 05 6d 68 8d 01 	mov    rax,QWORD PTR [rip+0x18d686d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b7c5b:	48 8d 78 28          	lea    rdi,[rax+0x28]
  5b7c5f:	e8 d6 41 f1 ff       	call   4cbe3a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xcdc0>
  5b7c64:	eb 41                	jmp    5b7ca7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x863d9>
  5b7c66:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7c6d:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5b7c74:	00 
  5b7c75:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5b7c7c:	00 
  5b7c7d:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b7c84:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b7c8a:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b7c90:	b9 00 00 00 00       	mov    ecx,0x0
  5b7c95:	ba 00 00 00 00       	mov    edx,0x0
  5b7c9a:	be 09 00 00 00       	mov    esi,0x9
  5b7c9f:	48 89 c7             	mov    rdi,rax
  5b7ca2:	e8 ab 4d ff ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5b7ca7:	44 0f b6 ad 77 ff ff 	movzx  r13d,BYTE PTR [rbp-0x89]
  5b7cae:	ff 
  5b7caf:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b7cb6:	48 89 c7             	mov    rdi,rax
  5b7cb9:	e8 66 b8 f2 ff       	call   4e3524 <_ZN12KNpcTemplateD1Ev@@Base+0xad7a>
  5b7cbe:	41 89 c4             	mov    r12d,eax
  5b7cc1:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7cc8:	44 8b b0 40 12 00 00 	mov    r14d,DWORD PTR [rax+0x1240]
  5b7ccf:	48 8b 9d 68 ff ff ff 	mov    rbx,QWORD PTR [rbp-0x98]
  5b7cd6:	e8 7f 59 7b 00       	call   d6d65a <_ZN12KEventCenterD1Ev@@Base+0xf2>
  5b7cdb:	44 89 2c 24          	mov    DWORD PTR [rsp],r13d
  5b7cdf:	45 89 e1             	mov    r9d,r12d
  5b7ce2:	45 89 f0             	mov    r8d,r14d
  5b7ce5:	48 8d 0d b9 fb dc 00 	lea    rcx,[rip+0xdcfbb9]        # 13878a5 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x243a5>
  5b7cec:	48 8d 15 c5 fb dc 00 	lea    rdx,[rip+0xdcfbc5]        # 13878b8 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x243b8>
  5b7cf3:	48 89 de             	mov    rsi,rbx
  5b7cf6:	48 89 c7             	mov    rdi,rax
  5b7cf9:	b8 00 00 00 00       	mov    eax,0x0
  5b7cfe:	e8 71 5a 7b 00       	call   d6d774 <_ZN12KEventCenterD1Ev@@Base+0x20c>
  5b7d03:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7d0a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b7d10:	be 03 00 00 00       	mov    esi,0x3
  5b7d15:	48 89 c7             	mov    rdi,rax
  5b7d18:	e8 1d cb f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b7d1d:	3d 5f ea 00 00       	cmp    eax,0xea5f
  5b7d22:	7f 21                	jg     5b7d45 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86477>
  5b7d24:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7d2b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b7d31:	be 04 00 00 00       	mov    esi,0x4
  5b7d36:	48 89 c7             	mov    rdi,rax
  5b7d39:	e8 fc ca f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b7d3e:	3d 5f ea 00 00       	cmp    eax,0xea5f
  5b7d43:	7e 07                	jle    5b7d4c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8647e>
  5b7d45:	b8 01 00 00 00       	mov    eax,0x1
  5b7d4a:	eb 05                	jmp    5b7d51 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86483>
  5b7d4c:	b8 00 00 00 00       	mov    eax,0x0
  5b7d51:	84 c0                	test   al,al
  5b7d53:	74 24                	je     5b7d79 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x864ab>
  5b7d55:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b7d5c:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b7d62:	b9 00 00 00 00       	mov    ecx,0x0
  5b7d67:	ba 00 00 00 00       	mov    edx,0x0
  5b7d6c:	be 00 00 00 00       	mov    esi,0x0
  5b7d71:	48 89 c7             	mov    rdi,rax
  5b7d74:	e8 2f f4 f5 ff       	call   5171a8 <_ZN15KPlayerEventManD1Ev@@Base+0x7152>
  5b7d79:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7d80:	8b 80 fc 10 00 00    	mov    eax,DWORD PTR [rax+0x10fc]
  5b7d86:	85 c0                	test   eax,eax
  5b7d88:	0f 84 7b 01 00 00    	je     5b7f09 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8663b>
  5b7d8e:	48 c7 45 90 00 00 00 	mov    QWORD PTR [rbp-0x70],0x0
  5b7d95:	00 
  5b7d96:	48 c7 45 98 00 00 00 	mov    QWORD PTR [rbp-0x68],0x0
  5b7d9d:	00 
  5b7d9e:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7da5:	8b 90 40 12 00 00    	mov    edx,DWORD PTR [rax+0x1240]
  5b7dab:	48 8b 05 16 67 8d 01 	mov    rax,QWORD PTR [rip+0x18d6716]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b7db2:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b7db9:	89 d6                	mov    esi,edx
  5b7dbb:	48 89 c7             	mov    rdi,rax
  5b7dbe:	e8 6b 36 f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b7dc3:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  5b7dc7:	48 83 7d 90 00       	cmp    QWORD PTR [rbp-0x70],0x0
  5b7dcc:	74 10                	je     5b7dde <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86510>
  5b7dce:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5b7dd2:	48 89 c7             	mov    rdi,rax
  5b7dd5:	e8 b2 8d 01 00       	call   5d0b8c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f2be>
  5b7dda:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  5b7dde:	48 83 7d 98 00       	cmp    QWORD PTR [rbp-0x68],0x0
  5b7de3:	74 2b                	je     5b7e10 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86542>
  5b7de5:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b7de9:	48 89 c7             	mov    rdi,rax
  5b7dec:	e8 cb ca f1 ff       	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  5b7df1:	89 c2                	mov    edx,eax
  5b7df3:	48 8d 85 c0 fe ff ff 	lea    rax,[rbp-0x140]
  5b7dfa:	48 8d 35 fd f7 dc 00 	lea    rsi,[rip+0xdcf7fd]        # 13875fe <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x240fe>
  5b7e01:	48 89 c7             	mov    rdi,rax
  5b7e04:	b8 00 00 00 00       	mov    eax,0x0
  5b7e09:	e8 aa 41 e9 ff       	call   44bfb8 <sprintf@plt>
  5b7e0e:	eb 28                	jmp    5b7e38 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8656a>
  5b7e10:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7e17:	8b 90 40 12 00 00    	mov    edx,DWORD PTR [rax+0x1240]
  5b7e1d:	48 8d 85 c0 fe ff ff 	lea    rax,[rbp-0x140]
  5b7e24:	48 8d 35 d3 f7 dc 00 	lea    rsi,[rip+0xdcf7d3]        # 13875fe <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x240fe>
  5b7e2b:	48 89 c7             	mov    rdi,rax
  5b7e2e:	b8 00 00 00 00       	mov    eax,0x0
  5b7e33:	e8 80 41 e9 ff       	call   44bfb8 <sprintf@plt>
  5b7e38:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7e3f:	8b 90 fc 10 00 00    	mov    edx,DWORD PTR [rax+0x10fc]
  5b7e45:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7e4c:	48 8d 8d c0 fe ff ff 	lea    rcx,[rbp-0x140]
  5b7e53:	48 89 0c 24          	mov    QWORD PTR [rsp],rcx
  5b7e57:	4c 8d 0d 5f fa dc 00 	lea    r9,[rip+0xdcfa5f]        # 13878bd <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x243bd>
  5b7e5e:	41 b8 01 00 00 00    	mov    r8d,0x1
  5b7e64:	48 8d 0d 54 fa dc 00 	lea    rcx,[rip+0xdcfa54]        # 13878bf <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x243bf>
  5b7e6b:	48 89 c6             	mov    rsi,rax
  5b7e6e:	48 8b 05 73 4b 8d 01 	mov    rax,QWORD PTR [rip+0x18d4b73]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b7e75:	48 89 c7             	mov    rdi,rax
  5b7e78:	b8 00 00 00 00       	mov    eax,0x0
  5b7e7d:	e8 b8 a3 ef ff       	call   4b223a <Decrypt@@Base+0x4a6b>
  5b7e82:	85 c0                	test   eax,eax
  5b7e84:	0f 95 c0             	setne  al
  5b7e87:	84 c0                	test   al,al
  5b7e89:	74 7e                	je     5b7f09 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8663b>
  5b7e8b:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7e92:	8b 80 10 11 00 00    	mov    eax,DWORD PTR [rax+0x1110]
  5b7e98:	83 f8 01             	cmp    eax,0x1
  5b7e9b:	75 50                	jne    5b7eed <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8661f>
  5b7e9d:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7ea4:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b7eaa:	be 02 00 00 00       	mov    esi,0x2
  5b7eaf:	48 89 c7             	mov    rdi,rax
  5b7eb2:	e8 83 c9 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b7eb7:	85 c0                	test   eax,eax
  5b7eb9:	0f 9e c0             	setle  al
  5b7ebc:	84 c0                	test   al,al
  5b7ebe:	0f 84 e9 08 00 00    	je     5b87ad <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86edf>
  5b7ec4:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7ecb:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b7ed1:	b9 00 00 00 00       	mov    ecx,0x0
  5b7ed6:	ba 01 00 00 00       	mov    edx,0x1
  5b7edb:	be 02 00 00 00       	mov    esi,0x2
  5b7ee0:	48 89 c7             	mov    rdi,rax
  5b7ee3:	e8 f8 2c 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b7ee8:	e9 c1 08 00 00       	jmp    5b87ae <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86ee0>
  5b7eed:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7ef4:	8b 80 10 11 00 00    	mov    eax,DWORD PTR [rax+0x1110]
  5b7efa:	83 f8 ff             	cmp    eax,0xffffffff
  5b7efd:	75 0a                	jne    5b7f09 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8663b>
  5b7eff:	c7 85 64 ff ff ff 00 	mov    DWORD PTR [rbp-0x9c],0x0
  5b7f06:	00 00 00 
  5b7f09:	83 bd 64 ff ff ff 00 	cmp    DWORD PTR [rbp-0x9c],0x0
  5b7f10:	0f 84 41 01 00 00    	je     5b8057 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86789>
  5b7f16:	c6 85 f0 fe ff ff 2a 	mov    BYTE PTR [rbp-0x110],0x2a
  5b7f1d:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7f24:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  5b7f27:	89 85 f1 fe ff ff    	mov    DWORD PTR [rbp-0x10f],eax
  5b7f2d:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7f34:	8b 80 24 1a 00 00    	mov    eax,DWORD PTR [rax+0x1a24]
  5b7f3a:	89 85 f5 fe ff ff    	mov    DWORD PTR [rbp-0x10b],eax
  5b7f40:	48 8b 05 81 65 8d 01 	mov    rax,QWORD PTR [rip+0x18d6581]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b7f47:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  5b7f4e:	48 85 c0             	test   rax,rax
  5b7f51:	74 2e                	je     5b7f81 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x866b3>
  5b7f53:	48 8b 05 6e 65 8d 01 	mov    rax,QWORD PTR [rip+0x18d656e]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b7f5a:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  5b7f61:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  5b7f68:	8b 8a fc 02 00 00    	mov    ecx,DWORD PTR [rdx+0x2fc]
  5b7f6e:	48 8d 9d f0 fe ff ff 	lea    rbx,[rbp-0x110]
  5b7f75:	ba 09 00 00 00       	mov    edx,0x9
  5b7f7a:	48 89 de             	mov    rsi,rbx
  5b7f7d:	89 cf                	mov    edi,ecx
  5b7f7f:	ff d0                	call   rax
  5b7f81:	83 bd 14 ff ff ff 01 	cmp    DWORD PTR [rbp-0xec],0x1
  5b7f88:	75 65                	jne    5b7fef <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86721>
  5b7f8a:	8b 95 18 ff ff ff    	mov    edx,DWORD PTR [rbp-0xe8]
  5b7f90:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b7f97:	89 d6                	mov    esi,edx
  5b7f99:	48 89 c7             	mov    rdi,rax
  5b7f9c:	e8 69 b5 f2 ff       	call   4e350a <_ZN12KNpcTemplateD1Ev@@Base+0xad60>
  5b7fa1:	c6 85 ef fe ff ff 7b 	mov    BYTE PTR [rbp-0x111],0x7b
  5b7fa8:	48 8b 05 19 65 8d 01 	mov    rax,QWORD PTR [rip+0x18d6519]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b7faf:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  5b7fb6:	48 85 c0             	test   rax,rax
  5b7fb9:	0f 84 98 00 00 00    	je     5b8057 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86789>
  5b7fbf:	48 8b 05 02 65 8d 01 	mov    rax,QWORD PTR [rip+0x18d6502]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b7fc6:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  5b7fcd:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  5b7fd4:	8b 8a fc 02 00 00    	mov    ecx,DWORD PTR [rdx+0x2fc]
  5b7fda:	48 8d 9d ef fe ff ff 	lea    rbx,[rbp-0x111]
  5b7fe1:	ba 01 00 00 00       	mov    edx,0x1
  5b7fe6:	48 89 de             	mov    rsi,rbx
  5b7fe9:	89 cf                	mov    edi,ecx
  5b7feb:	ff d0                	call   rax
  5b7fed:	eb 68                	jmp    5b8057 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86789>
  5b7fef:	83 bd 14 ff ff ff 00 	cmp    DWORD PTR [rbp-0xec],0x0
  5b7ff6:	75 5f                	jne    5b8057 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86789>
  5b7ff8:	8b 95 18 ff ff ff    	mov    edx,DWORD PTR [rbp-0xe8]
  5b7ffe:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b8005:	89 d6                	mov    esi,edx
  5b8007:	48 89 c7             	mov    rdi,rax
  5b800a:	e8 fb b4 f2 ff       	call   4e350a <_ZN12KNpcTemplateD1Ev@@Base+0xad60>
  5b800f:	c6 85 ee fe ff ff 97 	mov    BYTE PTR [rbp-0x112],0x97
  5b8016:	48 8b 05 ab 64 8d 01 	mov    rax,QWORD PTR [rip+0x18d64ab]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b801d:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  5b8024:	48 85 c0             	test   rax,rax
  5b8027:	74 2e                	je     5b8057 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86789>
  5b8029:	48 8b 05 98 64 8d 01 	mov    rax,QWORD PTR [rip+0x18d6498]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b8030:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  5b8037:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  5b803e:	8b 8a fc 02 00 00    	mov    ecx,DWORD PTR [rdx+0x2fc]
  5b8044:	48 8d 9d ee fe ff ff 	lea    rbx,[rbp-0x112]
  5b804b:	ba 01 00 00 00       	mov    edx,0x1
  5b8050:	48 89 de             	mov    rsi,rbx
  5b8053:	89 cf                	mov    edi,ecx
  5b8055:	ff d0                	call   rax
  5b8057:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b805e:	be 00 00 40 00       	mov    esi,0x400000
  5b8063:	48 89 c7             	mov    rdi,rax
  5b8066:	e8 77 c8 f1 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  5b806b:	85 c0                	test   eax,eax
  5b806d:	0f 95 c0             	setne  al
  5b8070:	84 c0                	test   al,al
  5b8072:	0f 84 46 04 00 00    	je     5b84be <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86bf0>
  5b8078:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b807f:	ba 00 00 00 00       	mov    edx,0x0
  5b8084:	be 00 00 40 00       	mov    esi,0x400000
  5b8089:	48 89 c7             	mov    rdi,rax
  5b808c:	e8 07 13 ff ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  5b8091:	e9 28 04 00 00       	jmp    5b84be <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86bf0>
  5b8096:	8b 95 10 ff ff ff    	mov    edx,DWORD PTR [rbp-0xf0]
  5b809c:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b80a3:	89 d1                	mov    ecx,edx
  5b80a5:	ba 00 00 00 00       	mov    edx,0x0
  5b80aa:	48 89 c6             	mov    rsi,rax
  5b80ad:	48 8b 05 14 64 8d 01 	mov    rax,QWORD PTR [rip+0x18d6414]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b80b4:	48 8d 78 28          	lea    rdi,[rax+0x28]
  5b80b8:	e8 7d 3d f1 ff       	call   4cbe3a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xcdc0>
  5b80bd:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b80c4:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  5b80ca:	85 c0                	test   eax,eax
  5b80cc:	7f 15                	jg     5b80e3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86815>
  5b80ce:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b80d5:	8b 80 ec 00 00 00    	mov    eax,DWORD PTR [rax+0xec]
  5b80db:	85 c0                	test   eax,eax
  5b80dd:	0f 84 83 00 00 00    	je     5b8166 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86898>
  5b80e3:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b80ea:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  5b80f0:	48 8b 05 d1 63 8d 01 	mov    rax,QWORD PTR [rip+0x18d63d1]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b80f7:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b80fe:	89 d6                	mov    esi,edx
  5b8100:	48 89 c7             	mov    rdi,rax
  5b8103:	e8 26 33 f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b8108:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  5b810c:	48 83 7d a0 00       	cmp    QWORD PTR [rbp-0x60],0x0
  5b8111:	74 39                	je     5b814c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8687e>
  5b8113:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  5b8117:	48 89 c7             	mov    rdi,rax
  5b811a:	e8 ab 1d f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b811f:	48 8b 95 b8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x148]
  5b8126:	8b 92 ec 00 00 00    	mov    edx,DWORD PTR [rdx+0xec]
  5b812c:	39 d0                	cmp    eax,edx
  5b812e:	75 1c                	jne    5b814c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8687e>
  5b8130:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  5b8134:	be 00 40 00 00       	mov    esi,0x4000
  5b8139:	48 89 c7             	mov    rdi,rax
  5b813c:	e8 a1 c7 f1 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  5b8141:	85 c0                	test   eax,eax
  5b8143:	74 07                	je     5b814c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8687e>
  5b8145:	b8 01 00 00 00       	mov    eax,0x1
  5b814a:	eb 05                	jmp    5b8151 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86883>
  5b814c:	b8 00 00 00 00       	mov    eax,0x0
  5b8151:	84 c0                	test   al,al
  5b8153:	74 11                	je     5b8166 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86898>
  5b8155:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b815c:	c7 80 40 18 00 00 00 	mov    DWORD PTR [rax+0x1840],0x0
  5b8163:	00 00 00 
  5b8166:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b816d:	8b 80 44 18 00 00    	mov    eax,DWORD PTR [rax+0x1844]
  5b8173:	85 c0                	test   eax,eax
  5b8175:	75 11                	jne    5b8188 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x868ba>
  5b8177:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b817e:	c7 80 40 18 00 00 00 	mov    DWORD PTR [rax+0x1840],0x0
  5b8185:	00 00 00 
  5b8188:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b818f:	8b 80 40 12 00 00    	mov    eax,DWORD PTR [rax+0x1240]
  5b8195:	85 c0                	test   eax,eax
  5b8197:	0f 8e 21 03 00 00    	jle    5b84be <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86bf0>
  5b819d:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b81a4:	8b 90 40 12 00 00    	mov    edx,DWORD PTR [rax+0x1240]
  5b81aa:	48 8b 05 17 63 8d 01 	mov    rax,QWORD PTR [rip+0x18d6317]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b81b1:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b81b8:	89 d6                	mov    esi,edx
  5b81ba:	48 89 c7             	mov    rdi,rax
  5b81bd:	e8 6c 32 f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b81c2:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  5b81c6:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  5b81cb:	74 0e                	je     5b81db <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8690d>
  5b81cd:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b81d1:	48 89 c7             	mov    rdi,rax
  5b81d4:	e8 b3 89 01 00       	call   5d0b8c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f2be>
  5b81d9:	eb 04                	jmp    5b81df <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86911>
  5b81db:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b81df:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  5b81e3:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  5b81e8:	0f 84 d0 02 00 00    	je     5b84be <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86bf0>
  5b81ee:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b81f2:	48 89 c7             	mov    rdi,rax
  5b81f5:	e8 f4 1c f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5b81fa:	85 c0                	test   eax,eax
  5b81fc:	0f 95 c0             	setne  al
  5b81ff:	84 c0                	test   al,al
  5b8201:	0f 84 1d 02 00 00    	je     5b8424 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86b56>
  5b8207:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b820b:	48 89 c7             	mov    rdi,rax
  5b820e:	e8 81 79 04 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5b8213:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  5b8217:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b821e:	48 89 c7             	mov    rdi,rax
  5b8221:	e8 a8 c6 f1 ff       	call   4d48ce <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15854>
  5b8226:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  5b8229:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5b822d:	48 8d 88 00 5f 00 00 	lea    rcx,[rax+0x5f00]
  5b8234:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b823b:	48 89 c2             	mov    rdx,rax
  5b823e:	be ff ff ff ff       	mov    esi,0xffffffff
  5b8243:	48 89 cf             	mov    rdi,rcx
  5b8246:	e8 2f 7d f4 ff       	call   4fff7a <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0xcbd4>
  5b824b:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b8252:	0f b6 80 58 10 00 00 	movzx  eax,BYTE PTR [rax+0x1058]
  5b8259:	84 c0                	test   al,al
  5b825b:	74 67                	je     5b82c4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x869f6>
  5b825d:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b8264:	48 89 c7             	mov    rdi,rax
  5b8267:	e8 70 1c f0 ff       	call   4b9edc <Decrypt@@Base+0xc70d>
  5b826c:	89 c2                	mov    edx,eax
  5b826e:	48 8d 85 c0 fe ff ff 	lea    rax,[rbp-0x140]
  5b8275:	48 8d 35 82 f3 dc 00 	lea    rsi,[rip+0xdcf382]        # 13875fe <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x240fe>
  5b827c:	48 89 c7             	mov    rdi,rax
  5b827f:	b8 00 00 00 00       	mov    eax,0x0
  5b8284:	e8 2f 3d e9 ff       	call   44bfb8 <sprintf@plt>
  5b8289:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b8290:	48 8d 90 58 10 00 00 	lea    rdx,[rax+0x1058]
  5b8297:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b829b:	48 8d 8d c0 fe ff ff 	lea    rcx,[rbp-0x140]
  5b82a2:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b82a8:	49 89 c8             	mov    r8,rcx
  5b82ab:	48 8d 0d 0d f6 dc 00 	lea    rcx,[rip+0xdcf60d]        # 13878bf <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x243bf>
  5b82b2:	48 89 c6             	mov    rsi,rax
  5b82b5:	48 8b 05 2c 47 8d 01 	mov    rax,QWORD PTR [rip+0x18d472c]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b82bc:	48 89 c7             	mov    rdi,rax
  5b82bf:	e8 20 93 ef ff       	call   4b15e4 <Decrypt@@Base+0x3e15>
  5b82c4:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b82cb:	48 89 c7             	mov    rdi,rax
  5b82ce:	e8 09 1c f0 ff       	call   4b9edc <Decrypt@@Base+0xc70d>
  5b82d3:	41 89 c4             	mov    r12d,eax
  5b82d6:	48 8b 5d a8          	mov    rbx,QWORD PTR [rbp-0x58]
  5b82da:	e8 7b 53 7b 00       	call   d6d65a <_ZN12KEventCenterD1Ev@@Base+0xf2>
  5b82df:	45 89 e0             	mov    r8d,r12d
  5b82e2:	48 8d 0d de f5 dc 00 	lea    rcx,[rip+0xdcf5de]        # 13878c7 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x243c7>
  5b82e9:	48 8d 15 e6 f5 dc 00 	lea    rdx,[rip+0xdcf5e6]        # 13878d6 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x243d6>
  5b82f0:	48 89 de             	mov    rsi,rbx
  5b82f3:	48 89 c7             	mov    rdi,rax
  5b82f6:	b8 00 00 00 00       	mov    eax,0x0
  5b82fb:	e8 74 54 7b 00       	call   d6d774 <_ZN12KEventCenterD1Ev@@Base+0x20c>
  5b8300:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b8307:	48 89 c7             	mov    rdi,rax
  5b830a:	e8 cd 1b f0 ff       	call   4b9edc <Decrypt@@Base+0xc70d>
  5b830f:	41 89 c5             	mov    r13d,eax
  5b8312:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b8319:	4c 8d b0 ac 00 00 00 	lea    r14,[rax+0xac]
  5b8320:	48 8b 05 61 33 8d 01 	mov    rax,QWORD PTR [rip+0x18d3361]        # 1e8b688 <tMisEventType@@Base-0xcdf8>
  5b8327:	4c 8b 20             	mov    r12,QWORD PTR [rax]
  5b832a:	e8 05 08 7c 00       	call   d78b34 <_ZN4KMisD1Ev@@Base+0x362>
  5b832f:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  5b8333:	45 89 e9             	mov    r9d,r13d
  5b8336:	4c 8d 05 a7 f3 dc 00 	lea    r8,[rip+0xdcf3a7]        # 13876e4 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x241e4>
  5b833d:	4c 89 f1             	mov    rcx,r14
  5b8340:	4c 89 e2             	mov    rdx,r12
  5b8343:	48 89 de             	mov    rsi,rbx
  5b8346:	48 89 c7             	mov    rdi,rax
  5b8349:	b8 00 00 00 00       	mov    eax,0x0
  5b834e:	e8 dd 1b 7c 00       	call   d79f30 <_ZN4KMisD1Ev@@Base+0x175e>
  5b8353:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5b8357:	48 05 f8 68 00 00    	add    rax,0x68f8
  5b835d:	be f3 08 00 00       	mov    esi,0x8f3
  5b8362:	48 89 c7             	mov    rdi,rax
  5b8365:	e8 78 de 22 00       	call   7e61e2 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f54>
  5b836a:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  5b836d:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5b8371:	48 8d 98 f8 68 00 00 	lea    rbx,[rax+0x68f8]
  5b8378:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b837b:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b8381:	b9 00 00 00 00       	mov    ecx,0x0
  5b8386:	89 c2                	mov    edx,eax
  5b8388:	be f3 08 00 00       	mov    esi,0x8f3
  5b838d:	48 89 df             	mov    rdi,rbx
  5b8390:	e8 7d de 22 00       	call   7e6212 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f84>
  5b8395:	81 7d c0 a0 86 01 00 	cmp    DWORD PTR [rbp-0x40],0x186a0
  5b839c:	7e 27                	jle    5b83c5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86af7>
  5b839e:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5b83a2:	48 05 f8 68 00 00    	add    rax,0x68f8
  5b83a8:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b83ae:	b9 00 00 00 00       	mov    ecx,0x0
  5b83b3:	ba 00 00 00 00       	mov    edx,0x0
  5b83b8:	be f3 08 00 00       	mov    esi,0x8f3
  5b83bd:	48 89 c7             	mov    rdi,rax
  5b83c0:	e8 4d de 22 00       	call   7e6212 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f84>
  5b83c5:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b83cc:	be 00 40 00 00       	mov    esi,0x4000
  5b83d1:	48 89 c7             	mov    rdi,rax
  5b83d4:	e8 09 c5 f1 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  5b83d9:	85 c0                	test   eax,eax
  5b83db:	0f 95 c0             	setne  al
  5b83de:	84 c0                	test   al,al
  5b83e0:	74 21                	je     5b8403 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86b35>
  5b83e2:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5b83e6:	48 05 a8 71 08 00    	add    rax,0x871a8
  5b83ec:	ba 02 00 00 00       	mov    edx,0x2
  5b83f1:	be 00 00 00 00       	mov    esi,0x0
  5b83f6:	48 89 c7             	mov    rdi,rax
  5b83f9:	e8 ec 59 4d 00       	call   a8ddea <_ZN22KMasterPrenticeProcess18_dragon_boat_pointERi@@Base+0x9da0>
  5b83fe:	e9 bb 00 00 00       	jmp    5b84be <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86bf0>
  5b8403:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5b8407:	48 05 a8 71 08 00    	add    rax,0x871a8
  5b840d:	ba 01 00 00 00       	mov    edx,0x1
  5b8412:	be 00 00 00 00       	mov    esi,0x0
  5b8417:	48 89 c7             	mov    rdi,rax
  5b841a:	e8 cb 59 4d 00       	call   a8ddea <_ZN22KMasterPrenticeProcess18_dragon_boat_pointERi@@Base+0x9da0>
  5b841f:	e9 9a 00 00 00       	jmp    5b84be <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86bf0>
  5b8424:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b842b:	0f b6 80 58 10 00 00 	movzx  eax,BYTE PTR [rax+0x1058]
  5b8432:	84 c0                	test   al,al
  5b8434:	0f 84 84 00 00 00    	je     5b84be <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86bf0>
  5b843a:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b8441:	48 89 c7             	mov    rdi,rax
  5b8444:	e8 93 1a f0 ff       	call   4b9edc <Decrypt@@Base+0xc70d>
  5b8449:	89 c2                	mov    edx,eax
  5b844b:	48 8d 85 c0 fe ff ff 	lea    rax,[rbp-0x140]
  5b8452:	48 8d 35 a5 f1 dc 00 	lea    rsi,[rip+0xdcf1a5]        # 13875fe <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x240fe>
  5b8459:	48 89 c7             	mov    rdi,rax
  5b845c:	b8 00 00 00 00       	mov    eax,0x0
  5b8461:	e8 52 3b e9 ff       	call   44bfb8 <sprintf@plt>
  5b8466:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b846a:	48 89 c7             	mov    rdi,rax
  5b846d:	e8 6a 1a f0 ff       	call   4b9edc <Decrypt@@Base+0xc70d>
  5b8472:	89 c3                	mov    ebx,eax
  5b8474:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b847b:	44 8b 60 74          	mov    r12d,DWORD PTR [rax+0x74]
  5b847f:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b8486:	48 05 58 10 00 00    	add    rax,0x1058
  5b848c:	48 89 c7             	mov    rdi,rax
  5b848f:	e8 77 e3 99 00       	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  5b8494:	48 8d 95 c0 fe ff ff 	lea    rdx,[rbp-0x140]
  5b849b:	41 89 d9             	mov    r9d,ebx
  5b849e:	45 89 e0             	mov    r8d,r12d
  5b84a1:	48 89 d1             	mov    rcx,rdx
  5b84a4:	48 8d 15 2e f4 dc 00 	lea    rdx,[rip+0xdcf42e]        # 13878d9 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x243d9>
  5b84ab:	48 8d 35 0d f4 dc 00 	lea    rsi,[rip+0xdcf40d]        # 13878bf <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x243bf>
  5b84b2:	89 c7                	mov    edi,eax
  5b84b4:	b8 00 00 00 00       	mov    eax,0x0
  5b84b9:	e8 57 57 23 00       	call   7edc15 <_ZN17KPlayerTaskConfigD1Ev@@Base+0x6e7b>
  5b84be:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b84c5:	48 89 c7             	mov    rdi,rax
  5b84c8:	e8 21 1a f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5b84cd:	85 c0                	test   eax,eax
  5b84cf:	75 1f                	jne    5b84f0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86c22>
  5b84d1:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b84d8:	be 00 00 20 00       	mov    esi,0x200000
  5b84dd:	48 89 c7             	mov    rdi,rax
  5b84e0:	e8 fd c3 f1 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  5b84e5:	85 c0                	test   eax,eax
  5b84e7:	74 07                	je     5b84f0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86c22>
  5b84e9:	b8 01 00 00 00       	mov    eax,0x1
  5b84ee:	eb 05                	jmp    5b84f5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86c27>
  5b84f0:	b8 00 00 00 00       	mov    eax,0x0
  5b84f5:	84 c0                	test   al,al
  5b84f7:	0f 84 9b 00 00 00    	je     5b8598 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86cca>
  5b84fd:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b8504:	8b 80 80 13 00 00    	mov    eax,DWORD PTR [rax+0x1380]
  5b850a:	48 8b 15 57 5a 8d 01 	mov    rdx,QWORD PTR [rip+0x18d5a57]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5b8511:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  5b8514:	48 8b 95 b8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x148]
  5b851b:	8b 52 74             	mov    edx,DWORD PTR [rdx+0x74]
  5b851e:	48 63 d2             	movsxd rdx,edx
  5b8521:	48 69 d2 70 0c 00 00 	imul   rdx,rdx,0xc70
  5b8528:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  5b852c:	89 c6                	mov    esi,eax
  5b852e:	48 89 d7             	mov    rdi,rdx
  5b8531:	e8 ae f3 01 00       	call   5d78e4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa6016>
  5b8536:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  5b8539:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  5b853d:	7e 40                	jle    5b857f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86cb1>
  5b853f:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  5b8542:	8d 58 ff             	lea    ebx,[rax-0x1]
  5b8545:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b854c:	8b 80 80 13 00 00    	mov    eax,DWORD PTR [rax+0x1380]
  5b8552:	48 8b 15 0f 5a 8d 01 	mov    rdx,QWORD PTR [rip+0x18d5a0f]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5b8559:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  5b855c:	48 8b 95 b8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x148]
  5b8563:	8b 52 74             	mov    edx,DWORD PTR [rdx+0x74]
  5b8566:	48 63 d2             	movsxd rdx,edx
  5b8569:	48 69 d2 70 0c 00 00 	imul   rdx,rdx,0xc70
  5b8570:	48 01 d1             	add    rcx,rdx
  5b8573:	89 da                	mov    edx,ebx
  5b8575:	89 c6                	mov    esi,eax
  5b8577:	48 89 cf             	mov    rdi,rcx
  5b857a:	e8 51 f4 01 00       	call   5d79d0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa6102>
  5b857f:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b8586:	ba 00 00 00 00       	mov    edx,0x0
  5b858b:	be 00 00 20 00       	mov    esi,0x200000
  5b8590:	48 89 c7             	mov    rdi,rax
  5b8593:	e8 00 0e ff ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  5b8598:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b859f:	c7 80 88 00 00 00 00 	mov    DWORD PTR [rax+0x88],0x0
  5b85a6:	00 00 00 
  5b85a9:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b85b0:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b85b6:	b9 00 00 00 00       	mov    ecx,0x0
  5b85bb:	ba 01 00 00 00       	mov    edx,0x1
  5b85c0:	be 02 00 00 00       	mov    esi,0x2
  5b85c5:	48 89 c7             	mov    rdi,rax
  5b85c8:	e8 13 26 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b85cd:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b85d4:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b85da:	b9 00 00 00 00       	mov    ecx,0x0
  5b85df:	ba 00 00 00 00       	mov    edx,0x0
  5b85e4:	be c1 00 00 00       	mov    esi,0xc1
  5b85e9:	48 89 c7             	mov    rdi,rax
  5b85ec:	e8 ef 25 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b85f1:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b85f8:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b85fe:	b9 00 00 00 00       	mov    ecx,0x0
  5b8603:	ba 00 00 00 00       	mov    edx,0x0
  5b8608:	be c2 00 00 00       	mov    esi,0xc2
  5b860d:	48 89 c7             	mov    rdi,rax
  5b8610:	e8 cb 25 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b8615:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b861c:	48 05 40 12 00 00    	add    rax,0x1240
  5b8622:	48 89 c7             	mov    rdi,rax
  5b8625:	e8 f8 99 02 00       	call   5e2022 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb0754>
  5b862a:	c7 85 1c ff ff ff 00 	mov    DWORD PTR [rbp-0xe4],0x0
  5b8631:	00 00 00 
  5b8634:	eb 26                	jmp    5b865c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86d8e>
  5b8636:	8b 95 1c ff ff ff    	mov    edx,DWORD PTR [rbp-0xe4]
  5b863c:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b8643:	48 63 d2             	movsxd rdx,edx
  5b8646:	48 81 c2 10 06 00 00 	add    rdx,0x610
  5b864d:	c7 44 90 0c ff ff ff 	mov    DWORD PTR [rax+rdx*4+0xc],0xffffffff
  5b8654:	ff 
  5b8655:	83 85 1c ff ff ff 01 	add    DWORD PTR [rbp-0xe4],0x1
  5b865c:	83 bd 1c ff ff ff 0a 	cmp    DWORD PTR [rbp-0xe4],0xa
  5b8663:	0f 9e c0             	setle  al
  5b8666:	84 c0                	test   al,al
  5b8668:	75 cc                	jne    5b8636 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86d68>
  5b866a:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b8671:	48 05 78 18 00 00    	add    rax,0x1878
  5b8677:	ba 2c 00 00 00       	mov    edx,0x2c
  5b867c:	be 00 00 00 00       	mov    esi,0x0
  5b8681:	48 89 c7             	mov    rdi,rax
  5b8684:	e8 df 2b e9 ff       	call   44b268 <memset@plt>
  5b8689:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b8690:	48 05 28 12 00 00    	add    rax,0x1228
  5b8696:	48 89 c7             	mov    rdi,rax
  5b8699:	e8 96 c9 f3 ff       	call   4f5034 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1c8e>
  5b869e:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b86a5:	c7 80 58 13 00 00 00 	mov    DWORD PTR [rax+0x1358],0x0
  5b86ac:	00 00 00 
  5b86af:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b86b6:	c7 80 5c 13 00 00 00 	mov    DWORD PTR [rax+0x135c],0x0
  5b86bd:	00 00 00 
  5b86c0:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b86c7:	c7 80 ac 18 00 00 36 	mov    DWORD PTR [rax+0x18ac],0x36
  5b86ce:	00 00 00 
  5b86d1:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b86d8:	c7 80 b0 18 00 00 00 	mov    DWORD PTR [rax+0x18b0],0x0
  5b86df:	00 00 00 
  5b86e2:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b86e9:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b86ef:	83 f8 04             	cmp    eax,0x4
  5b86f2:	74 0f                	je     5b8703 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86e35>
  5b86f4:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b86fb:	48 89 c7             	mov    rdi,rax
  5b86fe:	e8 df 5a 01 00       	call   5ce1e2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c914>
  5b8703:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b870a:	48 89 c7             	mov    rdi,rax
  5b870d:	e8 dc 17 f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5b8712:	85 c0                	test   eax,eax
  5b8714:	0f 95 c0             	setne  al
  5b8717:	84 c0                	test   al,al
  5b8719:	0f 84 87 00 00 00    	je     5b87a6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86ed8>
  5b871f:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b8726:	48 89 c7             	mov    rdi,rax
  5b8729:	e8 66 74 04 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5b872e:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  5b8732:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  5b8739:	eb 4c                	jmp    5b8787 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86eb9>
  5b873b:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5b873e:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  5b8742:	48 81 c2 c8 68 00 00 	add    rdx,0x68c8
  5b8749:	48 89 c6             	mov    rsi,rax
  5b874c:	48 89 d7             	mov    rdi,rdx
  5b874f:	e8 68 48 f7 ff       	call   52cfbc <_ZN15KPlayerEventManD1Ev@@Base+0x1cf66>
  5b8754:	8b 10                	mov    edx,DWORD PTR [rax]
  5b8756:	48 8b 05 6b 5d 8d 01 	mov    rax,QWORD PTR [rip+0x18d5d6b]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b875d:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b8764:	89 d6                	mov    esi,edx
  5b8766:	48 89 c7             	mov    rdi,rax
  5b8769:	e8 c0 2c f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b876e:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  5b8772:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b8776:	be 05 00 00 00       	mov    esi,0x5
  5b877b:	48 89 c7             	mov    rdi,rax
  5b877e:	e8 43 27 ff ff       	call   5aaec6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795f8>
  5b8783:	83 45 d4 01          	add    DWORD PTR [rbp-0x2c],0x1
  5b8787:	8b 5d d4             	mov    ebx,DWORD PTR [rbp-0x2c]
  5b878a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b878e:	48 05 c8 68 00 00    	add    rax,0x68c8
  5b8794:	48 89 c7             	mov    rdi,rax
  5b8797:	e8 e6 47 f7 ff       	call   52cf82 <_ZN15KPlayerEventManD1Ev@@Base+0x1cf2c>
  5b879c:	48 39 c3             	cmp    rbx,rax
  5b879f:	0f 92 c0             	setb   al
  5b87a2:	84 c0                	test   al,al
  5b87a4:	75 95                	jne    5b873b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86e6d>
  5b87a6:	b8 01 00 00 00       	mov    eax,0x1
  5b87ab:	eb 4f                	jmp    5b87fc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86f2e>
  5b87ad:	90                   	nop
  5b87ae:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b87b5:	ba 00 00 00 00       	mov    edx,0x0
  5b87ba:	be 02 00 00 00       	mov    esi,0x2
  5b87bf:	48 89 c7             	mov    rdi,rax
  5b87c2:	e8 77 74 04 00       	call   5ffc3e <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6aa>
  5b87c7:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b87ce:	ba 00 00 00 00       	mov    edx,0x0
  5b87d3:	be 80 00 00 00       	mov    esi,0x80
  5b87d8:	48 89 c7             	mov    rdi,rax
  5b87db:	e8 b8 0b ff ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  5b87e0:	8b 95 0c ff ff ff    	mov    edx,DWORD PTR [rbp-0xf4]
  5b87e6:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b87ed:	89 d6                	mov    esi,edx
  5b87ef:	48 89 c7             	mov    rdi,rax
  5b87f2:	e8 cf 26 ff ff       	call   5aaec6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795f8>
  5b87f7:	b8 00 00 00 00       	mov    eax,0x0
  5b87fc:	48 81 c4 60 01 00 00 	add    rsp,0x160
  5b8803:	5b                   	pop    rbx
  5b8804:	41 5c                	pop    r12
  5b8806:	41 5d                	pop    r13
  5b8808:	41 5e                	pop    r14
  5b880a:	c9                   	leave
  5b880b:	c3                   	ret
