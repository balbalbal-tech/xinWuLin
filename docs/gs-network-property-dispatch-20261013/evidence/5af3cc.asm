
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005af3cc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7dafe>:
  5af3cc:	55                   	push   rbp
  5af3cd:	48 89 e5             	mov    rbp,rsp
  5af3d0:	53                   	push   rbx
  5af3d1:	48 83 ec 68          	sub    rsp,0x68
  5af3d5:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  5af3d9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af3dd:	48 05 4c 14 00 00    	add    rax,0x144c
  5af3e3:	48 89 c7             	mov    rdi,rax
  5af3e6:	e8 a3 b6 02 00       	call   5daa8e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa91c0>
  5af3eb:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  5af3ef:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  5af3f4:	74 1e                	je     5af414 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7db46>
  5af3f6:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5af3fa:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af3fe:	48 89 d6             	mov    rsi,rdx
  5af401:	48 89 c7             	mov    rdi,rax
  5af404:	e8 e5 f5 ff ff       	call   5ae9ee <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7d120>
  5af409:	85 c0                	test   eax,eax
  5af40b:	74 07                	je     5af414 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7db46>
  5af40d:	b8 01 00 00 00       	mov    eax,0x1
  5af412:	eb 05                	jmp    5af419 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7db4b>
  5af414:	b8 00 00 00 00       	mov    eax,0x0
  5af419:	84 c0                	test   al,al
  5af41b:	0f 84 e7 06 00 00    	je     5afb08 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e23a>
  5af421:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af425:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5af429:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  5af42c:	48 89 88 f0 12 00 00 	mov    QWORD PTR [rax+0x12f0],rcx
  5af433:	48 8b 4a 08          	mov    rcx,QWORD PTR [rdx+0x8]
  5af437:	48 89 88 f8 12 00 00 	mov    QWORD PTR [rax+0x12f8],rcx
  5af43e:	48 8b 52 10          	mov    rdx,QWORD PTR [rdx+0x10]
  5af442:	48 89 90 00 13 00 00 	mov    QWORD PTR [rax+0x1300],rdx
  5af449:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af44d:	48 05 4c 14 00 00    	add    rax,0x144c
  5af453:	48 89 c7             	mov    rdi,rax
  5af456:	e8 71 b6 02 00       	call   5daacc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa91fe>
  5af45b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af45f:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5af463:	48 8b 8a f0 12 00 00 	mov    rcx,QWORD PTR [rdx+0x12f0]
  5af46a:	48 89 88 08 13 00 00 	mov    QWORD PTR [rax+0x1308],rcx
  5af471:	48 8b 8a f8 12 00 00 	mov    rcx,QWORD PTR [rdx+0x12f8]
  5af478:	48 89 88 10 13 00 00 	mov    QWORD PTR [rax+0x1310],rcx
  5af47f:	48 8b 92 00 13 00 00 	mov    rdx,QWORD PTR [rdx+0x1300]
  5af486:	48 89 90 18 13 00 00 	mov    QWORD PTR [rax+0x1318],rdx
  5af48d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af491:	48 89 c7             	mov    rdi,rax
  5af494:	e8 a5 ef ff ff       	call   5ae43e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cb70>
  5af499:	85 c0                	test   eax,eax
  5af49b:	0f 95 c0             	setne  al
  5af49e:	84 c0                	test   al,al
  5af4a0:	0f 84 65 06 00 00    	je     5afb0b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e23d>
  5af4a6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af4aa:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5af4ae:	48 8b 8a f0 12 00 00 	mov    rcx,QWORD PTR [rdx+0x12f0]
  5af4b5:	48 89 88 20 13 00 00 	mov    QWORD PTR [rax+0x1320],rcx
  5af4bc:	48 8b 8a f8 12 00 00 	mov    rcx,QWORD PTR [rdx+0x12f8]
  5af4c3:	48 89 88 28 13 00 00 	mov    QWORD PTR [rax+0x1328],rcx
  5af4ca:	48 8b 92 00 13 00 00 	mov    rdx,QWORD PTR [rdx+0x1300]
  5af4d1:	48 89 90 30 13 00 00 	mov    QWORD PTR [rax+0x1330],rdx
  5af4d8:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af4dc:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5af4e2:	83 f8 03             	cmp    eax,0x3
  5af4e5:	74 13                	je     5af4fa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7dc2c>
  5af4e7:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af4eb:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5af4f1:	83 f8 19             	cmp    eax,0x19
  5af4f4:	0f 85 72 04 00 00    	jne    5af96c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e09e>
  5af4fa:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af4fe:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5af505:	98                   	cwde
  5af506:	0f b7 d0             	movzx  edx,ax
  5af509:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af50d:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5af514:	0f be c0             	movsx  eax,al
  5af517:	25 ff 00 00 00       	and    eax,0xff
  5af51c:	c1 e0 10             	shl    eax,0x10
  5af51f:	01 c2                	add    edx,eax
  5af521:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af525:	0f b6 80 c0 13 00 00 	movzx  eax,BYTE PTR [rax+0x13c0]
  5af52c:	0f b6 c0             	movzx  eax,al
  5af52f:	c1 e0 18             	shl    eax,0x18
  5af532:	01 c2                	add    edx,eax
  5af534:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af538:	89 90 fc 12 00 00    	mov    DWORD PTR [rax+0x12fc],edx
  5af53e:	48 c7 45 c0 00 00 00 	mov    QWORD PTR [rbp-0x40],0x0
  5af545:	00 
  5af546:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af54a:	0f b7 80 94 13 00 00 	movzx  eax,WORD PTR [rax+0x1394]
  5af551:	66 85 c0             	test   ax,ax
  5af554:	7e 3c                	jle    5af592 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7dcc4>
  5af556:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af55a:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5af561:	0f be d0             	movsx  edx,al
  5af564:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af568:	0f b7 80 94 13 00 00 	movzx  eax,WORD PTR [rax+0x1394]
  5af56f:	98                   	cwde
  5af570:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5af576:	b9 00 00 00 00       	mov    ecx,0x0
  5af57b:	89 c6                	mov    esi,eax
  5af57d:	48 8b 05 9c e3 8d 01 	mov    rax,QWORD PTR [rip+0x18de39c]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5af584:	48 89 c7             	mov    rdi,rax
  5af587:	e8 b4 0b 11 00       	call   6c0140 <_ZN13KSkillManagerD1Ev@@Base+0x1e44>
  5af58c:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5af590:	eb 3a                	jmp    5af5cc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7dcfe>
  5af592:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af596:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5af59d:	0f be d0             	movsx  edx,al
  5af5a0:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af5a4:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5af5ab:	98                   	cwde
  5af5ac:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5af5b2:	b9 00 00 00 00       	mov    ecx,0x0
  5af5b7:	89 c6                	mov    esi,eax
  5af5b9:	48 8b 05 60 e3 8d 01 	mov    rax,QWORD PTR [rip+0x18de360]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5af5c0:	48 89 c7             	mov    rdi,rax
  5af5c3:	e8 78 0b 11 00       	call   6c0140 <_ZN13KSkillManagerD1Ev@@Base+0x1e44>
  5af5c8:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5af5cc:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  5af5d1:	74 48                	je     5af61b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7dd4d>
  5af5d3:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5af5d7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af5da:	48 83 c0 10          	add    rax,0x10
  5af5de:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af5e1:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  5af5e5:	be 04 00 00 00       	mov    esi,0x4
  5af5ea:	48 89 d7             	mov    rdi,rdx
  5af5ed:	ff d0                	call   rax
  5af5ef:	83 f8 14             	cmp    eax,0x14
  5af5f2:	75 27                	jne    5af61b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7dd4d>
  5af5f4:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5af5f8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af5fb:	48 83 c0 10          	add    rax,0x10
  5af5ff:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af602:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  5af606:	be 12 00 00 00       	mov    esi,0x12
  5af60b:	48 89 d7             	mov    rdi,rdx
  5af60e:	ff d0                	call   rax
  5af610:	85 c0                	test   eax,eax
  5af612:	7e 07                	jle    5af61b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7dd4d>
  5af614:	b8 01 00 00 00       	mov    eax,0x1
  5af619:	eb 05                	jmp    5af620 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7dd52>
  5af61b:	b8 00 00 00 00       	mov    eax,0x0
  5af620:	84 c0                	test   al,al
  5af622:	0f 84 25 02 00 00    	je     5af84d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7df7f>
  5af628:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af62c:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5af633:	0f be d8             	movsx  ebx,al
  5af636:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5af63a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af63d:	48 83 c0 10          	add    rax,0x10
  5af641:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af644:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  5af648:	be 12 00 00 00       	mov    esi,0x12
  5af64d:	48 89 d7             	mov    rdi,rdx
  5af650:	ff d0                	call   rax
  5af652:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5af658:	b9 00 00 00 00       	mov    ecx,0x0
  5af65d:	89 da                	mov    edx,ebx
  5af65f:	89 c6                	mov    esi,eax
  5af661:	48 8b 05 b8 e2 8d 01 	mov    rax,QWORD PTR [rip+0x18de2b8]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5af668:	48 89 c7             	mov    rdi,rax
  5af66b:	e8 d0 0a 11 00       	call   6c0140 <_ZN13KSkillManagerD1Ev@@Base+0x1e44>
  5af670:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  5af674:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  5af679:	0f 84 94 01 00 00    	je     5af813 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7df45>
  5af67f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5af683:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af686:	48 83 c0 20          	add    rax,0x20
  5af68a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af68d:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5af691:	0f b6 92 8a 13 00 00 	movzx  edx,BYTE PTR [rdx+0x138a]
  5af698:	0f be d2             	movsx  edx,dl
  5af69b:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  5af69f:	48 8b 5d c8          	mov    rbx,QWORD PTR [rbp-0x38]
  5af6a3:	be 10 00 00 00       	mov    esi,0x10
  5af6a8:	48 89 df             	mov    rdi,rbx
  5af6ab:	ff d0                	call   rax
  5af6ad:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5af6b0:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5af6b4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af6b7:	48 83 c0 18          	add    rax,0x18
  5af6bb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af6be:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5af6c2:	0f b6 92 8a 13 00 00 	movzx  edx,BYTE PTR [rdx+0x138a]
  5af6c9:	0f be d2             	movsx  edx,dl
  5af6cc:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  5af6d0:	be 11 00 00 00       	mov    esi,0x11
  5af6d5:	48 89 cf             	mov    rdi,rcx
  5af6d8:	ff d0                	call   rax
  5af6da:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  5af6dd:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af6e1:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5af6e8:	0f be d0             	movsx  edx,al
  5af6eb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af6ef:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5af6f2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5af6f6:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5af6fc:	b9 00 00 00 00       	mov    ecx,0x0
  5af701:	89 de                	mov    esi,ebx
  5af703:	48 89 c7             	mov    rdi,rax
  5af706:	e8 31 b1 0f 00       	call   6aa83c <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xa5a>
  5af70b:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5af70e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af712:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5af719:	0f be d0             	movsx  edx,al
  5af71c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af720:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5af723:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5af727:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5af72d:	b9 01 00 00 00       	mov    ecx,0x1
  5af732:	89 de                	mov    esi,ebx
  5af734:	48 89 c7             	mov    rdi,rax
  5af737:	e8 00 b1 0f 00       	call   6aa83c <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xa5a>
  5af73c:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5af73f:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  5af743:	7e 20                	jle    5af765 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7de97>
  5af745:	f3 0f 2a 45 d0       	cvtsi2ss xmm0,DWORD PTR [rbp-0x30]
  5af74a:	f3 0f 2a 4d d8       	cvtsi2ss xmm1,DWORD PTR [rbp-0x28]
  5af74f:	f3 0f 5e c1          	divss  xmm0,xmm1
  5af753:	f3 0f 10 0d 4d 42 de 	movss  xmm1,DWORD PTR [rip+0xde424d]        # 13939a8 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x304a8>
  5af75a:	00 
  5af75b:	f3 0f 59 c1          	mulss  xmm0,xmm1
  5af75f:	f3 0f 2c c0          	cvttss2si eax,xmm0
  5af763:	eb 05                	jmp    5af76a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7de9c>
  5af765:	b8 00 00 00 00       	mov    eax,0x0
  5af76a:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  5af76d:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  5af771:	7e 20                	jle    5af793 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7dec5>
  5af773:	f3 0f 2a 45 d4       	cvtsi2ss xmm0,DWORD PTR [rbp-0x2c]
  5af778:	f3 0f 2a 4d dc       	cvtsi2ss xmm1,DWORD PTR [rbp-0x24]
  5af77d:	f3 0f 5e c1          	divss  xmm0,xmm1
  5af781:	f3 0f 10 0d 1f 42 de 	movss  xmm1,DWORD PTR [rip+0xde421f]        # 13939a8 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x304a8>
  5af788:	00 
  5af789:	f3 0f 59 c1          	mulss  xmm0,xmm1
  5af78d:	f3 0f 2c c0          	cvttss2si eax,xmm0
  5af791:	eb 05                	jmp    5af798 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7deca>
  5af793:	b8 00 00 00 00       	mov    eax,0x0
  5af798:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5af79b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af79f:	0f b6 80 40 14 00 00 	movzx  eax,BYTE PTR [rax+0x1440]
  5af7a6:	0f be c0             	movsx  eax,al
  5af7a9:	0f b6 d0             	movzx  edx,al
  5af7ac:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af7b0:	0f b6 80 41 14 00 00 	movzx  eax,BYTE PTR [rax+0x1441]
  5af7b7:	0f b6 c0             	movzx  eax,al
  5af7ba:	c1 e0 08             	shl    eax,0x8
  5af7bd:	8d 1c 02             	lea    ebx,[rdx+rax*1]
  5af7c0:	8b 4d e0             	mov    ecx,DWORD PTR [rbp-0x20]
  5af7c3:	ba 67 66 66 66       	mov    edx,0x66666667
  5af7c8:	89 c8                	mov    eax,ecx
  5af7ca:	f7 ea                	imul   edx
  5af7cc:	c1 fa 02             	sar    edx,0x2
  5af7cf:	89 c8                	mov    eax,ecx
  5af7d1:	c1 f8 1f             	sar    eax,0x1f
  5af7d4:	89 d1                	mov    ecx,edx
  5af7d6:	29 c1                	sub    ecx,eax
  5af7d8:	89 c8                	mov    eax,ecx
  5af7da:	25 ff 00 00 00       	and    eax,0xff
  5af7df:	c1 e0 10             	shl    eax,0x10
  5af7e2:	01 c3                	add    ebx,eax
  5af7e4:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  5af7e7:	ba 67 66 66 66       	mov    edx,0x66666667
  5af7ec:	89 c8                	mov    eax,ecx
  5af7ee:	f7 ea                	imul   edx
  5af7f0:	c1 fa 02             	sar    edx,0x2
  5af7f3:	89 c8                	mov    eax,ecx
  5af7f5:	c1 f8 1f             	sar    eax,0x1f
  5af7f8:	89 d1                	mov    ecx,edx
  5af7fa:	29 c1                	sub    ecx,eax
  5af7fc:	89 c8                	mov    eax,ecx
  5af7fe:	c1 e0 18             	shl    eax,0x18
  5af801:	8d 14 03             	lea    edx,[rbx+rax*1]
  5af804:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af808:	89 90 00 13 00 00    	mov    DWORD PTR [rax+0x1300],edx
  5af80e:	e9 bb 00 00 00       	jmp    5af8ce <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e000>
  5af813:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af817:	0f b6 80 40 14 00 00 	movzx  eax,BYTE PTR [rax+0x1440]
  5af81e:	0f be c0             	movsx  eax,al
  5af821:	0f b6 d0             	movzx  edx,al
  5af824:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af828:	0f b6 80 41 14 00 00 	movzx  eax,BYTE PTR [rax+0x1441]
  5af82f:	0f b6 c0             	movzx  eax,al
  5af832:	c1 e0 08             	shl    eax,0x8
  5af835:	8d 04 02             	lea    eax,[rdx+rax*1]
  5af838:	8d 90 00 00 0a 0a    	lea    edx,[rax+0xa0a0000]
  5af83e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af842:	89 90 00 13 00 00    	mov    DWORD PTR [rax+0x1300],edx
  5af848:	e9 81 00 00 00       	jmp    5af8ce <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e000>
  5af84d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af851:	0f b6 80 40 14 00 00 	movzx  eax,BYTE PTR [rax+0x1440]
  5af858:	0f be c0             	movsx  eax,al
  5af85b:	0f b6 d0             	movzx  edx,al
  5af85e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af862:	0f b6 80 41 14 00 00 	movzx  eax,BYTE PTR [rax+0x1441]
  5af869:	0f b6 c0             	movzx  eax,al
  5af86c:	c1 e0 08             	shl    eax,0x8
  5af86f:	8d 1c 02             	lea    ebx,[rdx+rax*1]
  5af872:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af876:	8b 88 98 13 00 00    	mov    ecx,DWORD PTR [rax+0x1398]
  5af87c:	ba 67 66 66 66       	mov    edx,0x66666667
  5af881:	89 c8                	mov    eax,ecx
  5af883:	f7 ea                	imul   edx
  5af885:	c1 fa 02             	sar    edx,0x2
  5af888:	89 c8                	mov    eax,ecx
  5af88a:	c1 f8 1f             	sar    eax,0x1f
  5af88d:	89 d1                	mov    ecx,edx
  5af88f:	29 c1                	sub    ecx,eax
  5af891:	89 c8                	mov    eax,ecx
  5af893:	25 ff 00 00 00       	and    eax,0xff
  5af898:	c1 e0 10             	shl    eax,0x10
  5af89b:	01 c3                	add    ebx,eax
  5af89d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af8a1:	8b 88 9c 13 00 00    	mov    ecx,DWORD PTR [rax+0x139c]
  5af8a7:	ba 67 66 66 66       	mov    edx,0x66666667
  5af8ac:	89 c8                	mov    eax,ecx
  5af8ae:	f7 ea                	imul   edx
  5af8b0:	c1 fa 02             	sar    edx,0x2
  5af8b3:	89 c8                	mov    eax,ecx
  5af8b5:	c1 f8 1f             	sar    eax,0x1f
  5af8b8:	89 d1                	mov    ecx,edx
  5af8ba:	29 c1                	sub    ecx,eax
  5af8bc:	89 c8                	mov    eax,ecx
  5af8be:	c1 e0 18             	shl    eax,0x18
  5af8c1:	8d 14 03             	lea    edx,[rbx+rax*1]
  5af8c4:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af8c8:	89 90 00 13 00 00    	mov    DWORD PTR [rax+0x1300],edx
  5af8ce:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af8d2:	c7 80 04 13 00 00 00 	mov    DWORD PTR [rax+0x1304],0x0
  5af8d9:	00 00 00 
  5af8dc:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af8e0:	0f b7 80 94 13 00 00 	movzx  eax,WORD PTR [rax+0x1394]
  5af8e7:	66 85 c0             	test   ax,ax
  5af8ea:	7e 34                	jle    5af920 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e052>
  5af8ec:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af8f0:	0f b7 80 94 13 00 00 	movzx  eax,WORD PTR [rax+0x1394]
  5af8f7:	98                   	cwde
  5af8f8:	25 ff ff 00 00       	and    eax,0xffff
  5af8fd:	8d 90 00 00 00 40    	lea    edx,[rax+0x40000000]
  5af903:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af907:	0f b6 80 96 13 00 00 	movzx  eax,BYTE PTR [rax+0x1396]
  5af90e:	0f b6 c0             	movzx  eax,al
  5af911:	c1 e0 10             	shl    eax,0x10
  5af914:	01 c2                	add    edx,eax
  5af916:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af91a:	89 90 04 13 00 00    	mov    DWORD PTR [rax+0x1304],edx
  5af920:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af924:	48 89 c7             	mov    rdi,rax
  5af927:	e8 a4 7c 02 00       	call   5d75d0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5d02>
  5af92c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af930:	48 89 c7             	mov    rdi,rax
  5af933:	e8 b6 a5 f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5af938:	85 c0                	test   eax,eax
  5af93a:	74 16                	je     5af952 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e084>
  5af93c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af940:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5af946:	83 f8 19             	cmp    eax,0x19
  5af949:	75 07                	jne    5af952 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e084>
  5af94b:	b8 01 00 00 00       	mov    eax,0x1
  5af950:	eb 05                	jmp    5af957 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e089>
  5af952:	b8 00 00 00 00       	mov    eax,0x0
  5af957:	84 c0                	test   al,al
  5af959:	74 11                	je     5af96c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e09e>
  5af95b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af95f:	be 00 00 00 00       	mov    esi,0x0
  5af964:	48 89 c7             	mov    rdi,rax
  5af967:	e8 ee e7 01 00       	call   5ce15a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c88c>
  5af96c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af970:	48 89 c7             	mov    rdi,rax
  5af973:	e8 76 a5 f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5af978:	85 c0                	test   eax,eax
  5af97a:	75 34                	jne    5af9b0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e0e2>
  5af97c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af980:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5af986:	83 f8 02             	cmp    eax,0x2
  5af989:	74 1e                	je     5af9a9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e0db>
  5af98b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af98f:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5af995:	83 f8 12             	cmp    eax,0x12
  5af998:	74 0f                	je     5af9a9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e0db>
  5af99a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af99e:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5af9a4:	83 f8 18             	cmp    eax,0x18
  5af9a7:	75 07                	jne    5af9b0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e0e2>
  5af9a9:	b8 01 00 00 00       	mov    eax,0x1
  5af9ae:	eb 05                	jmp    5af9b5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e0e7>
  5af9b0:	b8 00 00 00 00       	mov    eax,0x0
  5af9b5:	84 c0                	test   al,al
  5af9b7:	74 26                	je     5af9df <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e111>
  5af9b9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af9bd:	48 05 c0 01 00 00    	add    rax,0x1c0
  5af9c3:	be 99 00 00 00       	mov    esi,0x99
  5af9c8:	48 89 c7             	mov    rdi,rax
  5af9cb:	e8 6a 4e f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5af9d0:	89 c2                	mov    edx,eax
  5af9d2:	c1 e2 10             	shl    edx,0x10
  5af9d5:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af9d9:	89 90 fc 12 00 00    	mov    DWORD PTR [rax+0x12fc],edx
  5af9df:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af9e3:	48 89 c7             	mov    rdi,rax
  5af9e6:	e8 03 a5 f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5af9eb:	85 c0                	test   eax,eax
  5af9ed:	0f 95 c0             	setne  al
  5af9f0:	84 c0                	test   al,al
  5af9f2:	0f 84 a7 00 00 00    	je     5afa9f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e1d1>
  5af9f8:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af9fc:	48 89 c7             	mov    rdi,rax
  5af9ff:	e8 90 01 05 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5afa04:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5afa08:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5afa0d:	0f 84 fb 00 00 00    	je     5afb0e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e240>
  5afa13:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5afa17:	8b 98 20 5b 00 00    	mov    ebx,DWORD PTR [rax+0x5b20]
  5afa1d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa21:	48 89 c7             	mov    rdi,rax
  5afa24:	e8 a1 a4 f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5afa29:	39 c3                	cmp    ebx,eax
  5afa2b:	0f 95 c0             	setne  al
  5afa2e:	84 c0                	test   al,al
  5afa30:	0f 84 db 00 00 00    	je     5afb11 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e243>
  5afa36:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa3a:	8b b0 04 13 00 00    	mov    esi,DWORD PTR [rax+0x1304]
  5afa40:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa44:	8b 98 00 13 00 00    	mov    ebx,DWORD PTR [rax+0x1300]
  5afa4a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa4e:	44 8b 80 fc 12 00 00 	mov    r8d,DWORD PTR [rax+0x12fc]
  5afa55:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa59:	8b b8 f8 12 00 00    	mov    edi,DWORD PTR [rax+0x12f8]
  5afa5f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa63:	8b 88 f4 12 00 00    	mov    ecx,DWORD PTR [rax+0x12f4]
  5afa69:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa6d:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5afa73:	0f b6 d0             	movzx  edx,al
  5afa76:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa7a:	89 74 24 08          	mov    DWORD PTR [rsp+0x8],esi
  5afa7e:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5afa81:	45 89 c1             	mov    r9d,r8d
  5afa84:	41 89 f8             	mov    r8d,edi
  5afa87:	48 89 c6             	mov    rsi,rax
  5afa8a:	48 8b 05 57 cf 8d 01 	mov    rax,QWORD PTR [rip+0x18dcf57]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5afa91:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5afa98:	e8 bd 98 09 00       	call   64935a <_ZN11KResListSvrD1Ev@@Base+0x1f1aa>
  5afa9d:	eb 73                	jmp    5afb12 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e244>
  5afa9f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afaa3:	8b b0 04 13 00 00    	mov    esi,DWORD PTR [rax+0x1304]
  5afaa9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afaad:	8b 98 00 13 00 00    	mov    ebx,DWORD PTR [rax+0x1300]
  5afab3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afab7:	44 8b 80 fc 12 00 00 	mov    r8d,DWORD PTR [rax+0x12fc]
  5afabe:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afac2:	8b b8 f8 12 00 00    	mov    edi,DWORD PTR [rax+0x12f8]
  5afac8:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afacc:	8b 88 f4 12 00 00    	mov    ecx,DWORD PTR [rax+0x12f4]
  5afad2:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afad6:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5afadc:	0f b6 d0             	movzx  edx,al
  5afadf:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afae3:	89 74 24 08          	mov    DWORD PTR [rsp+0x8],esi
  5afae7:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5afaea:	45 89 c1             	mov    r9d,r8d
  5afaed:	41 89 f8             	mov    r8d,edi
  5afaf0:	48 89 c6             	mov    rsi,rax
  5afaf3:	48 8b 05 ee ce 8d 01 	mov    rax,QWORD PTR [rip+0x18dceee]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5afafa:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5afb01:	e8 54 98 09 00       	call   64935a <_ZN11KResListSvrD1Ev@@Base+0x1f1aa>
  5afb06:	eb 0a                	jmp    5afb12 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e244>
  5afb08:	90                   	nop
  5afb09:	eb 07                	jmp    5afb12 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e244>
  5afb0b:	90                   	nop
  5afb0c:	eb 04                	jmp    5afb12 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e244>
  5afb0e:	90                   	nop
  5afb0f:	eb 01                	jmp    5afb12 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e244>
  5afb11:	90                   	nop
  5afb12:	48 83 c4 68          	add    rsp,0x68
  5afb16:	5b                   	pop    rbx
  5afb17:	c9                   	leave
  5afb18:	c3                   	ret
