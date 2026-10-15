
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004ca520 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb4a6>:
  4ca520:	55                                              	push   rbp
  4ca521:	48 89 e5                                        	mov    rbp,rsp
  4ca524:	53                                              	push   rbx
  4ca525:	48 83 ec 48                                     	sub    rsp,0x48
  4ca529:	48 89 7d b8                                     	mov    QWORD PTR [rbp-0x48],rdi
  4ca52d:	89 75 b4                                        	mov    DWORD PTR [rbp-0x4c],esi
  4ca530:	83 7d b4 00                                     	cmp    DWORD PTR [rbp-0x4c],0x0
  4ca534:	7f 0d                                           	jg     4ca543 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb4c9>
  4ca536:	81 7d b4 07 07 00 00                            	cmp    DWORD PTR [rbp-0x4c],0x707
  4ca53d:	0f 8f a3 02 00 00                               	jg     4ca7e6 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb76c>
  4ca543:	48 8b 05 7e 3f 9c 01                            	mov    rax,QWORD PTR [rip+0x19c3f7e]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4ca54a:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  4ca551:	8b 55 b4                                        	mov    edx,DWORD PTR [rbp-0x4c]
  4ca554:	89 d6                                           	mov    esi,edx
  4ca556:	48 89 c7                                        	mov    rdi,rax
  4ca559:	e8 de a9 00 00                                  	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  4ca55e:	48 89 45 d8                                     	mov    QWORD PTR [rbp-0x28],rax
  4ca562:	48 83 7d d8 00                                  	cmp    QWORD PTR [rbp-0x28],0x0
  4ca567:	74 0e                                           	je     4ca577 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb4fd>
  4ca569:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  4ca56d:	8b 80 78 01 00 00                               	mov    eax,DWORD PTR [rax+0x178]
  4ca573:	85 c0                                           	test   eax,eax
  4ca575:	7f 1b                                           	jg     4ca592 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb518>
  4ca577:	48 8d 35 da 73 e9 00                            	lea    rsi,[rip+0xe973da]        # 1361958 <IID_IUnknown@@Base+0x4358>
  4ca57e:	bf 06 00 00 00                                  	mov    edi,0x6
  4ca583:	b8 00 00 00 00                                  	mov    eax,0x0
  4ca588:	e8 0f 5d a9 00                                  	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  4ca58d:	e9 55 02 00 00                                  	jmp    4ca7e7 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb76d>
  4ca592:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  4ca596:	8b 90 78 01 00 00                               	mov    edx,DWORD PTR [rax+0x178]
  4ca59c:	48 8b 05 25 3f 9c 01                            	mov    rax,QWORD PTR [rip+0x19c3f25]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4ca5a3:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  4ca5aa:	89 d6                                           	mov    esi,edx
  4ca5ac:	48 89 c7                                        	mov    rdi,rax
  4ca5af:	e8 7a 0e ff ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  4ca5b4:	48 89 45 e0                                     	mov    QWORD PTR [rbp-0x20],rax
  4ca5b8:	48 83 7d e0 00                                  	cmp    QWORD PTR [rbp-0x20],0x0
  4ca5bd:	74 10                                           	je     4ca5cf <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb555>
  4ca5bf:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  4ca5c3:	48 89 c7                                        	mov    rdi,rax
  4ca5c6:	e8 3d f9 fe ff                                  	call   4b9f08 <Decrypt@@Base+0xc739>
  4ca5cb:	85 c0                                           	test   eax,eax
  4ca5cd:	7f 07                                           	jg     4ca5d6 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb55c>
  4ca5cf:	b8 01 00 00 00                                  	mov    eax,0x1
  4ca5d4:	eb 05                                           	jmp    4ca5db <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb561>
  4ca5d6:	b8 00 00 00 00                                  	mov    eax,0x0
  4ca5db:	84 c0                                           	test   al,al
  4ca5dd:	74 28                                           	je     4ca607 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb58d>
  4ca5df:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  4ca5e3:	48 05 80 03 00 00                               	add    rax,0x380
  4ca5e9:	48 89 c2                                        	mov    rdx,rax
  4ca5ec:	48 8d 35 a5 73 e9 00                            	lea    rsi,[rip+0xe973a5]        # 1361998 <IID_IUnknown@@Base+0x4398>
  4ca5f3:	bf 06 00 00 00                                  	mov    edi,0x6
  4ca5f8:	b8 00 00 00 00                                  	mov    eax,0x0
  4ca5fd:	e8 9a 5c a9 00                                  	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  4ca602:	e9 e0 01 00 00                                  	jmp    4ca7e7 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb76d>
  4ca607:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  4ca60b:	be 00 20 00 00                                  	mov    esi,0x2000
  4ca610:	48 89 c7                                        	mov    rdi,rax
  4ca613:	e8 a0 a3 00 00                                  	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  4ca618:	89 45 e8                                        	mov    DWORD PTR [rbp-0x18],eax
  4ca61b:	48 83 7d e0 00                                  	cmp    QWORD PTR [rbp-0x20],0x0
  4ca620:	74 5c                                           	je     4ca67e <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb604>
  4ca622:	83 7d e8 00                                     	cmp    DWORD PTR [rbp-0x18],0x0
  4ca626:	74 56                                           	je     4ca67e <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb604>
  4ca628:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  4ca62c:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  4ca62f:	83 f8 ff                                        	cmp    eax,0xffffffff
  4ca632:	74 4a                                           	je     4ca67e <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb604>
  4ca634:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  4ca638:	8b 40 7c                                        	mov    eax,DWORD PTR [rax+0x7c]
  4ca63b:	83 f8 ff                                        	cmp    eax,0xffffffff
  4ca63e:	74 3e                                           	je     4ca67e <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb604>
  4ca640:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  4ca644:	48 89 c7                                        	mov    rdi,rax
  4ca647:	e8 a8 28 01 00                                  	call   4dcef4 <_ZN12KNpcTemplateD1Ev@@Base+0x474a>
  4ca64c:	89 c2                                           	mov    edx,eax
  4ca64e:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  4ca652:	8b 40 7c                                        	mov    eax,DWORD PTR [rax+0x7c]
  4ca655:	48 8b 0d 0c 39 9c 01                            	mov    rcx,QWORD PTR [rip+0x19c390c]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  4ca65c:	48 8b 19                                        	mov    rbx,QWORD PTR [rcx]
  4ca65f:	48 8b 4d e0                                     	mov    rcx,QWORD PTR [rbp-0x20]
  4ca663:	8b 49 74                                        	mov    ecx,DWORD PTR [rcx+0x74]
  4ca666:	48 63 c9                                        	movsxd rcx,ecx
  4ca669:	48 69 c9 70 0c 00 00                            	imul   rcx,rcx,0xc70
  4ca670:	48 8d 0c 0b                                     	lea    rcx,[rbx+rcx*1]
  4ca674:	89 c6                                           	mov    esi,eax
  4ca676:	48 89 cf                                        	mov    rdi,rcx
  4ca679:	e8 82 34 21 00                                  	call   6ddb00 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x137f6>
  4ca67e:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  4ca682:	ba 01 00 00 00                                  	mov    edx,0x1
  4ca687:	48 89 c6                                        	mov    rsi,rax
  4ca68a:	48 8b 05 5f 16 9c 01                            	mov    rax,QWORD PTR [rip+0x19c165f]        # 1e8bcf0 <g_GestConvention@@Base-0x1974f30>
  4ca691:	48 89 c7                                        	mov    rdi,rax
  4ca694:	e8 29 f4 61 00                                  	call   ae9ac2 <_ZN15KGestConventionD1Ev@@Base+0x99c>
  4ca699:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  4ca69d:	be 00 00 00 00                                  	mov    esi,0x0
  4ca6a2:	48 89 c7                                        	mov    rdi,rax
  4ca6a5:	e8 88 93 01 00                                  	call   4e3a32 <_ZN12KNpcTemplateD1Ev@@Base+0xb288>
  4ca6aa:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  4ca6ae:	48 05 80 03 00 00                               	add    rax,0x380
  4ca6b4:	48 89 45 c8                                     	mov    QWORD PTR [rbp-0x38],rax
  4ca6b8:	48 8d 45 c8                                     	lea    rax,[rbp-0x38]
  4ca6bc:	48 89 c6                                        	mov    rsi,rax
  4ca6bf:	48 8b 05 02 3e 9c 01                            	mov    rax,QWORD PTR [rip+0x19c3e02]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4ca6c6:	48 8d b8 50 2c 17 00                            	lea    rdi,[rax+0x172c50]
  4ca6cd:	e8 18 aa 00 00                                  	call   4d50ea <_ZN9KBlueBossD1Ev@@Base+0x604>
  4ca6d2:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  4ca6d6:	48 05 98 01 00 00                               	add    rax,0x198
  4ca6dc:	48 89 c6                                        	mov    rsi,rax
  4ca6df:	48 8b 05 e2 3d 9c 01                            	mov    rax,QWORD PTR [rip+0x19c3de2]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4ca6e6:	48 8d b8 b0 2c 17 00                            	lea    rdi,[rax+0x172cb0]
  4ca6ed:	e8 1e aa 00 00                                  	call   4d5110 <_ZN9KBlueBossD1Ev@@Base+0x62a>
  4ca6f2:	48 83 7d e0 00                                  	cmp    QWORD PTR [rbp-0x20],0x0
  4ca6f7:	74 28                                           	je     4ca721 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb6a7>
  4ca6f9:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  4ca6fd:	48 05 ac 00 00 00                               	add    rax,0xac
  4ca703:	48 89 45 d0                                     	mov    QWORD PTR [rbp-0x30],rax
  4ca707:	48 8d 45 d0                                     	lea    rax,[rbp-0x30]
  4ca70b:	48 89 c6                                        	mov    rsi,rax
  4ca70e:	48 8b 05 b3 3d 9c 01                            	mov    rax,QWORD PTR [rip+0x19c3db3]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4ca715:	48 8d b8 80 2c 17 00                            	lea    rdi,[rax+0x172c80]
  4ca71c:	e8 c9 a9 00 00                                  	call   4d50ea <_ZN9KBlueBossD1Ev@@Base+0x604>
  4ca721:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  4ca725:	0f b6 80 d4 02 00 00                            	movzx  eax,BYTE PTR [rax+0x2d4]
  4ca72c:	0f b6 c0                                        	movzx  eax,al
  4ca72f:	83 f8 01                                        	cmp    eax,0x1
  4ca732:	74 07                                           	je     4ca73b <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb6c1>
  4ca734:	83 f8 02                                        	cmp    eax,0x2
  4ca737:	74 1b                                           	je     4ca754 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb6da>
  4ca739:	eb 30                                           	jmp    4ca76b <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb6f1>
  4ca73b:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  4ca73f:	8b 80 70 a8 12 00                               	mov    eax,DWORD PTR [rax+0x12a870]
  4ca745:	8d 50 ff                                        	lea    edx,[rax-0x1]
  4ca748:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  4ca74c:	89 90 70 a8 12 00                               	mov    DWORD PTR [rax+0x12a870],edx
  4ca752:	eb 17                                           	jmp    4ca76b <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb6f1>
  4ca754:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  4ca758:	8b 80 74 a8 12 00                               	mov    eax,DWORD PTR [rax+0x12a874]
  4ca75e:	8d 50 ff                                        	lea    edx,[rax-0x1]
  4ca761:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  4ca765:	89 90 74 a8 12 00                               	mov    DWORD PTR [rax+0x12a874],edx
  4ca76b:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  4ca76f:	48 8d 90 ac 00 00 00                            	lea    rdx,[rax+0xac]
  4ca776:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  4ca77a:	48 05 80 03 00 00                               	add    rax,0x380
  4ca780:	48 89 d1                                        	mov    rcx,rdx
  4ca783:	48 89 c2                                        	mov    rdx,rax
  4ca786:	48 8d 35 4b 72 e9 00                            	lea    rsi,[rip+0xe9724b]        # 13619d8 <IID_IUnknown@@Base+0x43d8>
  4ca78d:	bf 06 00 00 00                                  	mov    edi,0x6
  4ca792:	b8 00 00 00 00                                  	mov    eax,0x0
  4ca797:	e8 00 5b a9 00                                  	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  4ca79c:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  4ca7a0:	8b 80 78 01 00 00                               	mov    eax,DWORD PTR [rax+0x178]
  4ca7a6:	89 45 ec                                        	mov    DWORD PTR [rbp-0x14],eax
  4ca7a9:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  4ca7ad:	48 89 c7                                        	mov    rdi,rax
  4ca7b0:	e8 29 0e 01 00                                  	call   4db5de <_ZN12KNpcTemplateD1Ev@@Base+0x2e34>
  4ca7b5:	48 8b 05 0c 3d 9c 01                            	mov    rax,QWORD PTR [rip+0x19c3d0c]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4ca7bc:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  4ca7c3:	8b 55 b4                                        	mov    edx,DWORD PTR [rbp-0x4c]
  4ca7c6:	89 d6                                           	mov    esi,edx
  4ca7c8:	48 89 c7                                        	mov    rdi,rax
  4ca7cb:	e8 66 a9 00 00                                  	call   4d5136 <_ZN9KBlueBossD1Ev@@Base+0x650>
  4ca7d0:	8b 55 e8                                        	mov    edx,DWORD PTR [rbp-0x18]
  4ca7d3:	8b 4d ec                                        	mov    ecx,DWORD PTR [rbp-0x14]
  4ca7d6:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  4ca7da:	89 ce                                           	mov    esi,ecx
  4ca7dc:	48 89 c7                                        	mov    rdi,rax
  4ca7df:	e8 40 fb ff ff                                  	call   4ca324 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb2aa>
  4ca7e4:	eb 01                                           	jmp    4ca7e7 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb76d>
  4ca7e6:	90                                              	nop
  4ca7e7:	48 83 c4 48                                     	add    rsp,0x48
  4ca7eb:	5b                                              	pop    rbx
  4ca7ec:	c9                                              	leave
  4ca7ed:	c3                                              	ret
