
<STATIC_INPUT_ROOT>/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005ad3f6:
  5ad3f6:	55                   	push   rbp
  5ad3f7:	48 89 e5             	mov    rbp,rsp
  5ad3fa:	41 55                	push   r13
  5ad3fc:	41 54                	push   r12
  5ad3fe:	53                   	push   rbx
  5ad3ff:	48 83 ec 58          	sub    rsp,0x58
  5ad403:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  5ad407:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  5ad40a:	89 55 b0             	mov    DWORD PTR [rbp-0x50],edx
  5ad40d:	89 4d ac             	mov    DWORD PTR [rbp-0x54],ecx
  5ad410:	44 89 45 a8          	mov    DWORD PTR [rbp-0x58],r8d
  5ad414:	83 7d a8 00          	cmp    DWORD PTR [rbp-0x58],0x0
  5ad418:	75 49                	jne    5ad463
  5ad41a:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  5ad41d:	89 c6                	mov    esi,eax
  5ad41f:	48 8b 05 8a fb 8d 01 	mov    rax,QWORD PTR [rip+0x18dfb8a]        # 1e8cfb0
  5ad426:	48 89 c7             	mov    rdi,rax
  5ad429:	e8 38 a6 02 00       	call   5d7a66
  5ad42e:	85 c0                	test   eax,eax
  5ad430:	0f 94 c0             	sete   al
  5ad433:	84 c0                	test   al,al
  5ad435:	74 2c                	je     5ad463
  5ad437:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  5ad43a:	89 c1                	mov    ecx,eax
  5ad43c:	48 8d 15 59 65 de 00 	lea    rdx,[rip+0xde6559]        # 139399c
  5ad443:	48 8d 35 2e a2 dd 00 	lea    rsi,[rip+0xdda22e]        # 1387678
  5ad44a:	bf 04 00 00 00       	mov    edi,0x4
  5ad44f:	b8 00 00 00 00       	mov    eax,0x0
  5ad454:	e8 43 2e 9b 00       	call   f6029c
  5ad459:	b8 00 00 00 00       	mov    eax,0x0
  5ad45e:	e9 7f 0f 00 00       	jmp    5ae3e2
  5ad463:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad467:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  5ad46a:	89 90 80 13 00 00    	mov    DWORD PTR [rax+0x1380],edx
  5ad470:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  5ad473:	89 c6                	mov    esi,eax
  5ad475:	48 8b 05 34 fb 8d 01 	mov    rax,QWORD PTR [rip+0x18dfb34]        # 1e8cfb0
  5ad47c:	48 89 c7             	mov    rdi,rax
  5ad47f:	e8 e6 ac 04 00       	call   5f816a
  5ad484:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5ad488:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  5ad48f:	c7 45 d0 00 00 00 00 	mov    DWORD PTR [rbp-0x30],0x0
  5ad496:	83 7d b0 00          	cmp    DWORD PTR [rbp-0x50],0x0
  5ad49a:	7e 40                	jle    5ad4dc
  5ad49c:	48 8b 05 c5 0a 8e 01 	mov    rax,QWORD PTR [rip+0x18e0ac5]        # 1e8df68
  5ad4a3:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5ad4a6:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  5ad4a9:	48 98                	cdqe
  5ad4ab:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  5ad4b2:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5ad4b6:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  5ad4b9:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5ad4bc:	48 8b 05 a5 0a 8e 01 	mov    rax,QWORD PTR [rip+0x18e0aa5]        # 1e8df68
  5ad4c3:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5ad4c6:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  5ad4c9:	48 98                	cdqe
  5ad4cb:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  5ad4d2:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5ad4d6:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5ad4d9:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5ad4dc:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad4e0:	8b 00                	mov    eax,DWORD PTR [rax]
  5ad4e2:	3d 05 08 00 00       	cmp    eax,0x805
  5ad4e7:	7e 0d                	jle    5ad4f6
  5ad4e9:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad4ed:	8b 00                	mov    eax,DWORD PTR [rax]
  5ad4ef:	3d 0f 08 00 00       	cmp    eax,0x80f
  5ad4f4:	7e 0d                	jle    5ad503
  5ad4f6:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad4fa:	8b 00                	mov    eax,DWORD PTR [rax]
  5ad4fc:	3d 3f 08 00 00       	cmp    eax,0x83f
  5ad501:	75 5c                	jne    5ad55f
  5ad503:	81 7d cc 77 17 00 00 	cmp    DWORD PTR [rbp-0x34],0x1777
  5ad50a:	74 53                	je     5ad55f
  5ad50c:	83 7d ac 07          	cmp    DWORD PTR [rbp-0x54],0x7
  5ad510:	74 4d                	je     5ad55f
  5ad512:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad516:	48 8d 58 04          	lea    rbx,[rax+0x4]
  5ad51a:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad51e:	8b 00                	mov    eax,DWORD PTR [rax]
  5ad520:	8b 4d b0             	mov    ecx,DWORD PTR [rbp-0x50]
  5ad523:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  5ad526:	89 54 24 08          	mov    DWORD PTR [rsp+0x8],edx
  5ad52a:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  5ad52d:	89 14 24             	mov    DWORD PTR [rsp],edx
  5ad530:	41 89 c9             	mov    r9d,ecx
  5ad533:	49 89 d8             	mov    r8,rbx
  5ad536:	89 c1                	mov    ecx,eax
  5ad538:	48 8d 15 5d 64 de 00 	lea    rdx,[rip+0xde645d]        # 139399c
  5ad53f:	48 8d 35 5a a1 dd 00 	lea    rsi,[rip+0xdda15a]        # 13876a0
  5ad546:	bf 04 00 00 00       	mov    edi,0x4
  5ad54b:	b8 00 00 00 00       	mov    eax,0x0
  5ad550:	e8 47 2d 9b 00       	call   f6029c
  5ad555:	b8 00 00 00 00       	mov    eax,0x0
  5ad55a:	e9 83 0e 00 00       	jmp    5ae3e2
  5ad55f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad563:	48 89 c7             	mov    rdi,rax
  5ad566:	e8 d9 c2 ff ff       	call   5a9844
  5ad56b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad56f:	8b 80 40 18 00 00    	mov    eax,DWORD PTR [rax+0x1840]
  5ad575:	85 c0                	test   eax,eax
  5ad577:	79 15                	jns    5ad58e
  5ad579:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad57d:	0f b6 40 44          	movzx  eax,BYTE PTR [rax+0x44]
  5ad581:	0f b6 d0             	movzx  edx,al
  5ad584:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad588:	89 90 5c 01 00 00    	mov    DWORD PTR [rax+0x15c],edx
  5ad58e:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad592:	8b 90 f0 00 00 00    	mov    edx,DWORD PTR [rax+0xf0]
  5ad598:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad59c:	89 90 d0 14 00 00    	mov    DWORD PTR [rax+0x14d0],edx
  5ad5a2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad5a6:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5ad5ac:	83 f8 05             	cmp    eax,0x5
  5ad5af:	0f 84 b0 00 00 00    	je     5ad665
  5ad5b5:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad5b9:	0f b6 40 5a          	movzx  eax,BYTE PTR [rax+0x5a]
  5ad5bd:	0f be d0             	movsx  edx,al
  5ad5c0:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad5c4:	be 00 40 00 00       	mov    esi,0x4000
  5ad5c9:	48 89 c7             	mov    rdi,rax
  5ad5cc:	e8 c7 bd ff ff       	call   5a9398
  5ad5d1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad5d5:	0f b6 50 5a          	movzx  edx,BYTE PTR [rax+0x5a]
  5ad5d9:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad5dd:	88 90 d0 00 00 00    	mov    BYTE PTR [rax+0xd0],dl
  5ad5e3:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad5e7:	8b 40 5c             	mov    eax,DWORD PTR [rax+0x5c]
  5ad5ea:	89 c2                	mov    edx,eax
  5ad5ec:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad5f0:	66 89 90 d6 00 00 00 	mov    WORD PTR [rax+0xd6],dx
  5ad5f7:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad5fb:	0f b6 50 4e          	movzx  edx,BYTE PTR [rax+0x4e]
  5ad5ff:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad603:	88 90 d5 00 00 00    	mov    BYTE PTR [rax+0xd5],dl
  5ad609:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad60d:	0f b6 80 d5 00 00 00 	movzx  eax,BYTE PTR [rax+0xd5]
  5ad614:	0f be c0             	movsx  eax,al
  5ad617:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad61b:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ad622:	b9 00 00 00 00       	mov    ecx,0x0
  5ad627:	89 c2                	mov    edx,eax
  5ad629:	be 99 00 00 00       	mov    esi,0x99
  5ad62e:	48 89 df             	mov    rdi,rbx
  5ad631:	e8 aa d5 05 00       	call   60abe0
  5ad636:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad63a:	0f b6 80 d5 00 00 00 	movzx  eax,BYTE PTR [rax+0xd5]
  5ad641:	0f be c0             	movsx  eax,al
  5ad644:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad648:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ad64f:	b9 00 00 00 00       	mov    ecx,0x0
  5ad654:	89 c2                	mov    edx,eax
  5ad656:	be 9a 00 00 00       	mov    esi,0x9a
  5ad65b:	48 89 df             	mov    rdi,rbx
  5ad65e:	e8 7d d5 05 00       	call   60abe0
  5ad663:	eb 58                	jmp    5ad6bd
  5ad665:	48 8b 05 5c 0e 8e 01 	mov    rax,QWORD PTR [rip+0x18e0e5c]        # 1e8e4c8
  5ad66c:	8b 80 f0 39 06 00    	mov    eax,DWORD PTR [rax+0x639f0]
  5ad672:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad676:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ad67d:	b9 00 00 00 00       	mov    ecx,0x0
  5ad682:	89 c2                	mov    edx,eax
  5ad684:	be 99 00 00 00       	mov    esi,0x99
  5ad689:	48 89 df             	mov    rdi,rbx
  5ad68c:	e8 4f d5 05 00       	call   60abe0
  5ad691:	48 8b 05 30 0e 8e 01 	mov    rax,QWORD PTR [rip+0x18e0e30]        # 1e8e4c8
  5ad698:	8b 80 f4 39 06 00    	mov    eax,DWORD PTR [rax+0x639f4]
  5ad69e:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad6a2:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ad6a9:	b9 00 00 00 00       	mov    ecx,0x0
  5ad6ae:	89 c2                	mov    edx,eax
  5ad6b0:	be 9a 00 00 00       	mov    esi,0x9a
  5ad6b5:	48 89 df             	mov    rdi,rbx
  5ad6b8:	e8 23 d5 05 00       	call   60abe0
  5ad6bd:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad6c1:	0f b6 40 4d          	movzx  eax,BYTE PTR [rax+0x4d]
  5ad6c5:	0f be c0             	movsx  eax,al
  5ad6c8:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad6cc:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ad6d3:	b9 00 00 00 00       	mov    ecx,0x0
  5ad6d8:	89 c2                	mov    edx,eax
  5ad6da:	be 9c 00 00 00       	mov    esi,0x9c
  5ad6df:	48 89 df             	mov    rdi,rbx
  5ad6e2:	e8 f9 d4 05 00       	call   60abe0
  5ad6e7:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad6eb:	0f b6 40 4c          	movzx  eax,BYTE PTR [rax+0x4c]
  5ad6ef:	0f be c0             	movsx  eax,al
  5ad6f2:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad6f6:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ad6fd:	b9 00 00 00 00       	mov    ecx,0x0
  5ad702:	89 c2                	mov    edx,eax
  5ad704:	be 9b 00 00 00       	mov    esi,0x9b
  5ad709:	48 89 df             	mov    rdi,rbx
  5ad70c:	e8 cf d4 05 00       	call   60abe0
  5ad711:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad715:	8b 40 48             	mov    eax,DWORD PTR [rax+0x48]
  5ad718:	85 c0                	test   eax,eax
  5ad71a:	7e 5f                	jle    5ad77b
  5ad71c:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad720:	8b 50 48             	mov    edx,DWORD PTR [rax+0x48]
  5ad723:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad727:	89 90 08 18 00 00    	mov    DWORD PTR [rax+0x1808],edx
  5ad72d:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad731:	8b 40 48             	mov    eax,DWORD PTR [rax+0x48]
  5ad734:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad738:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ad73f:	b9 00 00 00 00       	mov    ecx,0x0
  5ad744:	89 c2                	mov    edx,eax
  5ad746:	be 01 00 00 00       	mov    esi,0x1
  5ad74b:	48 89 df             	mov    rdi,rbx
  5ad74e:	e8 8d d4 05 00       	call   60abe0
  5ad753:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad757:	8b 40 48             	mov    eax,DWORD PTR [rax+0x48]
  5ad75a:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad75e:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ad765:	b9 00 00 00 00       	mov    ecx,0x0
  5ad76a:	89 c2                	mov    edx,eax
  5ad76c:	be 02 00 00 00       	mov    esi,0x2
  5ad771:	48 89 df             	mov    rdi,rbx
  5ad774:	e8 67 d4 05 00       	call   60abe0
  5ad779:	eb 50                	jmp    5ad7cb
  5ad77b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad77f:	c7 80 08 18 00 00 01 	mov    DWORD PTR [rax+0x1808],0x1
  5ad786:	00 00 00 
  5ad789:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad78d:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ad793:	b9 00 00 00 00       	mov    ecx,0x0
  5ad798:	ba 01 00 00 00       	mov    edx,0x1
  5ad79d:	be 01 00 00 00       	mov    esi,0x1
  5ad7a2:	48 89 c7             	mov    rdi,rax
  5ad7a5:	e8 36 d4 05 00       	call   60abe0
  5ad7aa:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad7ae:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ad7b4:	b9 00 00 00 00       	mov    ecx,0x0
  5ad7b9:	ba 01 00 00 00       	mov    edx,0x1
  5ad7be:	be 02 00 00 00       	mov    esi,0x2
  5ad7c3:	48 89 c7             	mov    rdi,rax
  5ad7c6:	e8 15 d4 05 00       	call   60abe0
  5ad7cb:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad7cf:	0f b7 40 72          	movzx  eax,WORD PTR [rax+0x72]
  5ad7d3:	98                   	cwde
  5ad7d4:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad7d8:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ad7df:	b9 00 00 00 00       	mov    ecx,0x0
  5ad7e4:	89 c2                	mov    edx,eax
  5ad7e6:	be 1b 00 00 00       	mov    esi,0x1b
  5ad7eb:	48 89 df             	mov    rdi,rbx
  5ad7ee:	e8 ed d3 05 00       	call   60abe0
  5ad7f3:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad7f7:	0f b7 40 74          	movzx  eax,WORD PTR [rax+0x74]
  5ad7fb:	98                   	cwde
  5ad7fc:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad800:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ad807:	b9 00 00 00 00       	mov    ecx,0x0
  5ad80c:	89 c2                	mov    edx,eax
  5ad80e:	be 9e 00 00 00       	mov    esi,0x9e
  5ad813:	48 89 df             	mov    rdi,rbx
  5ad816:	e8 c5 d3 05 00       	call   60abe0
  5ad81b:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad81f:	0f b7 50 72          	movzx  edx,WORD PTR [rax+0x72]
  5ad823:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad827:	66 89 90 20 18 00 00 	mov    WORD PTR [rax+0x1820],dx
  5ad82e:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad832:	0f b7 40 76          	movzx  eax,WORD PTR [rax+0x76]
  5ad836:	98                   	cwde
  5ad837:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad83b:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ad842:	b9 00 00 00 00       	mov    ecx,0x0
  5ad847:	89 c2                	mov    edx,eax
  5ad849:	be 1a 00 00 00       	mov    esi,0x1a
  5ad84e:	48 89 df             	mov    rdi,rbx
  5ad851:	e8 8a d3 05 00       	call   60abe0
  5ad856:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad85a:	0f b7 40 78          	movzx  eax,WORD PTR [rax+0x78]
  5ad85e:	98                   	cwde
  5ad85f:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad863:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ad86a:	b9 00 00 00 00       	mov    ecx,0x0
  5ad86f:	89 c2                	mov    edx,eax
  5ad871:	be 9d 00 00 00       	mov    esi,0x9d
  5ad876:	48 89 df             	mov    rdi,rbx
  5ad879:	e8 62 d3 05 00       	call   60abe0
  5ad87e:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad882:	0f b7 40 76          	movzx  eax,WORD PTR [rax+0x76]
  5ad886:	0f bf d0             	movsx  edx,ax
  5ad889:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad88d:	89 90 1c 18 00 00    	mov    DWORD PTR [rax+0x181c],edx
  5ad893:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad897:	0f b7 40 74          	movzx  eax,WORD PTR [rax+0x74]
  5ad89b:	89 c2                	mov    edx,eax
  5ad89d:	c1 e2 08             	shl    edx,0x8
  5ad8a0:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad8a4:	0f b7 40 78          	movzx  eax,WORD PTR [rax+0x78]
  5ad8a8:	8d 04 02             	lea    eax,[rdx+rax*1]
  5ad8ab:	89 c2                	mov    edx,eax
  5ad8ad:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad8b1:	66 89 90 22 18 00 00 	mov    WORD PTR [rax+0x1822],dx
  5ad8b8:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad8bc:	8b 40 68             	mov    eax,DWORD PTR [rax+0x68]
  5ad8bf:	0f b7 d0             	movzx  edx,ax
  5ad8c2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad8c6:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ad8cc:	b9 00 00 00 00       	mov    ecx,0x0
  5ad8d1:	be 1e 00 00 00       	mov    esi,0x1e
  5ad8d6:	48 89 c7             	mov    rdi,rax
  5ad8d9:	e8 02 d3 05 00       	call   60abe0
  5ad8de:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad8e2:	8b 40 68             	mov    eax,DWORD PTR [rax+0x68]
  5ad8e5:	89 c2                	mov    edx,eax
  5ad8e7:	c1 fa 10             	sar    edx,0x10
  5ad8ea:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad8ee:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ad8f4:	b9 00 00 00 00       	mov    ecx,0x0
  5ad8f9:	be 1f 00 00 00       	mov    esi,0x1f
  5ad8fe:	48 89 c7             	mov    rdi,rax
  5ad901:	e8 da d2 05 00       	call   60abe0
  5ad906:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad90a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ad910:	be 1f 00 00 00       	mov    esi,0x1f
  5ad915:	48 89 c7             	mov    rdi,rax
  5ad918:	e8 1d 6f f2 ff       	call   4d483a
  5ad91d:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad921:	89 82 14 18 00 00    	mov    DWORD PTR [rdx+0x1814],eax
  5ad927:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad92b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ad931:	be 1e 00 00 00       	mov    esi,0x1e
  5ad936:	48 89 c7             	mov    rdi,rax
  5ad939:	e8 fc 6e f2 ff       	call   4d483a
  5ad93e:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad942:	89 82 10 18 00 00    	mov    DWORD PTR [rdx+0x1810],eax
  5ad948:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad94c:	8b 40 6c             	mov    eax,DWORD PTR [rax+0x6c]
  5ad94f:	0f b7 d0             	movzx  edx,ax
  5ad952:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad956:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ad95c:	b9 00 00 00 00       	mov    ecx,0x0
  5ad961:	be 20 00 00 00       	mov    esi,0x20
  5ad966:	48 89 c7             	mov    rdi,rax
  5ad969:	e8 72 d2 05 00       	call   60abe0
  5ad96e:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad972:	8b 40 6c             	mov    eax,DWORD PTR [rax+0x6c]
  5ad975:	89 c2                	mov    edx,eax
  5ad977:	c1 fa 10             	sar    edx,0x10
  5ad97a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad97e:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ad984:	b9 00 00 00 00       	mov    ecx,0x0
  5ad989:	be 21 00 00 00       	mov    esi,0x21
  5ad98e:	48 89 c7             	mov    rdi,rax
  5ad991:	e8 4a d2 05 00       	call   60abe0
  5ad996:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad99a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ad9a0:	be 21 00 00 00       	mov    esi,0x21
  5ad9a5:	48 89 c7             	mov    rdi,rax
  5ad9a8:	e8 8d 6e f2 ff       	call   4d483a
  5ad9ad:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad9b1:	89 82 0c 18 00 00    	mov    DWORD PTR [rdx+0x180c],eax
  5ad9b7:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad9bb:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ad9c1:	be 20 00 00 00       	mov    esi,0x20
  5ad9c6:	48 89 c7             	mov    rdi,rax
  5ad9c9:	e8 6c 6e f2 ff       	call   4d483a
  5ad9ce:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad9d2:	89 82 24 18 00 00    	mov    DWORD PTR [rdx+0x1824],eax
  5ad9d8:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad9dc:	0f b7 40 60          	movzx  eax,WORD PTR [rax+0x60]
  5ad9e0:	98                   	cwde
  5ad9e1:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad9e5:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ad9ec:	b9 00 00 00 00       	mov    ecx,0x0
  5ad9f1:	89 c2                	mov    edx,eax
  5ad9f3:	be 2a 00 00 00       	mov    esi,0x2a
  5ad9f8:	48 89 df             	mov    rdi,rbx
  5ad9fb:	e8 e0 d1 05 00       	call   60abe0
  5ada00:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ada04:	0f b7 40 64          	movzx  eax,WORD PTR [rax+0x64]
  5ada08:	98                   	cwde
  5ada09:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ada0d:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ada14:	b9 00 00 00 00       	mov    ecx,0x0
  5ada19:	89 c2                	mov    edx,eax
  5ada1b:	be 30 00 00 00       	mov    esi,0x30
  5ada20:	48 89 df             	mov    rdi,rbx
  5ada23:	e8 b8 d1 05 00       	call   60abe0
  5ada28:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ada2c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ada32:	b9 00 00 00 00       	mov    ecx,0x0
  5ada37:	ba 64 00 00 00       	mov    edx,0x64
  5ada3c:	be 2d 00 00 00       	mov    esi,0x2d
  5ada41:	48 89 c7             	mov    rdi,rax
  5ada44:	e8 97 d1 05 00       	call   60abe0
  5ada49:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ada4d:	8b 80 44 01 00 00    	mov    eax,DWORD PTR [rax+0x144]
  5ada53:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ada57:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ada5e:	b9 00 00 00 00       	mov    ecx,0x0
  5ada63:	89 c2                	mov    edx,eax
  5ada65:	be ca 01 00 00       	mov    esi,0x1ca
  5ada6a:	48 89 df             	mov    rdi,rbx
  5ada6d:	e8 6e d1 05 00       	call   60abe0
  5ada72:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ada76:	8b 80 48 01 00 00    	mov    eax,DWORD PTR [rax+0x148]
  5ada7c:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ada80:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ada87:	b9 00 00 00 00       	mov    ecx,0x0
  5ada8c:	89 c2                	mov    edx,eax
  5ada8e:	be cd 01 00 00       	mov    esi,0x1cd
  5ada93:	48 89 df             	mov    rdi,rbx
  5ada96:	e8 45 d1 05 00       	call   60abe0
  5ada9b:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ada9f:	8b 80 4c 01 00 00    	mov    eax,DWORD PTR [rax+0x14c]
  5adaa5:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5adaa9:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5adab0:	b9 00 00 00 00       	mov    ecx,0x0
  5adab5:	89 c2                	mov    edx,eax
  5adab7:	be cb 01 00 00       	mov    esi,0x1cb
  5adabc:	48 89 df             	mov    rdi,rbx
  5adabf:	e8 1c d1 05 00       	call   60abe0
  5adac4:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adac8:	8b 80 50 01 00 00    	mov    eax,DWORD PTR [rax+0x150]
  5adace:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5adad2:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5adad9:	b9 00 00 00 00       	mov    ecx,0x0
  5adade:	89 c2                	mov    edx,eax
  5adae0:	be ce 01 00 00       	mov    esi,0x1ce
  5adae5:	48 89 df             	mov    rdi,rbx
  5adae8:	e8 f3 d0 05 00       	call   60abe0
  5adaed:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adaf1:	0f b7 40 7a          	movzx  eax,WORD PTR [rax+0x7a]
  5adaf5:	0f bf d0             	movsx  edx,ax
  5adaf8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adafc:	89 90 10 0f 00 00    	mov    DWORD PTR [rax+0xf10],edx
  5adb02:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adb06:	0f b7 40 7e          	movzx  eax,WORD PTR [rax+0x7e]
  5adb0a:	0f bf d0             	movsx  edx,ax
  5adb0d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adb11:	89 90 14 0f 00 00    	mov    DWORD PTR [rax+0xf14],edx
  5adb17:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adb1b:	8b 50 54             	mov    edx,DWORD PTR [rax+0x54]
  5adb1e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adb22:	89 90 c0 18 00 00    	mov    DWORD PTR [rax+0x18c0],edx
  5adb28:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adb2c:	8b 90 ec 00 00 00    	mov    edx,DWORD PTR [rax+0xec]
  5adb32:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adb36:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  5adb3c:	89 d1                	mov    ecx,edx
  5adb3e:	29 c1                	sub    ecx,eax
  5adb40:	89 c8                	mov    eax,ecx
  5adb42:	85 c0                	test   eax,eax
  5adb44:	7e 47                	jle    5adb8d
  5adb46:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adb4a:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  5adb50:	89 c3                	mov    ebx,eax
  5adb52:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adb56:	8b 90 ec 00 00 00    	mov    edx,DWORD PTR [rax+0xec]
  5adb5c:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adb60:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  5adb66:	89 d1                	mov    ecx,edx
  5adb68:	29 c1                	sub    ecx,eax
  5adb6a:	89 c8                	mov    eax,ecx
  5adb6c:	89 c7                	mov    edi,eax
  5adb6e:	e8 53 4d 9b 00       	call   f628c6
  5adb73:	8d 04 03             	lea    eax,[rbx+rax*1]
  5adb76:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5adb7a:	48 81 c2 40 12 00 00 	add    rdx,0x1240
  5adb81:	89 c6                	mov    esi,eax
  5adb83:	48 89 d7             	mov    rdi,rdx
  5adb86:	e8 b1 3b 03 00       	call   5e173c
  5adb8b:	eb 1f                	jmp    5adbac
  5adb8d:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adb91:	8b 80 ec 00 00 00    	mov    eax,DWORD PTR [rax+0xec]
  5adb97:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5adb9b:	48 81 c2 40 12 00 00 	add    rdx,0x1240
  5adba2:	89 c6                	mov    esi,eax
  5adba4:	48 89 d7             	mov    rdi,rdx
  5adba7:	e8 90 3b 03 00       	call   5e173c
  5adbac:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adbb0:	8b 90 e4 00 00 00    	mov    edx,DWORD PTR [rax+0xe4]
  5adbb6:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adbba:	89 90 20 12 00 00    	mov    DWORD PTR [rax+0x1220],edx
  5adbc0:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adbc4:	0f b6 80 94 00 00 00 	movzx  eax,BYTE PTR [rax+0x94]
  5adbcb:	84 c0                	test   al,al
  5adbcd:	74 1d                	je     5adbec
  5adbcf:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adbd3:	48 05 94 00 00 00    	add    rax,0x94
  5adbd9:	48 89 c7             	mov    rdi,rax
  5adbdc:	e8 95 90 04 00       	call   5f6c76
  5adbe1:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5adbe5:	48 89 82 18 12 00 00 	mov    QWORD PTR [rdx+0x1218],rax
  5adbec:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  5adbf3:	e9 4a 01 00 00       	jmp    5add42
  5adbf8:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5adbfb:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adbff:	48 63 d2             	movsxd rdx,edx
  5adc02:	48 83 c2 40          	add    rdx,0x40
  5adc06:	0f b7 04 50          	movzx  eax,WORD PTR [rax+rdx*2]
  5adc0a:	66 85 c0             	test   ax,ax
  5adc0d:	74 18                	je     5adc27
  5adc0f:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5adc12:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adc16:	48 63 d2             	movsxd rdx,edx
  5adc19:	48 83 c2 40          	add    rdx,0x40
  5adc1d:	0f b7 44 50 08       	movzx  eax,WORD PTR [rax+rdx*2+0x8]
  5adc22:	66 85 c0             	test   ax,ax
  5adc25:	75 50                	jne    5adc77
  5adc27:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5adc2a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adc2e:	48 63 d2             	movsxd rdx,edx
  5adc31:	48 81 c2 c8 03 00 00 	add    rdx,0x3c8
  5adc38:	c7 44 90 0c 00 00 00 	mov    DWORD PTR [rax+rdx*4+0xc],0x0
  5adc3f:	00 
  5adc40:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5adc43:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adc47:	48 63 d2             	movsxd rdx,edx
  5adc4a:	48 81 c2 cc 03 00 00 	add    rdx,0x3cc
  5adc51:	c7 44 90 0c 00 00 00 	mov    DWORD PTR [rax+rdx*4+0xc],0x0
  5adc58:	00 
  5adc59:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5adc5c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adc60:	48 63 d2             	movsxd rdx,edx
  5adc63:	48 81 c2 d0 03 00 00 	add    rdx,0x3d0
  5adc6a:	c7 44 90 0c 00 00 00 	mov    DWORD PTR [rax+rdx*4+0xc],0x0
  5adc71:	00 
  5adc72:	e9 c7 00 00 00       	jmp    5add3e
  5adc77:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5adc7a:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adc7e:	48 63 d2             	movsxd rdx,edx
  5adc81:	48 83 c2 40          	add    rdx,0x40
  5adc85:	0f b7 44 50 08       	movzx  eax,WORD PTR [rax+rdx*2+0x8]
  5adc8a:	0f bf d0             	movsx  edx,ax
  5adc8d:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  5adc90:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adc94:	48 63 c9             	movsxd rcx,ecx
  5adc97:	48 83 c1 40          	add    rcx,0x40
  5adc9b:	0f b7 04 48          	movzx  eax,WORD PTR [rax+rcx*2]
  5adc9f:	98                   	cwde
  5adca0:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  5adca4:	48 8d 99 d8 14 00 00 	lea    rbx,[rcx+0x14d8]
  5adcab:	41 b8 00 00 00 00    	mov    r8d,0x0
  5adcb1:	b9 01 00 00 00       	mov    ecx,0x1
  5adcb6:	89 c6                	mov    esi,eax
  5adcb8:	48 89 df             	mov    rdi,rbx
  5adcbb:	e8 8c 51 10 00       	call   6b2e4c
  5adcc0:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  5adcc3:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5adcc6:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adcca:	48 63 d2             	movsxd rdx,edx
  5adccd:	48 83 c2 40          	add    rdx,0x40
  5adcd1:	0f b7 04 50          	movzx  eax,WORD PTR [rax+rdx*2]
  5adcd5:	0f bf d0             	movsx  edx,ax
  5adcd8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adcdc:	48 63 c9             	movsxd rcx,ecx
  5adcdf:	48 81 c1 c8 03 00 00 	add    rcx,0x3c8
  5adce6:	89 54 88 0c          	mov    DWORD PTR [rax+rcx*4+0xc],edx
  5adcea:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  5adced:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5adcf0:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adcf4:	48 63 d2             	movsxd rdx,edx
  5adcf7:	48 83 c2 40          	add    rdx,0x40
  5adcfb:	0f b7 44 50 08       	movzx  eax,WORD PTR [rax+rdx*2+0x8]
  5add00:	0f bf d0             	movsx  edx,ax
  5add03:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5add07:	48 63 c9             	movsxd rcx,ecx
  5add0a:	48 81 c1 cc 03 00 00 	add    rcx,0x3cc
  5add11:	89 54 88 0c          	mov    DWORD PTR [rax+rcx*4+0xc],edx
  5add15:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  5add18:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5add1b:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  5add1f:	48 98                	cdqe
  5add21:	0f b6 84 02 90 00 00 	movzx  eax,BYTE PTR [rdx+rax*1+0x90]
  5add28:	00 
  5add29:	0f be d0             	movsx  edx,al
  5add2c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5add30:	48 63 c9             	movsxd rcx,ecx
  5add33:	48 81 c1 d0 03 00 00 	add    rcx,0x3d0
  5add3a:	89 54 88 0c          	mov    DWORD PTR [rax+rcx*4+0xc],edx
  5add3e:	83 45 d4 01          	add    DWORD PTR [rbp-0x2c],0x1
  5add42:	83 7d d4 03          	cmp    DWORD PTR [rbp-0x2c],0x3
  5add46:	0f 9e c0             	setle  al
  5add49:	84 c0                	test   al,al
  5add4b:	0f 85 a7 fe ff ff    	jne    5adbf8
  5add51:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5add55:	8b 80 40 18 00 00    	mov    eax,DWORD PTR [rax+0x1840]
  5add5b:	85 c0                	test   eax,eax
  5add5d:	0f 89 e7 02 00 00    	jns    5ae04a
  5add63:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5add67:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5add6d:	85 c0                	test   eax,eax
  5add6f:	0f 88 75 02 00 00    	js     5adfea
  5add75:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5add79:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5add7f:	83 f8 04             	cmp    eax,0x4
  5add82:	0f 8f 62 02 00 00    	jg     5adfea
  5add88:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5add8c:	0f b7 40 7c          	movzx  eax,WORD PTR [rax+0x7c]
  5add90:	98                   	cwde
  5add91:	83 f8 08             	cmp    eax,0x8
  5add94:	0f 87 30 02 00 00    	ja     5adfca
  5add9a:	89 c0                	mov    eax,eax
  5add9c:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  5adda3:	00 
  5adda4:	48 8d 05 45 99 dd 00 	lea    rax,[rip+0xdd9945]        # 13876f0
  5addab:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  5addae:	48 63 d0             	movsxd rdx,eax
  5addb1:	48 8d 05 38 99 dd 00 	lea    rax,[rip+0xdd9938]        # 13876f0
  5addb8:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5addbc:	ff e0                	jmp    rax
  5addbe:	be 01 00 00 00       	mov    esi,0x1
  5addc3:	48 8b 05 fe 06 8e 01 	mov    rax,QWORD PTR [rip+0x18e06fe]        # 1e8e4c8
  5addca:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  5addd1:	e8 18 51 f4 ff       	call   4f2eee
  5addd6:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5addda:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  5adde1:	ba 01 00 00 00       	mov    edx,0x1
  5adde6:	48 89 c6             	mov    rsi,rax
  5adde9:	48 89 cf             	mov    rdi,rcx
  5addec:	e8 cb d3 fd ff       	call   58b1bc
  5addf1:	e9 f2 01 00 00       	jmp    5adfe8
  5addf6:	be 05 00 00 00       	mov    esi,0x5
  5addfb:	48 8b 05 c6 06 8e 01 	mov    rax,QWORD PTR [rip+0x18e06c6]        # 1e8e4c8
  5ade02:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  5ade09:	e8 e0 50 f4 ff       	call   4f2eee
  5ade0e:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ade12:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  5ade19:	ba 01 00 00 00       	mov    edx,0x1
  5ade1e:	48 89 c6             	mov    rsi,rax
  5ade21:	48 89 cf             	mov    rdi,rcx
  5ade24:	e8 93 d3 fd ff       	call   58b1bc
  5ade29:	e9 ba 01 00 00       	jmp    5adfe8
  5ade2e:	be 06 00 00 00       	mov    esi,0x6
  5ade33:	48 8b 05 8e 06 8e 01 	mov    rax,QWORD PTR [rip+0x18e068e]        # 1e8e4c8
  5ade3a:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  5ade41:	e8 a8 50 f4 ff       	call   4f2eee
  5ade46:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ade4a:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  5ade51:	ba 01 00 00 00       	mov    edx,0x1
  5ade56:	48 89 c6             	mov    rsi,rax
  5ade59:	48 89 cf             	mov    rdi,rcx
  5ade5c:	e8 5b d3 fd ff       	call   58b1bc
  5ade61:	e9 82 01 00 00       	jmp    5adfe8
  5ade66:	be 04 00 00 00       	mov    esi,0x4
  5ade6b:	48 8b 05 56 06 8e 01 	mov    rax,QWORD PTR [rip+0x18e0656]        # 1e8e4c8
  5ade72:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  5ade79:	e8 70 50 f4 ff       	call   4f2eee
  5ade7e:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ade82:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  5ade89:	ba 01 00 00 00       	mov    edx,0x1
  5ade8e:	48 89 c6             	mov    rsi,rax
  5ade91:	48 89 cf             	mov    rdi,rcx
  5ade94:	e8 23 d3 fd ff       	call   58b1bc
  5ade99:	e9 4a 01 00 00       	jmp    5adfe8
  5ade9e:	be 03 00 00 00       	mov    esi,0x3
  5adea3:	48 8b 05 1e 06 8e 01 	mov    rax,QWORD PTR [rip+0x18e061e]        # 1e8e4c8
  5adeaa:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  5adeb1:	e8 38 50 f4 ff       	call   4f2eee
  5adeb6:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5adeba:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  5adec1:	ba 01 00 00 00       	mov    edx,0x1
  5adec6:	48 89 c6             	mov    rsi,rax
  5adec9:	48 89 cf             	mov    rdi,rcx
  5adecc:	e8 eb d2 fd ff       	call   58b1bc
  5aded1:	e9 12 01 00 00       	jmp    5adfe8
  5aded6:	be 07 00 00 00       	mov    esi,0x7
  5adedb:	48 8b 05 e6 05 8e 01 	mov    rax,QWORD PTR [rip+0x18e05e6]        # 1e8e4c8
  5adee2:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  5adee9:	e8 00 50 f4 ff       	call   4f2eee
  5adeee:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5adef2:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  5adef9:	ba 01 00 00 00       	mov    edx,0x1
  5adefe:	48 89 c6             	mov    rsi,rax
  5adf01:	48 89 cf             	mov    rdi,rcx
  5adf04:	e8 b3 d2 fd ff       	call   58b1bc
  5adf09:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adf0d:	c6 80 f2 18 00 00 01 	mov    BYTE PTR [rax+0x18f2],0x1
  5adf14:	e9 cf 00 00 00       	jmp    5adfe8
  5adf19:	be 0a 00 00 00       	mov    esi,0xa
  5adf1e:	48 8b 05 a3 05 8e 01 	mov    rax,QWORD PTR [rip+0x18e05a3]        # 1e8e4c8
  5adf25:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  5adf2c:	e8 bd 4f f4 ff       	call   4f2eee
  5adf31:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5adf35:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  5adf3c:	ba 01 00 00 00       	mov    edx,0x1
  5adf41:	48 89 c6             	mov    rsi,rax
  5adf44:	48 89 cf             	mov    rdi,rcx
  5adf47:	e8 70 d2 fd ff       	call   58b1bc
  5adf4c:	e9 97 00 00 00       	jmp    5adfe8
  5adf51:	bf 88 00 00 00       	mov    edi,0x88
  5adf56:	e8 a5 70 da 00       	call   1355000
  5adf5b:	48 89 c3             	mov    rbx,rax
  5adf5e:	48 89 d8             	mov    rax,rbx
  5adf61:	48 89 c7             	mov    rdi,rax
  5adf64:	e8 ad 97 02 00       	call   5d7716
  5adf69:	eb 1c                	jmp    5adf87
  5adf6b:	41 89 d4             	mov    r12d,edx
  5adf6e:	49 89 c5             	mov    r13,rax
  5adf71:	48 89 df             	mov    rdi,rbx
  5adf74:	e8 47 64 da 00       	call   13543c0
  5adf79:	4c 89 e8             	mov    rax,r13
  5adf7c:	49 63 d4             	movsxd rdx,r12d
  5adf7f:	48 89 c7             	mov    rdi,rax
  5adf82:	e8 a1 d8 e9 ff       	call   44b828
  5adf87:	48 89 da             	mov    rdx,rbx
  5adf8a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adf8e:	48 89 90 28 1a 00 00 	mov    QWORD PTR [rax+0x1a28],rdx
  5adf95:	be 16 00 00 00       	mov    esi,0x16
  5adf9a:	48 8b 05 27 05 8e 01 	mov    rax,QWORD PTR [rip+0x18e0527]        # 1e8e4c8
  5adfa1:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  5adfa8:	e8 41 4f f4 ff       	call   4f2eee
  5adfad:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5adfb1:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  5adfb8:	ba 01 00 00 00       	mov    edx,0x1
  5adfbd:	48 89 c6             	mov    rsi,rax
  5adfc0:	48 89 cf             	mov    rdi,rcx
  5adfc3:	e8 f4 d1 fd ff       	call   58b1bc
  5adfc8:	eb 1e                	jmp    5adfe8
  5adfca:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adfce:	48 05 f8 0e 00 00    	add    rax,0xef8
  5adfd4:	ba 01 00 00 00       	mov    edx,0x1
  5adfd9:	be 00 00 00 00       	mov    esi,0x0
  5adfde:	48 89 c7             	mov    rdi,rax
  5adfe1:	e8 d6 d1 fd ff       	call   58b1bc
  5adfe6:	eb 62                	jmp    5ae04a
  5adfe8:	eb 60                	jmp    5ae04a
  5adfea:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adfee:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5adff4:	83 f8 06             	cmp    eax,0x6
  5adff7:	75 35                	jne    5ae02e
  5adff9:	be 00 00 00 00       	mov    esi,0x0
  5adffe:	48 8b 05 c3 04 8e 01 	mov    rax,QWORD PTR [rip+0x18e04c3]        # 1e8e4c8
  5ae005:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  5ae00c:	e8 dd 4e f4 ff       	call   4f2eee
  5ae011:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ae015:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  5ae01c:	ba 01 00 00 00       	mov    edx,0x1
  5ae021:	48 89 c6             	mov    rsi,rax
  5ae024:	48 89 cf             	mov    rdi,rcx
  5ae027:	e8 90 d1 fd ff       	call   58b1bc
  5ae02c:	eb 1c                	jmp    5ae04a
  5ae02e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae032:	48 05 f8 0e 00 00    	add    rax,0xef8
  5ae038:	ba 01 00 00 00       	mov    edx,0x1
  5ae03d:	be 00 00 00 00       	mov    esi,0x0
  5ae042:	48 89 c7             	mov    rdi,rax
  5ae045:	e8 72 d1 fd ff       	call   58b1bc
  5ae04a:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae04e:	0f b7 40 58          	movzx  eax,WORD PTR [rax+0x58]
  5ae052:	0f bf d0             	movsx  edx,ax
  5ae055:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae059:	89 90 18 0f 00 00    	mov    DWORD PTR [rax+0xf18],edx
  5ae05f:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae063:	0f b7 80 58 01 00 00 	movzx  eax,WORD PTR [rax+0x158]
  5ae06a:	98                   	cwde
  5ae06b:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ae06f:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ae076:	b9 01 00 00 00       	mov    ecx,0x1
  5ae07b:	89 c2                	mov    edx,eax
  5ae07d:	be 9b 01 00 00       	mov    esi,0x19b
  5ae082:	48 89 df             	mov    rdi,rbx
  5ae085:	e8 56 cb 05 00       	call   60abe0
  5ae08a:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae08e:	0f b7 80 62 01 00 00 	movzx  eax,WORD PTR [rax+0x162]
  5ae095:	98                   	cwde
  5ae096:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ae09a:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ae0a1:	b9 01 00 00 00       	mov    ecx,0x1
  5ae0a6:	89 c2                	mov    edx,eax
  5ae0a8:	be 9c 01 00 00       	mov    esi,0x19c
  5ae0ad:	48 89 df             	mov    rdi,rbx
  5ae0b0:	e8 2b cb 05 00       	call   60abe0
  5ae0b5:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae0b9:	0f b7 80 5a 01 00 00 	movzx  eax,WORD PTR [rax+0x15a]
  5ae0c0:	98                   	cwde
  5ae0c1:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ae0c5:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ae0cc:	b9 01 00 00 00       	mov    ecx,0x1
  5ae0d1:	89 c2                	mov    edx,eax
  5ae0d3:	be 9d 01 00 00       	mov    esi,0x19d
  5ae0d8:	48 89 df             	mov    rdi,rbx
  5ae0db:	e8 00 cb 05 00       	call   60abe0
  5ae0e0:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae0e4:	0f b7 80 64 01 00 00 	movzx  eax,WORD PTR [rax+0x164]
  5ae0eb:	98                   	cwde
  5ae0ec:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ae0f0:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ae0f7:	b9 01 00 00 00       	mov    ecx,0x1
  5ae0fc:	89 c2                	mov    edx,eax
  5ae0fe:	be 9e 01 00 00       	mov    esi,0x19e
  5ae103:	48 89 df             	mov    rdi,rbx
  5ae106:	e8 d5 ca 05 00       	call   60abe0
  5ae10b:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae10f:	0f b7 80 5c 01 00 00 	movzx  eax,WORD PTR [rax+0x15c]
  5ae116:	98                   	cwde
  5ae117:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ae11b:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ae122:	b9 01 00 00 00       	mov    ecx,0x1
  5ae127:	89 c2                	mov    edx,eax
  5ae129:	be 9f 01 00 00       	mov    esi,0x19f
  5ae12e:	48 89 df             	mov    rdi,rbx
  5ae131:	e8 aa ca 05 00       	call   60abe0
  5ae136:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae13a:	0f b7 80 66 01 00 00 	movzx  eax,WORD PTR [rax+0x166]
  5ae141:	98                   	cwde
  5ae142:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ae146:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ae14d:	b9 01 00 00 00       	mov    ecx,0x1
  5ae152:	89 c2                	mov    edx,eax
  5ae154:	be a0 01 00 00       	mov    esi,0x1a0
  5ae159:	48 89 df             	mov    rdi,rbx
  5ae15c:	e8 7f ca 05 00       	call   60abe0
  5ae161:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae165:	0f b7 80 5e 01 00 00 	movzx  eax,WORD PTR [rax+0x15e]
  5ae16c:	98                   	cwde
  5ae16d:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ae171:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ae178:	b9 01 00 00 00       	mov    ecx,0x1
  5ae17d:	89 c2                	mov    edx,eax
  5ae17f:	be a1 01 00 00       	mov    esi,0x1a1
  5ae184:	48 89 df             	mov    rdi,rbx
  5ae187:	e8 54 ca 05 00       	call   60abe0
  5ae18c:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae190:	0f b7 80 68 01 00 00 	movzx  eax,WORD PTR [rax+0x168]
  5ae197:	98                   	cwde
  5ae198:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ae19c:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ae1a3:	b9 01 00 00 00       	mov    ecx,0x1
  5ae1a8:	89 c2                	mov    edx,eax
  5ae1aa:	be a2 01 00 00       	mov    esi,0x1a2
  5ae1af:	48 89 df             	mov    rdi,rbx
  5ae1b2:	e8 29 ca 05 00       	call   60abe0
  5ae1b7:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae1bb:	0f b7 80 60 01 00 00 	movzx  eax,WORD PTR [rax+0x160]
  5ae1c2:	98                   	cwde
  5ae1c3:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ae1c7:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ae1ce:	b9 01 00 00 00       	mov    ecx,0x1
  5ae1d3:	89 c2                	mov    edx,eax
  5ae1d5:	be a3 01 00 00       	mov    esi,0x1a3
  5ae1da:	48 89 df             	mov    rdi,rbx
  5ae1dd:	e8 fe c9 05 00       	call   60abe0
  5ae1e2:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae1e6:	0f b7 80 6a 01 00 00 	movzx  eax,WORD PTR [rax+0x16a]
  5ae1ed:	98                   	cwde
  5ae1ee:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ae1f2:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ae1f9:	b9 01 00 00 00       	mov    ecx,0x1
  5ae1fe:	89 c2                	mov    edx,eax
  5ae200:	be a4 01 00 00       	mov    esi,0x1a4
  5ae205:	48 89 df             	mov    rdi,rbx
  5ae208:	e8 d3 c9 05 00       	call   60abe0
  5ae20d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae211:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ae217:	48 89 c7             	mov    rdi,rax
  5ae21a:	e8 df c4 05 00       	call   60a6fe
  5ae21f:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae223:	0f b6 40 4f          	movzx  eax,BYTE PTR [rax+0x4f]
  5ae227:	66 0f be d0          	movsx  dx,al
  5ae22b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae22f:	66 89 90 ba 18 00 00 	mov    WORD PTR [rax+0x18ba],dx
  5ae236:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae23a:	0f b6 40 51          	movzx  eax,BYTE PTR [rax+0x51]
  5ae23e:	66 0f be d0          	movsx  dx,al
  5ae242:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae246:	66 89 90 bc 18 00 00 	mov    WORD PTR [rax+0x18bc],dx
  5ae24d:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae251:	0f b6 40 50          	movzx  eax,BYTE PTR [rax+0x50]
  5ae255:	66 0f be d0          	movsx  dx,al
  5ae259:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae25d:	66 89 90 be 18 00 00 	mov    WORD PTR [rax+0x18be],dx
  5ae264:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae268:	ba 00 00 00 00       	mov    edx,0x0
  5ae26d:	be 00 00 20 00       	mov    esi,0x200000
  5ae272:	48 89 c7             	mov    rdi,rax
  5ae275:	e8 1e b1 ff ff       	call   5a9398
  5ae27a:	83 7d a8 00          	cmp    DWORD PTR [rbp-0x58],0x0
  5ae27e:	75 23                	jne    5ae2a3
  5ae280:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae284:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5ae287:	89 c6                	mov    esi,eax
  5ae289:	48 8b 05 c0 db 8d 01 	mov    rax,QWORD PTR [rip+0x18ddbc0]        # 1e8be50
  5ae290:	48 89 c7             	mov    rdi,rax
  5ae293:	e8 b2 7b 35 00       	call   905e4a
  5ae298:	85 c0                	test   eax,eax
  5ae29a:	74 07                	je     5ae2a3
  5ae29c:	b8 01 00 00 00       	mov    eax,0x1
  5ae2a1:	eb 05                	jmp    5ae2a8
  5ae2a3:	b8 00 00 00 00       	mov    eax,0x0
  5ae2a8:	84 c0                	test   al,al
  5ae2aa:	74 18                	je     5ae2c4
  5ae2ac:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae2b0:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5ae2b3:	89 c6                	mov    esi,eax
  5ae2b5:	48 8b 05 94 db 8d 01 	mov    rax,QWORD PTR [rip+0x18ddb94]        # 1e8be50
  5ae2bc:	48 89 c7             	mov    rdi,rax
  5ae2bf:	e8 f2 7e 35 00       	call   9061b6
  5ae2c4:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae2c8:	0f b6 80 f4 00 00 00 	movzx  eax,BYTE PTR [rax+0xf4]
  5ae2cf:	84 c0                	test   al,al
  5ae2d1:	0f 84 be 00 00 00    	je     5ae395
  5ae2d7:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae2db:	0f b6 40 44          	movzx  eax,BYTE PTR [rax+0x44]
  5ae2df:	3c 06                	cmp    al,0x6
  5ae2e1:	75 54                	jne    5ae337
  5ae2e3:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae2e7:	48 05 f4 00 00 00    	add    rax,0xf4
  5ae2ed:	48 89 c7             	mov    rdi,rax
  5ae2f0:	e8 16 85 9a 00       	call   f5680b
  5ae2f5:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5ae2f8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae2fc:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  5ae2ff:	89 90 f8 10 00 00    	mov    DWORD PTR [rax+0x10f8],edx
  5ae305:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae309:	48 8d 88 f4 00 00 00 	lea    rcx,[rax+0xf4]
  5ae310:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae314:	48 05 58 10 00 00    	add    rax,0x1058
  5ae31a:	ba 50 00 00 00       	mov    edx,0x50
  5ae31f:	48 89 ce             	mov    rsi,rcx
  5ae322:	48 89 c7             	mov    rdi,rax
  5ae325:	e8 de cc e9 ff       	call   44b008
  5ae32a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae32e:	c6 80 a7 10 00 00 00 	mov    BYTE PTR [rax+0x10a7],0x0
  5ae335:	eb 5e                	jmp    5ae395
  5ae337:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae33b:	0f b6 40 44          	movzx  eax,BYTE PTR [rax+0x44]
  5ae33f:	84 c0                	test   al,al
  5ae341:	75 52                	jne    5ae395
  5ae343:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae347:	48 05 f4 00 00 00    	add    rax,0xf4
  5ae34d:	48 89 c7             	mov    rdi,rax
  5ae350:	e8 b6 84 9a 00       	call   f5680b
  5ae355:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5ae358:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae35c:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  5ae35f:	89 90 fc 10 00 00    	mov    DWORD PTR [rax+0x10fc],edx
  5ae365:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae369:	48 8d 88 f4 00 00 00 	lea    rcx,[rax+0xf4]
  5ae370:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae374:	48 05 58 10 00 00    	add    rax,0x1058
  5ae37a:	ba 50 00 00 00       	mov    edx,0x50
  5ae37f:	48 89 ce             	mov    rsi,rcx
  5ae382:	48 89 c7             	mov    rdi,rax
  5ae385:	e8 7e cc e9 ff       	call   44b008
  5ae38a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae38e:	c6 80 a7 10 00 00 00 	mov    BYTE PTR [rax+0x10a7],0x0
  5ae395:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae399:	8b 80 54 01 00 00    	mov    eax,DWORD PTR [rax+0x154]
  5ae39f:	85 c0                	test   eax,eax
  5ae3a1:	74 3a                	je     5ae3dd
  5ae3a3:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae3a7:	48 89 c7             	mov    rdi,rax
  5ae3aa:	e8 2d bb f0 ff       	call   4b9edc
  5ae3af:	89 c2                	mov    edx,eax
  5ae3b1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae3b5:	8b 80 54 01 00 00    	mov    eax,DWORD PTR [rax+0x154]
  5ae3bb:	41 b8 00 00 00 00    	mov    r8d,0x0
  5ae3c1:	89 d1                	mov    ecx,edx
  5ae3c3:	48 8d 15 1a 93 dd 00 	lea    rdx,[rip+0xdd931a]        # 13876e4
  5ae3ca:	48 8d 35 15 93 dd 00 	lea    rsi,[rip+0xdd9315]        # 13876e6
  5ae3d1:	89 c7                	mov    edi,eax
  5ae3d3:	b8 00 00 00 00       	mov    eax,0x0
  5ae3d8:	e8 38 f8 23 00       	call   7edc15
  5ae3dd:	b8 01 00 00 00       	mov    eax,0x1
  5ae3e2:	48 83 c4 58          	add    rsp,0x58
  5ae3e6:	5b                   	pop    rbx
  5ae3e7:	41 5c                	pop    r12
  5ae3e9:	41 5d                	pop    r13
  5ae3eb:	c9                   	leave
  5ae3ec:	c3                   	ret
  5ae3ed:	90                   	nop
