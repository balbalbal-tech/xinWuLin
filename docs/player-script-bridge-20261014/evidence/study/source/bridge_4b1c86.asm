
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004b1c86 <Decrypt@@Base+0x44b7>:
  4b1c86:	55                                              	push   rbp
  4b1c87:	48 89 e5                                        	mov    rbp,rsp
  4b1c8a:	53                                              	push   rbx
  4b1c8b:	48 83 ec 58                                     	sub    rsp,0x58
  4b1c8f:	48 89 7d c8                                     	mov    QWORD PTR [rbp-0x38],rdi
  4b1c93:	48 89 75 c0                                     	mov    QWORD PTR [rbp-0x40],rsi
  4b1c97:	48 89 55 b8                                     	mov    QWORD PTR [rbp-0x48],rdx
  4b1c9b:	48 89 4d b0                                     	mov    QWORD PTR [rbp-0x50],rcx
  4b1c9f:	44 89 45 ac                                     	mov    DWORD PTR [rbp-0x54],r8d
  4b1ca3:	44 89 4d a8                                     	mov    DWORD PTR [rbp-0x58],r9d
  4b1ca7:	48 83 7d c0 00                                  	cmp    QWORD PTR [rbp-0x40],0x0
  4b1cac:	74 24                                           	je     4b1cd2 <Decrypt@@Base+0x4503>
  4b1cae:	48 83 7d b8 00                                  	cmp    QWORD PTR [rbp-0x48],0x0
  4b1cb3:	74 1d                                           	je     4b1cd2 <Decrypt@@Base+0x4503>
  4b1cb5:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  4b1cb9:	0f b6 00                                        	movzx  eax,BYTE PTR [rax]
  4b1cbc:	84 c0                                           	test   al,al
  4b1cbe:	74 12                                           	je     4b1cd2 <Decrypt@@Base+0x4503>
  4b1cc0:	48 83 7d b0 00                                  	cmp    QWORD PTR [rbp-0x50],0x0
  4b1cc5:	74 0b                                           	je     4b1cd2 <Decrypt@@Base+0x4503>
  4b1cc7:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  4b1ccb:	0f b6 00                                        	movzx  eax,BYTE PTR [rax]
  4b1cce:	84 c0                                           	test   al,al
  4b1cd0:	75 4e                                           	jne    4b1d20 <Decrypt@@Base+0x4551>
  4b1cd2:	48 83 7d b0 00                                  	cmp    QWORD PTR [rbp-0x50],0x0
  4b1cd7:	74 06                                           	je     4b1cdf <Decrypt@@Base+0x4510>
  4b1cd9:	48 8b 55 b0                                     	mov    rdx,QWORD PTR [rbp-0x50]
  4b1cdd:	eb 07                                           	jmp    4b1ce6 <Decrypt@@Base+0x4517>
  4b1cdf:	48 8d 15 59 c1 ea 00                            	lea    rdx,[rip+0xeac159]        # 135de3f <IID_IUnknown@@Base+0x83f>
  4b1ce6:	48 83 7d b8 00                                  	cmp    QWORD PTR [rbp-0x48],0x0
  4b1ceb:	74 06                                           	je     4b1cf3 <Decrypt@@Base+0x4524>
  4b1ced:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  4b1cf1:	eb 07                                           	jmp    4b1cfa <Decrypt@@Base+0x452b>
  4b1cf3:	48 8d 05 45 c1 ea 00                            	lea    rax,[rip+0xeac145]        # 135de3f <IID_IUnknown@@Base+0x83f>
  4b1cfa:	48 89 d1                                        	mov    rcx,rdx
  4b1cfd:	48 89 c2                                        	mov    rdx,rax
  4b1d00:	48 8d 35 a9 c2 ea 00                            	lea    rsi,[rip+0xeac2a9]        # 135dfb0 <IID_IUnknown@@Base+0x9b0>
  4b1d07:	bf 03 00 00 00                                  	mov    edi,0x3
  4b1d0c:	b8 00 00 00 00                                  	mov    eax,0x0
  4b1d11:	e8 86 e5 aa 00                                  	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  4b1d16:	b8 00 00 00 00                                  	mov    eax,0x0
  4b1d1b:	e9 86 00 00 00                                  	jmp    4b1da6 <Decrypt@@Base+0x45d7>
  4b1d20:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  4b1d24:	48 89 c6                                        	mov    rsi,rax
  4b1d27:	48 8b 05 72 b5 9d 01                            	mov    rax,QWORD PTR [rip+0x19db572]        # 1e8d2a0 <g_LuaScript@@Base-0x283de0>
  4b1d2e:	48 89 c7                                        	mov    rdi,rax
  4b1d31:	e8 56 47 24 00                                  	call   6f648c <_ZN11KSortScriptD1Ev@@Base+0xba0>
  4b1d36:	48 89 45 d8                                     	mov    QWORD PTR [rbp-0x28],rax
  4b1d3a:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  4b1d3e:	48 89 c7                                        	mov    rdi,rax
  4b1d41:	e8 c5 4a aa 00                                  	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  4b1d46:	89 45 e4                                        	mov    DWORD PTR [rbp-0x1c],eax
  4b1d49:	8b 7d a8                                        	mov    edi,DWORD PTR [rbp-0x58]
  4b1d4c:	8b 75 ac                                        	mov    esi,DWORD PTR [rbp-0x54]
  4b1d4f:	48 8b 4d b0                                     	mov    rcx,QWORD PTR [rbp-0x50]
  4b1d53:	8b 55 e4                                        	mov    edx,DWORD PTR [rbp-0x1c]
  4b1d56:	48 8b 5d c0                                     	mov    rbx,QWORD PTR [rbp-0x40]
  4b1d5a:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4b1d5e:	41 89 f9                                        	mov    r9d,edi
  4b1d61:	41 89 f0                                        	mov    r8d,esi
  4b1d64:	48 89 de                                        	mov    rsi,rbx
  4b1d67:	48 89 c7                                        	mov    rdi,rax
  4b1d6a:	e8 3f 00 00 00                                  	call   4b1dae <Decrypt@@Base+0x45df>
  4b1d6f:	89 45 e8                                        	mov    DWORD PTR [rbp-0x18],eax
  4b1d72:	83 7d e8 00                                     	cmp    DWORD PTR [rbp-0x18],0x0
  4b1d76:	75 2b                                           	jne    4b1da3 <Decrypt@@Base+0x45d4>
  4b1d78:	c7 45 ec 03 00 00 00                            	mov    DWORD PTR [rbp-0x14],0x3
  4b1d7f:	48 8b 5d b0                                     	mov    rbx,QWORD PTR [rbp-0x50]
  4b1d83:	48 8b 4d b8                                     	mov    rcx,QWORD PTR [rbp-0x48]
  4b1d87:	8b 55 e4                                        	mov    edx,DWORD PTR [rbp-0x1c]
  4b1d8a:	8b 45 ec                                        	mov    eax,DWORD PTR [rbp-0x14]
  4b1d8d:	49 89 d8                                        	mov    r8,rbx
  4b1d90:	48 8d 35 61 c2 ea 00                            	lea    rsi,[rip+0xeac261]        # 135dff8 <IID_IUnknown@@Base+0x9f8>
  4b1d97:	89 c7                                           	mov    edi,eax
  4b1d99:	b8 00 00 00 00                                  	mov    eax,0x0
  4b1d9e:	e8 f9 e4 aa 00                                  	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  4b1da3:	8b 45 e8                                        	mov    eax,DWORD PTR [rbp-0x18]
  4b1da6:	48 83 c4 58                                     	add    rsp,0x58
  4b1daa:	5b                                              	pop    rbx
  4b1dab:	c9                                              	leave
  4b1dac:	c3                                              	ret
