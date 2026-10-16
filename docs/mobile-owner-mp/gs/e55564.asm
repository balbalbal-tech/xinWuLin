
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000e55564 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x49ce0>:
  e55564:	55                                              	push   rbp
  e55565:	48 89 e5                                        	mov    rbp,rsp
  e55568:	48 83 ec 30                                     	sub    rsp,0x30
  e5556c:	48 89 7d d8                                     	mov    QWORD PTR [rbp-0x28],rdi
  e55570:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  e55574:	48 89 c7                                        	mov    rdi,rax
  e55577:	e8 ee fc fd ff                                  	call   e3526a <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x299e6>
  e5557c:	89 45 ec                                        	mov    DWORD PTR [rbp-0x14],eax
  e5557f:	83 7d ec 00                                     	cmp    DWORD PTR [rbp-0x14],0x0
  e55583:	7e 09                                           	jle    e5558e <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x49d0a>
  e55585:	81 7d ec 07 07 00 00                            	cmp    DWORD PTR [rbp-0x14],0x707
  e5558c:	7e 16                                           	jle    e555a4 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x49d20>
  e5558e:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  e55592:	48 89 c7                                        	mov    rdi,rax
  e55595:	e8 18 04 13 00                                  	call   f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>
  e5559a:	b8 01 00 00 00                                  	mov    eax,0x1
  e5559f:	e9 a5 00 00 00                                  	jmp    e55649 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x49dc5>
  e555a4:	48 8b 05 1d 8f 03 01                            	mov    rax,QWORD PTR [rip+0x1038f1d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e555ab:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  e555b2:	8b 55 ec                                        	mov    edx,DWORD PTR [rbp-0x14]
  e555b5:	89 d6                                           	mov    esi,edx
  e555b7:	48 89 c7                                        	mov    rdi,rax
  e555ba:	e8 7d f9 67 ff                                  	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  e555bf:	48 89 45 f0                                     	mov    QWORD PTR [rbp-0x10],rax
  e555c3:	48 83 7d f0 00                                  	cmp    QWORD PTR [rbp-0x10],0x0
  e555c8:	75 13                                           	jne    e555dd <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x49d59>
  e555ca:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  e555ce:	48 89 c7                                        	mov    rdi,rax
  e555d1:	e8 dc 03 13 00                                  	call   f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>
  e555d6:	b8 01 00 00 00                                  	mov    eax,0x1
  e555db:	eb 6c                                           	jmp    e55649 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x49dc5>
  e555dd:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  e555e1:	8b 90 78 01 00 00                               	mov    edx,DWORD PTR [rax+0x178]
  e555e7:	48 8b 05 da 8e 03 01                            	mov    rax,QWORD PTR [rip+0x1038eda]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e555ee:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  e555f5:	89 d6                                           	mov    esi,edx
  e555f7:	48 89 c7                                        	mov    rdi,rax
  e555fa:	e8 2f 5e 66 ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  e555ff:	48 89 45 f8                                     	mov    QWORD PTR [rbp-0x8],rax
  e55603:	48 83 7d f8 00                                  	cmp    QWORD PTR [rbp-0x8],0x0
  e55608:	75 13                                           	jne    e5561d <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x49d99>
  e5560a:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  e5560e:	48 89 c7                                        	mov    rdi,rax
  e55611:	e8 9c 03 13 00                                  	call   f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>
  e55616:	b8 01 00 00 00                                  	mov    eax,0x1
  e5561b:	eb 2c                                           	jmp    e55649 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x49dc5>
  e5561d:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  e55621:	48 05 c0 01 00 00                               	add    rax,0x1c0
  e55627:	be 0f 00 00 00                                  	mov    esi,0xf
  e5562c:	48 89 c7                                        	mov    rdi,rax
  e5562f:	e8 06 f2 67 ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  e55634:	f2 0f 2a c0                                     	cvtsi2sd xmm0,eax
  e55638:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  e5563c:	48 89 c7                                        	mov    rdi,rax
  e5563f:	e8 c0 03 13 00                                  	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e55644:	b8 01 00 00 00                                  	mov    eax,0x1
  e55649:	c9                                              	leave
  e5564a:	c3                                              	ret
