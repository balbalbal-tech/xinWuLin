  72d408:	55                   	push   rbp
  72d409:	48 89 e5             	mov    rbp,rsp
  72d40c:	41 54                	push   r12
  72d40e:	53                   	push   rbx
  72d40f:	48 81 ec 80 01 00 00 	sub    rsp,0x180
  72d416:	48 89 bd 88 fe ff ff 	mov    QWORD PTR [rbp-0x178],rdi
  72d41d:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  72d424:	48 89 c7             	mov    rdi,rax
  72d427:	e8 ba 07 00 00       	call   72dbe6
  72d42c:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  72d430:	48 89 c7             	mov    rdi,rax
  72d433:	e8 c6 d6 d8 ff       	call   4baafe
  72d438:	ba 00 00 00 00       	mov    edx,0x0
  72d43d:	be 00 00 00 00       	mov    esi,0x0
  72d442:	48 8d 3d 7f bf ca 00 	lea    rdi,[rip+0xcabf7f]        # 13d93c8
  72d449:	e8 86 cc 82 00       	call   f5a0d4
  72d44e:	48 89 c2             	mov    rdx,rax
  72d451:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  72d455:	48 89 d6             	mov    rsi,rdx
  72d458:	48 89 c7             	mov    rdi,rax
  72d45b:	e8 6e d6 d8 ff       	call   4baace
  72d460:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  72d464:	48 89 c7             	mov    rdi,rax
  72d467:	e8 c2 d6 d8 ff       	call   4bab2e
  72d46c:	84 c0                	test   al,al
  72d46e:	74 27                	je     72d497
  72d470:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  72d474:	48 89 c7             	mov    rdi,rax
  72d477:	e8 ca d6 d8 ff       	call   4bab46
  72d47c:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  72d47f:	48 83 c2 28          	add    rdx,0x28
  72d483:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  72d486:	48 89 c7             	mov    rdi,rax
  72d489:	ff d2                	call   rdx
  72d48b:	83 f8 01             	cmp    eax,0x1
  72d48e:	7e 07                	jle    72d497
  72d490:	b8 01 00 00 00       	mov    eax,0x1
  72d495:	eb 05                	jmp    72d49c
  72d497:	b8 00 00 00 00       	mov    eax,0x0
  72d49c:	84 c0                	test   al,al
  72d49e:	0f 84 02 07 00 00    	je     72dba6
  72d4a4:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  72d4a8:	48 89 c7             	mov    rdi,rax
  72d4ab:	e8 96 d6 d8 ff       	call   4bab46
  72d4b0:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  72d4b3:	48 83 c2 28          	add    rdx,0x28
  72d4b7:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  72d4ba:	48 89 c7             	mov    rdi,rax
  72d4bd:	ff d2                	call   rdx
  72d4bf:	48 8b 95 88 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x178]
  72d4c6:	89 42 10             	mov    DWORD PTR [rdx+0x10],eax
  72d4c9:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  72d4d0:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  72d4d3:	48 63 d0             	movsxd rdx,eax
  72d4d6:	48 89 d0             	mov    rax,rdx
  72d4d9:	48 01 c0             	add    rax,rax
  72d4dc:	48 01 d0             	add    rax,rdx
  72d4df:	48 c1 e0 03          	shl    rax,0x3
  72d4e3:	48 89 c7             	mov    rdi,rax
  72d4e6:	e8 15 7b c2 00       	call   1355000
  72d4eb:	48 89 c2             	mov    rdx,rax
  72d4ee:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  72d4f5:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  72d4f9:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  72d500:	c7 45 d4 02 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x2
  72d507:	e9 94 00 00 00       	jmp    72d5a0
  72d50c:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  72d50f:	83 e8 01             	sub    eax,0x1
  72d512:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  72d515:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  72d519:	48 89 c7             	mov    rdi,rax
  72d51c:	e8 25 d6 d8 ff       	call   4bab46
  72d521:	48 89 c3             	mov    rbx,rax
  72d524:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  72d527:	48 83 c0 48          	add    rax,0x48
  72d52b:	4c 8b 10             	mov    r10,QWORD PTR [rax]
  72d52e:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  72d535:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  72d539:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  72d53c:	48 63 d0             	movsxd rdx,eax
  72d53f:	48 89 d0             	mov    rax,rdx
  72d542:	48 01 c0             	add    rax,rax
  72d545:	48 01 d0             	add    rax,rdx
  72d548:	48 c1 e0 03          	shl    rax,0x3
  72d54c:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  72d550:	48 8d 50 08          	lea    rdx,[rax+0x8]
  72d554:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  72d557:	41 b9 01 00 00 00    	mov    r9d,0x1
  72d55d:	49 89 d0             	mov    r8,rdx
  72d560:	b9 00 00 00 00       	mov    ecx,0x0
  72d565:	48 8d 15 85 be ca 00 	lea    rdx,[rip+0xcabe85]        # 13d93f1
  72d56c:	89 c6                	mov    esi,eax
  72d56e:	48 89 df             	mov    rdi,rbx
  72d571:	41 ff d2             	call   r10
  72d574:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  72d57b:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  72d57f:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  72d582:	48 63 d0             	movsxd rdx,eax
  72d585:	48 89 d0             	mov    rax,rdx
  72d588:	48 01 c0             	add    rax,rax
  72d58b:	48 01 d0             	add    rax,rdx
  72d58e:	48 c1 e0 03          	shl    rax,0x3
  72d592:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  72d596:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  72d599:	01 45 cc             	add    DWORD PTR [rbp-0x34],eax
  72d59c:	83 45 d4 01          	add    DWORD PTR [rbp-0x2c],0x1
  72d5a0:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  72d5a4:	48 89 c7             	mov    rdi,rax
  72d5a7:	e8 9a d5 d8 ff       	call   4bab46
  72d5ac:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  72d5af:	48 83 c2 28          	add    rdx,0x28
  72d5b3:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  72d5b6:	48 89 c7             	mov    rdi,rax
  72d5b9:	ff d2                	call   rdx
  72d5bb:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  72d5be:	0f 9d c0             	setge  al
  72d5c1:	84 c0                	test   al,al
  72d5c3:	0f 85 43 ff ff ff    	jne    72d50c
  72d5c9:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  72d5cd:	75 0a                	jne    72d5d9
  72d5cf:	bb 01 00 00 00       	mov    ebx,0x1
  72d5d4:	e9 f3 05 00 00       	jmp    72dbcc
  72d5d9:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  72d5dc:	48 63 d0             	movsxd rdx,eax
  72d5df:	48 89 d0             	mov    rax,rdx
  72d5e2:	48 01 c0             	add    rax,rax
  72d5e5:	48 01 d0             	add    rax,rdx
  72d5e8:	48 c1 e0 02          	shl    rax,0x2
  72d5ec:	48 89 c7             	mov    rdi,rax
  72d5ef:	e8 0c 7a c2 00       	call   1355000
  72d5f4:	48 89 c2             	mov    rdx,rax
  72d5f7:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  72d5fe:	48 89 10             	mov    QWORD PTR [rax],rdx
  72d601:	c7 45 d0 00 00 00 00 	mov    DWORD PTR [rbp-0x30],0x0
  72d608:	c7 45 dc 02 00 00 00 	mov    DWORD PTR [rbp-0x24],0x2
  72d60f:	e9 69 05 00 00       	jmp    72db7d
  72d614:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  72d617:	83 e8 01             	sub    eax,0x1
  72d61a:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  72d61d:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  72d621:	48 89 c7             	mov    rdi,rax
  72d624:	e8 1d d5 d8 ff       	call   4bab46
  72d629:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  72d62c:	48 83 c2 30          	add    rdx,0x30
  72d630:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  72d633:	48 8d 95 90 fe ff ff 	lea    rdx,[rbp-0x170]
  72d63a:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  72d63d:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  72d644:	41 b9 00 01 00 00    	mov    r9d,0x100
  72d64a:	49 89 d0             	mov    r8,rdx
  72d64d:	48 8d 0d a5 bc ca 00 	lea    rcx,[rip+0xcabca5]        # 13d92f9
  72d654:	48 8d 15 a5 bd ca 00 	lea    rdx,[rip+0xcabda5]        # 13d9400
  72d65b:	48 89 c7             	mov    rdi,rax
  72d65e:	ff d3                	call   rbx
  72d660:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  72d667:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  72d66b:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  72d66e:	48 63 d0             	movsxd rdx,eax
  72d671:	48 89 d0             	mov    rax,rdx
  72d674:	48 01 c0             	add    rax,rax
  72d677:	48 01 d0             	add    rax,rdx
  72d67a:	48 c1 e0 03          	shl    rax,0x3
  72d67e:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  72d682:	c7 40 14 07 00 00 00 	mov    DWORD PTR [rax+0x14],0x7
  72d689:	0f b6 85 90 fe ff ff 	movzx  eax,BYTE PTR [rbp-0x170]
  72d690:	84 c0                	test   al,al
  72d692:	74 72                	je     72d706
  72d694:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  72d69b:	eb 5e                	jmp    72d6fb
  72d69d:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  72d6a0:	48 98                	cdqe
  72d6a2:	48 89 c2             	mov    rdx,rax
  72d6a5:	48 c1 e2 05          	shl    rdx,0x5
  72d6a9:	48 8b 05 a8 0c 76 01 	mov    rax,QWORD PTR [rip+0x1760ca8]        # 1e8e358
  72d6b0:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  72d6b4:	48 89 c2             	mov    rdx,rax
  72d6b7:	48 8d 85 90 fe ff ff 	lea    rax,[rbp-0x170]
  72d6be:	48 89 d6             	mov    rsi,rdx
  72d6c1:	48 89 c7             	mov    rdi,rax
  72d6c4:	e8 4f e5 d1 ff       	call   44bc18
  72d6c9:	85 c0                	test   eax,eax
  72d6cb:	75 2a                	jne    72d6f7
  72d6cd:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  72d6d4:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  72d6d8:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  72d6db:	48 63 d0             	movsxd rdx,eax
  72d6de:	48 89 d0             	mov    rax,rdx
  72d6e1:	48 01 c0             	add    rax,rax
  72d6e4:	48 01 d0             	add    rax,rdx
  72d6e7:	48 c1 e0 03          	shl    rax,0x3
  72d6eb:	48 8d 14 01          	lea    rdx,[rcx+rax*1]
  72d6ef:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  72d6f2:	89 42 14             	mov    DWORD PTR [rdx+0x14],eax
  72d6f5:	eb 0f                	jmp    72d706
  72d6f7:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  72d6fb:	83 7d e8 06          	cmp    DWORD PTR [rbp-0x18],0x6
  72d6ff:	0f 9e c0             	setle  al
  72d702:	84 c0                	test   al,al
  72d704:	75 97                	jne    72d69d
  72d706:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  72d70a:	48 89 c7             	mov    rdi,rax
  72d70d:	e8 34 d4 d8 ff       	call   4bab46
  72d712:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  72d715:	48 83 c2 48          	add    rdx,0x48
  72d719:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  72d71c:	48 8d 55 bc          	lea    rdx,[rbp-0x44]
  72d720:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  72d723:	41 b9 01 00 00 00    	mov    r9d,0x1
  72d729:	49 89 d0             	mov    r8,rdx
  72d72c:	b9 00 00 00 00       	mov    ecx,0x0
  72d731:	48 8d 15 d2 bc ca 00 	lea    rdx,[rip+0xcabcd2]        # 13d940a
  72d738:	48 89 c7             	mov    rdi,rax
  72d73b:	ff d3                	call   rbx
  72d73d:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  72d744:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  72d748:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  72d74b:	48 63 d0             	movsxd rdx,eax
  72d74e:	48 89 d0             	mov    rax,rdx
  72d751:	48 01 c0             	add    rax,rax
  72d754:	48 01 d0             	add    rax,rdx
  72d757:	48 c1 e0 03          	shl    rax,0x3
  72d75b:	48 8d 14 01          	lea    rdx,[rcx+rax*1]
  72d75f:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  72d762:	85 c0                	test   eax,eax
  72d764:	0f 94 c0             	sete   al
  72d767:	88 42 11             	mov    BYTE PTR [rdx+0x11],al
  72d76a:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  72d76e:	48 89 c7             	mov    rdi,rax
  72d771:	e8 d0 d3 d8 ff       	call   4bab46
  72d776:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  72d779:	48 83 c2 48          	add    rdx,0x48
  72d77d:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  72d780:	48 8d 55 bc          	lea    rdx,[rbp-0x44]
  72d784:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  72d787:	41 b9 01 00 00 00    	mov    r9d,0x1
  72d78d:	49 89 d0             	mov    r8,rdx
  72d790:	b9 00 00 00 00       	mov    ecx,0x0
  72d795:	48 8d 15 79 bc ca 00 	lea    rdx,[rip+0xcabc79]        # 13d9415
  72d79c:	48 89 c7             	mov    rdi,rax
  72d79f:	ff d3                	call   rbx
  72d7a1:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  72d7a8:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  72d7ac:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  72d7af:	48 63 d0             	movsxd rdx,eax
  72d7b2:	48 89 d0             	mov    rax,rdx
  72d7b5:	48 01 c0             	add    rax,rax
  72d7b8:	48 01 d0             	add    rax,rdx
  72d7bb:	48 c1 e0 03          	shl    rax,0x3
  72d7bf:	48 8d 14 01          	lea    rdx,[rcx+rax*1]
  72d7c3:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  72d7c6:	89 42 0c             	mov    DWORD PTR [rdx+0xc],eax
  72d7c9:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  72d7cd:	48 89 c7             	mov    rdi,rax
  72d7d0:	e8 71 d3 d8 ff       	call   4bab46
  72d7d5:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  72d7d8:	48 83 c2 48          	add    rdx,0x48
  72d7dc:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  72d7df:	48 8d 55 bc          	lea    rdx,[rbp-0x44]
  72d7e3:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  72d7e6:	41 b9 01 00 00 00    	mov    r9d,0x1
  72d7ec:	49 89 d0             	mov    r8,rdx
  72d7ef:	b9 00 00 00 00       	mov    ecx,0x0
  72d7f4:	48 8d 15 1f bc ca 00 	lea    rdx,[rip+0xcabc1f]        # 13d941a
  72d7fb:	48 89 c7             	mov    rdi,rax
  72d7fe:	ff d3                	call   rbx
  72d800:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  72d807:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  72d80b:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  72d80e:	48 63 d0             	movsxd rdx,eax
  72d811:	48 89 d0             	mov    rax,rdx
  72d814:	48 01 c0             	add    rax,rax
  72d817:	48 01 d0             	add    rax,rdx
  72d81a:	48 c1 e0 03          	shl    rax,0x3
  72d81e:	48 8d 14 01          	lea    rdx,[rcx+rax*1]
  72d822:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  72d825:	85 c0                	test   eax,eax
  72d827:	0f 94 c0             	sete   al
  72d82a:	88 42 10             	mov    BYTE PTR [rdx+0x10],al
  72d82d:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  72d834:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  72d838:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  72d83b:	48 63 d0             	movsxd rdx,eax
  72d83e:	48 89 d0             	mov    rax,rdx
  72d841:	48 01 c0             	add    rax,rax
  72d844:	48 01 d0             	add    rax,rdx
  72d847:	48 c1 e0 03          	shl    rax,0x3
  72d84b:	48 01 c1             	add    rcx,rax
  72d84e:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  72d855:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  72d858:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  72d85b:	48 63 d0             	movsxd rdx,eax
  72d85e:	48 89 d0             	mov    rax,rdx
  72d861:	48 01 c0             	add    rax,rax
  72d864:	48 01 d0             	add    rax,rdx
  72d867:	48 c1 e0 02          	shl    rax,0x2
  72d86b:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  72d86f:	48 89 01             	mov    QWORD PTR [rcx],rax
  72d872:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  72d879:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  72d880:	e9 90 02 00 00       	jmp    72db15
  72d885:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  72d888:	48 8d 45 90          	lea    rax,[rbp-0x70]
  72d88c:	48 8d 35 93 bb ca 00 	lea    rsi,[rip+0xcabb93]        # 13d9426
  72d893:	48 89 c7             	mov    rdi,rax
  72d896:	b8 00 00 00 00       	mov    eax,0x0
  72d89b:	e8 18 e7 d1 ff       	call   44bfb8
  72d8a0:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  72d8a4:	48 89 c7             	mov    rdi,rax
  72d8a7:	e8 9a d2 d8 ff       	call   4bab46
  72d8ac:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  72d8af:	48 83 c2 30          	add    rdx,0x30
  72d8b3:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  72d8b6:	48 8d 8d 90 fe ff ff 	lea    rcx,[rbp-0x170]
  72d8bd:	48 8d 55 90          	lea    rdx,[rbp-0x70]
  72d8c1:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  72d8c4:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  72d8cb:	41 b9 00 01 00 00    	mov    r9d,0x100
  72d8d1:	49 89 c8             	mov    r8,rcx
  72d8d4:	48 8d 0d 1e ba ca 00 	lea    rcx,[rip+0xcaba1e]        # 13d92f9
  72d8db:	48 89 c7             	mov    rdi,rax
  72d8de:	ff d3                	call   rbx
  72d8e0:	0f b6 85 90 fe ff ff 	movzx  eax,BYTE PTR [rbp-0x170]
  72d8e7:	84 c0                	test   al,al
  72d8e9:	0f 84 5b 02 00 00    	je     72db4a
  72d8ef:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  72d8f6:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  72d8fa:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  72d8fd:	48 63 d0             	movsxd rdx,eax
  72d900:	48 89 d0             	mov    rax,rdx
  72d903:	48 01 c0             	add    rax,rax
  72d906:	48 01 d0             	add    rax,rdx
  72d909:	48 c1 e0 03          	shl    rax,0x3
  72d90d:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  72d911:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  72d914:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  72d917:	48 63 d0             	movsxd rdx,eax
  72d91a:	48 89 d0             	mov    rax,rdx
  72d91d:	48 01 c0             	add    rax,rax
  72d920:	48 01 d0             	add    rax,rdx
  72d923:	48 c1 e0 02          	shl    rax,0x2
  72d927:	48 8d 1c 01          	lea    rbx,[rcx+rax*1]
  72d92b:	48 8d 95 90 fe ff ff 	lea    rdx,[rbp-0x170]
  72d932:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  72d939:	48 89 d6             	mov    rsi,rdx
  72d93c:	48 89 c7             	mov    rdi,rax
  72d93f:	e8 90 19 fe ff       	call   70f2d4
  72d944:	66 89 03             	mov    WORD PTR [rbx],ax
  72d947:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  72d94a:	48 8d 45 90          	lea    rax,[rbp-0x70]
  72d94e:	48 8d 35 de ba ca 00 	lea    rsi,[rip+0xcabade]        # 13d9433
  72d955:	48 89 c7             	mov    rdi,rax
  72d958:	b8 00 00 00 00       	mov    eax,0x0
  72d95d:	e8 56 e6 d1 ff       	call   44bfb8
  72d962:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  72d966:	48 89 c7             	mov    rdi,rax
  72d969:	e8 d8 d1 d8 ff       	call   4bab46
  72d96e:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  72d971:	48 83 c2 48          	add    rdx,0x48
  72d975:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  72d978:	48 8d 4d bc          	lea    rcx,[rbp-0x44]
  72d97c:	48 8d 55 90          	lea    rdx,[rbp-0x70]
  72d980:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  72d983:	41 b9 01 00 00 00    	mov    r9d,0x1
  72d989:	49 89 c8             	mov    r8,rcx
  72d98c:	b9 00 00 00 00       	mov    ecx,0x0
  72d991:	48 89 c7             	mov    rdi,rax
  72d994:	ff d3                	call   rbx
  72d996:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  72d99d:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  72d9a1:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  72d9a4:	48 63 d0             	movsxd rdx,eax
  72d9a7:	48 89 d0             	mov    rax,rdx
  72d9aa:	48 01 c0             	add    rax,rax
  72d9ad:	48 01 d0             	add    rax,rdx
  72d9b0:	48 c1 e0 03          	shl    rax,0x3
  72d9b4:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  72d9b8:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  72d9bb:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  72d9be:	48 63 d0             	movsxd rdx,eax
  72d9c1:	48 89 d0             	mov    rax,rdx
  72d9c4:	48 01 c0             	add    rax,rax
  72d9c7:	48 01 d0             	add    rax,rdx
  72d9ca:	48 c1 e0 02          	shl    rax,0x2
  72d9ce:	48 8d 14 01          	lea    rdx,[rcx+rax*1]
  72d9d2:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  72d9d5:	89 42 04             	mov    DWORD PTR [rdx+0x4],eax
  72d9d8:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  72d9db:	48 8d 45 90          	lea    rax,[rbp-0x70]
  72d9df:	48 8d 35 56 ba ca 00 	lea    rsi,[rip+0xcaba56]        # 13d943c
  72d9e6:	48 89 c7             	mov    rdi,rax
  72d9e9:	b8 00 00 00 00       	mov    eax,0x0
  72d9ee:	e8 c5 e5 d1 ff       	call   44bfb8
  72d9f3:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  72d9f7:	48 89 c7             	mov    rdi,rax
  72d9fa:	e8 47 d1 d8 ff       	call   4bab46
  72d9ff:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  72da02:	48 83 c2 48          	add    rdx,0x48
  72da06:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  72da09:	48 8d 4d bc          	lea    rcx,[rbp-0x44]
  72da0d:	48 8d 55 90          	lea    rdx,[rbp-0x70]
  72da11:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  72da14:	41 b9 01 00 00 00    	mov    r9d,0x1
  72da1a:	49 89 c8             	mov    r8,rcx
  72da1d:	b9 00 00 00 00       	mov    ecx,0x0
  72da22:	48 89 c7             	mov    rdi,rax
  72da25:	ff d3                	call   rbx
  72da27:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  72da2e:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  72da32:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  72da35:	48 63 d0             	movsxd rdx,eax
  72da38:	48 89 d0             	mov    rax,rdx
  72da3b:	48 01 c0             	add    rax,rax
  72da3e:	48 01 d0             	add    rax,rdx
  72da41:	48 c1 e0 03          	shl    rax,0x3
  72da45:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  72da49:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  72da4c:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  72da4f:	48 63 d0             	movsxd rdx,eax
  72da52:	48 89 d0             	mov    rax,rdx
  72da55:	48 01 c0             	add    rax,rax
  72da58:	48 01 d0             	add    rax,rdx
  72da5b:	48 c1 e0 02          	shl    rax,0x2
  72da5f:	48 8d 14 01          	lea    rdx,[rcx+rax*1]
  72da63:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  72da66:	66 89 42 08          	mov    WORD PTR [rdx+0x8],ax
  72da6a:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  72da6d:	48 8d 45 90          	lea    rax,[rbp-0x70]
  72da71:	48 8d 35 d3 b9 ca 00 	lea    rsi,[rip+0xcab9d3]        # 13d944b
  72da78:	48 89 c7             	mov    rdi,rax
  72da7b:	b8 00 00 00 00       	mov    eax,0x0
  72da80:	e8 33 e5 d1 ff       	call   44bfb8
  72da85:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  72da89:	48 89 c7             	mov    rdi,rax
  72da8c:	e8 b5 d0 d8 ff       	call   4bab46
  72da91:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  72da94:	48 83 c2 48          	add    rdx,0x48
  72da98:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  72da9b:	48 8d 4d bc          	lea    rcx,[rbp-0x44]
  72da9f:	48 8d 55 90          	lea    rdx,[rbp-0x70]
  72daa3:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  72daa6:	41 b9 01 00 00 00    	mov    r9d,0x1
  72daac:	49 89 c8             	mov    r8,rcx
  72daaf:	b9 00 00 00 00       	mov    ecx,0x0
  72dab4:	48 89 c7             	mov    rdi,rax
  72dab7:	ff d3                	call   rbx
  72dab9:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  72dac0:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  72dac4:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  72dac7:	48 63 d0             	movsxd rdx,eax
  72daca:	48 89 d0             	mov    rax,rdx
  72dacd:	48 01 c0             	add    rax,rax
  72dad0:	48 01 d0             	add    rax,rdx
  72dad3:	48 c1 e0 03          	shl    rax,0x3
  72dad7:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  72dadb:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  72dade:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  72dae1:	48 63 d0             	movsxd rdx,eax
  72dae4:	48 89 d0             	mov    rax,rdx
  72dae7:	48 01 c0             	add    rax,rax
  72daea:	48 01 d0             	add    rax,rdx
  72daed:	48 c1 e0 02          	shl    rax,0x2
  72daf1:	48 8d 1c 01          	lea    rbx,[rcx+rax*1]
  72daf5:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  72daf8:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  72daff:	89 d6                	mov    esi,edx
  72db01:	48 89 c7             	mov    rdi,rax
  72db04:	e8 8f 0a 00 00       	call   72e598
  72db09:	66 89 43 0a          	mov    WORD PTR [rbx+0xa],ax
  72db0d:	83 45 e4 01          	add    DWORD PTR [rbp-0x1c],0x1
  72db11:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  72db15:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  72db1c:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  72db20:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  72db23:	48 63 d0             	movsxd rdx,eax
  72db26:	48 89 d0             	mov    rax,rdx
  72db29:	48 01 c0             	add    rax,rax
  72db2c:	48 01 d0             	add    rax,rdx
  72db2f:	48 c1 e0 03          	shl    rax,0x3
  72db33:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  72db37:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  72db3a:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  72db3d:	0f 9f c0             	setg   al
  72db40:	84 c0                	test   al,al
  72db42:	0f 85 3d fd ff ff    	jne    72d885
  72db48:	eb 01                	jmp    72db4b
  72db4a:	90                   	nop
  72db4b:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  72db52:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  72db56:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  72db59:	48 63 d0             	movsxd rdx,eax
  72db5c:	48 89 d0             	mov    rax,rdx
  72db5f:	48 01 c0             	add    rax,rax
  72db62:	48 01 d0             	add    rax,rdx
  72db65:	48 c1 e0 03          	shl    rax,0x3
  72db69:	48 8d 14 01          	lea    rdx,[rcx+rax*1]
  72db6d:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  72db70:	89 42 08             	mov    DWORD PTR [rdx+0x8],eax
  72db73:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  72db76:	01 45 d0             	add    DWORD PTR [rbp-0x30],eax
  72db79:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  72db7d:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  72db81:	48 89 c7             	mov    rdi,rax
  72db84:	e8 bd cf d8 ff       	call   4bab46
  72db89:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  72db8c:	48 83 c2 28          	add    rdx,0x28
  72db90:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  72db93:	48 89 c7             	mov    rdi,rax
  72db96:	ff d2                	call   rdx
  72db98:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  72db9b:	0f 9d c0             	setge  al
  72db9e:	84 c0                	test   al,al
  72dba0:	0f 85 6e fa ff ff    	jne    72d614
  72dba6:	bb 01 00 00 00       	mov    ebx,0x1
  72dbab:	eb 1f                	jmp    72dbcc
  72dbad:	89 d3                	mov    ebx,edx
  72dbaf:	49 89 c4             	mov    r12,rax
  72dbb2:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  72dbb6:	48 89 c7             	mov    rdi,rax
  72dbb9:	e8 56 cf d8 ff       	call   4bab14
  72dbbe:	4c 89 e0             	mov    rax,r12
  72dbc1:	48 63 d3             	movsxd rdx,ebx
  72dbc4:	48 89 c7             	mov    rdi,rax
  72dbc7:	e8 5c dc d1 ff       	call   44b828
  72dbcc:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  72dbd0:	48 89 c7             	mov    rdi,rax
  72dbd3:	e8 3c cf d8 ff       	call   4bab14
  72dbd8:	89 d8                	mov    eax,ebx
  72dbda:	48 81 c4 80 01 00 00 	add    rsp,0x180
  72dbe1:	5b                   	pop    rbx
  72dbe2:	41 5c                	pop    r12
  72dbe4:	c9                   	leave
  72dbe5:	c3                   	ret
