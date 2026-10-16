
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000e3de75 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x325f1>:
  e3de75:	55                                              	push   rbp
  e3de76:	48 89 e5                                        	mov    rbp,rsp
  e3de79:	53                                              	push   rbx
  e3de7a:	48 83 ec 38                                     	sub    rsp,0x38
  e3de7e:	48 89 7d c8                                     	mov    QWORD PTR [rbp-0x38],rdi
  e3de82:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  e3de86:	48 89 c7                                        	mov    rdi,rax
  e3de89:	e8 dc 73 ff ff                                  	call   e3526a <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x299e6>
  e3de8e:	89 45 d8                                        	mov    DWORD PTR [rbp-0x28],eax
  e3de91:	83 7d d8 00                                     	cmp    DWORD PTR [rbp-0x28],0x0
  e3de95:	7e 09                                           	jle    e3dea0 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3261c>
  e3de97:	81 7d d8 07 07 00 00                            	cmp    DWORD PTR [rbp-0x28],0x707
  e3de9e:	7e 0a                                           	jle    e3deaa <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x32626>
  e3dea0:	b8 00 00 00 00                                  	mov    eax,0x0
  e3dea5:	e9 a6 00 00 00                                  	jmp    e3df50 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x326cc>
  e3deaa:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  e3deae:	be 01 00 00 00                                  	mov    esi,0x1
  e3deb3:	48 89 c7                                        	mov    rdi,rax
  e3deb6:	e8 df 77 14 00                                  	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  e3debb:	f2 0f 2c c0                                     	cvttsd2si eax,xmm0
  e3debf:	89 45 dc                                        	mov    DWORD PTR [rbp-0x24],eax
  e3dec2:	48 8b 05 ff 05 05 01                            	mov    rax,QWORD PTR [rip+0x10505ff]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e3dec9:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  e3ded0:	8b 55 d8                                        	mov    edx,DWORD PTR [rbp-0x28]
  e3ded3:	89 d6                                           	mov    esi,edx
  e3ded5:	48 89 c7                                        	mov    rdi,rax
  e3ded8:	e8 5f 70 69 ff                                  	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  e3dedd:	48 89 45 e0                                     	mov    QWORD PTR [rbp-0x20],rax
  e3dee1:	48 83 7d e0 00                                  	cmp    QWORD PTR [rbp-0x20],0x0
  e3dee6:	74 63                                           	je     e3df4b <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x326c7>
  e3dee8:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  e3deec:	8b 90 78 01 00 00                               	mov    edx,DWORD PTR [rax+0x178]
  e3def2:	48 8b 05 cf 05 05 01                            	mov    rax,QWORD PTR [rip+0x10505cf]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e3def9:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  e3df00:	89 d6                                           	mov    esi,edx
  e3df02:	48 89 c7                                        	mov    rdi,rax
  e3df05:	e8 24 d5 67 ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  e3df0a:	48 89 45 e8                                     	mov    QWORD PTR [rbp-0x18],rax
  e3df0e:	48 83 7d e8 00                                  	cmp    QWORD PTR [rbp-0x18],0x0
  e3df13:	74 36                                           	je     e3df4b <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x326c7>
  e3df15:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  e3df19:	48 05 c0 01 00 00                               	add    rax,0x1c0
  e3df1f:	be 10 00 00 00                                  	mov    esi,0x10
  e3df24:	48 89 c7                                        	mov    rdi,rax
  e3df27:	e8 0e 69 69 ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  e3df2c:	48 8b 55 e8                                     	mov    rdx,QWORD PTR [rbp-0x18]
  e3df30:	48 8d 9a c0 01 00 00                            	lea    rbx,[rdx+0x1c0]
  e3df37:	b9 00 00 00 00                                  	mov    ecx,0x0
  e3df3c:	89 c2                                           	mov    edx,eax
  e3df3e:	be 11 00 00 00                                  	mov    esi,0x11
  e3df43:	48 89 df                                        	mov    rdi,rbx
  e3df46:	e8 95 cc 7c ff                                  	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  e3df4b:	b8 00 00 00 00                                  	mov    eax,0x0
  e3df50:	48 83 c4 38                                     	add    rsp,0x38
  e3df54:	5b                                              	pop    rbx
  e3df55:	c9                                              	leave
  e3df56:	c3                                              	ret
