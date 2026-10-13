
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005ae43e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cb70>:
  5ae43e:	55                   	push   rbp
  5ae43f:	48 89 e5             	mov    rbp,rsp
  5ae442:	48 83 ec 30          	sub    rsp,0x30
  5ae446:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5ae44a:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  5ae451:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae455:	c6 80 58 01 00 00 00 	mov    BYTE PTR [rax+0x158],0x0
  5ae45c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae460:	48 8b 90 f0 12 00 00 	mov    rdx,QWORD PTR [rax+0x12f0]
  5ae467:	48 89 55 e0          	mov    QWORD PTR [rbp-0x20],rdx
  5ae46b:	48 8b 90 f8 12 00 00 	mov    rdx,QWORD PTR [rax+0x12f8]
  5ae472:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  5ae476:	48 8b 80 00 13 00 00 	mov    rax,QWORD PTR [rax+0x1300]
  5ae47d:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  5ae481:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae485:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5ae48b:	83 f8 1e             	cmp    eax,0x1e
  5ae48e:	0f 87 90 03 00 00    	ja     5ae824 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf56>
  5ae494:	89 c0                	mov    eax,eax
  5ae496:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  5ae49d:	00 
  5ae49e:	48 8d 05 6f 92 dd 00 	lea    rax,[rip+0xdd926f]        # 1387714 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x24214>
  5ae4a5:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  5ae4a8:	48 63 d0             	movsxd rdx,eax
  5ae4ab:	48 8d 05 62 92 dd 00 	lea    rax,[rip+0xdd9262]        # 1387714 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x24214>
  5ae4b2:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5ae4b6:	ff e0                	jmp    rax
  5ae4b8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae4bc:	48 89 c7             	mov    rdi,rax
  5ae4bf:	e8 b2 7d 00 00       	call   5b6276 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x849a8>
  5ae4c4:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5ae4c7:	e9 79 03 00 00       	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae4cc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae4d0:	48 89 c7             	mov    rdi,rax
  5ae4d3:	e8 08 7f 00 00       	call   5b63e0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84b12>
  5ae4d8:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5ae4db:	e9 65 03 00 00       	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae4e0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae4e4:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5ae4ea:	83 f8 0d             	cmp    eax,0xd
  5ae4ed:	75 18                	jne    5ae507 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cc39>
  5ae4ef:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae4f3:	48 89 c7             	mov    rdi,rax
  5ae4f6:	e8 db 37 ff ff       	call   5a1cd6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x70408>
  5ae4fb:	83 f8 05             	cmp    eax,0x5
  5ae4fe:	75 07                	jne    5ae507 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cc39>
  5ae500:	b8 01 00 00 00       	mov    eax,0x1
  5ae505:	eb 05                	jmp    5ae50c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cc3e>
  5ae507:	b8 00 00 00 00       	mov    eax,0x0
  5ae50c:	84 c0                	test   al,al
  5ae50e:	0f 85 21 03 00 00    	jne    5ae835 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf67>
  5ae514:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae518:	48 89 c7             	mov    rdi,rax
  5ae51b:	e8 ec a2 00 00       	call   5b880c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86f3e>
  5ae520:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5ae523:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae527:	8b 80 fc 12 00 00    	mov    eax,DWORD PTR [rax+0x12fc]
  5ae52d:	25 ff ff 00 00       	and    eax,0xffff
  5ae532:	89 c6                	mov    esi,eax
  5ae534:	48 8b 05 e5 f3 8d 01 	mov    rax,QWORD PTR [rip+0x18df3e5]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5ae53b:	48 89 c7             	mov    rdi,rax
  5ae53e:	e8 0d 8d 02 00       	call   5d7250 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5982>
  5ae543:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  5ae546:	83 7d f8 00          	cmp    DWORD PTR [rbp-0x8],0x0
  5ae54a:	75 63                	jne    5ae5af <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cce1>
  5ae54c:	83 7d fc 0b          	cmp    DWORD PTR [rbp-0x4],0xb
  5ae550:	74 2e                	je     5ae580 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ccb2>
  5ae552:	83 7d fc 0d          	cmp    DWORD PTR [rbp-0x4],0xd
  5ae556:	75 21                	jne    5ae579 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ccab>
  5ae558:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae55c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ae562:	be c2 00 00 00       	mov    esi,0xc2
  5ae567:	48 89 c7             	mov    rdi,rax
  5ae56a:	e8 cb 62 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5ae56f:	83 e0 01             	and    eax,0x1
  5ae572:	83 f0 01             	xor    eax,0x1
  5ae575:	84 c0                	test   al,al
  5ae577:	74 07                	je     5ae580 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ccb2>
  5ae579:	b8 01 00 00 00       	mov    eax,0x1
  5ae57e:	eb 05                	jmp    5ae585 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ccb7>
  5ae580:	b8 00 00 00 00       	mov    eax,0x0
  5ae585:	84 c0                	test   al,al
  5ae587:	74 75                	je     5ae5fe <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cd30>
  5ae589:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae58d:	66 c7 80 88 13 00 00 	mov    WORD PTR [rax+0x1388],0x0
  5ae594:	00 00 
  5ae596:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae59a:	c6 80 8a 13 00 00 00 	mov    BYTE PTR [rax+0x138a],0x0
  5ae5a1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae5a5:	48 89 c7             	mov    rdi,rax
  5ae5a8:	e8 c9 7c 00 00       	call   5b6276 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x849a8>
  5ae5ad:	eb 4f                	jmp    5ae5fe <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cd30>
  5ae5af:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae5b3:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ae5b9:	be c1 00 00 00       	mov    esi,0xc1
  5ae5be:	48 89 c7             	mov    rdi,rax
  5ae5c1:	e8 74 62 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5ae5c6:	83 e0 02             	and    eax,0x2
  5ae5c9:	85 c0                	test   eax,eax
  5ae5cb:	0f 95 c0             	setne  al
  5ae5ce:	84 c0                	test   al,al
  5ae5d0:	74 2c                	je     5ae5fe <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cd30>
  5ae5d2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae5d6:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ae5dc:	be 68 01 00 00       	mov    esi,0x168
  5ae5e1:	48 89 c7             	mov    rdi,rax
  5ae5e4:	e8 f3 00 06 00       	call   60e6dc <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xf148>
  5ae5e9:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  5ae5ed:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5ae5f4:	89 c6                	mov    esi,eax
  5ae5f6:	48 89 d7             	mov    rdi,rdx
  5ae5f9:	e8 ce cf 05 00       	call   60b5cc <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xc038>
  5ae5fe:	83 7d f8 00          	cmp    DWORD PTR [rbp-0x8],0x0
  5ae602:	0f 84 30 02 00 00    	je     5ae838 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf6a>
  5ae608:	83 7d fc ff          	cmp    DWORD PTR [rbp-0x4],0xffffffff
  5ae60c:	0f 84 29 02 00 00    	je     5ae83b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf6d>
  5ae612:	83 7d fc 03          	cmp    DWORD PTR [rbp-0x4],0x3
  5ae616:	0f 84 22 02 00 00    	je     5ae83e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf70>
  5ae61c:	83 7d fc 19          	cmp    DWORD PTR [rbp-0x4],0x19
  5ae620:	0f 84 1b 02 00 00    	je     5ae841 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf73>
  5ae626:	83 7d fc 06          	cmp    DWORD PTR [rbp-0x4],0x6
  5ae62a:	0f 84 14 02 00 00    	je     5ae844 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf76>
  5ae630:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae634:	48 05 30 0c 00 00    	add    rax,0xc30
  5ae63a:	48 89 c7             	mov    rdi,rax
  5ae63d:	e8 e4 9e 56 00       	call   b18526 <_ZN17KEventObserveableD1Ev@@Base+0x8692>
  5ae642:	e9 fe 01 00 00       	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae647:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae64b:	48 89 c7             	mov    rdi,rax
  5ae64e:	e8 8d 83 00 00       	call   5b69e0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85112>
  5ae653:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5ae656:	e9 ea 01 00 00       	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae65b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae65f:	48 89 c7             	mov    rdi,rax
  5ae662:	e8 03 d6 00 00       	call   5bbc6a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8a39c>
  5ae667:	c7 45 f8 01 00 00 00 	mov    DWORD PTR [rbp-0x8],0x1
  5ae66e:	e9 d2 01 00 00       	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae673:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae677:	48 05 4c 14 00 00    	add    rax,0x144c
  5ae67d:	48 89 c7             	mov    rdi,rax
  5ae680:	e8 a5 c4 02 00       	call   5dab2a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa925c>
  5ae685:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae689:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5ae68f:	89 c2                	mov    edx,eax
  5ae691:	81 ca 00 00 00 04    	or     edx,0x4000000
  5ae697:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae69b:	89 90 48 14 00 00    	mov    DWORD PTR [rax+0x1448],edx
  5ae6a1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae6a5:	48 89 c7             	mov    rdi,rax
  5ae6a8:	e8 51 85 00 00       	call   5b6bfe <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85330>
  5ae6ad:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae6b1:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5ae6b7:	89 c2                	mov    edx,eax
  5ae6b9:	81 e2 ff ff ff fb    	and    edx,0xfbffffff
  5ae6bf:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae6c3:	89 90 48 14 00 00    	mov    DWORD PTR [rax+0x1448],edx
  5ae6c9:	c7 45 f8 01 00 00 00 	mov    DWORD PTR [rbp-0x8],0x1
  5ae6d0:	e9 70 01 00 00       	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae6d5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae6d9:	48 89 c7             	mov    rdi,rax
  5ae6dc:	e8 21 d6 00 00       	call   5bbd02 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8a434>
  5ae6e1:	c7 45 f8 01 00 00 00 	mov    DWORD PTR [rbp-0x8],0x1
  5ae6e8:	e9 58 01 00 00       	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae6ed:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae6f1:	48 89 c7             	mov    rdi,rax
  5ae6f4:	e8 53 d6 00 00       	call   5bbd4c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8a47e>
  5ae6f9:	c7 45 f8 01 00 00 00 	mov    DWORD PTR [rbp-0x8],0x1
  5ae700:	e9 40 01 00 00       	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae705:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae709:	48 89 c7             	mov    rdi,rax
  5ae70c:	e8 cf b9 00 00       	call   5ba0e0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88812>
  5ae711:	e9 2f 01 00 00       	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae716:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae71a:	48 89 c7             	mov    rdi,rax
  5ae71d:	e8 1c bc 00 00       	call   5ba33e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88a70>
  5ae722:	c7 45 f8 01 00 00 00 	mov    DWORD PTR [rbp-0x8],0x1
  5ae729:	e9 17 01 00 00       	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae72e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae732:	48 89 c7             	mov    rdi,rax
  5ae735:	e8 74 bc 00 00       	call   5ba3ae <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88ae0>
  5ae73a:	c7 45 f8 01 00 00 00 	mov    DWORD PTR [rbp-0x8],0x1
  5ae741:	e9 ff 00 00 00       	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae746:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae74a:	48 89 c7             	mov    rdi,rax
  5ae74d:	e8 4e bd 00 00       	call   5ba4a0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88bd2>
  5ae752:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5ae755:	e9 eb 00 00 00       	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae75a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae75e:	48 89 c7             	mov    rdi,rax
  5ae761:	e8 cc c4 00 00       	call   5bac32 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x89364>
  5ae766:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5ae769:	e9 d7 00 00 00       	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae76e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae772:	48 89 c7             	mov    rdi,rax
  5ae775:	e8 98 c5 00 00       	call   5bad12 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x89444>
  5ae77a:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5ae77d:	e9 c3 00 00 00       	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae782:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae786:	48 89 c7             	mov    rdi,rax
  5ae789:	e8 10 ce 00 00       	call   5bb59e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x89cd0>
  5ae78e:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5ae791:	e9 af 00 00 00       	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae796:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae79a:	48 89 c7             	mov    rdi,rax
  5ae79d:	e8 20 ce 00 00       	call   5bb5c2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x89cf4>
  5ae7a2:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5ae7a5:	e9 9b 00 00 00       	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae7aa:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae7ae:	48 89 c7             	mov    rdi,rax
  5ae7b1:	e8 1c d3 00 00       	call   5bbad2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8a204>
  5ae7b6:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5ae7b9:	e9 87 00 00 00       	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae7be:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae7c2:	48 89 c7             	mov    rdi,rax
  5ae7c5:	e8 52 d0 00 00       	call   5bb81c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x89f4e>
  5ae7ca:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5ae7cd:	eb 76                	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae7cf:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae7d3:	48 89 c7             	mov    rdi,rax
  5ae7d6:	e8 bd d0 00 00       	call   5bb898 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x89fca>
  5ae7db:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5ae7de:	eb 65                	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae7e0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae7e4:	48 89 c7             	mov    rdi,rax
  5ae7e7:	e8 54 d1 00 00       	call   5bb940 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8a072>
  5ae7ec:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5ae7ef:	eb 54                	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae7f1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae7f5:	48 89 c7             	mov    rdi,rax
  5ae7f8:	e8 e3 c5 00 00       	call   5bade0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x89512>
  5ae7fd:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5ae800:	eb 43                	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae802:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae806:	48 89 c7             	mov    rdi,rax
  5ae809:	e8 76 01 02 00       	call   5ce984 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9d0b6>
  5ae80e:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5ae811:	eb 32                	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae813:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae817:	48 89 c7             	mov    rdi,rax
  5ae81a:	e8 bb c9 00 00       	call   5bb1da <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8990c>
  5ae81f:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5ae822:	eb 21                	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae824:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae828:	48 89 c7             	mov    rdi,rax
  5ae82b:	e8 46 7a 00 00       	call   5b6276 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x849a8>
  5ae830:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5ae833:	eb 10                	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae835:	90                   	nop
  5ae836:	eb 0d                	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae838:	90                   	nop
  5ae839:	eb 0a                	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae83b:	90                   	nop
  5ae83c:	eb 07                	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae83e:	90                   	nop
  5ae83f:	eb 04                	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae841:	90                   	nop
  5ae842:	eb 01                	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae844:	90                   	nop
  5ae845:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae849:	0f b6 80 58 01 00 00 	movzx  eax,BYTE PTR [rax+0x158]
  5ae850:	83 f0 01             	xor    eax,0x1
  5ae853:	84 c0                	test   al,al
  5ae855:	74 25                	je     5ae87c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cfae>
  5ae857:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae85b:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  5ae85f:	48 89 90 f0 12 00 00 	mov    QWORD PTR [rax+0x12f0],rdx
  5ae866:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  5ae86a:	48 89 90 f8 12 00 00 	mov    QWORD PTR [rax+0x12f8],rdx
  5ae871:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  5ae875:	48 89 90 00 13 00 00 	mov    QWORD PTR [rax+0x1300],rdx
  5ae87c:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  5ae87f:	c9                   	leave
  5ae880:	c3                   	ret
