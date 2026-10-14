
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000067b924 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x772>:
  67b924:	55                                              	push   rbp
  67b925:	48 89 e5                                        	mov    rbp,rsp
  67b928:	53                                              	push   rbx
  67b929:	48 83 ec 48                                     	sub    rsp,0x48
  67b92d:	48 89 7d d8                                     	mov    QWORD PTR [rbp-0x28],rdi
  67b931:	89 75 d4                                        	mov    DWORD PTR [rbp-0x2c],esi
  67b934:	48 89 55 c8                                     	mov    QWORD PTR [rbp-0x38],rdx
  67b938:	89 4d c4                                        	mov    DWORD PTR [rbp-0x3c],ecx
  67b93b:	4c 89 45 b8                                     	mov    QWORD PTR [rbp-0x48],r8
  67b93f:	4c 89 4d b0                                     	mov    QWORD PTR [rbp-0x50],r9
  67b943:	8b 5d c4                                        	mov    ebx,DWORD PTR [rbp-0x3c]
  67b946:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  67b94a:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  67b94d:	48 8b 48 08                                     	mov    rcx,QWORD PTR [rax+0x8]
  67b951:	8b 45 d4                                        	mov    eax,DWORD PTR [rbp-0x2c]
  67b954:	41 89 d8                                        	mov    r8d,ebx
  67b957:	89 c6                                           	mov    esi,eax
  67b959:	48 8b 05 88 10 81 01                            	mov    rax,QWORD PTR [rip+0x1811088]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  67b960:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  67b967:	e8 4c ce fc ff                                  	call   6487b8 <_ZN11KResListSvrD1Ev@@Base+0x1e608>
  67b96c:	89 45 e4                                        	mov    DWORD PTR [rbp-0x1c],eax
  67b96f:	83 7d e4 00                                     	cmp    DWORD PTR [rbp-0x1c],0x0
  67b973:	7e 6a                                           	jle    67b9df <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x82d>
  67b975:	48 83 7d b8 00                                  	cmp    QWORD PTR [rbp-0x48],0x0
  67b97a:	74 49                                           	je     67b9c5 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x813>
  67b97c:	48 8b 05 45 2b 81 01                            	mov    rax,QWORD PTR [rip+0x1812b45]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67b983:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  67b98a:	8b 55 e4                                        	mov    edx,DWORD PTR [rbp-0x1c]
  67b98d:	89 d6                                           	mov    esi,edx
  67b98f:	48 89 c7                                        	mov    rdi,rax
  67b992:	e8 a5 95 e5 ff                                  	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  67b997:	48 89 45 e8                                     	mov    QWORD PTR [rbp-0x18],rax
  67b99b:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  67b99f:	8b 90 98 01 00 00                               	mov    edx,DWORD PTR [rax+0x198]
  67b9a5:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  67b9a9:	89 10                                           	mov    DWORD PTR [rax],edx
  67b9ab:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  67b9af:	48 8d 90 50 03 00 00                            	lea    rdx,[rax+0x350]
  67b9b6:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  67b9ba:	48 89 c6                                        	mov    rsi,rax
  67b9bd:	48 89 d7                                        	mov    rdi,rdx
  67b9c0:	e8 43 00 dd ff                                  	call   44ba08 <_ZNSsaSERKSs@plt>
  67b9c5:	8b 45 e4                                        	mov    eax,DWORD PTR [rbp-0x1c]
  67b9c8:	89 c6                                           	mov    esi,eax
  67b9ca:	48 8b 05 f7 2a 81 01                            	mov    rax,QWORD PTR [rip+0x1812af7]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67b9d1:	48 8d 78 28                                     	lea    rdi,[rax+0x28]
  67b9d5:	e8 e0 03 e5 ff                                  	call   4cbdba <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xcd40>
  67b9da:	8b 45 e4                                        	mov    eax,DWORD PTR [rbp-0x1c]
  67b9dd:	eb 05                                           	jmp    67b9e4 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x832>
  67b9df:	b8 00 00 00 00                                  	mov    eax,0x0
  67b9e4:	48 83 c4 48                                     	add    rsp,0x48
  67b9e8:	5b                                              	pop    rbx
  67b9e9:	c9                                              	leave
  67b9ea:	c3                                              	ret
