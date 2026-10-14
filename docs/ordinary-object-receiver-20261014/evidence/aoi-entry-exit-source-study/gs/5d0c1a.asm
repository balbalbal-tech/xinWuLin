
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005d0c1a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f34c>:
  5d0c1a:	55                                              	push   rbp
  5d0c1b:	48 89 e5                                        	mov    rbp,rsp
  5d0c1e:	48 83 ec 20                                     	sub    rsp,0x20
  5d0c22:	48 89 7d e8                                     	mov    QWORD PTR [rbp-0x18],rdi
  5d0c26:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  5d0c2a:	8b 90 e8 00 00 00                               	mov    edx,DWORD PTR [rax+0xe8]
  5d0c30:	48 8b 05 91 d8 8b 01                            	mov    rax,QWORD PTR [rip+0x18bd891]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5d0c37:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  5d0c3e:	89 d6                                           	mov    esi,edx
  5d0c40:	48 89 c7                                        	mov    rdi,rax
  5d0c43:	e8 e6 a7 ee ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5d0c48:	48 89 45 f0                                     	mov    QWORD PTR [rbp-0x10],rax
  5d0c4c:	48 83 7d f0 00                                  	cmp    QWORD PTR [rbp-0x10],0x0
  5d0c51:	74 21                                           	je     5d0c74 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f3a6>
  5d0c53:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  5d0c57:	48 89 c7                                        	mov    rdi,rax
  5d0c5a:	e8 6b 92 ee ff                                  	call   4b9eca <Decrypt@@Base+0xc6fb>
  5d0c5f:	48 8b 55 e8                                     	mov    rdx,QWORD PTR [rbp-0x18]
  5d0c63:	8b 92 ec 00 00 00                               	mov    edx,DWORD PTR [rdx+0xec]
  5d0c69:	39 d0                                           	cmp    eax,edx
  5d0c6b:	75 07                                           	jne    5d0c74 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f3a6>
  5d0c6d:	b8 01 00 00 00                                  	mov    eax,0x1
  5d0c72:	eb 05                                           	jmp    5d0c79 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f3ab>
  5d0c74:	b8 00 00 00 00                                  	mov    eax,0x0
  5d0c79:	84 c0                                           	test   al,al
  5d0c7b:	74 11                                           	je     5d0c8e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f3c0>
  5d0c7d:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  5d0c81:	48 89 c7                                        	mov    rdi,rax
  5d0c84:	e8 91 ff ff ff                                  	call   5d0c1a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f34c>
  5d0c89:	e9 94 00 00 00                                  	jmp    5d0d22 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f454>
  5d0c8e:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  5d0c92:	48 89 c7                                        	mov    rdi,rax
  5d0c95:	e8 90 3c f0 ff                                  	call   4d492a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x158b0>
  5d0c9a:	85 c0                                           	test   eax,eax
  5d0c9c:	0f 95 c0                                        	setne  al
  5d0c9f:	84 c0                                           	test   al,al
  5d0ca1:	74 07                                           	je     5d0caa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f3dc>
  5d0ca3:	b8 00 00 00 00                                  	mov    eax,0x0
  5d0ca8:	eb 78                                           	jmp    5d0d22 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f454>
  5d0caa:	c7 45 fc 00 00 00 00                            	mov    DWORD PTR [rbp-0x4],0x0
  5d0cb1:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  5d0cb5:	48 05 c0 01 00 00                               	add    rax,0x1c0
  5d0cbb:	be c1 00 00 00                                  	mov    esi,0xc1
  5d0cc0:	48 89 c7                                        	mov    rdi,rax
  5d0cc3:	e8 72 3b f0 ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5d0cc8:	89 45 fc                                        	mov    DWORD PTR [rbp-0x4],eax
  5d0ccb:	8b 45 fc                                        	mov    eax,DWORD PTR [rbp-0x4]
  5d0cce:	83 e0 02                                        	and    eax,0x2
  5d0cd1:	85 c0                                           	test   eax,eax
  5d0cd3:	74 07                                           	je     5d0cdc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f40e>
  5d0cd5:	b8 01 00 00 00                                  	mov    eax,0x1
  5d0cda:	eb 46                                           	jmp    5d0d22 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f454>
  5d0cdc:	8b 45 fc                                        	mov    eax,DWORD PTR [rbp-0x4]
  5d0cdf:	25 00 c0 00 00                                  	and    eax,0xc000
  5d0ce4:	3d 00 40 00 00                                  	cmp    eax,0x4000
  5d0ce9:	75 07                                           	jne    5d0cf2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f424>
  5d0ceb:	b8 01 00 00 00                                  	mov    eax,0x1
  5d0cf0:	eb 30                                           	jmp    5d0d22 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f454>
  5d0cf2:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  5d0cf6:	48 05 c0 01 00 00                               	add    rax,0x1c0
  5d0cfc:	be c2 00 00 00                                  	mov    esi,0xc2
  5d0d01:	48 89 c7                                        	mov    rdi,rax
  5d0d04:	e8 31 3b f0 ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5d0d09:	89 45 fc                                        	mov    DWORD PTR [rbp-0x4],eax
  5d0d0c:	8b 45 fc                                        	mov    eax,DWORD PTR [rbp-0x4]
  5d0d0f:	83 e0 01                                        	and    eax,0x1
  5d0d12:	84 c0                                           	test   al,al
  5d0d14:	74 07                                           	je     5d0d1d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f44f>
  5d0d16:	b8 01 00 00 00                                  	mov    eax,0x1
  5d0d1b:	eb 05                                           	jmp    5d0d22 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f454>
  5d0d1d:	b8 00 00 00 00                                  	mov    eax,0x0
  5d0d22:	c9                                              	leave
  5d0d23:	c3                                              	ret
