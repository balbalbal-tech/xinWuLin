
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000970658 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x4236d>:
  970658:	55                   	push   rbp
  970659:	48 89 e5             	mov    rbp,rsp
  97065c:	41 54                	push   r12
  97065e:	53                   	push   rbx
  97065f:	48 83 ec 30          	sub    rsp,0x30
  970663:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  970667:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  97066b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  97066f:	48 89 c7             	mov    rdi,rax
  970672:	e8 89 03 00 00       	call   970a00 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x42715>
  970677:	49 89 c4             	mov    r12,rax
  97067a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  97067e:	48 89 c7             	mov    rdi,rax
  970681:	e8 4a fc b4 ff       	call   4c02d0 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1256>
  970686:	48 89 c3             	mov    rbx,rax
  970689:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  97068d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  970691:	48 89 d1             	mov    rcx,rdx
  970694:	4c 89 e2             	mov    rdx,r12
  970697:	48 89 de             	mov    rsi,rbx
  97069a:	48 89 c7             	mov    rdi,rax
  97069d:	e8 70 03 00 00       	call   970a12 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x42727>
  9706a2:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  9706a6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  9706aa:	48 89 c7             	mov    rdi,rax
  9706ad:	e8 5c 00 00 00       	call   97070e <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x42423>
  9706b2:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  9706b6:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  9706ba:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  9706be:	48 89 d6             	mov    rsi,rdx
  9706c1:	48 89 c7             	mov    rdi,rax
  9706c4:	e8 5f fe ff ff       	call   970528 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x4223d>
  9706c9:	84 c0                	test   al,al
  9706cb:	75 26                	jne    9706f3 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x42408>
  9706cd:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  9706d1:	48 89 c7             	mov    rdi,rax
  9706d4:	e8 cb 03 00 00       	call   970aa4 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x427b9>
  9706d9:	48 89 c2             	mov    rdx,rax
  9706dc:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  9706e0:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  9706e4:	48 89 ce             	mov    rsi,rcx
  9706e7:	48 89 c7             	mov    rdi,rax
  9706ea:	e8 b9 cc ae ff       	call   45d3a8 <_ZN6KMutexD1Ev@@Base+0x1c9c>
  9706ef:	84 c0                	test   al,al
  9706f1:	74 0e                	je     970701 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x42416>
  9706f3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  9706f7:	48 89 c7             	mov    rdi,rax
  9706fa:	e8 0f 00 00 00       	call   97070e <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x42423>
  9706ff:	eb 04                	jmp    970705 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x4241a>
  970701:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  970705:	48 83 c4 30          	add    rsp,0x30
  970709:	5b                   	pop    rbx
  97070a:	41 5c                	pop    r12
  97070c:	c9                   	leave
  97070d:	c3                   	ret
  97070e:	55                   	push   rbp
  97070f:	48 89 e5             	mov    rbp,rsp
  970712:	48 83 ec 20          	sub    rsp,0x20
  970716:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  97071a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  97071e:	48 83 c0 08          	add    rax,0x8
  970722:	48 89 c2             	mov    rdx,rax
  970725:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  970729:	48 89 d6             	mov    rsi,rdx
  97072c:	48 89 c7             	mov    rdi,rax
  97072f:	e8 9c 03 00 00       	call   970ad0 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x427e5>
  970734:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  970738:	c9                   	leave
  970739:	c3                   	ret
  97073a:	55                   	push   rbp
  97073b:	48 89 e5             	mov    rbp,rsp
  97073e:	48 83 ec 20          	sub    rsp,0x20
  970742:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  970746:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  97074a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  97074e:	48 8d 50 08          	lea    rdx,[rax+0x8]
  970752:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  970756:	48 89 d6             	mov    rsi,rdx
  970759:	48 89 c7             	mov    rdi,rax
  97075c:	e8 87 b5 ad ff       	call   44bce8 <_ZSt28_Rb_tree_rebalance_for_erasePSt18_Rb_tree_node_baseRS_@plt>
  970761:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  970765:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  970769:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  97076d:	48 89 d6             	mov    rsi,rdx
  970770:	48 89 c7             	mov    rdi,rax
  970773:	e8 04 03 b5 ff       	call   4c0a7c <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1a02>
  970778:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  97077c:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  970780:	48 8d 50 ff          	lea    rdx,[rax-0x1]
  970784:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  970788:	48 89 50 28          	mov    QWORD PTR [rax+0x28],rdx
  97078c:	c9                   	leave
  97078d:	c3                   	ret
