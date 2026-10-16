
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000703d6c <_ZN8KBuySellD1Ev@@Base+0x7a22>:
  703d6c:	55                                              	push   rbp
  703d6d:	48 89 e5                                        	mov    rbp,rsp
  703d70:	53                                              	push   rbx
  703d71:	48 83 ec 58                                     	sub    rsp,0x58
  703d75:	89 7d bc                                        	mov    DWORD PTR [rbp-0x44],edi
  703d78:	48 89 75 b0                                     	mov    QWORD PTR [rbp-0x50],rsi
  703d7c:	48 89 55 a8                                     	mov    QWORD PTR [rbp-0x58],rdx
  703d80:	89 4d a4                                        	mov    DWORD PTR [rbp-0x5c],ecx
  703d83:	48 83 7d b0 00                                  	cmp    QWORD PTR [rbp-0x50],0x0
  703d88:	0f 84 aa 01 00 00                               	je     703f38 <_ZN8KBuySellD1Ev@@Base+0x7bee>
  703d8e:	48 83 7d a8 00                                  	cmp    QWORD PTR [rbp-0x58],0x0
  703d93:	0f 84 a2 01 00 00                               	je     703f3b <_ZN8KBuySellD1Ev@@Base+0x7bf1>
  703d99:	81 7d a4 ff 01 00 00                            	cmp    DWORD PTR [rbp-0x5c],0x1ff
  703da0:	7e 07                                           	jle    703da9 <_ZN8KBuySellD1Ev@@Base+0x7a5f>
  703da2:	c7 45 a4 00 02 00 00                            	mov    DWORD PTR [rbp-0x5c],0x200
  703da9:	8b 45 a4                                        	mov    eax,DWORD PTR [rbp-0x5c]
  703dac:	48 98                                           	cdqe
  703dae:	48 83 c0 2f                                     	add    rax,0x2f
  703db2:	48 89 45 c8                                     	mov    QWORD PTR [rbp-0x38],rax
  703db6:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  703dba:	48 83 c0 0f                                     	add    rax,0xf
  703dbe:	48 83 c0 0f                                     	add    rax,0xf
  703dc2:	48 c1 e8 04                                     	shr    rax,0x4
  703dc6:	48 c1 e0 04                                     	shl    rax,0x4
  703dca:	48 29 c4                                        	sub    rsp,rax
  703dcd:	48 89 e0                                        	mov    rax,rsp
  703dd0:	48 83 c0 0f                                     	add    rax,0xf
  703dd4:	48 c1 e8 04                                     	shr    rax,0x4
  703dd8:	48 c1 e0 04                                     	shl    rax,0x4
  703ddc:	48 89 45 d0                                     	mov    QWORD PTR [rbp-0x30],rax
  703de0:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  703de4:	c6 00 3d                                        	mov    BYTE PTR [rax],0x3d
  703de7:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  703deb:	c6 40 05 08                                     	mov    BYTE PTR [rax+0x5],0x8
  703def:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  703df3:	8d 50 ff                                        	lea    edx,[rax-0x1]
  703df6:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  703dfa:	89 50 01                                        	mov    DWORD PTR [rax+0x1],edx
  703dfd:	8b 45 a4                                        	mov    eax,DWORD PTR [rbp-0x5c]
  703e00:	89 c2                                           	mov    edx,eax
  703e02:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  703e06:	88 50 2e                                        	mov    BYTE PTR [rax+0x2e],dl
  703e09:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  703e0d:	c7 40 06 ff ff ff ff                            	mov    DWORD PTR [rax+0x6],0xffffffff
  703e14:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  703e18:	48 8d 48 0a                                     	lea    rcx,[rax+0xa]
  703e1c:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  703e20:	ba 1f 00 00 00                                  	mov    edx,0x1f
  703e25:	48 89 c6                                        	mov    rsi,rax
  703e28:	48 89 cf                                        	mov    rdi,rcx
  703e2b:	e8 d8 71 d4 ff                                  	call   44b008 <strncpy@plt>
  703e30:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  703e34:	c7 40 2a ff ff ff ff                            	mov    DWORD PTR [rax+0x2a],0xffffffff
  703e3b:	8b 45 a4                                        	mov    eax,DWORD PTR [rbp-0x5c]
  703e3e:	48 63 d0                                        	movsxd rdx,eax
  703e41:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  703e45:	48 8d 48 2f                                     	lea    rcx,[rax+0x2f]
  703e49:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  703e4d:	48 89 c6                                        	mov    rsi,rax
  703e50:	48 89 cf                                        	mov    rdi,rcx
  703e53:	e8 70 81 d4 ff                                  	call   44bfc8 <memcpy@plt>
  703e58:	83 7d bc 00                                     	cmp    DWORD PTR [rbp-0x44],0x0
  703e5c:	0f 85 81 00 00 00                               	jne    703ee3 <_ZN8KBuySellD1Ev@@Base+0x7b99>
  703e62:	c7 45 dc 00 00 00 00                            	mov    DWORD PTR [rbp-0x24],0x0
  703e69:	eb 4d                                           	jmp    703eb8 <_ZN8KBuySellD1Ev@@Base+0x7b6e>
  703e6b:	48 8b 05 56 a6 78 01                            	mov    rax,QWORD PTR [rip+0x178a656]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  703e72:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  703e79:	8b 55 dc                                        	mov    edx,DWORD PTR [rbp-0x24]
  703e7c:	89 d6                                           	mov    esi,edx
  703e7e:	48 89 c7                                        	mov    rdi,rax
  703e81:	e8 b6 10 dd ff                                  	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  703e86:	48 89 45 e0                                     	mov    QWORD PTR [rbp-0x20],rax
  703e8a:	48 83 7d e0 00                                  	cmp    QWORD PTR [rbp-0x20],0x0
  703e8f:	74 27                                           	je     703eb8 <_ZN8KBuySellD1Ev@@Base+0x7b6e>
  703e91:	48 8b 05 30 a6 78 01                            	mov    rax,QWORD PTR [rip+0x178a630]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  703e98:	48 8b 80 20 0b 13 00                            	mov    rax,QWORD PTR [rax+0x130b20]
  703e9f:	48 8b 55 c8                                     	mov    rdx,QWORD PTR [rbp-0x38]
  703ea3:	48 8b 4d e0                                     	mov    rcx,QWORD PTR [rbp-0x20]
  703ea7:	8b 89 fc 02 00 00                               	mov    ecx,DWORD PTR [rcx+0x2fc]
  703ead:	48 8b 5d d0                                     	mov    rbx,QWORD PTR [rbp-0x30]
  703eb1:	48 89 de                                        	mov    rsi,rbx
  703eb4:	89 cf                                           	mov    edi,ecx
  703eb6:	ff d0                                           	call   rax
  703eb8:	48 8b 05 09 a6 78 01                            	mov    rax,QWORD PTR [rip+0x178a609]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  703ebf:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  703ec6:	8b 55 dc                                        	mov    edx,DWORD PTR [rbp-0x24]
  703ec9:	89 d6                                           	mov    esi,edx
  703ecb:	48 89 c7                                        	mov    rdi,rax
  703ece:	e8 e5 17 dd ff                                  	call   4d56b8 <_ZN9KBlueBossD1Ev@@Base+0xbd2>
  703ed3:	89 45 dc                                        	mov    DWORD PTR [rbp-0x24],eax
  703ed6:	83 7d dc 00                                     	cmp    DWORD PTR [rbp-0x24],0x0
  703eda:	0f 95 c0                                        	setne  al
  703edd:	84 c0                                           	test   al,al
  703edf:	75 8a                                           	jne    703e6b <_ZN8KBuySellD1Ev@@Base+0x7b21>
  703ee1:	eb 5f                                           	jmp    703f42 <_ZN8KBuySellD1Ev@@Base+0x7bf8>
  703ee3:	83 7d bc 00                                     	cmp    DWORD PTR [rbp-0x44],0x0
  703ee7:	7e 55                                           	jle    703f3e <_ZN8KBuySellD1Ev@@Base+0x7bf4>
  703ee9:	48 8b 05 d8 a5 78 01                            	mov    rax,QWORD PTR [rip+0x178a5d8]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  703ef0:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  703ef7:	8b 55 bc                                        	mov    edx,DWORD PTR [rbp-0x44]
  703efa:	89 d6                                           	mov    esi,edx
  703efc:	48 89 c7                                        	mov    rdi,rax
  703eff:	e8 38 10 dd ff                                  	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  703f04:	48 89 45 e8                                     	mov    QWORD PTR [rbp-0x18],rax
  703f08:	48 83 7d e8 00                                  	cmp    QWORD PTR [rbp-0x18],0x0
  703f0d:	74 32                                           	je     703f41 <_ZN8KBuySellD1Ev@@Base+0x7bf7>
  703f0f:	48 8b 05 b2 a5 78 01                            	mov    rax,QWORD PTR [rip+0x178a5b2]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  703f16:	48 8b 80 20 0b 13 00                            	mov    rax,QWORD PTR [rax+0x130b20]
  703f1d:	48 8b 55 c8                                     	mov    rdx,QWORD PTR [rbp-0x38]
  703f21:	48 8b 4d e8                                     	mov    rcx,QWORD PTR [rbp-0x18]
  703f25:	8b 89 fc 02 00 00                               	mov    ecx,DWORD PTR [rcx+0x2fc]
  703f2b:	48 8b 5d d0                                     	mov    rbx,QWORD PTR [rbp-0x30]
  703f2f:	48 89 de                                        	mov    rsi,rbx
  703f32:	89 cf                                           	mov    edi,ecx
  703f34:	ff d0                                           	call   rax
  703f36:	eb 0a                                           	jmp    703f42 <_ZN8KBuySellD1Ev@@Base+0x7bf8>
  703f38:	90                                              	nop
  703f39:	eb 07                                           	jmp    703f42 <_ZN8KBuySellD1Ev@@Base+0x7bf8>
  703f3b:	90                                              	nop
  703f3c:	eb 04                                           	jmp    703f42 <_ZN8KBuySellD1Ev@@Base+0x7bf8>
  703f3e:	90                                              	nop
  703f3f:	eb 01                                           	jmp    703f42 <_ZN8KBuySellD1Ev@@Base+0x7bf8>
  703f41:	90                                              	nop
  703f42:	48 8b 5d f8                                     	mov    rbx,QWORD PTR [rbp-0x8]
  703f46:	c9                                              	leave
  703f47:	c3                                              	ret
