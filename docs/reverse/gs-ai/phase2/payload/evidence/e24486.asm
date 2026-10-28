
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e24486:
  e24486:	55                   	push   rbp
  e24487:	48 89 e5             	mov    rbp,rsp
  e2448a:	41 54                	push   r12
  e2448c:	53                   	push   rbx
  e2448d:	48 81 ec 90 00 00 00 	sub    rsp,0x90
  e24494:	48 89 7d 88          	mov    QWORD PTR [rbp-0x78],rdi
  e24498:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  e2449c:	8b 50 4c             	mov    edx,DWORD PTR [rax+0x4c]
  e2449f:	48 8b 05 22 a0 06 01 	mov    rax,QWORD PTR [rip+0x106a022]        # 1e8e4c8
  e244a6:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e244ad:	89 d6                	mov    esi,edx
  e244af:	48 89 c7             	mov    rdi,rax
  e244b2:	e8 77 6f 69 ff       	call   4bb42e
  e244b7:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  e244bb:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  e244c0:	0f 84 79 04 00 00    	je     e2493f
  e244c6:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  e244ca:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  e244cd:	89 c6                	mov    esi,eax
  e244cf:	48 8b 05 2a 51 06 01 	mov    rax,QWORD PTR [rip+0x106512a]        # 1e89600
  e244d6:	48 89 c7             	mov    rdi,rax
  e244d9:	e8 42 75 87 ff       	call   69ba20
  e244de:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  e244e1:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  e244e4:	83 7d c8 04          	cmp    DWORD PTR [rbp-0x38],0x4
  e244e8:	75 1c                	jne    e24506
  e244ea:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  e244ee:	8b 40 5c             	mov    eax,DWORD PTR [rax+0x5c]
  e244f1:	89 c7                	mov    edi,eax
  e244f3:	e8 74 18 91 ff       	call   735d6c
  e244f8:	83 f0 01             	xor    eax,0x1
  e244fb:	84 c0                	test   al,al
  e244fd:	74 07                	je     e24506
  e244ff:	b8 01 00 00 00       	mov    eax,0x1
  e24504:	eb 05                	jmp    e2450b
  e24506:	b8 00 00 00 00       	mov    eax,0x0
  e2450b:	84 c0                	test   al,al
  e2450d:	0f 84 1c 04 00 00    	je     e2492f
  e24513:	48 c7 45 90 00 00 00 	mov    QWORD PTR [rbp-0x70],0x0
  e2451a:	00 
  e2451b:	48 c7 45 98 00 00 00 	mov    QWORD PTR [rbp-0x68],0x0
  e24522:	00 
  e24523:	48 c7 45 a0 00 00 00 	mov    QWORD PTR [rbp-0x60],0x0
  e2452a:	00 
  e2452b:	48 c7 45 a8 00 00 00 	mov    QWORD PTR [rbp-0x58],0x0
  e24532:	00 
  e24533:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  e24537:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  e2453a:	89 c6                	mov    esi,eax
  e2453c:	48 8b 05 bd 50 06 01 	mov    rax,QWORD PTR [rip+0x10650bd]        # 1e89600
  e24543:	48 89 c7             	mov    rdi,rax
  e24546:	e8 d5 74 87 ff       	call   69ba20
  e2454b:	48 89 c1             	mov    rcx,rax
  e2454e:	48 8d 45 90          	lea    rax,[rbp-0x70]
  e24552:	ba 20 00 00 00       	mov    edx,0x20
  e24557:	48 89 ce             	mov    rsi,rcx
  e2455a:	48 89 c7             	mov    rdi,rax
  e2455d:	e8 a6 6a 62 ff       	call   44b008
  e24562:	c6 45 af 00          	mov    BYTE PTR [rbp-0x51],0x0
  e24566:	48 8d 45 90          	lea    rax,[rbp-0x70]
  e2456a:	ba 00 00 00 00       	mov    edx,0x0
  e2456f:	48 89 c6             	mov    rsi,rax
  e24572:	48 8b 05 6f 84 06 01 	mov    rax,QWORD PTR [rip+0x106846f]        # 1e8c9e8
  e24579:	48 89 c7             	mov    rdi,rax
  e2457c:	e8 e9 ea 68 ff       	call   4b306a
  e24581:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  e24584:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  e2458b:	00 
  e2458c:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  e24590:	8b 58 44             	mov    ebx,DWORD PTR [rax+0x44]
  e24593:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  e24597:	8b 48 40             	mov    ecx,DWORD PTR [rax+0x40]
  e2459a:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  e2459e:	8b 50 3c             	mov    edx,DWORD PTR [rax+0x3c]
  e245a1:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  e245a4:	41 b9 0e 00 00 00    	mov    r9d,0xe
  e245aa:	41 89 d8             	mov    r8d,ebx
  e245ad:	89 c6                	mov    esi,eax
  e245af:	48 8b 05 12 9f 06 01 	mov    rax,QWORD PTR [rip+0x1069f12]        # 1e8e4c8
  e245b6:	48 8d 78 28          	lea    rdi,[rax+0x28]
  e245ba:	e8 83 6c 6a ff       	call   4cb242
  e245bf:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  e245c3:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  e245c8:	75 1b                	jne    e245e5
  e245ca:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  e245ce:	ba 00 00 00 00       	mov    edx,0x0
  e245d3:	be 01 00 00 00       	mov    esi,0x1
  e245d8:	48 89 c7             	mov    rdi,rax
  e245db:	e8 e4 2f 00 00       	call   e275c4
  e245e0:	e9 5b 03 00 00       	jmp    e24940
  e245e5:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  e245e9:	0f b6 40 38          	movzx  eax,BYTE PTR [rax+0x38]
  e245ed:	0f be d0             	movsx  edx,al
  e245f0:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  e245f4:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e245f8:	be 00 00 00 00       	mov    esi,0x0
  e245fd:	48 89 c7             	mov    rdi,rax
  e24600:	e8 47 29 7b ff       	call   5d6f4c
  e24605:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  e24608:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  e2460c:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e24610:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e24613:	48 83 c0 10          	add    rax,0x10
  e24617:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e2461a:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  e2461e:	48 8b 52 30          	mov    rdx,QWORD PTR [rdx+0x30]
  e24622:	be 08 00 00 00       	mov    esi,0x8
  e24627:	48 89 d7             	mov    rdi,rdx
  e2462a:	ff d0                	call   rax
  e2462c:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  e2462f:	48 8d 4d b8          	lea    rcx,[rbp-0x48]
  e24633:	48 8d 55 bc          	lea    rdx,[rbp-0x44]
  e24637:	8b 5d e0             	mov    ebx,DWORD PTR [rbp-0x20]
  e2463a:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e2463e:	41 b8 00 00 00 00    	mov    r8d,0x0
  e24644:	89 de                	mov    esi,ebx
  e24646:	48 89 c7             	mov    rdi,rax
  e24649:	e8 dc f0 79 ff       	call   5c372a
  e2464e:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  e24655:	e9 96 01 00 00       	jmp    e247f0
  e2465a:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  e2465e:	0f b6 40 38          	movzx  eax,BYTE PTR [rax+0x38]
  e24662:	0f be d0             	movsx  edx,al
  e24665:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  e24669:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e2466d:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  e24670:	be 00 00 00 00       	mov    esi,0x0
  e24675:	48 89 c7             	mov    rdi,rax
  e24678:	e8 2f 29 7b ff       	call   5d6fac
  e2467d:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  e24681:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e24685:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  e24688:	83 f8 1d             	cmp    eax,0x1d
  e2468b:	0f 85 de 00 00 00    	jne    e2476f
  e24691:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  e24695:	0f b6 40 38          	movzx  eax,BYTE PTR [rax+0x38]
  e24699:	44 0f be e0          	movsx  r12d,al
  e2469d:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  e246a1:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e246a5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e246a8:	48 83 c0 10          	add    rax,0x10
  e246ac:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e246af:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  e246b3:	48 8b 52 30          	mov    rdx,QWORD PTR [rdx+0x30]
  e246b7:	be 00 00 00 00       	mov    esi,0x0
  e246bc:	48 89 d7             	mov    rdi,rdx
  e246bf:	ff d0                	call   rax
  e246c1:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  e246c5:	0f b7 92 d6 00 00 00 	movzx  edx,WORD PTR [rdx+0xd6]
  e246cc:	0f bf fa             	movsx  edi,dx
  e246cf:	8b 4d b8             	mov    ecx,DWORD PTR [rbp-0x48]
  e246d2:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  e246d5:	48 8b 75 e8          	mov    rsi,QWORD PTR [rbp-0x18]
  e246d9:	48 8b 5d c0          	mov    rbx,QWORD PTR [rbp-0x40]
  e246dd:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  e246e4:	00 
  e246e5:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e246ec:	00 
  e246ed:	44 89 64 24 08       	mov    DWORD PTR [rsp+0x8],r12d
  e246f2:	89 04 24             	mov    DWORD PTR [rsp],eax
  e246f5:	41 89 f9             	mov    r9d,edi
  e246f8:	41 89 c8             	mov    r8d,ecx
  e246fb:	89 d1                	mov    ecx,edx
  e246fd:	ba 01 00 00 00       	mov    edx,0x1
  e24702:	48 89 df             	mov    rdi,rbx
  e24705:	e8 66 0f 79 ff       	call   5b5670
  e2470a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e2470e:	8b 50 44             	mov    edx,DWORD PTR [rax+0x44]
  e24711:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e24715:	89 90 08 18 00 00    	mov    DWORD PTR [rax+0x1808],edx
  e2471b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e2471f:	8b 80 08 18 00 00    	mov    eax,DWORD PTR [rax+0x1808]
  e24725:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  e24729:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  e24730:	b9 00 00 00 00       	mov    ecx,0x0
  e24735:	89 c2                	mov    edx,eax
  e24737:	be 01 00 00 00       	mov    esi,0x1
  e2473c:	48 89 df             	mov    rdi,rbx
  e2473f:	e8 9c 64 7e ff       	call   60abe0
  e24744:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e24748:	8b 80 08 18 00 00    	mov    eax,DWORD PTR [rax+0x1808]
  e2474e:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  e24752:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  e24759:	b9 00 00 00 00       	mov    ecx,0x0
  e2475e:	89 c2                	mov    edx,eax
  e24760:	be 02 00 00 00       	mov    esi,0x2
  e24765:	48 89 df             	mov    rdi,rbx
  e24768:	e8 73 64 7e ff       	call   60abe0
  e2476d:	eb 7d                	jmp    e247ec
  e2476f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e24773:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  e24776:	83 f8 23             	cmp    eax,0x23
  e24779:	75 30                	jne    e247ab
  e2477b:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  e2477f:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e24783:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e24786:	48 83 c0 10          	add    rax,0x10
  e2478a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e2478d:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  e24791:	48 8b 52 30          	mov    rdx,QWORD PTR [rdx+0x30]
  e24795:	be 04 00 00 00       	mov    esi,0x4
  e2479a:	48 89 d7             	mov    rdi,rdx
  e2479d:	ff d0                	call   rax
  e2479f:	83 f8 1c             	cmp    eax,0x1c
  e247a2:	75 07                	jne    e247ab
  e247a4:	b8 01 00 00 00       	mov    eax,0x1
  e247a9:	eb 05                	jmp    e247b0
  e247ab:	b8 00 00 00 00       	mov    eax,0x0
  e247b0:	84 c0                	test   al,al
  e247b2:	74 38                	je     e247ec
  e247b4:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e247b8:	48 05 c0 01 00 00    	add    rax,0x1c0
  e247be:	be c1 00 00 00       	mov    esi,0xc1
  e247c3:	48 89 c7             	mov    rdi,rax
  e247c6:	e8 6f 00 6b ff       	call   4d483a
  e247cb:	89 c2                	mov    edx,eax
  e247cd:	80 ce 04             	or     dh,0x4
  e247d0:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e247d4:	48 05 c0 01 00 00    	add    rax,0x1c0
  e247da:	b9 00 00 00 00       	mov    ecx,0x0
  e247df:	be c1 00 00 00       	mov    esi,0xc1
  e247e4:	48 89 c7             	mov    rdi,rax
  e247e7:	e8 f4 63 7e ff       	call   60abe0
  e247ec:	83 45 e4 01          	add    DWORD PTR [rbp-0x1c],0x1
  e247f0:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  e247f3:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  e247f6:	0f 9c c0             	setl   al
  e247f9:	84 c0                	test   al,al
  e247fb:	0f 85 59 fe ff ff    	jne    e2465a
  e24801:	48 8b 05 c0 9c 06 01 	mov    rax,QWORD PTR [rip+0x1069cc0]        # 1e8e4c8
  e24808:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  e2480b:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  e2480f:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  e24812:	01 c2                	add    edx,eax
  e24814:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  e24818:	8b 80 88 00 00 00    	mov    eax,DWORD PTR [rax+0x88]
  e2481e:	29 c2                	sub    edx,eax
  e24820:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e24824:	89 90 40 18 00 00    	mov    DWORD PTR [rax+0x1840],edx
  e2482a:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e2482e:	48 89 c7             	mov    rdi,rax
  e24831:	e8 86 00 6b ff       	call   4d48bc
  e24836:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  e2483a:	89 82 48 13 00 00    	mov    DWORD PTR [rdx+0x1348],eax
  e24840:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e24844:	48 89 c7             	mov    rdi,rax
  e24847:	e8 7e 56 69 ff       	call   4b9eca
  e2484c:	89 c2                	mov    edx,eax
  e2484e:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e24852:	89 90 44 13 00 00    	mov    DWORD PTR [rax+0x1344],edx
  e24858:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e2485c:	8b 90 48 13 00 00    	mov    edx,DWORD PTR [rax+0x1348]
  e24862:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e24866:	89 90 e8 00 00 00    	mov    DWORD PTR [rax+0xe8],edx
  e2486c:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e24870:	8b 80 44 13 00 00    	mov    eax,DWORD PTR [rax+0x1344]
  e24876:	89 c2                	mov    edx,eax
  e24878:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e2487c:	89 90 ec 00 00 00    	mov    DWORD PTR [rax+0xec],edx
  e24882:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  e24886:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e2488a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e2488d:	48 83 c0 10          	add    rax,0x10
  e24891:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e24894:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  e24898:	48 8b 52 30          	mov    rdx,QWORD PTR [rdx+0x30]
  e2489c:	be 00 00 00 00       	mov    esi,0x0
  e248a1:	48 89 d7             	mov    rdi,rdx
  e248a4:	ff d0                	call   rax
  e248a6:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  e248aa:	89 82 4c 13 00 00    	mov    DWORD PTR [rdx+0x134c],eax
  e248b0:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  e248b4:	0f b6 40 38          	movzx  eax,BYTE PTR [rax+0x38]
  e248b8:	0f be d0             	movsx  edx,al
  e248bb:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e248bf:	89 90 50 13 00 00    	mov    DWORD PTR [rax+0x1350],edx
  e248c5:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  e248c9:	8b 50 2c             	mov    edx,DWORD PTR [rax+0x2c]
  e248cc:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e248d0:	89 90 54 13 00 00    	mov    DWORD PTR [rax+0x1354],edx
  e248d6:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  e248da:	0f b6 40 48          	movzx  eax,BYTE PTR [rax+0x48]
  e248de:	0f be d0             	movsx  edx,al
  e248e1:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e248e5:	89 d6                	mov    esi,edx
  e248e7:	48 89 c7             	mov    rdi,rax
  e248ea:	e8 bf bc 7d ff       	call   6005ae
  e248ef:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e248f3:	48 89 c7             	mov    rdi,rax
  e248f6:	e8 c1 ff 6a ff       	call   4d48bc
  e248fb:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  e248ff:	89 42 5c             	mov    DWORD PTR [rdx+0x5c],eax
  e24902:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e24906:	48 89 c7             	mov    rdi,rax
  e24909:	e8 bc 55 69 ff       	call   4b9eca
  e2490e:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  e24912:	89 42 60             	mov    DWORD PTR [rdx+0x60],eax
  e24915:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e24919:	48 89 c6             	mov    rsi,rax
  e2491c:	48 8b 05 c5 80 06 01 	mov    rax,QWORD PTR [rip+0x10680c5]        # 1e8c9e8
  e24923:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  e2492a:	e8 bb 63 82 ff       	call   64acea
  e2492f:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  e24933:	c7 80 8c 00 00 00 01 	mov    DWORD PTR [rax+0x8c],0x1
  e2493a:	00 00 00 
  e2493d:	eb 01                	jmp    e24940
  e2493f:	90                   	nop
  e24940:	48 81 c4 90 00 00 00 	add    rsp,0x90
  e24947:	5b                   	pop    rbx
  e24948:	41 5c                	pop    r12
  e2494a:	c9                   	leave
  e2494b:	c3                   	ret
