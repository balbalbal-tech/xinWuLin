SO2GameSvrD.unpacked.elf:     file format elf64-x86-64
Disassembly of section .text:
00000000005ab1b0:
  5ab1b0:	55                   	push   rbp
  5ab1b1:	48 89 e5             	mov    rbp,rsp
  5ab1b4:	41 55                	push   r13
  5ab1b6:	41 54                	push   r12
  5ab1b8:	53                   	push   rbx
  5ab1b9:	48 81 ec a8 01 00 00 	sub    rsp,0x1a8
  5ab1c0:	48 89 bd 78 fe ff ff 	mov    QWORD PTR [rbp-0x188],rdi
  5ab1c7:	89 b5 74 fe ff ff    	mov    DWORD PTR [rbp-0x18c],esi
  5ab1cd:	48 89 95 68 fe ff ff 	mov    QWORD PTR [rbp-0x198],rdx
  5ab1d4:	48 89 8d 60 fe ff ff 	mov    QWORD PTR [rbp-0x1a0],rcx
  5ab1db:	4c 89 85 58 fe ff ff 	mov    QWORD PTR [rbp-0x1a8],r8
  5ab1e2:	44 89 8d 54 fe ff ff 	mov    DWORD PTR [rbp-0x1ac],r9d
  5ab1e9:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab1f0:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5ab1f6:	25 00 00 00 04       	and    eax,0x4000000
  5ab1fb:	85 c0                	test   eax,eax
  5ab1fd:	74 0a                	je     5ab209
  5ab1ff:	b8 00 00 00 00       	mov    eax,0x0
  5ab204:	e9 3b 18 00 00       	jmp    5aca44
  5ab209:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab210:	be 14 00 00 00       	mov    esi,0x14
  5ab215:	48 89 c7             	mov    rdi,rax
  5ab218:	e8 e9 96 f2 ff       	call   4d4906
  5ab21d:	85 c0                	test   eax,eax
  5ab21f:	0f 95 c0             	setne  al
  5ab222:	84 c0                	test   al,al
  5ab224:	74 0a                	je     5ab230
  5ab226:	b8 00 00 00 00       	mov    eax,0x0
  5ab22b:	e9 14 18 00 00       	jmp    5aca44
  5ab230:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab237:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ab23d:	83 f8 05             	cmp    eax,0x5
  5ab240:	74 12                	je     5ab254
  5ab242:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab249:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ab24f:	83 f8 06             	cmp    eax,0x6
  5ab252:	75 1c                	jne    5ab270
  5ab254:	83 bd 74 fe ff ff 0d 	cmp    DWORD PTR [rbp-0x18c],0xd
  5ab25b:	75 09                	jne    5ab266
  5ab25d:	83 bd 54 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1ac],0x0
  5ab264:	75 0a                	jne    5ab270
  5ab266:	b8 00 00 00 00       	mov    eax,0x0
  5ab26b:	e9 d4 17 00 00       	jmp    5aca44
  5ab270:	48 8b 05 f1 2c 8e 01 	mov    rax,QWORD PTR [rip+0x18e2cf1]        # 1e8df68
  5ab277:	48 89 c7             	mov    rdi,rax
  5ab27a:	e8 0b 98 f2 ff       	call   4d4a8a
  5ab27f:	89 c2                	mov    edx,eax
  5ab281:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab288:	89 90 e4 18 00 00    	mov    DWORD PTR [rax+0x18e4],edx
  5ab28e:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab295:	48 89 c7             	mov    rdi,rax
  5ab298:	e8 c5 2c 02 00       	call   5cdf62
  5ab29d:	48 c7 85 10 ff ff ff 	mov    QWORD PTR [rbp-0xf0],0x0
  5ab2a4:	00 00 00 00 
  5ab2a8:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab2af:	48 89 c7             	mov    rdi,rax
  5ab2b2:	e8 51 ec f0 ff       	call   4b9f08
  5ab2b7:	85 c0                	test   eax,eax
  5ab2b9:	0f 9f c0             	setg   al
  5ab2bc:	84 c0                	test   al,al
  5ab2be:	74 30                	je     5ab2f0
  5ab2c0:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab2c7:	48 89 c7             	mov    rdi,rax
  5ab2ca:	e8 39 ec f0 ff       	call   4b9f08
  5ab2cf:	89 c2                	mov    edx,eax
  5ab2d1:	48 8b 05 f0 31 8e 01 	mov    rax,QWORD PTR [rip+0x18e31f0]        # 1e8e4c8
  5ab2d8:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  5ab2df:	89 d6                	mov    esi,edx
  5ab2e1:	48 89 c7             	mov    rdi,rax
  5ab2e4:	e8 53 9c f2 ff       	call   4d4f3c
  5ab2e9:	48 89 85 10 ff ff ff 	mov    QWORD PTR [rbp-0xf0],rax
  5ab2f0:	c7 85 18 ff ff ff 00 	mov    DWORD PTR [rbp-0xe8],0x0
  5ab2f7:	00 00 00 
  5ab2fa:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  5ab301:	89 85 1c ff ff ff    	mov    DWORD PTR [rbp-0xe4],eax
  5ab307:	48 8b 85 60 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a0]
  5ab30e:	89 85 20 ff ff ff    	mov    DWORD PTR [rbp-0xe0],eax
  5ab314:	48 8b 85 58 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a8]
  5ab31b:	89 85 24 ff ff ff    	mov    DWORD PTR [rbp-0xdc],eax
  5ab321:	8b 85 74 fe ff ff    	mov    eax,DWORD PTR [rbp-0x18c]
  5ab327:	83 f8 14             	cmp    eax,0x14
  5ab32a:	0f 87 be 16 00 00    	ja     5ac9ee
  5ab330:	89 c0                	mov    eax,eax
  5ab332:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  5ab339:	00 
  5ab33a:	48 8d 05 cb c2 dd 00 	lea    rax,[rip+0xddc2cb]        # 138760c
  5ab341:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  5ab344:	48 63 d0             	movsxd rdx,eax
  5ab347:	48 8d 05 be c2 dd 00 	lea    rax,[rip+0xddc2be]        # 138760c
  5ab34e:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5ab352:	ff e0                	jmp    rax
  5ab354:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab35b:	be 0d 00 00 00       	mov    esi,0xd
  5ab360:	48 89 c7             	mov    rdi,rax
  5ab363:	e8 9e 95 f2 ff       	call   4d4906
  5ab368:	85 c0                	test   eax,eax
  5ab36a:	0f 85 90 00 00 00    	jne    5ab400
  5ab370:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab377:	be 11 00 00 00       	mov    esi,0x11
  5ab37c:	48 89 c7             	mov    rdi,rax
  5ab37f:	e8 82 95 f2 ff       	call   4d4906
  5ab384:	85 c0                	test   eax,eax
  5ab386:	75 78                	jne    5ab400
  5ab388:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab38f:	be 01 00 00 00       	mov    esi,0x1
  5ab394:	48 89 c7             	mov    rdi,rax
  5ab397:	e8 6a 95 f2 ff       	call   4d4906
  5ab39c:	85 c0                	test   eax,eax
  5ab39e:	75 60                	jne    5ab400
  5ab3a0:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab3a7:	be 14 00 00 00       	mov    esi,0x14
  5ab3ac:	48 89 c7             	mov    rdi,rax
  5ab3af:	e8 52 95 f2 ff       	call   4d4906
  5ab3b4:	85 c0                	test   eax,eax
  5ab3b6:	75 48                	jne    5ab400
  5ab3b8:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab3bf:	be 1b 00 00 00       	mov    esi,0x1b
  5ab3c4:	48 89 c7             	mov    rdi,rax
  5ab3c7:	e8 3a 95 f2 ff       	call   4d4906
  5ab3cc:	85 c0                	test   eax,eax
  5ab3ce:	74 18                	je     5ab3e8
  5ab3d0:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab3d7:	be 01 00 00 00       	mov    esi,0x1
  5ab3dc:	48 89 c7             	mov    rdi,rax
  5ab3df:	e8 20 3f 02 00       	call   5cf304
  5ab3e4:	85 c0                	test   eax,eax
  5ab3e6:	75 18                	jne    5ab400
  5ab3e8:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab3ef:	be 1c 00 00 00       	mov    esi,0x1c
  5ab3f4:	48 89 c7             	mov    rdi,rax
  5ab3f7:	e8 0a 95 f2 ff       	call   4d4906
  5ab3fc:	85 c0                	test   eax,eax
  5ab3fe:	74 07                	je     5ab407
  5ab400:	b8 01 00 00 00       	mov    eax,0x1
  5ab405:	eb 05                	jmp    5ab40c
  5ab407:	b8 00 00 00 00       	mov    eax,0x0
  5ab40c:	84 c0                	test   al,al
  5ab40e:	0f 84 94 15 00 00    	je     5ac9a8
  5ab414:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab41b:	48 89 c7             	mov    rdi,rax
  5ab41e:	e8 53 ae 00 00       	call   5b6276
  5ab423:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5ab42a:	00 00 00 
  5ab42d:	e9 bc 15 00 00       	jmp    5ac9ee
  5ab432:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab439:	be 07 00 00 00       	mov    esi,0x7
  5ab43e:	48 89 c7             	mov    rdi,rax
  5ab441:	e8 c0 94 f2 ff       	call   4d4906
  5ab446:	85 c0                	test   eax,eax
  5ab448:	0f 85 a3 01 00 00    	jne    5ab5f1
  5ab44e:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab455:	be 08 00 00 00       	mov    esi,0x8
  5ab45a:	48 89 c7             	mov    rdi,rax
  5ab45d:	e8 a4 94 f2 ff       	call   4d4906
  5ab462:	85 c0                	test   eax,eax
  5ab464:	0f 85 87 01 00 00    	jne    5ab5f1
  5ab46a:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab471:	be 0d 00 00 00       	mov    esi,0xd
  5ab476:	48 89 c7             	mov    rdi,rax
  5ab479:	e8 88 94 f2 ff       	call   4d4906
  5ab47e:	85 c0                	test   eax,eax
  5ab480:	0f 85 6b 01 00 00    	jne    5ab5f1
  5ab486:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab48d:	be 11 00 00 00       	mov    esi,0x11
  5ab492:	48 89 c7             	mov    rdi,rax
  5ab495:	e8 6c 94 f2 ff       	call   4d4906
  5ab49a:	85 c0                	test   eax,eax
  5ab49c:	0f 85 4f 01 00 00    	jne    5ab5f1
  5ab4a2:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab4a9:	be 0f 00 00 00       	mov    esi,0xf
  5ab4ae:	48 89 c7             	mov    rdi,rax
  5ab4b1:	e8 50 94 f2 ff       	call   4d4906
  5ab4b6:	85 c0                	test   eax,eax
  5ab4b8:	0f 85 33 01 00 00    	jne    5ab5f1
  5ab4be:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab4c5:	be 0e 00 00 00       	mov    esi,0xe
  5ab4ca:	48 89 c7             	mov    rdi,rax
  5ab4cd:	e8 34 94 f2 ff       	call   4d4906
  5ab4d2:	85 c0                	test   eax,eax
  5ab4d4:	0f 85 17 01 00 00    	jne    5ab5f1
  5ab4da:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab4e1:	be 10 00 00 00       	mov    esi,0x10
  5ab4e6:	48 89 c7             	mov    rdi,rax
  5ab4e9:	e8 18 94 f2 ff       	call   4d4906
  5ab4ee:	85 c0                	test   eax,eax
  5ab4f0:	0f 85 fb 00 00 00    	jne    5ab5f1
  5ab4f6:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab4fd:	be 02 00 00 00       	mov    esi,0x2
  5ab502:	48 89 c7             	mov    rdi,rax
  5ab505:	e8 fc 93 f2 ff       	call   4d4906
  5ab50a:	85 c0                	test   eax,eax
  5ab50c:	0f 85 df 00 00 00    	jne    5ab5f1
  5ab512:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab519:	be 09 00 00 00       	mov    esi,0x9
  5ab51e:	48 89 c7             	mov    rdi,rax
  5ab521:	e8 e0 93 f2 ff       	call   4d4906
  5ab526:	85 c0                	test   eax,eax
  5ab528:	0f 85 c3 00 00 00    	jne    5ab5f1
  5ab52e:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab535:	be 0a 00 00 00       	mov    esi,0xa
  5ab53a:	48 89 c7             	mov    rdi,rax
  5ab53d:	e8 c4 93 f2 ff       	call   4d4906
  5ab542:	85 c0                	test   eax,eax
  5ab544:	0f 85 a7 00 00 00    	jne    5ab5f1
  5ab54a:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab551:	be 0b 00 00 00       	mov    esi,0xb
  5ab556:	48 89 c7             	mov    rdi,rax
  5ab559:	e8 a8 93 f2 ff       	call   4d4906
  5ab55e:	85 c0                	test   eax,eax
  5ab560:	0f 85 8b 00 00 00    	jne    5ab5f1
  5ab566:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab56d:	be 05 00 00 00       	mov    esi,0x5
  5ab572:	48 89 c7             	mov    rdi,rax
  5ab575:	e8 8c 93 f2 ff       	call   4d4906
  5ab57a:	85 c0                	test   eax,eax
  5ab57c:	75 73                	jne    5ab5f1
  5ab57e:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab585:	be 15 00 00 00       	mov    esi,0x15
  5ab58a:	48 89 c7             	mov    rdi,rax
  5ab58d:	e8 74 93 f2 ff       	call   4d4906
  5ab592:	85 c0                	test   eax,eax
  5ab594:	75 5b                	jne    5ab5f1
  5ab596:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab59d:	be 1b 00 00 00       	mov    esi,0x1b
  5ab5a2:	48 89 c7             	mov    rdi,rax
  5ab5a5:	e8 5c 93 f2 ff       	call   4d4906
  5ab5aa:	85 c0                	test   eax,eax
  5ab5ac:	75 43                	jne    5ab5f1
  5ab5ae:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab5b5:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ab5bb:	be c2 00 00 00       	mov    esi,0xc2
  5ab5c0:	48 89 c7             	mov    rdi,rax
  5ab5c3:	e8 72 92 f2 ff       	call   4d483a
  5ab5c8:	83 e0 01             	and    eax,0x1
  5ab5cb:	84 c0                	test   al,al
  5ab5cd:	75 22                	jne    5ab5f1
  5ab5cf:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab5d6:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ab5dc:	be a8 00 00 00       	mov    esi,0xa8
  5ab5e1:	48 89 c7             	mov    rdi,rax
  5ab5e4:	e8 51 92 f2 ff       	call   4d483a
  5ab5e9:	c1 f8 06             	sar    eax,0x6
  5ab5ec:	83 f8 02             	cmp    eax,0x2
  5ab5ef:	75 07                	jne    5ab5f8
  5ab5f1:	b8 01 00 00 00       	mov    eax,0x1
  5ab5f6:	eb 05                	jmp    5ab5fd
  5ab5f8:	b8 00 00 00 00       	mov    eax,0x0
  5ab5fd:	84 c0                	test   al,al
  5ab5ff:	74 0b                	je     5ab60c
  5ab601:	8b 85 18 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe8]
  5ab607:	e9 38 14 00 00       	jmp    5aca44
  5ab60c:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab613:	48 05 90 0b 00 00    	add    rax,0xb90
  5ab619:	48 89 c7             	mov    rdi,rax
  5ab61c:	e8 a3 c8 02 00       	call   5d7ec4
  5ab621:	48 89 85 d0 fe ff ff 	mov    QWORD PTR [rbp-0x130],rax
  5ab628:	c7 85 ec fe ff ff 13 	mov    DWORD PTR [rbp-0x114],0x13
  5ab62f:	00 00 00 
  5ab632:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab639:	48 8d 90 90 0b 00 00 	lea    rdx,[rax+0xb90]
  5ab640:	48 8d 85 ec fe ff ff 	lea    rax,[rbp-0x114]
  5ab647:	48 89 c6             	mov    rsi,rax
  5ab64a:	48 89 d7             	mov    rdi,rdx
  5ab64d:	e8 4c c8 02 00       	call   5d7e9e
  5ab652:	48 89 85 e0 fe ff ff 	mov    QWORD PTR [rbp-0x120],rax
  5ab659:	48 8d 95 d0 fe ff ff 	lea    rdx,[rbp-0x130]
  5ab660:	48 8d 85 e0 fe ff ff 	lea    rax,[rbp-0x120]
  5ab667:	48 89 d6             	mov    rsi,rdx
  5ab66a:	48 89 c7             	mov    rdi,rax
  5ab66d:	e8 6c c8 02 00       	call   5d7ede
  5ab672:	84 c0                	test   al,al
  5ab674:	0f 85 86 00 00 00    	jne    5ab700
  5ab67a:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab681:	48 05 c0 0b 00 00    	add    rax,0xbc0
  5ab687:	48 89 c7             	mov    rdi,rax
  5ab68a:	e8 71 c8 02 00       	call   5d7f00
  5ab68f:	83 f0 01             	xor    eax,0x1
  5ab692:	84 c0                	test   al,al
  5ab694:	74 71                	je     5ab707
  5ab696:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab69d:	48 05 c0 0b 00 00    	add    rax,0xbc0
  5ab6a3:	48 89 c7             	mov    rdi,rax
  5ab6a6:	e8 19 c8 02 00       	call   5d7ec4
  5ab6ab:	48 89 85 f0 fe ff ff 	mov    QWORD PTR [rbp-0x110],rax
  5ab6b2:	c7 85 0c ff ff ff 13 	mov    DWORD PTR [rbp-0xf4],0x13
  5ab6b9:	00 00 00 
  5ab6bc:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab6c3:	48 8d 90 c0 0b 00 00 	lea    rdx,[rax+0xbc0]
  5ab6ca:	48 8d 85 0c ff ff ff 	lea    rax,[rbp-0xf4]
  5ab6d1:	48 89 c6             	mov    rsi,rax
  5ab6d4:	48 89 d7             	mov    rdi,rdx
  5ab6d7:	e8 c2 c7 02 00       	call   5d7e9e
  5ab6dc:	48 89 85 00 ff ff ff 	mov    QWORD PTR [rbp-0x100],rax
  5ab6e3:	48 8d 95 f0 fe ff ff 	lea    rdx,[rbp-0x110]
  5ab6ea:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  5ab6f1:	48 89 d6             	mov    rsi,rdx
  5ab6f4:	48 89 c7             	mov    rdi,rax
  5ab6f7:	e8 1e c8 02 00       	call   5d7f1a
  5ab6fc:	84 c0                	test   al,al
  5ab6fe:	74 07                	je     5ab707
  5ab700:	b8 01 00 00 00       	mov    eax,0x1
  5ab705:	eb 05                	jmp    5ab70c
  5ab707:	b8 00 00 00 00       	mov    eax,0x0
  5ab70c:	84 c0                	test   al,al
  5ab70e:	74 0a                	je     5ab71a
  5ab710:	b8 00 00 00 00       	mov    eax,0x0
  5ab715:	e9 2a 13 00 00       	jmp    5aca44
  5ab71a:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab721:	be 02 00 00 00       	mov    esi,0x2
  5ab726:	48 89 c7             	mov    rdi,rax
  5ab729:	e8 b4 91 f2 ff       	call   4d48e2
  5ab72e:	85 c0                	test   eax,eax
  5ab730:	0f 95 c0             	setne  al
  5ab733:	84 c0                	test   al,al
  5ab735:	74 0b                	je     5ab742
  5ab737:	8b 85 18 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe8]
  5ab73d:	e9 02 13 00 00       	jmp    5aca44
  5ab742:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab749:	ba 01 00 00 00       	mov    edx,0x1
  5ab74e:	be 13 00 00 00       	mov    esi,0x13
  5ab753:	48 89 c7             	mov    rdi,rax
  5ab756:	e8 5b 45 01 00       	call   5bfcb6
  5ab75b:	85 c0                	test   eax,eax
  5ab75d:	0f 94 c0             	sete   al
  5ab760:	84 c0                	test   al,al
  5ab762:	74 0b                	je     5ab76f
  5ab764:	8b 85 18 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe8]
  5ab76a:	e9 d5 12 00 00       	jmp    5aca44
  5ab76f:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab776:	48 89 c7             	mov    rdi,rax
  5ab779:	e8 22 ed 00 00       	call   5ba4a0
  5ab77e:	89 85 18 ff ff ff    	mov    DWORD PTR [rbp-0xe8],eax
  5ab784:	e9 65 12 00 00       	jmp    5ac9ee
  5ab789:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab790:	be 00 00 00 00       	mov    esi,0x0
  5ab795:	48 89 c7             	mov    rdi,rax
  5ab798:	e8 ad 37 02 00       	call   5cef4a
  5ab79d:	85 c0                	test   eax,eax
  5ab79f:	0f 94 c0             	sete   al
  5ab7a2:	84 c0                	test   al,al
  5ab7a4:	74 0a                	je     5ab7b0
  5ab7a6:	b8 00 00 00 00       	mov    eax,0x0
  5ab7ab:	e9 94 12 00 00       	jmp    5aca44
  5ab7b0:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab7b7:	48 89 c7             	mov    rdi,rax
  5ab7ba:	e8 c5 31 02 00       	call   5ce984
  5ab7bf:	89 85 18 ff ff ff    	mov    DWORD PTR [rbp-0xe8],eax
  5ab7c5:	e9 24 12 00 00       	jmp    5ac9ee
  5ab7ca:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab7d1:	be 00 01 00 00       	mov    esi,0x100
  5ab7d6:	48 89 c7             	mov    rdi,rax
  5ab7d9:	e8 04 91 f2 ff       	call   4d48e2
  5ab7de:	85 c0                	test   eax,eax
  5ab7e0:	0f 94 c0             	sete   al
  5ab7e3:	84 c0                	test   al,al
  5ab7e5:	0f 84 c0 11 00 00    	je     5ac9ab
  5ab7eb:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab7f2:	ba 01 00 00 00       	mov    edx,0x1
  5ab7f7:	be 00 01 00 00       	mov    esi,0x100
  5ab7fc:	48 89 c7             	mov    rdi,rax
  5ab7ff:	e8 94 db ff ff       	call   5a9398
  5ab804:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab80b:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ab811:	83 f8 0d             	cmp    eax,0xd
  5ab814:	74 10                	je     5ab826
  5ab816:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab81d:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ab823:	83 f8 11             	cmp    eax,0x11
  5ab826:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5ab82d:	00 00 00 
  5ab830:	e9 b9 11 00 00       	jmp    5ac9ee
  5ab835:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab83c:	be 00 01 00 00       	mov    esi,0x100
  5ab841:	48 89 c7             	mov    rdi,rax
  5ab844:	e8 99 90 f2 ff       	call   4d48e2
  5ab849:	85 c0                	test   eax,eax
  5ab84b:	0f 95 c0             	setne  al
  5ab84e:	84 c0                	test   al,al
  5ab850:	0f 84 58 11 00 00    	je     5ac9ae
  5ab856:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab85d:	ba 00 00 00 00       	mov    edx,0x0
  5ab862:	be 00 01 00 00       	mov    esi,0x100
  5ab867:	48 89 c7             	mov    rdi,rax
  5ab86a:	e8 29 db ff ff       	call   5a9398
  5ab86f:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab876:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ab87c:	83 f8 0d             	cmp    eax,0xd
  5ab87f:	74 10                	je     5ab891
  5ab881:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab888:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ab88e:	83 f8 11             	cmp    eax,0x11
  5ab891:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5ab898:	00 00 00 
  5ab89b:	e9 4e 11 00 00       	jmp    5ac9ee
  5ab8a0:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab8a7:	be 01 00 00 00       	mov    esi,0x1
  5ab8ac:	48 89 c7             	mov    rdi,rax
  5ab8af:	e8 ce 2f 00 00       	call   5ae882
  5ab8b4:	89 85 18 ff ff ff    	mov    DWORD PTR [rbp-0xe8],eax
  5ab8ba:	e9 2f 11 00 00       	jmp    5ac9ee
  5ab8bf:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab8c6:	be 00 00 00 00       	mov    esi,0x0
  5ab8cb:	48 89 c7             	mov    rdi,rax
  5ab8ce:	e8 af 2f 00 00       	call   5ae882
  5ab8d3:	89 85 18 ff ff ff    	mov    DWORD PTR [rbp-0xe8],eax
  5ab8d9:	e9 10 11 00 00       	jmp    5ac9ee
  5ab8de:	83 7d 10 00          	cmp    DWORD PTR [rbp+0x10],0x0
  5ab8e2:	0f 95 c0             	setne  al
  5ab8e5:	0f b6 d8             	movzx  ebx,al
  5ab8e8:	48 8b 95 68 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x198]
  5ab8ef:	8b 8d 20 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xe0]
  5ab8f5:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab8fc:	41 89 d8             	mov    r8d,ebx
  5ab8ff:	48 89 c6             	mov    rsi,rax
  5ab902:	48 8b 05 df 10 8e 01 	mov    rax,QWORD PTR [rip+0x18e10df]        # 1e8c9e8
  5ab909:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5ab910:	e8 bb 48 0a 00       	call   6501d0
  5ab915:	e9 d4 10 00 00       	jmp    5ac9ee
  5ab91a:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab921:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ab927:	83 f8 07             	cmp    eax,0x7
  5ab92a:	74 12                	je     5ab93e
  5ab92c:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab933:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ab939:	83 f8 08             	cmp    eax,0x8
  5ab93c:	75 17                	jne    5ab955
  5ab93e:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab945:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5ab94c:	98                   	cwde
  5ab94d:	3b 85 1c ff ff ff    	cmp    eax,DWORD PTR [rbp-0xe4]
  5ab953:	74 0a                	je     5ab95f
  5ab955:	b8 00 00 00 00       	mov    eax,0x0
  5ab95a:	e9 e5 10 00 00       	jmp    5aca44
  5ab95f:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab966:	48 89 c7             	mov    rdi,rax
  5ab969:	e8 8a bb 02 00       	call   5d74f8
  5ab96e:	48 89 85 28 ff ff ff 	mov    QWORD PTR [rbp-0xd8],rax
  5ab975:	48 83 bd 28 ff ff ff 	cmp    QWORD PTR [rbp-0xd8],0x0
  5ab97c:	00 
  5ab97d:	75 0a                	jne    5ab989
  5ab97f:	b8 00 00 00 00       	mov    eax,0x0
  5ab984:	e9 bb 10 00 00       	jmp    5aca44
  5ab989:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab990:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5ab997:	0f be d0             	movsx  edx,al
  5ab99a:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab9a1:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5ab9a8:	98                   	cwde
  5ab9a9:	48 8b 8d 78 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x188]
  5ab9b0:	48 8d 99 d8 14 00 00 	lea    rbx,[rcx+0x14d8]
  5ab9b7:	41 b9 00 00 00 00    	mov    r9d,0x0
  5ab9bd:	41 b8 00 00 00 00    	mov    r8d,0x0
  5ab9c3:	b9 00 00 00 00       	mov    ecx,0x0
  5ab9c8:	89 c6                	mov    esi,eax
  5ab9ca:	48 89 df             	mov    rdi,rbx
  5ab9cd:	e8 4c 88 10 00       	call   6b421e
  5ab9d2:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5ab9d9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ab9dc:	48 83 c0 10          	add    rax,0x10
  5ab9e0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ab9e3:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  5ab9ea:	be 04 00 00 00       	mov    esi,0x4
  5ab9ef:	48 89 d7             	mov    rdi,rdx
  5ab9f2:	ff d0                	call   rax
  5ab9f4:	89 85 34 ff ff ff    	mov    DWORD PTR [rbp-0xcc],eax
  5ab9fa:	83 bd 34 ff ff ff 0d 	cmp    DWORD PTR [rbp-0xcc],0xd
  5aba01:	75 3e                	jne    5aba41
  5aba03:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5aba0a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aba10:	be c2 00 00 00       	mov    esi,0xc2
  5aba15:	48 89 c7             	mov    rdi,rax
  5aba18:	e8 1d 8e f2 ff       	call   4d483a
  5aba1d:	89 c2                	mov    edx,eax
  5aba1f:	83 e2 fe             	and    edx,0xfffffffe
  5aba22:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5aba29:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aba2f:	b9 00 00 00 00       	mov    ecx,0x0
  5aba34:	be c2 00 00 00       	mov    esi,0xc2
  5aba39:	48 89 c7             	mov    rdi,rax
  5aba3c:	e8 9f f1 05 00       	call   60abe0
  5aba41:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5aba48:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5aba4f:	0f be c0             	movsx  eax,al
  5aba52:	89 85 38 ff ff ff    	mov    DWORD PTR [rbp-0xc8],eax
  5aba58:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5aba5f:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5aba66:	98                   	cwde
  5aba67:	89 85 3c ff ff ff    	mov    DWORD PTR [rbp-0xc4],eax
  5aba6d:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5aba74:	0f b6 80 a0 13 00 00 	movzx  eax,BYTE PTR [rax+0x13a0]
  5aba7b:	3c 01                	cmp    al,0x1
  5aba7d:	75 2a                	jne    5abaa9
  5aba7f:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5aba86:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5aba89:	48 83 c0 10          	add    rax,0x10
  5aba8d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5aba90:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  5aba97:	be 16 00 00 00       	mov    esi,0x16
  5aba9c:	48 89 d7             	mov    rdi,rdx
  5aba9f:	ff d0                	call   rax
  5abaa1:	89 85 3c ff ff ff    	mov    DWORD PTR [rbp-0xc4],eax
  5abaa7:	eb 3a                	jmp    5abae3
  5abaa9:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abab0:	0f b6 80 a0 13 00 00 	movzx  eax,BYTE PTR [rax+0x13a0]
  5abab7:	3c 02                	cmp    al,0x2
  5abab9:	75 28                	jne    5abae3
  5ababb:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5abac2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5abac5:	48 83 c0 10          	add    rax,0x10
  5abac9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5abacc:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  5abad3:	be 17 00 00 00       	mov    esi,0x17
  5abad8:	48 89 d7             	mov    rdi,rdx
  5abadb:	ff d0                	call   rax
  5abadd:	89 85 3c ff ff ff    	mov    DWORD PTR [rbp-0xc4],eax
  5abae3:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abaea:	66 c7 80 88 13 00 00 	mov    WORD PTR [rax+0x1388],0x0
  5abaf1:	00 00 
  5abaf3:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abafa:	c6 80 8a 13 00 00 00 	mov    BYTE PTR [rax+0x138a],0x0
  5abb01:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abb08:	66 c7 80 b8 18 00 00 	mov    WORD PTR [rax+0x18b8],0x0
  5abb0f:	00 00 
  5abb11:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abb18:	66 c7 80 b6 18 00 00 	mov    WORD PTR [rax+0x18b6],0x0
  5abb1f:	00 00 
  5abb21:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abb28:	ba 00 00 00 00       	mov    edx,0x0
  5abb2d:	be 00 10 00 00       	mov    esi,0x1000
  5abb32:	48 89 c7             	mov    rdi,rax
  5abb35:	e8 5e d8 ff ff       	call   5a9398
  5abb3a:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abb41:	ba 01 00 00 00       	mov    edx,0x1
  5abb46:	be 00 04 00 00       	mov    esi,0x400
  5abb4b:	48 89 c7             	mov    rdi,rax
  5abb4e:	e8 45 d8 ff ff       	call   5a9398
  5abb53:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abb5a:	48 89 c7             	mov    rdi,rax
  5abb5d:	e8 14 a7 00 00       	call   5b6276
  5abb62:	48 83 bd 10 ff ff ff 	cmp    QWORD PTR [rbp-0xf0],0x0
  5abb69:	00 
  5abb6a:	75 11                	jne    5abb7d
  5abb6c:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abb73:	48 89 c7             	mov    rdi,rax
  5abb76:	e8 81 2b 02 00       	call   5ce6fc
  5abb7b:	eb 07                	jmp    5abb84
  5abb7d:	48 8b 85 10 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf0]
  5abb84:	48 89 85 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],rax
  5abb8b:	48 83 bd 40 ff ff ff 	cmp    QWORD PTR [rbp-0xc0],0x0
  5abb92:	00 
  5abb93:	0f 84 b6 00 00 00    	je     5abc4f
  5abb99:	48 c7 85 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],0x0
  5abba0:	00 00 00 00 
  5abba4:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abbab:	8b 80 40 12 00 00    	mov    eax,DWORD PTR [rax+0x1240]
  5abbb1:	85 c0                	test   eax,eax
  5abbb3:	7e 2c                	jle    5abbe1
  5abbb5:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abbbc:	8b 90 40 12 00 00    	mov    edx,DWORD PTR [rax+0x1240]
  5abbc2:	48 8b 05 ff 28 8e 01 	mov    rax,QWORD PTR [rip+0x18e28ff]        # 1e8e4c8
  5abbc9:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5abbd0:	89 d6                	mov    esi,edx
  5abbd2:	48 89 c7             	mov    rdi,rax
  5abbd5:	e8 54 f8 f0 ff       	call   4bb42e
  5abbda:	48 89 85 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rax
  5abbe1:	48 8b b5 48 ff ff ff 	mov    rsi,QWORD PTR [rbp-0xb8]
  5abbe8:	48 8b 8d 78 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x188]
  5abbef:	8b 95 38 ff ff ff    	mov    edx,DWORD PTR [rbp-0xc8]
  5abbf5:	8b 9d 3c ff ff ff    	mov    ebx,DWORD PTR [rbp-0xc4]
  5abbfb:	48 8b 85 40 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc0]
  5abc02:	c7 44 24 08 02 00 00 	mov    DWORD PTR [rsp+0x8],0x2
  5abc09:	00 
  5abc0a:	c7 04 24 05 00 00 00 	mov    DWORD PTR [rsp],0x5
  5abc11:	41 b9 04 00 00 00    	mov    r9d,0x4
  5abc17:	49 89 f0             	mov    r8,rsi
  5abc1a:	89 de                	mov    esi,ebx
  5abc1c:	48 89 c7             	mov    rdi,rax
  5abc1f:	e8 8e 47 f3 ff       	call   4e03b2
  5abc24:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  5abc2b:	48 8b 9d 78 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x188]
  5abc32:	48 8b 85 40 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc0]
  5abc39:	41 b8 0c 00 00 00    	mov    r8d,0xc
  5abc3f:	b9 00 00 00 00       	mov    ecx,0x0
  5abc44:	48 89 de             	mov    rsi,rbx
  5abc47:	48 89 c7             	mov    rdi,rax
  5abc4a:	e8 07 48 f3 ff       	call   4e0456
  5abc4f:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5abc56:	00 00 00 
  5abc59:	e9 90 0d 00 00       	jmp    5ac9ee
  5abc5e:	8b 8d 1c ff ff ff    	mov    ecx,DWORD PTR [rbp-0xe4]
  5abc64:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abc6b:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  5abc6e:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abc75:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5abc78:	89 c6                	mov    esi,eax
  5abc7a:	48 8b 05 67 0d 8e 01 	mov    rax,QWORD PTR [rip+0x18e0d67]        # 1e8c9e8
  5abc81:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5abc88:	e8 7d 57 09 00       	call   64140a
  5abc8d:	89 85 5c ff ff ff    	mov    DWORD PTR [rbp-0xa4],eax
  5abc93:	83 bd 5c ff ff ff 00 	cmp    DWORD PTR [rbp-0xa4],0x0
  5abc9a:	0f 84 11 0d 00 00    	je     5ac9b1
  5abca0:	48 8b 05 21 28 8e 01 	mov    rax,QWORD PTR [rip+0x18e2821]        # 1e8e4c8
  5abca7:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5abcae:	8b 95 5c ff ff ff    	mov    edx,DWORD PTR [rbp-0xa4]
  5abcb4:	89 d6                	mov    esi,edx
  5abcb6:	48 89 c7             	mov    rdi,rax
  5abcb9:	e8 70 f7 f0 ff       	call   4bb42e
  5abcbe:	48 89 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rax
  5abcc5:	48 83 bd 60 ff ff ff 	cmp    QWORD PTR [rbp-0xa0],0x0
  5abccc:	00 
  5abccd:	0f 84 e1 0c 00 00    	je     5ac9b4
  5abcd3:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  5abcda:	48 8d 8d c8 fe ff ff 	lea    rcx,[rbp-0x138]
  5abce1:	48 8d 95 cc fe ff ff 	lea    rdx,[rbp-0x134]
  5abce8:	49 89 c8             	mov    r8,rcx
  5abceb:	48 89 d1             	mov    rcx,rdx
  5abcee:	ba 00 40 00 00       	mov    edx,0x4000
  5abcf3:	be 00 40 00 00       	mov    esi,0x4000
  5abcf8:	48 89 c7             	mov    rdi,rax
  5abcfb:	e8 12 40 05 00       	call   5ffd12
  5abd00:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abd07:	48 8d 8d c0 fe ff ff 	lea    rcx,[rbp-0x140]
  5abd0e:	48 8d 95 c4 fe ff ff 	lea    rdx,[rbp-0x13c]
  5abd15:	49 89 c8             	mov    r8,rcx
  5abd18:	48 89 d1             	mov    rcx,rdx
  5abd1b:	ba 00 40 00 00       	mov    edx,0x4000
  5abd20:	be 00 40 00 00       	mov    esi,0x4000
  5abd25:	48 89 c7             	mov    rdi,rax
  5abd28:	e8 e5 3f 05 00       	call   5ffd12
  5abd2d:	8b 8d c8 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x138]
  5abd33:	8b 95 cc fe ff ff    	mov    edx,DWORD PTR [rbp-0x134]
  5abd39:	8b 9d c0 fe ff ff    	mov    ebx,DWORD PTR [rbp-0x140]
  5abd3f:	8b 85 c4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x13c]
  5abd45:	89 de                	mov    esi,ebx
  5abd47:	89 c7                	mov    edi,eax
  5abd49:	e8 33 b0 f6 ff       	call   516d81
  5abd4e:	89 85 58 ff ff ff    	mov    DWORD PTR [rbp-0xa8],eax
  5abd54:	8b 85 58 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa8]
  5abd5a:	be 40 00 00 00       	mov    esi,0x40
  5abd5f:	89 c7                	mov    edi,eax
  5abd61:	e8 75 b1 f6 ff       	call   516edb
  5abd66:	89 85 54 ff ff ff    	mov    DWORD PTR [rbp-0xac],eax
  5abd6c:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abd73:	48 89 c7             	mov    rdi,rax
  5abd76:	e8 1b 48 05 00       	call   600596
  5abd7b:	3b 85 54 ff ff ff    	cmp    eax,DWORD PTR [rbp-0xac]
  5abd81:	0f 95 c0             	setne  al
  5abd84:	84 c0                	test   al,al
  5abd86:	0f 84 2b 0c 00 00    	je     5ac9b7
  5abd8c:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abd93:	8b 95 54 ff ff ff    	mov    edx,DWORD PTR [rbp-0xac]
  5abd99:	89 d6                	mov    esi,edx
  5abd9b:	48 89 c7             	mov    rdi,rax
  5abd9e:	e8 0b 48 05 00       	call   6005ae
  5abda3:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5abdaa:	00 00 00 
  5abdad:	e9 3c 0c 00 00       	jmp    5ac9ee
  5abdb2:	c7 85 18 ff ff ff 00 	mov    DWORD PTR [rbp-0xe8],0x0
  5abdb9:	00 00 00 
  5abdbc:	e9 2d 0c 00 00       	jmp    5ac9ee
  5abdc1:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5abdc8:	00 00 00 
  5abdcb:	e9 1e 0c 00 00       	jmp    5ac9ee
  5abdd0:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5abdd7:	00 00 00 
  5abdda:	e9 0f 0c 00 00       	jmp    5ac9ee
  5abddf:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5abde6:	00 00 00 
  5abde9:	e9 00 0c 00 00       	jmp    5ac9ee
  5abdee:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abdf5:	48 89 c7             	mov    rdi,rax
  5abdf8:	e8 79 a4 00 00       	call   5b6276
  5abdfd:	e9 ec 0b 00 00       	jmp    5ac9ee
  5abe02:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5abe09:	00 00 00 
  5abe0c:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abe13:	8b 8d 20 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xe0]
  5abe19:	8b 95 1c ff ff ff    	mov    edx,DWORD PTR [rbp-0xe4]
  5abe1f:	41 b9 00 00 00 00    	mov    r9d,0x0
  5abe25:	41 b8 00 00 00 00    	mov    r8d,0x0
  5abe2b:	48 89 c6             	mov    rsi,rax
  5abe2e:	48 8b 05 b3 0b 8e 01 	mov    rax,QWORD PTR [rip+0x18e0bb3]        # 1e8c9e8
  5abe35:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5abe3c:	e8 af 43 09 00       	call   6401f0
  5abe41:	e9 a8 0b 00 00       	jmp    5ac9ee
  5abe46:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5abe4d:	00 00 00 
  5abe50:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abe57:	be 01 00 00 00       	mov    esi,0x1
  5abe5c:	48 89 c7             	mov    rdi,rax
  5abe5f:	e8 7e 8a f2 ff       	call   4d48e2
  5abe64:	85 c0                	test   eax,eax
  5abe66:	0f 95 c0             	setne  al
  5abe69:	84 c0                	test   al,al
  5abe6b:	74 59                	je     5abec6
  5abe6d:	c7 85 18 ff ff ff 00 	mov    DWORD PTR [rbp-0xe8],0x0
  5abe74:	00 00 00 
  5abe77:	48 8b 05 42 13 8e 01 	mov    rax,QWORD PTR [rip+0x18e1342]        # 1e8d1c0
  5abe7e:	48 8d 80 00 cd 01 00 	lea    rax,[rax+0x1cd00]
  5abe85:	48 89 c7             	mov    rdi,rax
  5abe88:	e8 4b f5 e9 ff       	call   44b3d8
  5abe8d:	41 89 c4             	mov    r12d,eax
  5abe90:	48 8b 05 29 13 8e 01 	mov    rax,QWORD PTR [rip+0x18e1329]        # 1e8d1c0
  5abe97:	48 8d 98 00 cd 01 00 	lea    rbx,[rax+0x1cd00]
  5abe9e:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abea5:	48 89 c7             	mov    rdi,rax
  5abea8:	e8 5b e0 f0 ff       	call   4b9f08
  5abead:	44 89 e1             	mov    ecx,r12d
  5abeb0:	48 89 da             	mov    rdx,rbx
  5abeb3:	48 8d 35 36 b7 dd 00 	lea    rsi,[rip+0xddb736]        # 13875f0
  5abeba:	89 c7                	mov    edi,eax
  5abebc:	e8 ab 7e 15 00       	call   703d6c
  5abec1:	e9 28 0b 00 00       	jmp    5ac9ee
  5abec6:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abecd:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5abed3:	85 c0                	test   eax,eax
  5abed5:	74 7d                	je     5abf54
  5abed7:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abede:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5abee4:	83 f8 01             	cmp    eax,0x1
  5abee7:	75 12                	jne    5abefb
  5abee9:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abef0:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5abef6:	83 f8 02             	cmp    eax,0x2
  5abef9:	74 59                	je     5abf54
  5abefb:	c7 85 18 ff ff ff 00 	mov    DWORD PTR [rbp-0xe8],0x0
  5abf02:	00 00 00 
  5abf05:	48 8b 05 b4 12 8e 01 	mov    rax,QWORD PTR [rip+0x18e12b4]        # 1e8d1c0
  5abf0c:	48 8d 80 00 8a 01 00 	lea    rax,[rax+0x18a00]
  5abf13:	48 89 c7             	mov    rdi,rax
  5abf16:	e8 bd f4 e9 ff       	call   44b3d8
  5abf1b:	41 89 c4             	mov    r12d,eax
  5abf1e:	48 8b 05 9b 12 8e 01 	mov    rax,QWORD PTR [rip+0x18e129b]        # 1e8d1c0
  5abf25:	48 8d 98 00 8a 01 00 	lea    rbx,[rax+0x18a00]
  5abf2c:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abf33:	48 89 c7             	mov    rdi,rax
  5abf36:	e8 cd df f0 ff       	call   4b9f08
  5abf3b:	44 89 e1             	mov    ecx,r12d
  5abf3e:	48 89 da             	mov    rdx,rbx
  5abf41:	48 8d 35 a8 b6 dd 00 	lea    rsi,[rip+0xddb6a8]        # 13875f0
  5abf48:	89 c7                	mov    edi,eax
  5abf4a:	e8 1d 7e 15 00       	call   703d6c
  5abf4f:	e9 9a 0a 00 00       	jmp    5ac9ee
  5abf54:	83 bd 54 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1ac],0x0
  5abf5b:	0f 85 b1 00 00 00    	jne    5ac012
  5abf61:	c7 85 18 ff ff ff 00 	mov    DWORD PTR [rbp-0xe8],0x0
  5abf68:	00 00 00 
  5abf6b:	8b 85 1c ff ff ff    	mov    eax,DWORD PTR [rbp-0xe4]
  5abf71:	69 c0 e8 03 00 00    	imul   eax,eax,0x3e8
  5abf77:	89 c3                	mov    ebx,eax
  5abf79:	03 9d 20 ff ff ff    	add    ebx,DWORD PTR [rbp-0xe0]
  5abf7f:	44 8b a5 74 fe ff ff 	mov    r12d,DWORD PTR [rbp-0x18c]
  5abf86:	e8 bd 19 6e 00       	call   c8d948
  5abf8b:	48 8b 95 10 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xf0]
  5abf92:	89 5c 24 08          	mov    DWORD PTR [rsp+0x8],ebx
  5abf96:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  5abf9d:	00 
  5abf9e:	41 b9 00 00 00 00    	mov    r9d,0x0
  5abfa4:	45 89 e0             	mov    r8d,r12d
  5abfa7:	48 89 d1             	mov    rcx,rdx
  5abfaa:	48 8d 15 40 b6 dd 00 	lea    rdx,[rip+0xddb640]        # 13875f1
  5abfb1:	be 0e 00 00 00       	mov    esi,0xe
  5abfb6:	48 89 c7             	mov    rdi,rax
  5abfb9:	e8 6c 1a 6e 00       	call   c8da2a
  5abfbe:	48 83 bd 10 ff ff ff 	cmp    QWORD PTR [rbp-0xf0],0x0
  5abfc5:	00 
  5abfc6:	0f 84 ee 09 00 00    	je     5ac9ba
  5abfcc:	48 8b 85 10 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf0]
  5abfd3:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  5abfd9:	85 c0                	test   eax,eax
  5abfdb:	0f 88 dc 09 00 00    	js     5ac9bd
  5abfe1:	48 8b 85 10 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf0]
  5abfe8:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  5abfee:	b9 00 00 00 00       	mov    ecx,0x0
  5abff3:	ba 20 00 00 00       	mov    edx,0x20
  5abff8:	89 c6                	mov    esi,eax
  5abffa:	48 8b 05 e7 09 8e 01 	mov    rax,QWORD PTR [rip+0x18e09e7]        # 1e8c9e8
  5ac001:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5ac008:	e8 6d 37 0a 00       	call   64f77a
  5ac00d:	e9 dc 09 00 00       	jmp    5ac9ee
  5ac012:	c7 85 bc fe ff ff 00 	mov    DWORD PTR [rbp-0x144],0x0
  5ac019:	00 00 00 
  5ac01c:	c7 85 b8 fe ff ff 00 	mov    DWORD PTR [rbp-0x148],0x0
  5ac023:	00 00 00 
  5ac026:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac02d:	48 8d 95 b8 fe ff ff 	lea    rdx,[rbp-0x148]
  5ac034:	48 8d 8d bc fe ff ff 	lea    rcx,[rbp-0x144]
  5ac03b:	48 89 ce             	mov    rsi,rcx
  5ac03e:	48 89 c7             	mov    rdi,rax
  5ac041:	e8 44 3c 05 00       	call   5ffc8a
  5ac046:	8b 95 bc fe ff ff    	mov    edx,DWORD PTR [rbp-0x144]
  5ac04c:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac053:	89 90 f4 12 00 00    	mov    DWORD PTR [rax+0x12f4],edx
  5ac059:	8b 95 b8 fe ff ff    	mov    edx,DWORD PTR [rbp-0x148]
  5ac05f:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac066:	89 90 f8 12 00 00    	mov    DWORD PTR [rax+0x12f8],edx
  5ac06c:	8b 85 20 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe0]
  5ac072:	c1 e0 10             	shl    eax,0x10
  5ac075:	89 c2                	mov    edx,eax
  5ac077:	03 95 1c ff ff ff    	add    edx,DWORD PTR [rbp-0xe4]
  5ac07d:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac084:	89 90 fc 12 00 00    	mov    DWORD PTR [rax+0x12fc],edx
  5ac08a:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac091:	c7 80 00 13 00 00 00 	mov    DWORD PTR [rax+0x1300],0xa0a0000
  5ac098:	00 0a 0a 
  5ac09b:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac0a2:	48 89 c7             	mov    rdi,rax
  5ac0a5:	e8 62 c7 00 00       	call   5b880c
  5ac0aa:	85 c0                	test   eax,eax
  5ac0ac:	0f 95 c0             	setne  al
  5ac0af:	84 c0                	test   al,al
  5ac0b1:	74 22                	je     5ac0d5
  5ac0b3:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac0ba:	8b 80 b0 18 00 00    	mov    eax,DWORD PTR [rax+0x18b0]
  5ac0c0:	8d 50 ff             	lea    edx,[rax-0x1]
  5ac0c3:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac0ca:	89 90 b0 18 00 00    	mov    DWORD PTR [rax+0x18b0],edx
  5ac0d0:	e9 19 09 00 00       	jmp    5ac9ee
  5ac0d5:	c7 85 18 ff ff ff 00 	mov    DWORD PTR [rbp-0xe8],0x0
  5ac0dc:	00 00 00 
  5ac0df:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac0e6:	66 c7 80 88 13 00 00 	mov    WORD PTR [rax+0x1388],0x0
  5ac0ed:	00 00 
  5ac0ef:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac0f6:	c6 80 8a 13 00 00 00 	mov    BYTE PTR [rax+0x138a],0x0
  5ac0fd:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac104:	48 89 c7             	mov    rdi,rax
  5ac107:	e8 6a a1 00 00       	call   5b6276
  5ac10c:	e9 dd 08 00 00       	jmp    5ac9ee
  5ac111:	48 83 bd 10 ff ff ff 	cmp    QWORD PTR [rbp-0xf0],0x0
  5ac118:	00 
  5ac119:	74 1f                	je     5ac13a
  5ac11b:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac122:	be 02 00 00 00       	mov    esi,0x2
  5ac127:	48 89 c7             	mov    rdi,rax
  5ac12a:	e8 b3 87 f2 ff       	call   4d48e2
  5ac12f:	85 c0                	test   eax,eax
  5ac131:	74 07                	je     5ac13a
  5ac133:	b8 01 00 00 00       	mov    eax,0x1
  5ac138:	eb 05                	jmp    5ac13f
  5ac13a:	b8 00 00 00 00       	mov    eax,0x0
  5ac13f:	84 c0                	test   al,al
  5ac141:	0f 84 79 08 00 00    	je     5ac9c0
  5ac147:	48 8b 85 10 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf0]
  5ac14e:	48 05 a8 03 00 00    	add    rax,0x3a8
  5ac154:	be 0a 00 00 00       	mov    esi,0xa
  5ac159:	48 89 c7             	mov    rdi,rax
  5ac15c:	e8 1b d8 1b 00       	call   76997c
  5ac161:	89 85 6c ff ff ff    	mov    DWORD PTR [rbp-0x94],eax
  5ac167:	83 bd 6c ff ff ff 00 	cmp    DWORD PTR [rbp-0x94],0x0
  5ac16e:	0f 8e 4f 08 00 00    	jle    5ac9c3
  5ac174:	48 8b 05 4d 23 8e 01 	mov    rax,QWORD PTR [rip+0x18e234d]        # 1e8e4c8
  5ac17b:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  5ac182:	8b 95 6c ff ff ff    	mov    edx,DWORD PTR [rbp-0x94]
  5ac188:	89 d6                	mov    esi,edx
  5ac18a:	48 89 c7             	mov    rdi,rax
  5ac18d:	e8 ee 7c f4 ff       	call   4f3e80
  5ac192:	48 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rax
  5ac199:	48 83 bd 70 ff ff ff 	cmp    QWORD PTR [rbp-0x90],0x0
  5ac1a0:	00 
  5ac1a1:	0f 84 1f 08 00 00    	je     5ac9c6
  5ac1a7:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac1ae:	ba 00 00 00 00       	mov    edx,0x0
  5ac1b3:	be 02 00 00 00       	mov    esi,0x2
  5ac1b8:	48 89 c7             	mov    rdi,rax
  5ac1bb:	e8 d8 d1 ff ff       	call   5a9398
  5ac1c0:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  5ac1c7:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  5ac1ce:	66 85 c0             	test   ax,ax
  5ac1d1:	74 19                	je     5ac1ec
  5ac1d3:	48 8b 95 78 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x188]
  5ac1da:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  5ac1e1:	48 89 d6             	mov    rsi,rdx
  5ac1e4:	48 89 c7             	mov    rdi,rax
  5ac1e7:	e8 d0 fe 19 00       	call   74c0bc
  5ac1ec:	48 8b 85 10 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf0]
  5ac1f3:	48 05 20 5b 00 00    	add    rax,0x5b20
  5ac1f9:	48 89 c7             	mov    rdi,rax
  5ac1fc:	e8 b3 4b f6 ff       	call   510db4
  5ac201:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac208:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ac20e:	be 00 01 00 00       	mov    esi,0x100
  5ac213:	48 89 c7             	mov    rdi,rax
  5ac216:	e8 b9 38 06 00       	call   60fad4
  5ac21b:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  5ac222:	8b 80 74 05 00 00    	mov    eax,DWORD PTR [rax+0x574]
  5ac228:	85 c0                	test   eax,eax
  5ac22a:	0f 84 99 07 00 00    	je     5ac9c9
  5ac230:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  5ac237:	48 89 c7             	mov    rdi,rax
  5ac23a:	e8 9d dc f0 ff       	call   4b9edc
  5ac23f:	89 c2                	mov    edx,eax
  5ac241:	48 8d 85 a0 fe ff ff 	lea    rax,[rbp-0x160]
  5ac248:	48 8d 35 af b3 dd 00 	lea    rsi,[rip+0xddb3af]        # 13875fe
  5ac24f:	48 89 c7             	mov    rdi,rax
  5ac252:	b8 00 00 00 00       	mov    eax,0x0
  5ac257:	e8 5c fd e9 ff       	call   44bfb8
  5ac25c:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  5ac263:	8b 90 74 05 00 00    	mov    edx,DWORD PTR [rax+0x574]
  5ac269:	48 8b 85 10 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf0]
  5ac270:	48 8d 8d a0 fe ff ff 	lea    rcx,[rbp-0x160]
  5ac277:	41 b9 01 00 00 00    	mov    r9d,0x1
  5ac27d:	49 89 c8             	mov    r8,rcx
  5ac280:	48 8d 0d 7a b3 dd 00 	lea    rcx,[rip+0xddb37a]        # 1387601
  5ac287:	48 89 c6             	mov    rsi,rax
  5ac28a:	48 8b 05 57 07 8e 01 	mov    rax,QWORD PTR [rip+0x18e0757]        # 1e8c9e8
  5ac291:	48 89 c7             	mov    rdi,rax
  5ac294:	e8 73 54 f0 ff       	call   4b170c
  5ac299:	e9 50 07 00 00       	jmp    5ac9ee
  5ac29e:	c7 85 18 ff ff ff 00 	mov    DWORD PTR [rbp-0xe8],0x0
  5ac2a5:	00 00 00 
  5ac2a8:	8b 85 1c ff ff ff    	mov    eax,DWORD PTR [rbp-0xe4]
  5ac2ae:	89 85 78 ff ff ff    	mov    DWORD PTR [rbp-0x88],eax
  5ac2b4:	8b 85 20 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe0]
  5ac2ba:	89 85 7c ff ff ff    	mov    DWORD PTR [rbp-0x84],eax
  5ac2c0:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  5ac2c6:	89 c6                	mov    esi,eax
  5ac2c8:	48 8b 05 51 16 8e 01 	mov    rax,QWORD PTR [rip+0x18e1651]        # 1e8d920
  5ac2cf:	48 89 c7             	mov    rdi,rax
  5ac2d2:	e8 79 af 02 00       	call   5d7250
  5ac2d7:	83 f8 19             	cmp    eax,0x19
  5ac2da:	75 5d                	jne    5ac339
  5ac2dc:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac2e3:	48 8d 90 d8 14 00 00 	lea    rdx,[rax+0x14d8]
  5ac2ea:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  5ac2f0:	89 c6                	mov    esi,eax
  5ac2f2:	48 89 d7             	mov    rdi,rdx
  5ac2f5:	e8 f4 12 fc ff       	call   56d5ee
  5ac2fa:	85 c0                	test   eax,eax
  5ac2fc:	74 3b                	je     5ac339
  5ac2fe:	83 bd 7c ff ff ff 00 	cmp    DWORD PTR [rbp-0x84],0x0
  5ac305:	7e 32                	jle    5ac339
  5ac307:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac30e:	48 8d 88 d8 14 00 00 	lea    rcx,[rax+0x14d8]
  5ac315:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  5ac31b:	ba 01 00 00 00       	mov    edx,0x1
  5ac320:	89 c6                	mov    esi,eax
  5ac322:	48 89 cf             	mov    rdi,rcx
  5ac325:	e8 bc 61 f4 ff       	call   4f24e6
  5ac32a:	3b 85 7c ff ff ff    	cmp    eax,DWORD PTR [rbp-0x84]
  5ac330:	7c 07                	jl     5ac339
  5ac332:	b8 01 00 00 00       	mov    eax,0x1
  5ac337:	eb 05                	jmp    5ac33e
  5ac339:	b8 00 00 00 00       	mov    eax,0x0
  5ac33e:	84 c0                	test   al,al
  5ac340:	0f 84 86 06 00 00    	je     5ac9cc
  5ac346:	8b 95 7c ff ff ff    	mov    edx,DWORD PTR [rbp-0x84]
  5ac34c:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  5ac352:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5ac358:	b9 00 00 00 00       	mov    ecx,0x0
  5ac35d:	89 c6                	mov    esi,eax
  5ac35f:	48 8b 05 ba 15 8e 01 	mov    rax,QWORD PTR [rip+0x18e15ba]        # 1e8d920
  5ac366:	48 89 c7             	mov    rdi,rax
  5ac369:	e8 d2 3d 11 00       	call   6c0140
  5ac36e:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  5ac372:	48 83 7d 80 00       	cmp    QWORD PTR [rbp-0x80],0x0
  5ac377:	0f 84 52 06 00 00    	je     5ac9cf
  5ac37d:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac384:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5ac387:	8b 95 7c ff ff ff    	mov    edx,DWORD PTR [rbp-0x84]
  5ac38d:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5ac391:	41 b8 00 00 00 00    	mov    r8d,0x0
  5ac397:	b9 01 00 00 00       	mov    ecx,0x1
  5ac39c:	89 de                	mov    esi,ebx
  5ac39e:	48 89 c7             	mov    rdi,rax
  5ac3a1:	e8 76 26 0f 00       	call   69ea1c
  5ac3a6:	85 c0                	test   eax,eax
  5ac3a8:	0f 95 c0             	setne  al
  5ac3ab:	84 c0                	test   al,al
  5ac3ad:	0f 84 1f 06 00 00    	je     5ac9d2
  5ac3b3:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac3ba:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5ac3bd:	8b 95 7c ff ff ff    	mov    edx,DWORD PTR [rbp-0x84]
  5ac3c3:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5ac3c7:	41 b8 00 00 00 00    	mov    r8d,0x0
  5ac3cd:	b9 00 00 00 00       	mov    ecx,0x0
  5ac3d2:	89 de                	mov    esi,ebx
  5ac3d4:	48 89 c7             	mov    rdi,rax
  5ac3d7:	e8 40 26 0f 00       	call   69ea1c
  5ac3dc:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac3e3:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  5ac3e6:	89 c1                	mov    ecx,eax
  5ac3e8:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac3ef:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5ac3f2:	8b 95 7c ff ff ff    	mov    edx,DWORD PTR [rbp-0x84]
  5ac3f8:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5ac3fc:	41 b9 00 00 00 00    	mov    r9d,0x0
  5ac402:	41 89 c8             	mov    r8d,ecx
  5ac405:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5ac40a:	89 de                	mov    esi,ebx
  5ac40c:	48 89 c7             	mov    rdi,rax
  5ac40f:	e8 f0 63 0f 00       	call   6a2804
  5ac414:	e9 d5 05 00 00       	jmp    5ac9ee
  5ac419:	c7 85 18 ff ff ff 00 	mov    DWORD PTR [rbp-0xe8],0x0
  5ac420:	00 00 00 
  5ac423:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5ac429:	25 ff ff 00 00       	and    eax,0xffff
  5ac42e:	89 45 88             	mov    DWORD PTR [rbp-0x78],eax
  5ac431:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5ac437:	c1 f8 10             	sar    eax,0x10
  5ac43a:	89 45 8c             	mov    DWORD PTR [rbp-0x74],eax
  5ac43d:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  5ac440:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  5ac443:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5ac449:	b9 00 00 00 00       	mov    ecx,0x0
  5ac44e:	89 c6                	mov    esi,eax
  5ac450:	48 8b 05 c9 14 8e 01 	mov    rax,QWORD PTR [rip+0x18e14c9]        # 1e8d920
  5ac457:	48 89 c7             	mov    rdi,rax
  5ac45a:	e8 e1 3c 11 00       	call   6c0140
  5ac45f:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  5ac463:	48 83 7d 90 00       	cmp    QWORD PTR [rbp-0x70],0x0
  5ac468:	0f 84 67 05 00 00    	je     5ac9d5
  5ac46e:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5ac472:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ac475:	48 83 c0 10          	add    rax,0x10
  5ac479:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ac47c:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  5ac480:	be 1a 00 00 00       	mov    esi,0x1a
  5ac485:	48 89 d7             	mov    rdi,rdx
  5ac488:	ff d0                	call   rax
  5ac48a:	83 e0 04             	and    eax,0x4
  5ac48d:	85 c0                	test   eax,eax
  5ac48f:	0f 94 c0             	sete   al
  5ac492:	84 c0                	test   al,al
  5ac494:	0f 85 3e 05 00 00    	jne    5ac9d8
  5ac49a:	8b 85 1c ff ff ff    	mov    eax,DWORD PTR [rbp-0xe4]
  5ac4a0:	89 85 9c fe ff ff    	mov    DWORD PTR [rbp-0x164],eax
  5ac4a6:	8b 85 20 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe0]
  5ac4ac:	89 85 98 fe ff ff    	mov    DWORD PTR [rbp-0x168],eax
  5ac4b2:	48 c7 45 98 00 00 00 	mov    QWORD PTR [rbp-0x68],0x0
  5ac4b9:	00 
  5ac4ba:	8b 85 9c fe ff ff    	mov    eax,DWORD PTR [rbp-0x164]
  5ac4c0:	83 f8 ff             	cmp    eax,0xffffffff
  5ac4c3:	75 5d                	jne    5ac522
  5ac4c5:	8b 85 98 fe ff ff    	mov    eax,DWORD PTR [rbp-0x168]
  5ac4cb:	89 c1                	mov    ecx,eax
  5ac4cd:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac4d4:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  5ac4d7:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac4de:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5ac4e1:	89 c6                	mov    esi,eax
  5ac4e3:	48 8b 05 fe 04 8e 01 	mov    rax,QWORD PTR [rip+0x18e04fe]        # 1e8c9e8
  5ac4ea:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5ac4f1:	e8 14 4f 09 00       	call   64140a
  5ac4f6:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  5ac4f9:	83 7d c0 00          	cmp    DWORD PTR [rbp-0x40],0x0
  5ac4fd:	0f 8e d8 04 00 00    	jle    5ac9db
  5ac503:	48 8b 05 be 1f 8e 01 	mov    rax,QWORD PTR [rip+0x18e1fbe]        # 1e8e4c8
  5ac50a:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5ac511:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  5ac514:	89 d6                	mov    esi,edx
  5ac516:	48 89 c7             	mov    rdi,rax
  5ac519:	e8 10 ef f0 ff       	call   4bb42e
  5ac51e:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  5ac522:	48 c7 45 a0 00 00 00 	mov    QWORD PTR [rbp-0x60],0x0
  5ac529:	00 
  5ac52a:	48 c7 45 a8 00 00 00 	mov    QWORD PTR [rbp-0x58],0x0
  5ac531:	00 
  5ac532:	48 83 7d 98 00       	cmp    QWORD PTR [rbp-0x68],0x0
  5ac537:	74 17                	je     5ac550
  5ac539:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ac53d:	48 89 c7             	mov    rdi,rax
  5ac540:	e8 a9 d9 f0 ff       	call   4b9eee
  5ac545:	85 c0                	test   eax,eax
  5ac547:	74 07                	je     5ac550
  5ac549:	b8 01 00 00 00       	mov    eax,0x1
  5ac54e:	eb 05                	jmp    5ac555
  5ac550:	b8 00 00 00 00       	mov    eax,0x0
  5ac555:	84 c0                	test   al,al
  5ac557:	74 2a                	je     5ac583
  5ac559:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ac55d:	48 89 c7             	mov    rdi,rax
  5ac560:	e8 a3 d9 f0 ff       	call   4b9f08
  5ac565:	89 c2                	mov    edx,eax
  5ac567:	48 8b 05 5a 1f 8e 01 	mov    rax,QWORD PTR [rip+0x18e1f5a]        # 1e8e4c8
  5ac56e:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  5ac575:	89 d6                	mov    esi,edx
  5ac577:	48 89 c7             	mov    rdi,rax
  5ac57a:	e8 bd 89 f2 ff       	call   4d4f3c
  5ac57f:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  5ac583:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac58a:	48 89 c7             	mov    rdi,rax
  5ac58d:	e8 5c d9 f0 ff       	call   4b9eee
  5ac592:	85 c0                	test   eax,eax
  5ac594:	0f 95 c0             	setne  al
  5ac597:	84 c0                	test   al,al
  5ac599:	74 2d                	je     5ac5c8
  5ac59b:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac5a2:	48 89 c7             	mov    rdi,rax
  5ac5a5:	e8 5e d9 f0 ff       	call   4b9f08
  5ac5aa:	89 c2                	mov    edx,eax
  5ac5ac:	48 8b 05 15 1f 8e 01 	mov    rax,QWORD PTR [rip+0x18e1f15]        # 1e8e4c8
  5ac5b3:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  5ac5ba:	89 d6                	mov    esi,edx
  5ac5bc:	48 89 c7             	mov    rdi,rax
  5ac5bf:	e8 78 89 f2 ff       	call   4d4f3c
  5ac5c4:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  5ac5c8:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5ac5cc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ac5cf:	48 83 c0 10          	add    rax,0x10
  5ac5d3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ac5d6:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  5ac5da:	be 04 00 00 00       	mov    esi,0x4
  5ac5df:	48 89 d7             	mov    rdi,rdx
  5ac5e2:	ff d0                	call   rax
  5ac5e4:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  5ac5e7:	83 7d b4 02          	cmp    DWORD PTR [rbp-0x4c],0x2
  5ac5eb:	74 0a                	je     5ac5f7
  5ac5ed:	83 7d b4 15          	cmp    DWORD PTR [rbp-0x4c],0x15
  5ac5f1:	0f 85 e7 03 00 00    	jne    5ac9de
  5ac5f7:	48 8b 05 ca 1e 8e 01 	mov    rax,QWORD PTR [rip+0x18e1eca]        # 1e8e4c8
  5ac5fe:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5ac601:	89 c2                	mov    edx,eax
  5ac603:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac60a:	48 8d 88 d8 14 00 00 	lea    rcx,[rax+0x14d8]
  5ac611:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  5ac614:	89 c6                	mov    esi,eax
  5ac616:	48 89 cf             	mov    rdi,rcx
  5ac619:	e8 14 8e 10 00       	call   6b5432
  5ac61e:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  5ac621:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  5ac625:	0f 8f b6 03 00 00    	jg     5ac9e1
  5ac62b:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac632:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5ac635:	48 8d b5 98 fe ff ff 	lea    rsi,[rbp-0x168]
  5ac63c:	48 8d 8d 9c fe ff ff 	lea    rcx,[rbp-0x164]
  5ac643:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  5ac646:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5ac64a:	49 89 f0             	mov    r8,rsi
  5ac64d:	89 de                	mov    esi,ebx
  5ac64f:	48 89 c7             	mov    rdi,rax
  5ac652:	e8 1f 41 0f 00       	call   6a0776
  5ac657:	85 c0                	test   eax,eax
  5ac659:	0f 94 c0             	sete   al
  5ac65c:	84 c0                	test   al,al
  5ac65e:	0f 85 80 03 00 00    	jne    5ac9e4
  5ac664:	8b 85 9c fe ff ff    	mov    eax,DWORD PTR [rbp-0x164]
  5ac66a:	83 f8 ff             	cmp    eax,0xffffffff
  5ac66d:	75 5d                	jne    5ac6cc
  5ac66f:	8b 85 98 fe ff ff    	mov    eax,DWORD PTR [rbp-0x168]
  5ac675:	89 c1                	mov    ecx,eax
  5ac677:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac67e:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  5ac681:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac688:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5ac68b:	89 c6                	mov    esi,eax
  5ac68d:	48 8b 05 54 03 8e 01 	mov    rax,QWORD PTR [rip+0x18e0354]        # 1e8c9e8
  5ac694:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5ac69b:	e8 6a 4d 09 00       	call   64140a
  5ac6a0:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  5ac6a3:	83 7d c8 00          	cmp    DWORD PTR [rbp-0x38],0x0
  5ac6a7:	0f 8e 3a 03 00 00    	jle    5ac9e7
  5ac6ad:	48 8b 05 14 1e 8e 01 	mov    rax,QWORD PTR [rip+0x18e1e14]        # 1e8e4c8
  5ac6b4:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5ac6bb:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  5ac6be:	89 d6                	mov    esi,edx
  5ac6c0:	48 89 c7             	mov    rdi,rax
  5ac6c3:	e8 66 ed f0 ff       	call   4bb42e
  5ac6c8:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  5ac6cc:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac6d3:	48 8d 98 d8 14 00 00 	lea    rbx,[rax+0x14d8]
  5ac6da:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  5ac6dd:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  5ac6e0:	41 b9 00 00 00 00    	mov    r9d,0x0
  5ac6e6:	41 b8 00 00 00 00    	mov    r8d,0x0
  5ac6ec:	b9 00 00 00 00       	mov    ecx,0x0
  5ac6f1:	89 c6                	mov    esi,eax
  5ac6f3:	48 89 df             	mov    rdi,rbx
  5ac6f6:	e8 23 7b 10 00       	call   6b421e
  5ac6fb:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac702:	48 8d 95 90 fe ff ff 	lea    rdx,[rbp-0x170]
  5ac709:	48 8d 8d 94 fe ff ff 	lea    rcx,[rbp-0x16c]
  5ac710:	48 89 ce             	mov    rsi,rcx
  5ac713:	48 89 c7             	mov    rdi,rax
  5ac716:	e8 6f 35 05 00       	call   5ffc8a
  5ac71b:	c7 85 8c fe ff ff 00 	mov    DWORD PTR [rbp-0x174],0x0
  5ac722:	00 00 00 
  5ac725:	c7 85 88 fe ff ff 00 	mov    DWORD PTR [rbp-0x178],0x0
  5ac72c:	00 00 00 
  5ac72f:	8b 85 9c fe ff ff    	mov    eax,DWORD PTR [rbp-0x164]
  5ac735:	83 f8 ff             	cmp    eax,0xffffffff
  5ac738:	75 2d                	jne    5ac767
  5ac73a:	48 83 7d 98 00       	cmp    QWORD PTR [rbp-0x68],0x0
  5ac73f:	0f 84 a5 02 00 00    	je     5ac9ea
  5ac745:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ac749:	48 8d 95 88 fe ff ff 	lea    rdx,[rbp-0x178]
  5ac750:	48 8d 8d 8c fe ff ff 	lea    rcx,[rbp-0x174]
  5ac757:	48 89 ce             	mov    rsi,rcx
  5ac75a:	48 89 c7             	mov    rdi,rax
  5ac75d:	e8 28 35 05 00       	call   5ffc8a
  5ac762:	e9 cd 00 00 00       	jmp    5ac834
  5ac767:	8b 85 9c fe ff ff    	mov    eax,DWORD PTR [rbp-0x164]
  5ac76d:	83 f8 fe             	cmp    eax,0xfffffffe
  5ac770:	0f 85 a6 00 00 00    	jne    5ac81c
  5ac776:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac77d:	8b 80 f8 12 00 00    	mov    eax,DWORD PTR [rax+0x12f8]
  5ac783:	89 c6                	mov    esi,eax
  5ac785:	48 8b 05 74 18 8e 01 	mov    rax,QWORD PTR [rip+0x18e1874]        # 1e8e000
  5ac78c:	48 89 c7             	mov    rdi,rax
  5ac78f:	e8 14 b1 02 00       	call   5d78a8
  5ac794:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5ac797:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  5ac79e:	00 
  5ac79f:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  5ac7a3:	7e 4b                	jle    5ac7f0
  5ac7a5:	48 8b 05 a4 ea 8d 01 	mov    rax,QWORD PTR [rip+0x18deaa4]        # 1e8b250
  5ac7ac:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  5ac7af:	3b 45 cc             	cmp    eax,DWORD PTR [rbp-0x34]
  5ac7b2:	7e 3c                	jle    5ac7f0
  5ac7b4:	48 8b 05 45 18 8e 01 	mov    rax,QWORD PTR [rip+0x18e1845]        # 1e8e000
  5ac7bb:	48 89 c7             	mov    rdi,rax
  5ac7be:	e8 0f b1 02 00       	call   5d78d2
  5ac7c3:	48 89 c1             	mov    rcx,rax
  5ac7c6:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  5ac7c9:	48 63 d0             	movsxd rdx,eax
  5ac7cc:	48 89 d0             	mov    rax,rdx
  5ac7cf:	48 c1 e0 03          	shl    rax,0x3
  5ac7d3:	48 01 d0             	add    rax,rdx
  5ac7d6:	48 c1 e0 05          	shl    rax,0x5
  5ac7da:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5ac7de:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  5ac7e2:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  5ac7e7:	74 07                	je     5ac7f0
  5ac7e9:	b8 01 00 00 00       	mov    eax,0x1
  5ac7ee:	eb 05                	jmp    5ac7f5
  5ac7f0:	b8 00 00 00 00       	mov    eax,0x0
  5ac7f5:	84 c0                	test   al,al
  5ac7f7:	0f 84 f0 01 00 00    	je     5ac9ed
  5ac7fd:	48 8d 95 88 fe ff ff 	lea    rdx,[rbp-0x178]
  5ac804:	48 8d 8d 8c fe ff ff 	lea    rcx,[rbp-0x174]
  5ac80b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5ac80f:	48 89 ce             	mov    rsi,rcx
  5ac812:	48 89 c7             	mov    rdi,rax
  5ac815:	e8 9a b2 02 00       	call   5d7ab4
  5ac81a:	eb 18                	jmp    5ac834
  5ac81c:	8b 85 9c fe ff ff    	mov    eax,DWORD PTR [rbp-0x164]
  5ac822:	89 85 8c fe ff ff    	mov    DWORD PTR [rbp-0x174],eax
  5ac828:	8b 85 98 fe ff ff    	mov    eax,DWORD PTR [rbp-0x168]
  5ac82e:	89 85 88 fe ff ff    	mov    DWORD PTR [rbp-0x178],eax
  5ac834:	8b 95 94 fe ff ff    	mov    edx,DWORD PTR [rbp-0x16c]
  5ac83a:	8b 85 8c fe ff ff    	mov    eax,DWORD PTR [rbp-0x174]
  5ac840:	39 c2                	cmp    edx,eax
  5ac842:	75 10                	jne    5ac854
  5ac844:	8b 95 90 fe ff ff    	mov    edx,DWORD PTR [rbp-0x170]
  5ac84a:	8b 85 88 fe ff ff    	mov    eax,DWORD PTR [rbp-0x178]
  5ac850:	39 c2                	cmp    edx,eax
  5ac852:	74 4a                	je     5ac89e
  5ac854:	8b 8d 88 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x178]
  5ac85a:	8b 95 8c fe ff ff    	mov    edx,DWORD PTR [rbp-0x174]
  5ac860:	8b 9d 90 fe ff ff    	mov    ebx,DWORD PTR [rbp-0x170]
  5ac866:	8b 85 94 fe ff ff    	mov    eax,DWORD PTR [rbp-0x16c]
  5ac86c:	89 de                	mov    esi,ebx
  5ac86e:	89 c7                	mov    edi,eax
  5ac870:	e8 0c a5 f6 ff       	call   516d81
  5ac875:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5ac878:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5ac87b:	be 40 00 00 00       	mov    esi,0x40
  5ac880:	89 c7                	mov    edi,eax
  5ac882:	e8 54 a6 f6 ff       	call   516edb
  5ac887:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5ac88a:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac891:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  5ac894:	89 d6                	mov    esi,edx
  5ac896:	48 89 c7             	mov    rdi,rax
  5ac899:	e8 10 3d 05 00       	call   6005ae
  5ac89e:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  5ac8a3:	75 11                	jne    5ac8b6
  5ac8a5:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac8ac:	48 89 c7             	mov    rdi,rax
  5ac8af:	e8 48 1e 02 00       	call   5ce6fc
  5ac8b4:	eb 04                	jmp    5ac8ba
  5ac8b6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5ac8ba:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  5ac8be:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  5ac8c3:	74 37                	je     5ac8fc
  5ac8c5:	48 8b 75 98          	mov    rsi,QWORD PTR [rbp-0x68]
  5ac8c9:	48 8b 8d 78 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x188]
  5ac8d0:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  5ac8d3:	8b 5d 88             	mov    ebx,DWORD PTR [rbp-0x78]
  5ac8d6:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ac8da:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  5ac8e1:	ff 
  5ac8e2:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  5ac8e9:	41 b9 00 00 00 00    	mov    r9d,0x0
  5ac8ef:	49 89 f0             	mov    r8,rsi
  5ac8f2:	89 de                	mov    esi,ebx
  5ac8f4:	48 89 c7             	mov    rdi,rax
  5ac8f7:	e8 b6 3a f3 ff       	call   4e03b2
  5ac8fc:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  5ac8ff:	8b 4d 88             	mov    ecx,DWORD PTR [rbp-0x78]
  5ac902:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac909:	89 ce                	mov    esi,ecx
  5ac90b:	48 89 c7             	mov    rdi,rax
  5ac90e:	e8 b9 65 01 00       	call   5c2ecc
  5ac913:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac91a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ac920:	be 00 02 00 00       	mov    esi,0x200
  5ac925:	48 89 c7             	mov    rdi,rax
  5ac928:	e8 a7 31 06 00       	call   60fad4
  5ac92d:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac934:	8b 4d 8c             	mov    ecx,DWORD PTR [rbp-0x74]
  5ac937:	8b 55 88             	mov    edx,DWORD PTR [rbp-0x78]
  5ac93a:	41 b9 00 00 00 00    	mov    r9d,0x0
  5ac940:	f3 0f 10 05 5c 70 de 	movss  xmm0,DWORD PTR [rip+0xde705c]        # 13939a4
  5ac947:	00 
  5ac948:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5ac94e:	48 89 c6             	mov    rsi,rax
  5ac951:	48 8b 05 c8 0f 8e 01 	mov    rax,QWORD PTR [rip+0x18e0fc8]        # 1e8d920
  5ac958:	48 89 c7             	mov    rdi,rax
  5ac95b:	e8 ea 48 11 00       	call   6c124a
  5ac960:	44 8b ad 98 fe ff ff 	mov    r13d,DWORD PTR [rbp-0x168]
  5ac967:	44 8b a5 9c fe ff ff 	mov    r12d,DWORD PTR [rbp-0x164]
  5ac96e:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac975:	48 89 c7             	mov    rdi,rax
  5ac978:	e8 3f 7f f2 ff       	call   4d48bc
  5ac97d:	89 c3                	mov    ebx,eax
  5ac97f:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  5ac982:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5ac986:	41 b9 00 00 00 00    	mov    r9d,0x0
  5ac98c:	45 89 e8             	mov    r8d,r13d
  5ac98f:	44 89 e1             	mov    ecx,r12d
  5ac992:	89 de                	mov    esi,ebx
  5ac994:	48 89 c7             	mov    rdi,rax
  5ac997:	e8 68 5e 0f 00       	call   6a2804
  5ac99c:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5ac9a3:	00 00 00 
  5ac9a6:	eb 46                	jmp    5ac9ee
  5ac9a8:	90                   	nop
  5ac9a9:	eb 43                	jmp    5ac9ee
  5ac9ab:	90                   	nop
  5ac9ac:	eb 40                	jmp    5ac9ee
  5ac9ae:	90                   	nop
  5ac9af:	eb 3d                	jmp    5ac9ee
  5ac9b1:	90                   	nop
  5ac9b2:	eb 3a                	jmp    5ac9ee
  5ac9b4:	90                   	nop
  5ac9b5:	eb 37                	jmp    5ac9ee
  5ac9b7:	90                   	nop
  5ac9b8:	eb 34                	jmp    5ac9ee
  5ac9ba:	90                   	nop
  5ac9bb:	eb 31                	jmp    5ac9ee
  5ac9bd:	90                   	nop
  5ac9be:	eb 2e                	jmp    5ac9ee
  5ac9c0:	90                   	nop
  5ac9c1:	eb 2b                	jmp    5ac9ee
  5ac9c3:	90                   	nop
  5ac9c4:	eb 28                	jmp    5ac9ee
  5ac9c6:	90                   	nop
  5ac9c7:	eb 25                	jmp    5ac9ee
  5ac9c9:	90                   	nop
  5ac9ca:	eb 22                	jmp    5ac9ee
  5ac9cc:	90                   	nop
  5ac9cd:	eb 1f                	jmp    5ac9ee
  5ac9cf:	90                   	nop
  5ac9d0:	eb 1c                	jmp    5ac9ee
  5ac9d2:	90                   	nop
  5ac9d3:	eb 19                	jmp    5ac9ee
  5ac9d5:	90                   	nop
  5ac9d6:	eb 16                	jmp    5ac9ee
  5ac9d8:	90                   	nop
  5ac9d9:	eb 13                	jmp    5ac9ee
  5ac9db:	90                   	nop
  5ac9dc:	eb 10                	jmp    5ac9ee
  5ac9de:	90                   	nop
  5ac9df:	eb 0d                	jmp    5ac9ee
  5ac9e1:	90                   	nop
  5ac9e2:	eb 0a                	jmp    5ac9ee
  5ac9e4:	90                   	nop
  5ac9e5:	eb 07                	jmp    5ac9ee
  5ac9e7:	90                   	nop
  5ac9e8:	eb 04                	jmp    5ac9ee
  5ac9ea:	90                   	nop
  5ac9eb:	eb 01                	jmp    5ac9ee
  5ac9ed:	90                   	nop
  5ac9ee:	83 bd 18 ff ff ff 00 	cmp    DWORD PTR [rbp-0xe8],0x0
  5ac9f5:	74 47                	je     5aca3e
  5ac9f7:	8b 85 74 fe ff ff    	mov    eax,DWORD PTR [rbp-0x18c]
  5ac9fd:	0f b6 d0             	movzx  edx,al
  5aca00:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5aca07:	8b bd 24 ff ff ff    	mov    edi,DWORD PTR [rbp-0xdc]
  5aca0d:	8b b5 20 ff ff ff    	mov    esi,DWORD PTR [rbp-0xe0]
  5aca13:	8b 8d 1c ff ff ff    	mov    ecx,DWORD PTR [rbp-0xe4]
  5aca19:	8b 9d 54 fe ff ff    	mov    ebx,DWORD PTR [rbp-0x1ac]
  5aca1f:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5aca22:	41 89 f9             	mov    r9d,edi
  5aca25:	41 89 f0             	mov    r8d,esi
  5aca28:	48 89 c6             	mov    rsi,rax
  5aca2b:	48 8b 05 b6 ff 8d 01 	mov    rax,QWORD PTR [rip+0x18dffb6]        # 1e8c9e8
  5aca32:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5aca39:	e8 72 ca 09 00       	call   6494b0
  5aca3e:	8b 85 18 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe8]
  5aca44:	48 81 c4 a8 01 00 00 	add    rsp,0x1a8
  5aca4b:	5b                   	pop    rbx
  5aca4c:	41 5c                	pop    r12
  5aca4e:	41 5d                	pop    r13
  5aca50:	c9                   	leave
  5aca51:	c3                   	ret
