
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000e552af <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x49a2b>:
  e552af:	55                                              	push   rbp
  e552b0:	48 89 e5                                        	mov    rbp,rsp
  e552b3:	48 83 ec 30                                     	sub    rsp,0x30
  e552b7:	48 89 7d d8                                     	mov    QWORD PTR [rbp-0x28],rdi
  e552bb:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  e552bf:	48 89 c7                                        	mov    rdi,rax
  e552c2:	e8 a3 ff fd ff                                  	call   e3526a <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x299e6>
  e552c7:	89 45 ec                                        	mov    DWORD PTR [rbp-0x14],eax
  e552ca:	83 7d ec 00                                     	cmp    DWORD PTR [rbp-0x14],0x0
  e552ce:	7e 09                                           	jle    e552d9 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x49a55>
  e552d0:	81 7d ec 07 07 00 00                            	cmp    DWORD PTR [rbp-0x14],0x707
  e552d7:	7e 16                                           	jle    e552ef <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x49a6b>
  e552d9:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  e552dd:	48 89 c7                                        	mov    rdi,rax
  e552e0:	e8 cd 06 13 00                                  	call   f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>
  e552e5:	b8 01 00 00 00                                  	mov    eax,0x1
  e552ea:	e9 a5 00 00 00                                  	jmp    e55394 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x49b10>
  e552ef:	48 8b 05 d2 91 03 01                            	mov    rax,QWORD PTR [rip+0x10391d2]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e552f6:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  e552fd:	8b 55 ec                                        	mov    edx,DWORD PTR [rbp-0x14]
  e55300:	89 d6                                           	mov    esi,edx
  e55302:	48 89 c7                                        	mov    rdi,rax
  e55305:	e8 32 fc 67 ff                                  	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  e5530a:	48 89 45 f0                                     	mov    QWORD PTR [rbp-0x10],rax
  e5530e:	48 83 7d f0 00                                  	cmp    QWORD PTR [rbp-0x10],0x0
  e55313:	75 13                                           	jne    e55328 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x49aa4>
  e55315:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  e55319:	48 89 c7                                        	mov    rdi,rax
  e5531c:	e8 91 06 13 00                                  	call   f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>
  e55321:	b8 01 00 00 00                                  	mov    eax,0x1
  e55326:	eb 6c                                           	jmp    e55394 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x49b10>
  e55328:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  e5532c:	8b 90 78 01 00 00                               	mov    edx,DWORD PTR [rax+0x178]
  e55332:	48 8b 05 8f 91 03 01                            	mov    rax,QWORD PTR [rip+0x103918f]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e55339:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  e55340:	89 d6                                           	mov    esi,edx
  e55342:	48 89 c7                                        	mov    rdi,rax
  e55345:	e8 e4 60 66 ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  e5534a:	48 89 45 f8                                     	mov    QWORD PTR [rbp-0x8],rax
  e5534e:	48 83 7d f8 00                                  	cmp    QWORD PTR [rbp-0x8],0x0
  e55353:	75 13                                           	jne    e55368 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x49ae4>
  e55355:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  e55359:	48 89 c7                                        	mov    rdi,rax
  e5535c:	e8 51 06 13 00                                  	call   f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>
  e55361:	b8 01 00 00 00                                  	mov    eax,0x1
  e55366:	eb 2c                                           	jmp    e55394 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x49b10>
  e55368:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  e5536c:	48 05 c0 01 00 00                               	add    rax,0x1c0
  e55372:	be 11 00 00 00                                  	mov    esi,0x11
  e55377:	48 89 c7                                        	mov    rdi,rax
  e5537a:	e8 bb f4 67 ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  e5537f:	f2 0f 2a c0                                     	cvtsi2sd xmm0,eax
  e55383:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  e55387:	48 89 c7                                        	mov    rdi,rax
  e5538a:	e8 75 06 13 00                                  	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e5538f:	b8 01 00 00 00                                  	mov    eax,0x1
  e55394:	c9                                              	leave
  e55395:	c3                                              	ret
