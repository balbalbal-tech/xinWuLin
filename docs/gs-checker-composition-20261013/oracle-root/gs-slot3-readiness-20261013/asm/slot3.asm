
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005302f8 <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base>:
  5302f8:	55                                              	push   rbp
  5302f9:	48 89 e5                                        	mov    rbp,rsp
  5302fc:	53                                              	push   rbx
  5302fd:	48 83 ec 28                                     	sub    rsp,0x28
  530301:	48 89 7d d8                                     	mov    QWORD PTR [rbp-0x28],rdi
  530305:	48 89 75 d0                                     	mov    QWORD PTR [rbp-0x30],rsi
  530309:	48 83 7d d0 00                                  	cmp    QWORD PTR [rbp-0x30],0x0
  53030e:	0f 84 c4 02 00 00                               	je     5305d8 <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0x2e0>
  530314:	48 c7 45 e8 00 00 00 00                         	mov    QWORD PTR [rbp-0x18],0x0
  53031c:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  530320:	48 89 c7                                        	mov    rdi,rax
  530323:	e8 c6 9b f8 ff                                  	call   4b9eee <Decrypt@@Base+0xc71f>
  530328:	85 c0                                           	test   eax,eax
  53032a:	0f 95 c0                                        	setne  al
  53032d:	84 c0                                           	test   al,al
  53032f:	74 10                                           	je     530341 <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0x49>
  530331:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  530335:	48 89 c7                                        	mov    rdi,rax
  530338:	e8 57 f8 0c 00                                  	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  53033d:	48 89 45 e8                                     	mov    QWORD PTR [rbp-0x18],rax
  530341:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  530345:	0f b7 80 e4 00 00 00                            	movzx  eax,WORD PTR [rax+0xe4]
  53034c:	0f bf d0                                        	movsx  edx,ax
  53034f:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  530353:	8b 80 14 18 00 00                               	mov    eax,DWORD PTR [rax+0x1814]
  530359:	39 c2                                           	cmp    edx,eax
  53035b:	74 28                                           	je     530385 <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0x8d>
  53035d:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  530361:	8b 90 14 18 00 00                               	mov    edx,DWORD PTR [rax+0x1814]
  530367:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  53036b:	be 2f 00 00 00                                  	mov    esi,0x2f
  530370:	48 89 c7                                        	mov    rdi,rax
  530373:	e8 d2 24 00 00                                  	call   53284a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf7c>
  530378:	85 c0                                           	test   eax,eax
  53037a:	0f 94 c0                                        	sete   al
  53037d:	84 c0                                           	test   al,al
  53037f:	0f 85 40 02 00 00                               	jne    5305c5 <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0x2cd>
  530385:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  530389:	0f b7 90 e6 00 00 00                            	movzx  edx,WORD PTR [rax+0xe6]
  530390:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  530394:	0f b7 80 18 18 00 00                            	movzx  eax,WORD PTR [rax+0x1818]
  53039b:	66 39 c2                                        	cmp    dx,ax
  53039e:	74 2c                                           	je     5303cc <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0xd4>
  5303a0:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  5303a4:	0f b7 80 18 18 00 00                            	movzx  eax,WORD PTR [rax+0x1818]
  5303ab:	0f bf d0                                        	movsx  edx,ax
  5303ae:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  5303b2:	be 30 00 00 00                                  	mov    esi,0x30
  5303b7:	48 89 c7                                        	mov    rdi,rax
  5303ba:	e8 8b 24 00 00                                  	call   53284a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf7c>
  5303bf:	85 c0                                           	test   eax,eax
  5303c1:	0f 94 c0                                        	sete   al
  5303c4:	84 c0                                           	test   al,al
  5303c6:	0f 85 fc 01 00 00                               	jne    5305c8 <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0x2d0>
  5303cc:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  5303d0:	0f b7 80 e8 00 00 00                            	movzx  eax,WORD PTR [rax+0xe8]
  5303d7:	0f bf d0                                        	movsx  edx,ax
  5303da:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  5303de:	8b 80 1c 18 00 00                               	mov    eax,DWORD PTR [rax+0x181c]
  5303e4:	39 c2                                           	cmp    edx,eax
  5303e6:	74 28                                           	je     530410 <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0x118>
  5303e8:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  5303ec:	8b 90 1c 18 00 00                               	mov    edx,DWORD PTR [rax+0x181c]
  5303f2:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  5303f6:	be 31 00 00 00                                  	mov    esi,0x31
  5303fb:	48 89 c7                                        	mov    rdi,rax
  5303fe:	e8 47 24 00 00                                  	call   53284a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf7c>
  530403:	85 c0                                           	test   eax,eax
  530405:	0f 94 c0                                        	sete   al
  530408:	84 c0                                           	test   al,al
  53040a:	0f 85 bb 01 00 00                               	jne    5305cb <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0x2d3>
  530410:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  530414:	0f b7 90 ea 00 00 00                            	movzx  edx,WORD PTR [rax+0xea]
  53041b:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  53041f:	0f b7 80 20 18 00 00                            	movzx  eax,WORD PTR [rax+0x1820]
  530426:	66 39 c2                                        	cmp    dx,ax
  530429:	74 2c                                           	je     530457 <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0x15f>
  53042b:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  53042f:	0f b7 80 20 18 00 00                            	movzx  eax,WORD PTR [rax+0x1820]
  530436:	0f bf d0                                        	movsx  edx,ax
  530439:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  53043d:	be 32 00 00 00                                  	mov    esi,0x32
  530442:	48 89 c7                                        	mov    rdi,rax
  530445:	e8 00 24 00 00                                  	call   53284a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf7c>
  53044a:	85 c0                                           	test   eax,eax
  53044c:	0f 94 c0                                        	sete   al
  53044f:	84 c0                                           	test   al,al
  530451:	0f 85 77 01 00 00                               	jne    5305ce <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0x2d6>
  530457:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  53045b:	0f b7 90 ec 00 00 00                            	movzx  edx,WORD PTR [rax+0xec]
  530462:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  530466:	0f b7 80 22 18 00 00                            	movzx  eax,WORD PTR [rax+0x1822]
  53046d:	66 39 c2                                        	cmp    dx,ax
  530470:	74 2c                                           	je     53049e <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0x1a6>
  530472:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  530476:	0f b7 80 22 18 00 00                            	movzx  eax,WORD PTR [rax+0x1822]
  53047d:	0f bf d0                                        	movsx  edx,ax
  530480:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  530484:	be 33 00 00 00                                  	mov    esi,0x33
  530489:	48 89 c7                                        	mov    rdi,rax
  53048c:	e8 b9 23 00 00                                  	call   53284a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf7c>
  530491:	85 c0                                           	test   eax,eax
  530493:	0f 94 c0                                        	sete   al
  530496:	84 c0                                           	test   al,al
  530498:	0f 85 33 01 00 00                               	jne    5305d1 <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0x2d9>
  53049e:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  5304a2:	0f b7 80 ee 00 00 00                            	movzx  eax,WORD PTR [rax+0xee]
  5304a9:	0f bf d8                                        	movsx  ebx,ax
  5304ac:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  5304b0:	48 05 c0 01 00 00                               	add    rax,0x1c0
  5304b6:	be 2a 00 00 00                                  	mov    esi,0x2a
  5304bb:	48 89 c7                                        	mov    rdi,rax
  5304be:	e8 77 43 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5304c3:	39 c3                                           	cmp    ebx,eax
  5304c5:	0f 95 c0                                        	setne  al
  5304c8:	84 c0                                           	test   al,al
  5304ca:	74 37                                           	je     530503 <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0x20b>
  5304cc:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  5304d0:	48 05 c0 01 00 00                               	add    rax,0x1c0
  5304d6:	be 2a 00 00 00                                  	mov    esi,0x2a
  5304db:	48 89 c7                                        	mov    rdi,rax
  5304de:	e8 57 43 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5304e3:	89 c2                                           	mov    edx,eax
  5304e5:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  5304e9:	be 39 00 00 00                                  	mov    esi,0x39
  5304ee:	48 89 c7                                        	mov    rdi,rax
  5304f1:	e8 54 23 00 00                                  	call   53284a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf7c>
  5304f6:	85 c0                                           	test   eax,eax
  5304f8:	0f 94 c0                                        	sete   al
  5304fb:	84 c0                                           	test   al,al
  5304fd:	0f 85 d1 00 00 00                               	jne    5305d4 <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0x2dc>
  530503:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  530507:	0f b7 80 f0 00 00 00                            	movzx  eax,WORD PTR [rax+0xf0]
  53050e:	0f bf d8                                        	movsx  ebx,ax
  530511:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  530515:	48 05 c0 01 00 00                               	add    rax,0x1c0
  53051b:	be 30 00 00 00                                  	mov    esi,0x30
  530520:	48 89 c7                                        	mov    rdi,rax
  530523:	e8 12 43 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530528:	39 c3                                           	cmp    ebx,eax
  53052a:	0f 95 c0                                        	setne  al
  53052d:	84 c0                                           	test   al,al
  53052f:	74 33                                           	je     530564 <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0x26c>
  530531:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  530535:	48 05 c0 01 00 00                               	add    rax,0x1c0
  53053b:	be 30 00 00 00                                  	mov    esi,0x30
  530540:	48 89 c7                                        	mov    rdi,rax
  530543:	e8 f2 42 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530548:	89 c2                                           	mov    edx,eax
  53054a:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  53054e:	be 3a 00 00 00                                  	mov    esi,0x3a
  530553:	48 89 c7                                        	mov    rdi,rax
  530556:	e8 ef 22 00 00                                  	call   53284a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf7c>
  53055b:	85 c0                                           	test   eax,eax
  53055d:	0f 94 c0                                        	sete   al
  530560:	84 c0                                           	test   al,al
  530562:	75 73                                           	jne    5305d7 <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0x2df>
  530564:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  530568:	0f b7 80 f2 00 00 00                            	movzx  eax,WORD PTR [rax+0xf2]
  53056f:	0f bf d8                                        	movsx  ebx,ax
  530572:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  530576:	48 05 c0 01 00 00                               	add    rax,0x1c0
  53057c:	be 90 00 00 00                                  	mov    esi,0x90
  530581:	48 89 c7                                        	mov    rdi,rax
  530584:	e8 b1 42 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530589:	39 c3                                           	cmp    ebx,eax
  53058b:	0f 95 c0                                        	setne  al
  53058e:	84 c0                                           	test   al,al
  530590:	74 46                                           	je     5305d8 <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0x2e0>
  530592:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  530596:	48 05 c0 01 00 00                               	add    rax,0x1c0
  53059c:	be 90 00 00 00                                  	mov    esi,0x90
  5305a1:	48 89 c7                                        	mov    rdi,rax
  5305a4:	e8 91 42 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5305a9:	89 c2                                           	mov    edx,eax
  5305ab:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  5305af:	be 3b 00 00 00                                  	mov    esi,0x3b
  5305b4:	48 89 c7                                        	mov    rdi,rax
  5305b7:	e8 8e 22 00 00                                  	call   53284a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf7c>
  5305bc:	85 c0                                           	test   eax,eax
  5305be:	0f 94 c0                                        	sete   al
  5305c1:	84 c0                                           	test   al,al
  5305c3:	eb 13                                           	jmp    5305d8 <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0x2e0>
  5305c5:	90                                              	nop
  5305c6:	eb 10                                           	jmp    5305d8 <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0x2e0>
  5305c8:	90                                              	nop
  5305c9:	eb 0d                                           	jmp    5305d8 <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0x2e0>
  5305cb:	90                                              	nop
  5305cc:	eb 0a                                           	jmp    5305d8 <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0x2e0>
  5305ce:	90                                              	nop
  5305cf:	eb 07                                           	jmp    5305d8 <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0x2e0>
  5305d1:	90                                              	nop
  5305d2:	eb 04                                           	jmp    5305d8 <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0x2e0>
  5305d4:	90                                              	nop
  5305d5:	eb 01                                           	jmp    5305d8 <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0x2e0>
  5305d7:	90                                              	nop
  5305d8:	48 83 c4 28                                     	add    rsp,0x28
  5305dc:	5b                                              	pop    rbx
  5305dd:	c9                                              	leave
  5305de:	c3                                              	ret
  5305df:	90                                              	nop
