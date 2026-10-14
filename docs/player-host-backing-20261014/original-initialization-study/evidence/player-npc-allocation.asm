
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004cb2f2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xc278>:
  4cb2f2:	55                                              	push   rbp
  4cb2f3:	48 89 e5                                        	mov    rbp,rsp
  4cb2f6:	53                                              	push   rbx
  4cb2f7:	48 83 ec 78                                     	sub    rsp,0x78
  4cb2fb:	48 89 7d b8                                     	mov    QWORD PTR [rbp-0x48],rdi
  4cb2ff:	48 89 f1                                        	mov    rcx,rsi
  4cb302:	48 89 d0                                        	mov    rax,rdx
  4cb305:	48 89 4d a8                                     	mov    QWORD PTR [rbp-0x58],rcx
  4cb309:	48 89 45 b0                                     	mov    QWORD PTR [rbp-0x50],rax
  4cb30d:	48 8b 05 b4 31 9c 01                            	mov    rax,QWORD PTR [rip+0x19c31b4]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4cb314:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  4cb31b:	48 8d 55 c0                                     	lea    rdx,[rbp-0x40]
  4cb31f:	48 89 d6                                        	mov    rsi,rdx
  4cb322:	48 89 c7                                        	mov    rdi,rax
  4cb325:	e8 a8 9f 00 00                                  	call   4d52d2 <_ZN9KBlueBossD1Ev@@Base+0x7ec>
  4cb32a:	89 45 d4                                        	mov    DWORD PTR [rbp-0x2c],eax
  4cb32d:	83 7d d4 00                                     	cmp    DWORD PTR [rbp-0x2c],0x0
  4cb331:	75 38                                           	jne    4cb36b <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xc2f1>
  4cb333:	48 8b 05 8e 31 9c 01                            	mov    rax,QWORD PTR [rip+0x19c318e]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4cb33a:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  4cb341:	48 89 c7                                        	mov    rdi,rax
  4cb344:	e8 e5 9f 00 00                                  	call   4d532e <_ZN9KBlueBossD1Ev@@Base+0x848>
  4cb349:	89 c2                                           	mov    edx,eax
  4cb34b:	48 8d 35 2e 67 e9 00                            	lea    rsi,[rip+0xe9672e]        # 1361a80 <IID_IUnknown@@Base+0x4480>
  4cb352:	bf 04 00 00 00                                  	mov    edi,0x4
  4cb357:	b8 00 00 00 00                                  	mov    eax,0x0
  4cb35c:	e8 3b 4f a9 00                                  	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  4cb361:	b8 00 00 00 00                                  	mov    eax,0x0
  4cb366:	e9 77 02 00 00                                  	jmp    4cb5e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xc568>
  4cb36b:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  4cb36f:	48 89 c7                                        	mov    rdi,rax
  4cb372:	e8 5f f9 00 00                                  	call   4dacd6 <_ZN12KNpcTemplateD1Ev@@Base+0x252c>
  4cb377:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  4cb37b:	8b 55 d4                                        	mov    edx,DWORD PTR [rbp-0x2c]
  4cb37e:	89 d6                                           	mov    esi,edx
  4cb380:	48 89 c7                                        	mov    rdi,rax
  4cb383:	e8 7e 1b 01 00                                  	call   4dcf06 <_ZN12KNpcTemplateD1Ev@@Base+0x475c>
  4cb388:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  4cb38c:	48 8b 55 a8                                     	mov    rdx,QWORD PTR [rbp-0x58]
  4cb390:	48 89 90 88 01 00 00                            	mov    QWORD PTR [rax+0x188],rdx
  4cb397:	48 8b 55 b0                                     	mov    rdx,QWORD PTR [rbp-0x50]
  4cb39b:	48 89 90 90 01 00 00                            	mov    QWORD PTR [rax+0x190],rdx
  4cb3a2:	c7 45 d8 ff ff ff ff                            	mov    DWORD PTR [rbp-0x28],0xffffffff
  4cb3a9:	c7 45 dc 01 00 00 00                            	mov    DWORD PTR [rbp-0x24],0x1
  4cb3b0:	c7 45 e0 00 00 00 00                            	mov    DWORD PTR [rbp-0x20],0x0
  4cb3b7:	8b 5d d8                                        	mov    ebx,DWORD PTR [rbp-0x28]
  4cb3ba:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  4cb3be:	c7 44 24 10 10 00 00 00                         	mov    DWORD PTR [rsp+0x10],0x10
  4cb3c6:	c7 44 24 08 00 00 00 00                         	mov    DWORD PTR [rsp+0x8],0x0
  4cb3ce:	c7 04 24 00 00 00 00                            	mov    DWORD PTR [rsp],0x0
  4cb3d5:	41 b9 ff ff ff ff                               	mov    r9d,0xffffffff
  4cb3db:	41 b8 ff ff ff ff                               	mov    r8d,0xffffffff
  4cb3e1:	b9 ff ff ff ff                                  	mov    ecx,0xffffffff
  4cb3e6:	ba ff ff ff ff                                  	mov    edx,0xffffffff
  4cb3eb:	89 de                                           	mov    esi,ebx
  4cb3ed:	48 89 c7                                        	mov    rdi,rax
  4cb3f0:	e8 01 f6 ff ff                                  	call   4ca9f6 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb97c>
  4cb3f5:	48 89 45 c8                                     	mov    QWORD PTR [rbp-0x38],rax
  4cb3f9:	48 83 7d c8 00                                  	cmp    QWORD PTR [rbp-0x38],0x0
  4cb3fe:	0f 84 54 01 00 00                               	je     4cb558 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xc4de>
  4cb404:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4cb408:	48 89 c7                                        	mov    rdi,rax
  4cb40b:	e8 ba ea fe ff                                  	call   4b9eca <Decrypt@@Base+0xc6fb>
  4cb410:	89 c2                                           	mov    edx,eax
  4cb412:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  4cb416:	89 d6                                           	mov    esi,edx
  4cb418:	48 89 c7                                        	mov    rdi,rax
  4cb41b:	e8 58 94 00 00                                  	call   4d4878 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157fe>
  4cb420:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4cb424:	ba 01 00 00 00                                  	mov    edx,0x1
  4cb429:	be 02 00 00 00                                  	mov    esi,0x2
  4cb42e:	48 89 c7                                        	mov    rdi,rax
  4cb431:	e8 08 48 13 00                                  	call   5ffc3e <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6aa>
  4cb436:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  4cb43a:	48 89 c7                                        	mov    rdi,rax
  4cb43d:	e8 b2 1a 01 00                                  	call   4dcef4 <_ZN12KNpcTemplateD1Ev@@Base+0x474a>
  4cb442:	89 c2                                           	mov    edx,eax
  4cb444:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4cb448:	89 d6                                           	mov    esi,edx
  4cb44a:	48 89 c7                                        	mov    rdi,rax
  4cb44d:	e8 50 94 00 00                                  	call   4d48a2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15828>
  4cb452:	48 8b 5d c0                                     	mov    rbx,QWORD PTR [rbp-0x40]
  4cb456:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4cb45a:	48 89 c7                                        	mov    rdi,rax
  4cb45d:	e8 5a 94 00 00                                  	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  4cb462:	89 83 78 01 00 00                               	mov    DWORD PTR [rbx+0x178],eax
  4cb468:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  4cb46c:	48 8b 55 c8                                     	mov    rdx,QWORD PTR [rbp-0x38]
  4cb470:	48 89 90 80 01 00 00                            	mov    QWORD PTR [rax+0x180],rdx
  4cb477:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4cb47b:	ba 01 00 00 00                                  	mov    edx,0x1
  4cb480:	be 00 02 00 00                                  	mov    esi,0x200
  4cb485:	48 89 c7                                        	mov    rdi,rax
  4cb488:	e8 b1 47 13 00                                  	call   5ffc3e <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6aa>
  4cb48d:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4cb491:	c7 80 5c 01 00 00 05 00 00 00                   	mov    DWORD PTR [rax+0x15c],0x5
  4cb49b:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4cb49f:	66 c7 80 94 01 00 00 00 00                      	mov    WORD PTR [rax+0x194],0x0
  4cb4a8:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4cb4ac:	66 c7 80 96 01 00 00 00 00                      	mov    WORD PTR [rax+0x196],0x0
  4cb4b5:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4cb4b9:	66 c7 80 a0 01 00 00 00 00                      	mov    WORD PTR [rax+0x1a0],0x0
  4cb4c2:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4cb4c6:	c6 80 a2 01 00 00 00                            	mov    BYTE PTR [rax+0x1a2],0x0
  4cb4cd:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4cb4d1:	66 c7 80 98 01 00 00 00 00                      	mov    WORD PTR [rax+0x198],0x0
  4cb4da:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4cb4de:	66 c7 80 9a 01 00 00 00 00                      	mov    WORD PTR [rax+0x19a],0x0
  4cb4e7:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4cb4eb:	66 c7 80 9c 01 00 00 00 00                      	mov    WORD PTR [rax+0x19c],0x0
  4cb4f4:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4cb4f8:	66 c7 80 9e 01 00 00 00 00                      	mov    WORD PTR [rax+0x19e],0x0
  4cb501:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4cb505:	66 c7 80 a4 01 00 00 00 00                      	mov    WORD PTR [rax+0x1a4],0x0
  4cb50e:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4cb512:	c6 80 b7 01 00 00 00                            	mov    BYTE PTR [rax+0x1b7],0x0
  4cb519:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4cb51d:	c6 80 b6 01 00 00 00                            	mov    BYTE PTR [rax+0x1b6],0x0
  4cb524:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4cb528:	66 c7 80 b8 01 00 00 00 00                      	mov    WORD PTR [rax+0x1b8],0x0
  4cb531:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  4cb534:	89 c2                                           	mov    edx,eax
  4cb536:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4cb53a:	88 90 d1 00 00 00                               	mov    BYTE PTR [rax+0xd1],dl
  4cb540:	8b 45 e0                                        	mov    eax,DWORD PTR [rbp-0x20]
  4cb543:	89 c2                                           	mov    edx,eax
  4cb545:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4cb549:	88 90 d0 00 00 00                               	mov    BYTE PTR [rax+0xd0],dl
  4cb54f:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  4cb553:	e9 8a 00 00 00                                  	jmp    4cb5e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xc568>
  4cb558:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  4cb55c:	48 89 c7                                        	mov    rdi,rax
  4cb55f:	e8 90 19 01 00                                  	call   4dcef4 <_ZN12KNpcTemplateD1Ev@@Base+0x474a>
  4cb564:	89 45 e4                                        	mov    DWORD PTR [rbp-0x1c],eax
  4cb567:	8b 45 d8                                        	mov    eax,DWORD PTR [rbp-0x28]
  4cb56a:	89 c6                                           	mov    esi,eax
  4cb56c:	48 8b 05 3d 1a 9c 01                            	mov    rax,QWORD PTR [rip+0x19c1a3d]        # 1e8cfb0 <g_NpcTemplate@@Base-0x2c58d0>
  4cb573:	48 89 c7                                        	mov    rdi,rax
  4cb576:	e8 ef cb 12 00                                  	call   5f816a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc689c>
  4cb57b:	48 89 45 e8                                     	mov    QWORD PTR [rbp-0x18],rax
  4cb57f:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4cb583:	48 8d 58 04                                     	lea    rbx,[rax+0x4]
  4cb587:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  4cb58b:	48 8d 90 80 03 00 00                            	lea    rdx,[rax+0x380]
  4cb592:	8b 4d e4                                        	mov    ecx,DWORD PTR [rbp-0x1c]
  4cb595:	8b 45 d8                                        	mov    eax,DWORD PTR [rbp-0x28]
  4cb598:	41 89 c9                                        	mov    r9d,ecx
  4cb59b:	49 89 d8                                        	mov    r8,rbx
  4cb59e:	89 c1                                           	mov    ecx,eax
  4cb5a0:	48 8d 35 09 65 e9 00                            	lea    rsi,[rip+0xe96509]        # 1361ab0 <IID_IUnknown@@Base+0x44b0>
  4cb5a7:	bf 06 00 00 00                                  	mov    edi,0x6
  4cb5ac:	b8 00 00 00 00                                  	mov    eax,0x0
  4cb5b1:	e8 e6 4c a9 00                                  	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  4cb5b6:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  4cb5ba:	48 89 c7                                        	mov    rdi,rax
  4cb5bd:	e8 1c 00 01 00                                  	call   4db5de <_ZN12KNpcTemplateD1Ev@@Base+0x2e34>
  4cb5c2:	48 8b 05 ff 2e 9c 01                            	mov    rax,QWORD PTR [rip+0x19c2eff]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4cb5c9:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  4cb5d0:	8b 55 e4                                        	mov    edx,DWORD PTR [rbp-0x1c]
  4cb5d3:	89 d6                                           	mov    esi,edx
  4cb5d5:	48 89 c7                                        	mov    rdi,rax
  4cb5d8:	e8 59 9b 00 00                                  	call   4d5136 <_ZN9KBlueBossD1Ev@@Base+0x650>
  4cb5dd:	b8 00 00 00 00                                  	mov    eax,0x0
  4cb5e2:	48 83 c4 78                                     	add    rsp,0x78
  4cb5e6:	5b                                              	pop    rbx
  4cb5e7:	c9                                              	leave
  4cb5e8:	c3                                              	ret
