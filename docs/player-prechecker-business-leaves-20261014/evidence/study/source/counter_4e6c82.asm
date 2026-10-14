
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004e6c82 <_ZN12KNpcTemplateD1Ev@@Base+0xe4d8>:
  4e6c82:	55                                              	push   rbp
  4e6c83:	48 89 e5                                        	mov    rbp,rsp
  4e6c86:	53                                              	push   rbx
  4e6c87:	48 83 ec 18                                     	sub    rsp,0x18
  4e6c8b:	48 89 7d e8                                     	mov    QWORD PTR [rbp-0x18],rdi
  4e6c8f:	48 8b 05 32 78 9a 01                            	mov    rax,QWORD PTR [rip+0x19a7832]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4e6c96:	8b 48 1c                                        	mov    ecx,DWORD PTR [rax+0x1c]
  4e6c99:	ba 39 8e e3 38                                  	mov    edx,0x38e38e39
  4e6c9e:	89 c8                                           	mov    eax,ecx
  4e6ca0:	f7 ea                                           	imul   edx
  4e6ca2:	c1 fa 02                                        	sar    edx,0x2
  4e6ca5:	89 c8                                           	mov    eax,ecx
  4e6ca7:	c1 f8 1f                                        	sar    eax,0x1f
  4e6caa:	29 c2                                           	sub    edx,eax
  4e6cac:	89 d0                                           	mov    eax,edx
  4e6cae:	c1 e0 03                                        	shl    eax,0x3
  4e6cb1:	01 d0                                           	add    eax,edx
  4e6cb3:	01 c0                                           	add    eax,eax
  4e6cb5:	89 ca                                           	mov    edx,ecx
  4e6cb7:	29 c2                                           	sub    edx,eax
  4e6cb9:	85 d2                                           	test   edx,edx
  4e6cbb:	0f 85 8b 00 00 00                               	jne    4e6d4c <_ZN12KNpcTemplateD1Ev@@Base+0xe5a2>
  4e6cc1:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4e6cc5:	8b 80 a0 03 00 00                               	mov    eax,DWORD PTR [rax+0x3a0]
  4e6ccb:	8d 50 ff                                        	lea    edx,[rax-0x1]
  4e6cce:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4e6cd2:	89 90 a0 03 00 00                               	mov    DWORD PTR [rax+0x3a0],edx
  4e6cd8:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4e6cdc:	8b 80 a0 03 00 00                               	mov    eax,DWORD PTR [rax+0x3a0]
  4e6ce2:	85 c0                                           	test   eax,eax
  4e6ce4:	75 10                                           	jne    4e6cf6 <_ZN12KNpcTemplateD1Ev@@Base+0xe54c>
  4e6ce6:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4e6cea:	c7 80 fc 02 00 00 ff ff ff ff                   	mov    DWORD PTR [rax+0x2fc],0xffffffff
  4e6cf4:	eb 56                                           	jmp    4e6d4c <_ZN12KNpcTemplateD1Ev@@Base+0xe5a2>
  4e6cf6:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4e6cfa:	8b 80 a0 03 00 00                               	mov    eax,DWORD PTR [rax+0x3a0]
  4e6d00:	3d 58 02 00 00                                  	cmp    eax,0x258
  4e6d05:	75 45                                           	jne    4e6d4c <_ZN12KNpcTemplateD1Ev@@Base+0xe5a2>
  4e6d07:	48 8b 05 b2 64 9a 01                            	mov    rax,QWORD PTR [rip+0x19a64b2]        # 1e8d1c0 <g_strTable@@Base-0x2a77220>
  4e6d0e:	48 8d 80 00 41 01 00                            	lea    rax,[rax+0x14100]
  4e6d15:	48 89 c7                                        	mov    rdi,rax
  4e6d18:	e8 bb 46 f6 ff                                  	call   44b3d8 <strlen@plt>
  4e6d1d:	89 c1                                           	mov    ecx,eax
  4e6d1f:	48 8b 05 9a 64 9a 01                            	mov    rax,QWORD PTR [rip+0x19a649a]        # 1e8d1c0 <g_strTable@@Base-0x2a77220>
  4e6d26:	48 8d 90 00 41 01 00                            	lea    rdx,[rax+0x14100]
  4e6d2d:	48 8b 05 8c 64 9a 01                            	mov    rax,QWORD PTR [rip+0x19a648c]        # 1e8d1c0 <g_strTable@@Base-0x2a77220>
  4e6d34:	48 8d 98 00 b5 02 00                            	lea    rbx,[rax+0x2b500]
  4e6d3b:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4e6d3f:	8b 40 0c                                        	mov    eax,DWORD PTR [rax+0xc]
  4e6d42:	48 89 de                                        	mov    rsi,rbx
  4e6d45:	89 c7                                           	mov    edi,eax
  4e6d47:	e8 20 d0 21 00                                  	call   703d6c <_ZN8KBuySellD1Ev@@Base+0x7a22>
  4e6d4c:	48 83 c4 18                                     	add    rsp,0x18
  4e6d50:	5b                                              	pop    rbx
  4e6d51:	c9                                              	leave
  4e6d52:	c3                                              	ret
