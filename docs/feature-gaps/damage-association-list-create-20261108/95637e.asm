  95637e:	55                   	push   rbp
  95637f:	48 89 e5             	mov    rbp,rsp
  956382:	41 54                	push   r12
  956384:	53                   	push   rbx
  956385:	48 81 ec b0 00 00 00 	sub    rsp,0xb0
  95638c:	48 89 bd 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rdi
  956393:	48 89 b5 50 ff ff ff 	mov    QWORD PTR [rbp-0xb0],rsi
  95639a:	48 89 95 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rdx
  9563a1:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  9563a8:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  9563ac:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  9563b3:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  9563b7:	48 39 c2             	cmp    rdx,rax
  9563ba:	0f 84 64 01 00 00    	je     956524
  9563c0:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  9563c7:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  9563cb:	48 8d 50 ac          	lea    rdx,[rax-0x54]
  9563cf:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  9563d6:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  9563da:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  9563e1:	48 89 ce             	mov    rsi,rcx
  9563e4:	48 89 c7             	mov    rdi,rax
  9563e7:	e8 0a ff ff ff       	call   9562f6
  9563ec:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  9563f3:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  9563f7:	48 8d 50 54          	lea    rdx,[rax+0x54]
  9563fb:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  956402:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  956406:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  95640d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  956410:	48 89 95 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rdx
  956417:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  95641b:	48 89 95 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rdx
  956422:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  956426:	48 89 95 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rdx
  95642d:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  956431:	48 89 95 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],rdx
  956438:	48 8b 50 20          	mov    rdx,QWORD PTR [rax+0x20]
  95643c:	48 89 55 80          	mov    QWORD PTR [rbp-0x80],rdx
  956440:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  956444:	48 89 55 88          	mov    QWORD PTR [rbp-0x78],rdx
  956448:	48 8b 50 30          	mov    rdx,QWORD PTR [rax+0x30]
  95644c:	48 89 55 90          	mov    QWORD PTR [rbp-0x70],rdx
  956450:	48 8b 50 38          	mov    rdx,QWORD PTR [rax+0x38]
  956454:	48 89 55 98          	mov    QWORD PTR [rbp-0x68],rdx
  956458:	48 8b 50 40          	mov    rdx,QWORD PTR [rax+0x40]
  95645c:	48 89 55 a0          	mov    QWORD PTR [rbp-0x60],rdx
  956460:	48 8b 50 48          	mov    rdx,QWORD PTR [rax+0x48]
  956464:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  956468:	8b 40 50             	mov    eax,DWORD PTR [rax+0x50]
  95646b:	89 45 b0             	mov    DWORD PTR [rbp-0x50],eax
  95646e:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  956475:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  956479:	4c 8d 60 ac          	lea    r12,[rax-0x54]
  95647d:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  956484:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  956488:	48 8d 98 58 ff ff ff 	lea    rbx,[rax-0xa8]
  95648f:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  956496:	48 89 c7             	mov    rdi,rax
  956499:	e8 5e 03 00 00       	call   9567fc
  95649e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  9564a1:	4c 89 e2             	mov    rdx,r12
  9564a4:	48 89 de             	mov    rsi,rbx
  9564a7:	48 89 c7             	mov    rdi,rax
  9564aa:	e8 cb 04 00 00       	call   95697a
  9564af:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  9564b6:	48 89 c7             	mov    rdi,rax
  9564b9:	e8 98 fb ff ff       	call   956056
  9564be:	48 8b 95 60 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa0]
  9564c5:	48 89 10             	mov    QWORD PTR [rax],rdx
  9564c8:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  9564cf:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  9564d3:	48 8b 95 70 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x90]
  9564da:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  9564de:	48 8b 95 78 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x88]
  9564e5:	48 89 50 18          	mov    QWORD PTR [rax+0x18],rdx
  9564e9:	48 8b 55 80          	mov    rdx,QWORD PTR [rbp-0x80]
  9564ed:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  9564f1:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  9564f5:	48 89 50 28          	mov    QWORD PTR [rax+0x28],rdx
  9564f9:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  9564fd:	48 89 50 30          	mov    QWORD PTR [rax+0x30],rdx
  956501:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  956505:	48 89 50 38          	mov    QWORD PTR [rax+0x38],rdx
  956509:	48 8b 55 a0          	mov    rdx,QWORD PTR [rbp-0x60]
  95650d:	48 89 50 40          	mov    QWORD PTR [rax+0x40],rdx
  956511:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  956515:	48 89 50 48          	mov    QWORD PTR [rax+0x48],rdx
  956519:	8b 55 b0             	mov    edx,DWORD PTR [rbp-0x50]
  95651c:	89 50 50             	mov    DWORD PTR [rax+0x50],edx
  95651f:	e9 b0 02 00 00       	jmp    9567d4
  956524:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  95652b:	48 8d 15 ec 62 af 00 	lea    rdx,[rip+0xaf62ec]        # 144c81e
  956532:	be 01 00 00 00       	mov    esi,0x1
  956537:	48 89 c7             	mov    rdi,rax
  95653a:	e8 81 04 00 00       	call   9569c0
  95653f:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  956543:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  95654a:	48 89 c7             	mov    rdi,rax
  95654d:	e8 3a fa ff ff       	call   955f8c
  956552:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  956556:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  95655a:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  956561:	48 89 d6             	mov    rsi,rdx
  956564:	48 89 c7             	mov    rdi,rax
  956567:	e8 1e 05 00 00       	call   956a8a
  95656c:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  956570:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  956577:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  95657b:	48 89 d6             	mov    rsi,rdx
  95657e:	48 89 c7             	mov    rdi,rax
  956581:	e8 5c 05 00 00       	call   956ae2
  956586:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  95658a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  95658e:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  956592:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  956596:	48 89 d0             	mov    rax,rdx
  956599:	48 c1 e0 02          	shl    rax,0x2
  95659d:	48 01 d0             	add    rax,rdx
  9565a0:	48 c1 e0 02          	shl    rax,0x2
  9565a4:	48 01 d0             	add    rax,rdx
  9565a7:	48 c1 e0 02          	shl    rax,0x2
  9565ab:	48 89 c1             	mov    rcx,rax
  9565ae:	48 03 4d e0          	add    rcx,QWORD PTR [rbp-0x20]
  9565b2:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  9565b9:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  9565c0:	48 89 ce             	mov    rsi,rcx
  9565c3:	48 89 c7             	mov    rdi,rax
  9565c6:	e8 2b fd ff ff       	call   9562f6
  9565cb:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  9565d2:	00
  9565d3:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  9565da:	48 89 c7             	mov    rdi,rax
  9565dd:	e8 b8 01 ba ff       	call   4f679a
  9565e2:	49 89 c4             	mov    r12,rax
  9565e5:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  9565ec:	48 89 c7             	mov    rdi,rax
  9565ef:	e8 08 02 00 00       	call   9567fc
  9565f4:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  9565f7:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  9565fe:	48 8b 00             	mov    rax,QWORD PTR [rax]
  956601:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  956605:	4c 89 e1             	mov    rcx,r12
  956608:	48 89 de             	mov    rsi,rbx
  95660b:	48 89 c7             	mov    rdi,rax
  95660e:	e8 07 05 00 00       	call   956b1a
  956613:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  956617:	48 83 45 e8 54       	add    QWORD PTR [rbp-0x18],0x54
  95661c:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  956623:	48 89 c7             	mov    rdi,rax
  956626:	e8 6f 01 ba ff       	call   4f679a
  95662b:	49 89 c4             	mov    r12,rax
  95662e:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  956635:	48 8b 58 08          	mov    rbx,QWORD PTR [rax+0x8]
  956639:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  956640:	48 89 c7             	mov    rdi,rax
  956643:	e8 b4 01 00 00       	call   9567fc
  956648:	48 8b 00             	mov    rax,QWORD PTR [rax]
  95664b:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  95664f:	4c 89 e1             	mov    rcx,r12
  956652:	48 89 de             	mov    rsi,rbx
  956655:	48 89 c7             	mov    rdi,rax
  956658:	e8 bd 04 00 00       	call   956b1a
  95665d:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  956661:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  956668:	48 89 c7             	mov    rdi,rax
  95666b:	e8 2a 01 ba ff       	call   4f679a
  956670:	48 89 c2             	mov    rdx,rax
  956673:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  95667a:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  95667e:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  956685:	48 8b 00             	mov    rax,QWORD PTR [rax]
  956688:	48 89 ce             	mov    rsi,rcx
  95668b:	48 89 c7             	mov    rdi,rax
  95668e:	e8 15 01 ba ff       	call   4f67a8
  956693:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  95669a:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  95669e:	48 89 c2             	mov    rdx,rax
  9566a1:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  9566a8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  9566ab:	48 89 d1             	mov    rcx,rdx
  9566ae:	48 29 c1             	sub    rcx,rax
  9566b1:	48 89 c8             	mov    rax,rcx
  9566b4:	48 89 c2             	mov    rdx,rax
  9566b7:	48 c1 fa 02          	sar    rdx,0x2
  9566bb:	48 b8 3d cf f3 3c cf 	movabs rax,0xcf3cf3cf3cf3cf3d
  9566c2:	f3 3c cf
  9566c5:	48 0f af c2          	imul   rax,rdx
  9566c9:	48 89 c2             	mov    rdx,rax
  9566cc:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  9566d3:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  9566d6:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  9566dd:	48 89 ce             	mov    rsi,rcx
  9566e0:	48 89 c7             	mov    rdi,rax
  9566e3:	e8 82 37 ba ff       	call   4f9e6a
  9566e8:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  9566ef:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  9566f3:	48 89 10             	mov    QWORD PTR [rax],rdx
  9566f6:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  9566fd:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  956701:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  956705:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  956709:	48 89 d0             	mov    rax,rdx
  95670c:	48 c1 e0 02          	shl    rax,0x2
  956710:	48 01 d0             	add    rax,rdx
  956713:	48 c1 e0 02          	shl    rax,0x2
  956717:	48 01 d0             	add    rax,rdx
  95671a:	48 c1 e0 02          	shl    rax,0x2
  95671e:	48 89 c2             	mov    rdx,rax
  956721:	48 03 55 e0          	add    rdx,QWORD PTR [rbp-0x20]
  956725:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  95672c:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  956730:	e9 9f 00 00 00       	jmp    9567d4
  956735:	48 89 c7             	mov    rdi,rax
  956738:	e8 1b 47 af ff       	call   44ae58
  95673d:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  956742:	75 34                	jne    956778
  956744:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  956748:	48 89 d0             	mov    rax,rdx
  95674b:	48 c1 e0 02          	shl    rax,0x2
  95674f:	48 01 d0             	add    rax,rdx
  956752:	48 c1 e0 02          	shl    rax,0x2
  956756:	48 01 d0             	add    rax,rdx
  956759:	48 c1 e0 02          	shl    rax,0x2
  95675d:	48 89 c2             	mov    rdx,rax
  956760:	48 03 55 e0          	add    rdx,QWORD PTR [rbp-0x20]
  956764:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  95676b:	48 89 d6             	mov    rsi,rdx
  95676e:	48 89 c7             	mov    rdi,rax
  956771:	e8 3c 01 00 00       	call   9568b2
  956776:	eb 25                	jmp    95679d
  956778:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  95677f:	48 89 c7             	mov    rdi,rax
  956782:	e8 13 00 ba ff       	call   4f679a
  956787:	48 89 c2             	mov    rdx,rax
  95678a:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  95678e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  956792:	48 89 ce             	mov    rsi,rcx
  956795:	48 89 c7             	mov    rdi,rax
  956798:	e8 0b 00 ba ff       	call   4f67a8
  95679d:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  9567a4:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  9567a8:	48 8b 4d e0          	mov    rcx,QWORD PTR [rbp-0x20]
  9567ac:	48 89 ce             	mov    rsi,rcx
  9567af:	48 89 c7             	mov    rdi,rax
  9567b2:	e8 b3 36 ba ff       	call   4f9e6a
  9567b7:	e8 cc 53 af ff       	call   44bb88
  9567bc:	89 d3                	mov    ebx,edx
  9567be:	49 89 c4             	mov    r12,rax
  9567c1:	e8 f2 52 af ff       	call   44bab8
  9567c6:	4c 89 e0             	mov    rax,r12
  9567c9:	48 63 d3             	movsxd rdx,ebx
  9567cc:	48 89 c7             	mov    rdi,rax
  9567cf:	e8 54 50 af ff       	call   44b828
  9567d4:	48 81 c4 b0 00 00 00 	add    rsp,0xb0
  9567db:	5b                   	pop    rbx
  9567dc:	41 5c                	pop    r12
  9567de:	c9                   	leave
  9567df:	c3                   	ret
