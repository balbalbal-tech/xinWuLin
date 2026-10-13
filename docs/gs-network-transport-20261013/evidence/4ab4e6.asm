Disassembly of section .text:

00000000004ab4e6:
  4ab4e6:	55                   	push   rbp
  4ab4e7:	48 89 e5             	mov    rbp,rsp
  4ab4ea:	41 55                	push   r13
  4ab4ec:	41 54                	push   r12
  4ab4ee:	53                   	push   rbx
  4ab4ef:	48 81 ec 98 00 00 00 	sub    rsp,0x98
  4ab4f6:	89 7d 8c             	mov    DWORD PTR [rbp-0x74],edi
  4ab4f9:	89 75 88             	mov    DWORD PTR [rbp-0x78],esi
  4ab4fc:	89 55 84             	mov    DWORD PTR [rbp-0x7c],edx
  4ab4ff:	89 4d 80             	mov    DWORD PTR [rbp-0x80],ecx
  4ab502:	44 89 85 7c ff ff ff 	mov    DWORD PTR [rbp-0x84],r8d
  4ab509:	44 89 8d 78 ff ff ff 	mov    DWORD PTR [rbp-0x88],r9d
  4ab510:	c7 45 c8 ff ff ff ff 	mov    DWORD PTR [rbp-0x38],0xffffffff
  4ab517:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  4ab51e:	c7 45 d0 ff ff ff ff 	mov    DWORD PTR [rbp-0x30],0xffffffff
  4ab525:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  4ab52c:	c7 45 c0 00 00 00 00 	mov    DWORD PTR [rbp-0x40],0x0
  4ab533:	c7 45 bc 00 00 00 00 	mov    DWORD PTR [rbp-0x44],0x0
  4ab53a:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  4ab541:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  4ab548:	00 
  4ab549:	83 7d 8c ff          	cmp    DWORD PTR [rbp-0x74],0xffffffff
  4ab54d:	0f 84 b1 01 00 00    	je     4ab704
  4ab553:	83 7d 88 00          	cmp    DWORD PTR [rbp-0x78],0x0
  4ab557:	0f 8e a7 01 00 00    	jle    4ab704
  4ab55d:	83 7d 84 00          	cmp    DWORD PTR [rbp-0x7c],0x0
  4ab561:	0f 8e 9d 01 00 00    	jle    4ab704
  4ab567:	48 83 7d 10 00       	cmp    QWORD PTR [rbp+0x10],0x0
  4ab56c:	0f 84 92 01 00 00    	je     4ab704
  4ab572:	83 bd 78 ff ff ff ff 	cmp    DWORD PTR [rbp-0x88],0xffffffff
  4ab579:	0f 84 85 01 00 00    	je     4ab704
  4ab57f:	c7 45 c4 10 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x10
  4ab586:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4ab58a:	ba 10 00 00 00       	mov    edx,0x10
  4ab58f:	be 00 00 00 00       	mov    esi,0x0
  4ab594:	48 89 c7             	mov    rdi,rax
  4ab597:	e8 cc fc f9 ff       	call   44b268
  4ab59c:	48 8d 4d a0          	lea    rcx,[rbp-0x60]
  4ab5a0:	48 8d 55 c4          	lea    rdx,[rbp-0x3c]
  4ab5a4:	8b 45 8c             	mov    eax,DWORD PTR [rbp-0x74]
  4ab5a7:	48 89 ce             	mov    rsi,rcx
  4ab5aa:	89 c7                	mov    edi,eax
  4ab5ac:	e8 77 06 fa ff       	call   44bc28
  4ab5b1:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  4ab5b4:	83 7d d0 ff          	cmp    DWORD PTR [rbp-0x30],0xffffffff
  4ab5b8:	75 31                	jne    4ab5eb
  4ab5ba:	e8 84 ba ff ff       	call   4a7043
  4ab5bf:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  4ab5c2:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  4ab5c6:	74 05                	je     4ab5cd
  4ab5c8:	e9 31 01 00 00       	jmp    4ab6fe
  4ab5cd:	e8 87 ba ff ff       	call   4a7059
  4ab5d2:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  4ab5d5:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  4ab5d9:	0f 84 24 01 00 00    	je     4ab703
  4ab5df:	c7 45 c8 fe ff ff ff 	mov    DWORD PTR [rbp-0x38],0xfffffffe
  4ab5e6:	e9 19 01 00 00       	jmp    4ab704
  4ab5eb:	48 8d 4d bc          	lea    rcx,[rbp-0x44]
  4ab5ef:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  4ab5f3:	8b 5d 80             	mov    ebx,DWORD PTR [rbp-0x80]
  4ab5f6:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  4ab5f9:	89 de                	mov    esi,ebx
  4ab5fb:	89 c7                	mov    edi,eax
  4ab5fd:	e8 fc c1 ff ff       	call   4a77fe
  4ab602:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  4ab605:	83 7d cc 01          	cmp    DWORD PTR [rbp-0x34],0x1
  4ab609:	74 1c                	je     4ab627
  4ab60b:	83 7d d0 ff          	cmp    DWORD PTR [rbp-0x30],0xffffffff
  4ab60f:	74 11                	je     4ab622
  4ab611:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  4ab614:	89 c7                	mov    edi,eax
  4ab616:	e8 6b ba ff ff       	call   4a7086
  4ab61b:	c7 45 d0 ff ff ff ff 	mov    DWORD PTR [rbp-0x30],0xffffffff
  4ab622:	e9 d7 00 00 00       	jmp    4ab6fe
  4ab627:	bf a0 00 00 00       	mov    edi,0xa0
  4ab62c:	e8 cf 99 ea 00       	call   1355000
  4ab631:	48 89 c3             	mov    rbx,rax
  4ab634:	48 89 d8             	mov    rax,rbx
  4ab637:	48 89 c7             	mov    rdi,rax
  4ab63a:	e8 43 eb ff ff       	call   4aa182
  4ab63f:	eb 1c                	jmp    4ab65d
  4ab641:	41 89 d4             	mov    r12d,edx
  4ab644:	49 89 c5             	mov    r13,rax
  4ab647:	48 89 df             	mov    rdi,rbx
  4ab64a:	e8 71 8d ea 00       	call   13543c0
  4ab64f:	4c 89 e8             	mov    rax,r13
  4ab652:	49 63 d4             	movsxd rdx,r12d
  4ab655:	48 89 c7             	mov    rdi,rax
  4ab658:	e8 cb 01 fa ff       	call   44b828
  4ab65d:	48 89 5d d8          	mov    QWORD PTR [rbp-0x28],rbx
  4ab661:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  4ab666:	0f 84 98 00 00 00    	je     4ab704
  4ab66c:	c7 45 90 01 00 00 80 	mov    DWORD PTR [rbp-0x70],0x80000001
  4ab673:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ab677:	48 89 45 94          	mov    QWORD PTR [rbp-0x6c],rax
  4ab67b:	48 8d 4d 90          	lea    rcx,[rbp-0x70]
  4ab67f:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  4ab682:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  4ab688:	be 01 00 00 00       	mov    esi,0x1
  4ab68d:	89 c7                	mov    edi,eax
  4ab68f:	e8 b4 f7 f9 ff       	call   44ae48
  4ab694:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  4ab697:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  4ab69b:	78 67                	js     4ab704
  4ab69d:	8b 75 bc             	mov    esi,DWORD PTR [rbp-0x44]
  4ab6a0:	44 8b 4d c0          	mov    r9d,DWORD PTR [rbp-0x40]
  4ab6a4:	44 8b 45 84          	mov    r8d,DWORD PTR [rbp-0x7c]
  4ab6a8:	8b 4d 88             	mov    ecx,DWORD PTR [rbp-0x78]
  4ab6ab:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  4ab6af:	8b 5d d0             	mov    ebx,DWORD PTR [rbp-0x30]
  4ab6b2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ab6b6:	48 c7 44 24 18 00 00 	mov    QWORD PTR [rsp+0x18],0x0
  4ab6bd:	00 00 
  4ab6bf:	8b bd 7c ff ff ff    	mov    edi,DWORD PTR [rbp-0x84]
  4ab6c5:	89 7c 24 10          	mov    DWORD PTR [rsp+0x10],edi
  4ab6c9:	8b 7d 80             	mov    edi,DWORD PTR [rbp-0x80]
  4ab6cc:	89 7c 24 08          	mov    DWORD PTR [rsp+0x8],edi
  4ab6d0:	89 34 24             	mov    DWORD PTR [rsp],esi
  4ab6d3:	89 de                	mov    esi,ebx
  4ab6d5:	48 89 c7             	mov    rdi,rax
  4ab6d8:	e8 ed eb ff ff       	call   4aa2ca
  4ab6dd:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  4ab6e0:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  4ab6e4:	74 1e                	je     4ab704
  4ab6e6:	c7 45 d0 ff ff ff ff 	mov    DWORD PTR [rbp-0x30],0xffffffff
  4ab6ed:	c7 45 d4 01 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x1
  4ab6f4:	90                   	nop
  4ab6f5:	c7 45 c8 01 00 00 00 	mov    DWORD PTR [rbp-0x38],0x1
  4ab6fc:	eb 06                	jmp    4ab704
  4ab6fe:	e9 7c fe ff ff       	jmp    4ab57f
  4ab703:	90                   	nop
  4ab704:	83 7d c8 ff          	cmp    DWORD PTR [rbp-0x38],0xffffffff
  4ab708:	75 46                	jne    4ab750
  4ab70a:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  4ab70e:	74 18                	je     4ab728
  4ab710:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ab714:	be 00 00 00 00       	mov    esi,0x0
  4ab719:	48 89 c7             	mov    rdi,rax
  4ab71c:	e8 ed ed ff ff       	call   4aa50e
  4ab721:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  4ab728:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  4ab72d:	74 21                	je     4ab750
  4ab72f:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  4ab733:	48 85 db             	test   rbx,rbx
  4ab736:	74 10                	je     4ab748
  4ab738:	48 89 df             	mov    rdi,rbx
  4ab73b:	e8 6e eb ff ff       	call   4aa2ae
  4ab740:	48 89 df             	mov    rdi,rbx
  4ab743:	e8 78 8c ea 00       	call   13543c0
  4ab748:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  4ab74f:	00 
  4ab750:	83 7d d0 ff          	cmp    DWORD PTR [rbp-0x30],0xffffffff
  4ab754:	74 11                	je     4ab767
  4ab756:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  4ab759:	89 c7                	mov    edi,eax
  4ab75b:	e8 26 b9 ff ff       	call   4a7086
  4ab760:	c7 45 d0 ff ff ff ff 	mov    DWORD PTR [rbp-0x30],0xffffffff
  4ab767:	48 83 7d 10 00       	cmp    QWORD PTR [rbp+0x10],0x0
  4ab76c:	74 0b                	je     4ab779
  4ab76e:	48 8b 45 10          	mov    rax,QWORD PTR [rbp+0x10]
  4ab772:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  4ab776:	48 89 10             	mov    QWORD PTR [rax],rdx
  4ab779:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  4ab77c:	48 81 c4 98 00 00 00 	add    rsp,0x98
  4ab783:	5b                   	pop    rbx
  4ab784:	41 5c                	pop    r12
  4ab786:	41 5d                	pop    r13
  4ab788:	c9                   	leave
  4ab789:	c3                   	ret
