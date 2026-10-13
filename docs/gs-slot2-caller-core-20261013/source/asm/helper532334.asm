
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000532334 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa66>:
  532334:	55                                              	push   rbp
  532335:	48 89 e5                                        	mov    rbp,rsp
  532338:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  53233c:	89 75 f4                                        	mov    DWORD PTR [rbp-0xc],esi
  53233f:	89 55 f0                                        	mov    DWORD PTR [rbp-0x10],edx
  532342:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532346:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  53234d:	3c 04                                           	cmp    al,0x4
  53234f:	7e 0a                                           	jle    53235b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa8d>
  532351:	b8 00 00 00 00                                  	mov    eax,0x0
  532356:	e9 ec 04 00 00                                  	jmp    532847 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf79>
  53235b:	8b 45 f4                                        	mov    eax,DWORD PTR [rbp-0xc]
  53235e:	83 e8 11                                        	sub    eax,0x11
  532361:	83 f8 1a                                        	cmp    eax,0x1a
  532364:	0f 87 65 04 00 00                               	ja     5327cf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf01>
  53236a:	89 c0                                           	mov    eax,eax
  53236c:	48 8d 14 85 00 00 00 00                         	lea    rdx,[rax*4+0x0]
  532374:	48 8d 05 09 b6 e3 00                            	lea    rax,[rip+0xe3b609]        # 136d984 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0xa484>
  53237b:	8b 04 02                                        	mov    eax,DWORD PTR [rdx+rax*1]
  53237e:	48 63 d0                                        	movsxd rdx,eax
  532381:	48 8d 05 fc b5 e3 00                            	lea    rax,[rip+0xe3b5fc]        # 136d984 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0xa484>
  532388:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  53238c:	ff e0                                           	jmp    rax
  53238e:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532392:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532399:	0f be c0                                        	movsx  eax,al
  53239c:	ba 05 00 00 00                                  	mov    edx,0x5
  5323a1:	89 d1                                           	mov    ecx,edx
  5323a3:	29 c1                                           	sub    ecx,eax
  5323a5:	89 c8                                           	mov    eax,ecx
  5323a7:	83 f8 02                                        	cmp    eax,0x2
  5323aa:	0f 8e 85 00 00 00                               	jle    532435 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb67>
  5323b0:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5323b4:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  5323bb:	0f be c0                                        	movsx  eax,al
  5323be:	8d 14 00                                        	lea    edx,[rax+rax*1]
  5323c1:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5323c5:	48 63 d2                                        	movsxd rdx,edx
  5323c8:	48 81 c2 d0 00 00 00                            	add    rdx,0xd0
  5323cf:	66 c7 44 50 08 10 00                            	mov    WORD PTR [rax+rdx*2+0x8],0x10
  5323d6:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5323da:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  5323e1:	0f be c0                                        	movsx  eax,al
  5323e4:	01 c0                                           	add    eax,eax
  5323e6:	8d 48 01                                        	lea    ecx,[rax+0x1]
  5323e9:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  5323ec:	c1 e8 10                                        	shr    eax,0x10
  5323ef:	89 c2                                           	mov    edx,eax
  5323f1:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5323f5:	48 63 c9                                        	movsxd rcx,ecx
  5323f8:	48 81 c1 d0 00 00 00                            	add    rcx,0xd0
  5323ff:	66 89 54 48 08                                  	mov    WORD PTR [rax+rcx*2+0x8],dx
  532404:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532408:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  53240f:	8d 50 01                                        	lea    edx,[rax+0x1]
  532412:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532416:	88 90 bc 01 00 00                               	mov    BYTE PTR [rax+0x1bc],dl
  53241c:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532420:	8b 55 f0                                        	mov    edx,DWORD PTR [rbp-0x10]
  532423:	89 90 c4 00 00 00                               	mov    DWORD PTR [rax+0xc4],edx
  532429:	81 65 f0 ff ff 00 00                            	and    DWORD PTR [rbp-0x10],0xffff
  532430:	e9 a1 03 00 00                                  	jmp    5327d6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf08>
  532435:	b8 00 00 00 00                                  	mov    eax,0x0
  53243a:	e9 08 04 00 00                                  	jmp    532847 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf79>
  53243f:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532443:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  53244a:	0f be c0                                        	movsx  eax,al
  53244d:	ba 05 00 00 00                                  	mov    edx,0x5
  532452:	89 d1                                           	mov    ecx,edx
  532454:	29 c1                                           	sub    ecx,eax
  532456:	89 c8                                           	mov    eax,ecx
  532458:	83 f8 02                                        	cmp    eax,0x2
  53245b:	0f 8e 85 00 00 00                               	jle    5324e6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc18>
  532461:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532465:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  53246c:	0f be c0                                        	movsx  eax,al
  53246f:	8d 14 00                                        	lea    edx,[rax+rax*1]
  532472:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532476:	48 63 d2                                        	movsxd rdx,edx
  532479:	48 81 c2 d0 00 00 00                            	add    rdx,0xd0
  532480:	66 c7 44 50 08 14 00                            	mov    WORD PTR [rax+rdx*2+0x8],0x14
  532487:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53248b:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532492:	0f be c0                                        	movsx  eax,al
  532495:	01 c0                                           	add    eax,eax
  532497:	8d 48 01                                        	lea    ecx,[rax+0x1]
  53249a:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  53249d:	c1 e8 10                                        	shr    eax,0x10
  5324a0:	89 c2                                           	mov    edx,eax
  5324a2:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5324a6:	48 63 c9                                        	movsxd rcx,ecx
  5324a9:	48 81 c1 d0 00 00 00                            	add    rcx,0xd0
  5324b0:	66 89 54 48 08                                  	mov    WORD PTR [rax+rcx*2+0x8],dx
  5324b5:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5324b9:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  5324c0:	8d 50 01                                        	lea    edx,[rax+0x1]
  5324c3:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5324c7:	88 90 bc 01 00 00                               	mov    BYTE PTR [rax+0x1bc],dl
  5324cd:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5324d1:	8b 55 f0                                        	mov    edx,DWORD PTR [rbp-0x10]
  5324d4:	89 90 c8 00 00 00                               	mov    DWORD PTR [rax+0xc8],edx
  5324da:	81 65 f0 ff ff 00 00                            	and    DWORD PTR [rbp-0x10],0xffff
  5324e1:	e9 f0 02 00 00                                  	jmp    5327d6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf08>
  5324e6:	b8 00 00 00 00                                  	mov    eax,0x0
  5324eb:	e9 57 03 00 00                                  	jmp    532847 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf79>
  5324f0:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5324f4:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  5324fb:	0f be c0                                        	movsx  eax,al
  5324fe:	ba 05 00 00 00                                  	mov    edx,0x5
  532503:	89 d1                                           	mov    ecx,edx
  532505:	29 c1                                           	sub    ecx,eax
  532507:	89 c8                                           	mov    eax,ecx
  532509:	83 f8 02                                        	cmp    eax,0x2
  53250c:	0f 8e 85 00 00 00                               	jle    532597 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xcc9>
  532512:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532516:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  53251d:	0f be c0                                        	movsx  eax,al
  532520:	8d 14 00                                        	lea    edx,[rax+rax*1]
  532523:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532527:	48 63 d2                                        	movsxd rdx,edx
  53252a:	48 81 c2 d0 00 00 00                            	add    rdx,0xd0
  532531:	66 c7 44 50 08 24 00                            	mov    WORD PTR [rax+rdx*2+0x8],0x24
  532538:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53253c:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532543:	0f be c0                                        	movsx  eax,al
  532546:	01 c0                                           	add    eax,eax
  532548:	8d 48 01                                        	lea    ecx,[rax+0x1]
  53254b:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  53254e:	c1 e8 10                                        	shr    eax,0x10
  532551:	89 c2                                           	mov    edx,eax
  532553:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532557:	48 63 c9                                        	movsxd rcx,ecx
  53255a:	48 81 c1 d0 00 00 00                            	add    rcx,0xd0
  532561:	66 89 54 48 08                                  	mov    WORD PTR [rax+rcx*2+0x8],dx
  532566:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53256a:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532571:	8d 50 01                                        	lea    edx,[rax+0x1]
  532574:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532578:	88 90 bc 01 00 00                               	mov    BYTE PTR [rax+0x1bc],dl
  53257e:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532582:	8b 55 f0                                        	mov    edx,DWORD PTR [rbp-0x10]
  532585:	89 90 d4 00 00 00                               	mov    DWORD PTR [rax+0xd4],edx
  53258b:	81 65 f0 ff ff 00 00                            	and    DWORD PTR [rbp-0x10],0xffff
  532592:	e9 3f 02 00 00                                  	jmp    5327d6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf08>
  532597:	b8 00 00 00 00                                  	mov    eax,0x0
  53259c:	e9 a6 02 00 00                                  	jmp    532847 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf79>
  5325a1:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5325a5:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  5325ac:	0f be c0                                        	movsx  eax,al
  5325af:	ba 05 00 00 00                                  	mov    edx,0x5
  5325b4:	89 d1                                           	mov    ecx,edx
  5325b6:	29 c1                                           	sub    ecx,eax
  5325b8:	89 c8                                           	mov    eax,ecx
  5325ba:	83 f8 02                                        	cmp    eax,0x2
  5325bd:	0f 8e 85 00 00 00                               	jle    532648 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xd7a>
  5325c3:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5325c7:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  5325ce:	0f be c0                                        	movsx  eax,al
  5325d1:	8d 14 00                                        	lea    edx,[rax+rax*1]
  5325d4:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5325d8:	48 63 d2                                        	movsxd rdx,edx
  5325db:	48 81 c2 d0 00 00 00                            	add    rdx,0xd0
  5325e2:	66 c7 44 50 08 26 00                            	mov    WORD PTR [rax+rdx*2+0x8],0x26
  5325e9:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5325ed:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  5325f4:	0f be c0                                        	movsx  eax,al
  5325f7:	01 c0                                           	add    eax,eax
  5325f9:	8d 48 01                                        	lea    ecx,[rax+0x1]
  5325fc:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  5325ff:	c1 e8 10                                        	shr    eax,0x10
  532602:	89 c2                                           	mov    edx,eax
  532604:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532608:	48 63 c9                                        	movsxd rcx,ecx
  53260b:	48 81 c1 d0 00 00 00                            	add    rcx,0xd0
  532612:	66 89 54 48 08                                  	mov    WORD PTR [rax+rcx*2+0x8],dx
  532617:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53261b:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532622:	8d 50 01                                        	lea    edx,[rax+0x1]
  532625:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532629:	88 90 bc 01 00 00                               	mov    BYTE PTR [rax+0x1bc],dl
  53262f:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532633:	8b 55 f0                                        	mov    edx,DWORD PTR [rbp-0x10]
  532636:	89 90 d8 00 00 00                               	mov    DWORD PTR [rax+0xd8],edx
  53263c:	81 65 f0 ff ff 00 00                            	and    DWORD PTR [rbp-0x10],0xffff
  532643:	e9 8e 01 00 00                                  	jmp    5327d6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf08>
  532648:	b8 00 00 00 00                                  	mov    eax,0x0
  53264d:	e9 f5 01 00 00                                  	jmp    532847 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf79>
  532652:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532656:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  53265d:	0f be c0                                        	movsx  eax,al
  532660:	ba 05 00 00 00                                  	mov    edx,0x5
  532665:	89 d1                                           	mov    ecx,edx
  532667:	29 c1                                           	sub    ecx,eax
  532669:	89 c8                                           	mov    eax,ecx
  53266b:	83 f8 02                                        	cmp    eax,0x2
  53266e:	0f 8e 85 00 00 00                               	jle    5326f9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xe2b>
  532674:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532678:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  53267f:	0f be c0                                        	movsx  eax,al
  532682:	8d 14 00                                        	lea    edx,[rax+rax*1]
  532685:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532689:	48 63 d2                                        	movsxd rdx,edx
  53268c:	48 81 c2 d0 00 00 00                            	add    rdx,0xd0
  532693:	66 c7 44 50 08 28 00                            	mov    WORD PTR [rax+rdx*2+0x8],0x28
  53269a:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53269e:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  5326a5:	0f be c0                                        	movsx  eax,al
  5326a8:	01 c0                                           	add    eax,eax
  5326aa:	8d 48 01                                        	lea    ecx,[rax+0x1]
  5326ad:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  5326b0:	c1 e8 10                                        	shr    eax,0x10
  5326b3:	89 c2                                           	mov    edx,eax
  5326b5:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5326b9:	48 63 c9                                        	movsxd rcx,ecx
  5326bc:	48 81 c1 d0 00 00 00                            	add    rcx,0xd0
  5326c3:	66 89 54 48 08                                  	mov    WORD PTR [rax+rcx*2+0x8],dx
  5326c8:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5326cc:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  5326d3:	8d 50 01                                        	lea    edx,[rax+0x1]
  5326d6:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5326da:	88 90 bc 01 00 00                               	mov    BYTE PTR [rax+0x1bc],dl
  5326e0:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5326e4:	8b 55 f0                                        	mov    edx,DWORD PTR [rbp-0x10]
  5326e7:	89 90 dc 00 00 00                               	mov    DWORD PTR [rax+0xdc],edx
  5326ed:	81 65 f0 ff ff 00 00                            	and    DWORD PTR [rbp-0x10],0xffff
  5326f4:	e9 dd 00 00 00                                  	jmp    5327d6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf08>
  5326f9:	b8 00 00 00 00                                  	mov    eax,0x0
  5326fe:	e9 44 01 00 00                                  	jmp    532847 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf79>
  532703:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532707:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  53270e:	0f be c0                                        	movsx  eax,al
  532711:	ba 05 00 00 00                                  	mov    edx,0x5
  532716:	89 d1                                           	mov    ecx,edx
  532718:	29 c1                                           	sub    ecx,eax
  53271a:	89 c8                                           	mov    eax,ecx
  53271c:	83 f8 02                                        	cmp    eax,0x2
  53271f:	0f 8e 82 00 00 00                               	jle    5327a7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xed9>
  532725:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532729:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532730:	0f be c0                                        	movsx  eax,al
  532733:	8d 14 00                                        	lea    edx,[rax+rax*1]
  532736:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53273a:	48 63 d2                                        	movsxd rdx,edx
  53273d:	48 81 c2 d0 00 00 00                            	add    rdx,0xd0
  532744:	66 c7 44 50 08 2a 00                            	mov    WORD PTR [rax+rdx*2+0x8],0x2a
  53274b:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53274f:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532756:	0f be c0                                        	movsx  eax,al
  532759:	01 c0                                           	add    eax,eax
  53275b:	8d 48 01                                        	lea    ecx,[rax+0x1]
  53275e:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532761:	c1 e8 10                                        	shr    eax,0x10
  532764:	89 c2                                           	mov    edx,eax
  532766:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53276a:	48 63 c9                                        	movsxd rcx,ecx
  53276d:	48 81 c1 d0 00 00 00                            	add    rcx,0xd0
  532774:	66 89 54 48 08                                  	mov    WORD PTR [rax+rcx*2+0x8],dx
  532779:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53277d:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532784:	8d 50 01                                        	lea    edx,[rax+0x1]
  532787:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53278b:	88 90 bc 01 00 00                               	mov    BYTE PTR [rax+0x1bc],dl
  532791:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532795:	8b 55 f0                                        	mov    edx,DWORD PTR [rbp-0x10]
  532798:	89 90 e0 00 00 00                               	mov    DWORD PTR [rax+0xe0],edx
  53279e:	81 65 f0 ff ff 00 00                            	and    DWORD PTR [rbp-0x10],0xffff
  5327a5:	eb 2f                                           	jmp    5327d6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf08>
  5327a7:	b8 00 00 00 00                                  	mov    eax,0x0
  5327ac:	e9 96 00 00 00                                  	jmp    532847 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf79>
  5327b1:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5327b5:	8b 55 f0                                        	mov    edx,DWORD PTR [rbp-0x10]
  5327b8:	89 90 cc 00 00 00                               	mov    DWORD PTR [rax+0xcc],edx
  5327be:	eb 16                                           	jmp    5327d6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf08>
  5327c0:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5327c4:	8b 55 f0                                        	mov    edx,DWORD PTR [rbp-0x10]
  5327c7:	89 90 d0 00 00 00                               	mov    DWORD PTR [rax+0xd0],edx
  5327cd:	eb 07                                           	jmp    5327d6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf08>
  5327cf:	b8 00 00 00 00                                  	mov    eax,0x0
  5327d4:	eb 71                                           	jmp    532847 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf79>
  5327d6:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5327da:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  5327e1:	0f be c0                                        	movsx  eax,al
  5327e4:	8d 0c 00                                        	lea    ecx,[rax+rax*1]
  5327e7:	8b 45 f4                                        	mov    eax,DWORD PTR [rbp-0xc]
  5327ea:	89 c2                                           	mov    edx,eax
  5327ec:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5327f0:	48 63 c9                                        	movsxd rcx,ecx
  5327f3:	48 81 c1 d0 00 00 00                            	add    rcx,0xd0
  5327fa:	66 89 54 48 08                                  	mov    WORD PTR [rax+rcx*2+0x8],dx
  5327ff:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532803:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  53280a:	0f be c0                                        	movsx  eax,al
  53280d:	01 c0                                           	add    eax,eax
  53280f:	8d 48 01                                        	lea    ecx,[rax+0x1]
  532812:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532815:	89 c2                                           	mov    edx,eax
  532817:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53281b:	48 63 c9                                        	movsxd rcx,ecx
  53281e:	48 81 c1 d0 00 00 00                            	add    rcx,0xd0
  532825:	66 89 54 48 08                                  	mov    WORD PTR [rax+rcx*2+0x8],dx
  53282a:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53282e:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532835:	8d 50 01                                        	lea    edx,[rax+0x1]
  532838:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53283c:	88 90 bc 01 00 00                               	mov    BYTE PTR [rax+0x1bc],dl
  532842:	b8 01 00 00 00                                  	mov    eax,0x1
  532847:	c9                                              	leave
  532848:	c3                                              	ret
  532849:	90                                              	nop
