
missile-region-audit-20261108/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000006fc4fa:
  6fc4fa:	55                   	push   rbp
  6fc4fb:	48 89 e5             	mov    rbp,rsp
  6fc4fe:	41 57                	push   r15
  6fc500:	41 56                	push   r14
  6fc502:	41 55                	push   r13
  6fc504:	41 54                	push   r12
  6fc506:	53                   	push   rbx
  6fc507:	48 83 ec 78          	sub    rsp,0x78
  6fc50b:	48 89 bd 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],rdi
  6fc512:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6fc516:	48 89 c7             	mov    rdi,rax
  6fc519:	e8 e0 e5 db ff       	call   4baafe
  6fc51e:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  6fc522:	48 89 c7             	mov    rdi,rax
  6fc525:	e8 d4 e5 db ff       	call   4baafe
  6fc52a:	ba 00 00 00 00       	mov    edx,0x0
  6fc52f:	be 00 00 00 00       	mov    esi,0x0
  6fc534:	48 8d 3d 25 9d cd 00 	lea    rdi,[rip+0xcd9d25]        # 13d6260
  6fc53b:	e8 94 db 85 00       	call   f5a0d4
  6fc540:	48 89 c2             	mov    rdx,rax
  6fc543:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6fc547:	48 89 d6             	mov    rsi,rdx
  6fc54a:	48 89 c7             	mov    rdi,rax
  6fc54d:	e8 7c e5 db ff       	call   4baace
  6fc552:	ba 00 00 00 00       	mov    edx,0x0
  6fc557:	be 00 00 00 00       	mov    esi,0x0
  6fc55c:	48 8d 3d 11 9d cd 00 	lea    rdi,[rip+0xcd9d11]        # 13d6274
  6fc563:	e8 6c db 85 00       	call   f5a0d4
  6fc568:	48 89 c2             	mov    rdx,rax
  6fc56b:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  6fc56f:	48 89 d6             	mov    rsi,rdx
  6fc572:	48 89 c7             	mov    rdi,rax
  6fc575:	e8 54 e5 db ff       	call   4baace
  6fc57a:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  6fc57e:	48 89 c7             	mov    rdi,rax
  6fc581:	e8 a8 e5 db ff       	call   4bab2e
  6fc586:	83 f0 01             	xor    eax,0x1
  6fc589:	84 c0                	test   al,al
  6fc58b:	75 13                	jne    6fc5a0
  6fc58d:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6fc591:	48 89 c7             	mov    rdi,rax
  6fc594:	e8 95 e5 db ff       	call   4bab2e
  6fc599:	83 f0 01             	xor    eax,0x1
  6fc59c:	84 c0                	test   al,al
  6fc59e:	74 07                	je     6fc5a7
  6fc5a0:	b8 01 00 00 00       	mov    eax,0x1
  6fc5a5:	eb 05                	jmp    6fc5ac
  6fc5a7:	b8 00 00 00 00       	mov    eax,0x0
  6fc5ac:	84 c0                	test   al,al
  6fc5ae:	74 0a                	je     6fc5ba
  6fc5b0:	bb 00 00 00 00       	mov    ebx,0x0
  6fc5b5:	e9 ab 09 00 00       	jmp    6fcf65
  6fc5ba:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6fc5be:	48 89 c7             	mov    rdi,rax
  6fc5c1:	e8 80 e5 db ff       	call   4bab46
  6fc5c6:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6fc5c9:	48 83 c2 28          	add    rdx,0x28
  6fc5cd:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  6fc5d0:	48 89 c7             	mov    rdi,rax
  6fc5d3:	ff d2                	call   rdx
  6fc5d5:	83 e8 01             	sub    eax,0x1
  6fc5d8:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  6fc5db:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6fc5df:	48 89 c7             	mov    rdi,rax
  6fc5e2:	e8 5f e5 db ff       	call   4bab46
  6fc5e7:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6fc5ea:	48 83 c2 20          	add    rdx,0x20
  6fc5ee:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  6fc5f1:	48 89 c7             	mov    rdi,rax
  6fc5f4:	ff d2                	call   rdx
  6fc5f6:	83 e8 01             	sub    eax,0x1
  6fc5f9:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  6fc5fc:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  6fc600:	74 06                	je     6fc608
  6fc602:	83 7d b8 00          	cmp    DWORD PTR [rbp-0x48],0x0
  6fc606:	75 0a                	jne    6fc612
  6fc608:	bb 00 00 00 00       	mov    ebx,0x0
  6fc60d:	e9 53 09 00 00       	jmp    6fcf65
  6fc612:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  6fc615:	48 63 d8             	movsxd rbx,eax
  6fc618:	48 69 c3 dd 00 00 00 	imul   rax,rbx,0xdd
  6fc61f:	48 83 c0 01          	add    rax,0x1
  6fc623:	48 c1 e0 03          	shl    rax,0x3
  6fc627:	48 89 c7             	mov    rdi,rax
  6fc62a:	e8 d1 89 c5 00       	call   1355000
  6fc62f:	49 89 c4             	mov    r12,rax
  6fc632:	4c 89 e0             	mov    rax,r12
  6fc635:	48 89 18             	mov    QWORD PTR [rax],rbx
  6fc638:	4c 89 e0             	mov    rax,r12
  6fc63b:	4c 8d 68 08          	lea    r13,[rax+0x8]
  6fc63f:	4d 89 ef             	mov    r15,r13
  6fc642:	48 8d 43 ff          	lea    rax,[rbx-0x1]
  6fc646:	49 89 c6             	mov    r14,rax
  6fc649:	eb 13                	jmp    6fc65e
  6fc64b:	4c 89 ff             	mov    rdi,r15
  6fc64e:	e8 b1 e4 04 00       	call   74ab04
  6fc653:	49 81 c7 e8 06 00 00 	add    r15,0x6e8
  6fc65a:	49 83 ee 01          	sub    r14,0x1
  6fc65e:	49 83 fe ff          	cmp    r14,0xffffffffffffffff
  6fc662:	0f 95 c0             	setne  al
  6fc665:	84 c0                	test   al,al
  6fc667:	75 e2                	jne    6fc64b
  6fc669:	eb 5a                	jmp    6fc6c5
  6fc66b:	41 89 d7             	mov    r15d,edx
  6fc66e:	48 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rax
  6fc675:	4d 85 ed             	test   r13,r13
  6fc678:	74 29                	je     6fc6a3
  6fc67a:	48 8d 43 ff          	lea    rax,[rbx-0x1]
  6fc67e:	4c 29 f0             	sub    rax,r14
  6fc681:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fc688:	49 8d 5c 05 00       	lea    rbx,[r13+rax*1+0x0]
  6fc68d:	4c 39 eb             	cmp    rbx,r13
  6fc690:	74 11                	je     6fc6a3
  6fc692:	48 81 eb e8 06 00 00 	sub    rbx,0x6e8
  6fc699:	48 89 df             	mov    rdi,rbx
  6fc69c:	e8 45 e6 04 00       	call   74ace6
  6fc6a1:	eb ea                	jmp    6fc68d
  6fc6a3:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  6fc6aa:	49 63 d7             	movsxd rdx,r15d
  6fc6ad:	89 d3                	mov    ebx,edx
  6fc6af:	49 89 c5             	mov    r13,rax
  6fc6b2:	4c 89 e7             	mov    rdi,r12
  6fc6b5:	e8 06 7d c5 00       	call   13543c0
  6fc6ba:	4c 89 e8             	mov    rax,r13
  6fc6bd:	48 63 d3             	movsxd rdx,ebx
  6fc6c0:	e9 87 08 00 00       	jmp    6fcf4c
  6fc6c5:	4c 89 e0             	mov    rax,r12
  6fc6c8:	48 8d 50 08          	lea    rdx,[rax+0x8]
  6fc6cc:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fc6d3:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  6fc6d7:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  6fc6da:	48 98                	cdqe
  6fc6dc:	48 c1 e0 02          	shl    rax,0x2
  6fc6e0:	48 89 c7             	mov    rdi,rax
  6fc6e3:	e8 18 89 c5 00       	call   1355000
  6fc6e8:	48 89 c2             	mov    rdx,rax
  6fc6eb:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fc6f2:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  6fc6f6:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fc6fd:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  6fc701:	48 85 c0             	test   rax,rax
  6fc704:	75 0a                	jne    6fc710
  6fc706:	bb 00 00 00 00       	mov    ebx,0x0
  6fc70b:	e9 55 08 00 00       	jmp    6fcf65
  6fc710:	c7 45 84 00 00 00 00 	mov    DWORD PTR [rbp-0x7c],0x0
  6fc717:	c7 45 80 00 00 00 00 	mov    DWORD PTR [rbp-0x80],0x0
  6fc71e:	c7 45 c0 00 00 00 00 	mov    DWORD PTR [rbp-0x40],0x0
  6fc725:	e9 80 05 00 00       	jmp    6fccaa
  6fc72a:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6fc72e:	48 89 c7             	mov    rdi,rax
  6fc731:	e8 10 e4 db ff       	call   4bab46
  6fc736:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6fc739:	48 83 c2 50          	add    rdx,0x50
  6fc73d:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6fc740:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  6fc743:	8d 72 02             	lea    esi,[rdx+0x2]
  6fc746:	48 8d 55 9c          	lea    rdx,[rbp-0x64]
  6fc74a:	49 89 d0             	mov    r8,rdx
  6fc74d:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  6fc752:	ba 01 00 00 00       	mov    edx,0x1
  6fc757:	48 89 c7             	mov    rdi,rax
  6fc75a:	ff d3                	call   rbx
  6fc75c:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6fc760:	48 89 c7             	mov    rdi,rax
  6fc763:	e8 de e3 db ff       	call   4bab46
  6fc768:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6fc76b:	48 83 c2 50          	add    rdx,0x50
  6fc76f:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6fc772:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  6fc775:	8d 72 02             	lea    esi,[rdx+0x2]
  6fc778:	48 8d 55 98          	lea    rdx,[rbp-0x68]
  6fc77c:	49 89 d0             	mov    r8,rdx
  6fc77f:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  6fc784:	ba 02 00 00 00       	mov    edx,0x2
  6fc789:	48 89 c7             	mov    rdi,rax
  6fc78c:	ff d3                	call   rbx
  6fc78e:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6fc792:	48 89 c7             	mov    rdi,rax
  6fc795:	e8 ac e3 db ff       	call   4bab46
  6fc79a:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6fc79d:	48 83 c2 50          	add    rdx,0x50
  6fc7a1:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6fc7a4:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  6fc7a7:	8d 72 02             	lea    esi,[rdx+0x2]
  6fc7aa:	48 8d 55 94          	lea    rdx,[rbp-0x6c]
  6fc7ae:	49 89 d0             	mov    r8,rdx
  6fc7b1:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  6fc7b6:	ba 03 00 00 00       	mov    edx,0x3
  6fc7bb:	48 89 c7             	mov    rdi,rax
  6fc7be:	ff d3                	call   rbx
  6fc7c0:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6fc7c4:	48 89 c7             	mov    rdi,rax
  6fc7c7:	e8 7a e3 db ff       	call   4bab46
  6fc7cc:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6fc7cf:	48 83 c2 50          	add    rdx,0x50
  6fc7d3:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6fc7d6:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  6fc7d9:	8d 72 02             	lea    esi,[rdx+0x2]
  6fc7dc:	48 8d 55 90          	lea    rdx,[rbp-0x70]
  6fc7e0:	49 89 d0             	mov    r8,rdx
  6fc7e3:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  6fc7e8:	ba 04 00 00 00       	mov    edx,0x4
  6fc7ed:	48 89 c7             	mov    rdi,rax
  6fc7f0:	ff d3                	call   rbx
  6fc7f2:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6fc7f6:	48 89 c7             	mov    rdi,rax
  6fc7f9:	e8 48 e3 db ff       	call   4bab46
  6fc7fe:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6fc801:	48 83 c2 50          	add    rdx,0x50
  6fc805:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6fc808:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  6fc80b:	8d 72 02             	lea    esi,[rdx+0x2]
  6fc80e:	48 8d 55 8c          	lea    rdx,[rbp-0x74]
  6fc812:	49 89 d0             	mov    r8,rdx
  6fc815:	b9 00 00 00 00       	mov    ecx,0x0
  6fc81a:	ba 06 00 00 00       	mov    edx,0x6
  6fc81f:	48 89 c7             	mov    rdi,rax
  6fc822:	ff d3                	call   rbx
  6fc824:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6fc828:	48 89 c7             	mov    rdi,rax
  6fc82b:	e8 16 e3 db ff       	call   4bab46
  6fc830:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6fc833:	48 83 c2 50          	add    rdx,0x50
  6fc837:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6fc83a:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  6fc83d:	8d 72 02             	lea    esi,[rdx+0x2]
  6fc840:	48 8d 55 88          	lea    rdx,[rbp-0x78]
  6fc844:	49 89 d0             	mov    r8,rdx
  6fc847:	b9 01 00 00 00       	mov    ecx,0x1
  6fc84c:	ba 07 00 00 00       	mov    edx,0x7
  6fc851:	48 89 c7             	mov    rdi,rax
  6fc854:	ff d3                	call   rbx
  6fc856:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6fc85a:	48 89 c7             	mov    rdi,rax
  6fc85d:	e8 e4 e2 db ff       	call   4bab46
  6fc862:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6fc865:	48 83 c2 50          	add    rdx,0x50
  6fc869:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6fc86c:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  6fc86f:	8d 72 02             	lea    esi,[rdx+0x2]
  6fc872:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  6fc876:	49 89 d0             	mov    r8,rdx
  6fc879:	b9 00 00 00 00       	mov    ecx,0x0
  6fc87e:	ba 08 00 00 00       	mov    edx,0x8
  6fc883:	48 89 c7             	mov    rdi,rax
  6fc886:	ff d3                	call   rbx
  6fc888:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6fc88c:	48 89 c7             	mov    rdi,rax
  6fc88f:	e8 b2 e2 db ff       	call   4bab46
  6fc894:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6fc897:	48 83 c2 50          	add    rdx,0x50
  6fc89b:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6fc89e:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  6fc8a1:	8d 72 02             	lea    esi,[rdx+0x2]
  6fc8a4:	48 8d 55 84          	lea    rdx,[rbp-0x7c]
  6fc8a8:	49 89 d0             	mov    r8,rdx
  6fc8ab:	b9 00 00 00 00       	mov    ecx,0x0
  6fc8b0:	ba 09 00 00 00       	mov    edx,0x9
  6fc8b5:	48 89 c7             	mov    rdi,rax
  6fc8b8:	ff d3                	call   rbx
  6fc8ba:	8b 45 84             	mov    eax,DWORD PTR [rbp-0x7c]
  6fc8bd:	85 c0                	test   eax,eax
  6fc8bf:	7e 07                	jle    6fc8c8
  6fc8c1:	c7 45 8c 00 00 00 00 	mov    DWORD PTR [rbp-0x74],0x0
  6fc8c8:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fc8cf:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  6fc8d3:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6fc8d6:	48 98                	cdqe
  6fc8d8:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fc8df:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  6fc8e3:	8b 4d 94             	mov    ecx,DWORD PTR [rbp-0x6c]
  6fc8e6:	8b 55 98             	mov    edx,DWORD PTR [rbp-0x68]
  6fc8e9:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  6fc8ec:	49 89 d9             	mov    r9,rbx
  6fc8ef:	41 b8 01 00 00 00    	mov    r8d,0x1
  6fc8f5:	89 c6                	mov    esi,eax
  6fc8f7:	48 8b 05 ca 1b 79 01 	mov    rax,QWORD PTR [rip+0x1791bca]        # 1e8e4c8
  6fc8fe:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  6fc905:	e8 9c e5 07 00       	call   77aea6
  6fc90a:	8b 4d 94             	mov    ecx,DWORD PTR [rbp-0x6c]
  6fc90d:	8b 55 98             	mov    edx,DWORD PTR [rbp-0x68]
  6fc910:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  6fc913:	41 b8 00 00 00 00    	mov    r8d,0x0
  6fc919:	89 c6                	mov    esi,eax
  6fc91b:	48 8b 05 a6 1b 79 01 	mov    rax,QWORD PTR [rip+0x1791ba6]        # 1e8e4c8
  6fc922:	48 8d b8 88 cd 12 00 	lea    rdi,[rax+0x12cd88]
  6fc929:	e8 32 bf 05 00       	call   758860
  6fc92e:	85 c0                	test   eax,eax
  6fc930:	0f 94 c0             	sete   al
  6fc933:	84 c0                	test   al,al
  6fc935:	74 7f                	je     6fc9b6
  6fc937:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  6fc93a:	83 f8 02             	cmp    eax,0x2
  6fc93d:	75 0c                	jne    6fc94b
  6fc93f:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  6fc942:	83 f8 14             	cmp    eax,0x14
  6fc945:	0f 84 62 01 00 00    	je     6fcaad
  6fc94b:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  6fc94e:	85 c0                	test   eax,eax
  6fc950:	75 18                	jne    6fc96a
  6fc952:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  6fc955:	83 f8 6b             	cmp    eax,0x6b
  6fc958:	0f 84 4f 01 00 00    	je     6fcaad
  6fc95e:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  6fc961:	83 f8 70             	cmp    eax,0x70
  6fc964:	0f 84 43 01 00 00    	je     6fcaad
  6fc96a:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  6fc971:	eb 33                	jmp    6fc9a6
  6fc973:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fc97a:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  6fc97e:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6fc981:	48 98                	cdqe
  6fc983:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fc98a:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6fc98e:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6fc991:	48 63 d2             	movsxd rdx,edx
  6fc994:	48 81 c2 a8 02 00 00 	add    rdx,0x2a8
  6fc99b:	66 c7 44 50 04 ff ff 	mov    WORD PTR [rax+rdx*2+0x4],0xffff
  6fc9a2:	83 45 c4 01          	add    DWORD PTR [rbp-0x3c],0x1
  6fc9a6:	83 7d c4 02          	cmp    DWORD PTR [rbp-0x3c],0x2
  6fc9aa:	0f 9e c0             	setle  al
  6fc9ad:	84 c0                	test   al,al
  6fc9af:	75 c2                	jne    6fc973
  6fc9b1:	e9 f7 00 00 00       	jmp    6fcaad
  6fc9b6:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fc9bd:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  6fc9c1:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6fc9c4:	48 98                	cdqe
  6fc9c6:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fc9cd:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6fc9d1:	48 89 c7             	mov    rdi,rax
  6fc9d4:	e8 e5 05 05 00       	call   74cfbe
  6fc9d9:	89 c3                	mov    ebx,eax
  6fc9db:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fc9e2:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  6fc9e6:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6fc9e9:	48 98                	cdqe
  6fc9eb:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fc9f2:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6fc9f6:	48 89 c7             	mov    rdi,rax
  6fc9f9:	e8 88 05 05 00       	call   74cf86
  6fc9fe:	41 89 c4             	mov    r12d,eax
  6fca01:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fca08:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  6fca0c:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6fca0f:	48 98                	cdqe
  6fca11:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fca18:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6fca1c:	48 89 c7             	mov    rdi,rax
  6fca1f:	e8 2c 05 05 00       	call   74cf50
  6fca24:	89 c2                	mov    edx,eax
  6fca26:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fca2d:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  6fca31:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6fca34:	48 98                	cdqe
  6fca36:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fca3d:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6fca41:	0f b7 40 74          	movzx  eax,WORD PTR [rax+0x74]
  6fca45:	98                   	cwde
  6fca46:	48 8b 8d 78 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x88]
  6fca4d:	48 8b 71 08          	mov    rsi,QWORD PTR [rcx+0x8]
  6fca51:	8b 4d c0             	mov    ecx,DWORD PTR [rbp-0x40]
  6fca54:	48 63 c9             	movsxd rcx,ecx
  6fca57:	48 69 c9 e8 06 00 00 	imul   rcx,rcx,0x6e8
  6fca5e:	48 8d 0c 0e          	lea    rcx,[rsi+rcx*1]
  6fca62:	48 8d b9 5a 05 00 00 	lea    rdi,[rcx+0x55a]
  6fca69:	48 8b 8d 78 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x88]
  6fca70:	48 8b 71 08          	mov    rsi,QWORD PTR [rcx+0x8]
  6fca74:	8b 4d c0             	mov    ecx,DWORD PTR [rbp-0x40]
  6fca77:	48 63 c9             	movsxd rcx,ecx
  6fca7a:	48 69 c9 e8 06 00 00 	imul   rcx,rcx,0x6e8
  6fca81:	48 8d 0c 0e          	lea    rcx,[rsi+rcx*1]
  6fca85:	48 8d b1 54 05 00 00 	lea    rsi,[rcx+0x554]
  6fca8c:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  6fca8f:	45 89 e1             	mov    r9d,r12d
  6fca92:	41 89 d0             	mov    r8d,edx
  6fca95:	89 c1                	mov    ecx,eax
  6fca97:	48 89 fa             	mov    rdx,rdi
  6fca9a:	48 8b 05 27 1a 79 01 	mov    rax,QWORD PTR [rip+0x1791a27]        # 1e8e4c8
  6fcaa1:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  6fcaa8:	e8 7b 05 08 00       	call   77d028
  6fcaad:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  6fcab0:	85 c0                	test   eax,eax
  6fcab2:	75 25                	jne    6fcad9
  6fcab4:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcabb:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  6fcabf:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6fcac2:	48 98                	cdqe
  6fcac4:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fcacb:	48 01 c2             	add    rdx,rax
  6fcace:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  6fcad1:	89 42 70             	mov    DWORD PTR [rdx+0x70],eax
  6fcad4:	e9 c1 00 00 00       	jmp    6fcb9a
  6fcad9:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcae0:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  6fcae4:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6fcae7:	48 98                	cdqe
  6fcae9:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fcaf0:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6fcaf4:	0f b7 80 8a 00 00 00 	movzx  eax,WORD PTR [rax+0x8a]
  6fcafb:	66 83 f8 01          	cmp    ax,0x1
  6fcaff:	0f 8e 95 00 00 00    	jle    6fcb9a
  6fcb05:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcb0c:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  6fcb10:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6fcb13:	48 98                	cdqe
  6fcb15:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fcb1c:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6fcb20:	0f b7 80 8a 00 00 00 	movzx  eax,WORD PTR [rax+0x8a]
  6fcb27:	0f bf d0             	movsx  edx,ax
  6fcb2a:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  6fcb2d:	39 c2                	cmp    edx,eax
  6fcb2f:	7c 26                	jl     6fcb57
  6fcb31:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcb38:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  6fcb3c:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6fcb3f:	48 98                	cdqe
  6fcb41:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fcb48:	48 01 c2             	add    rdx,rax
  6fcb4b:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  6fcb4e:	66 89 82 96 00 00 00 	mov    WORD PTR [rdx+0x96],ax
  6fcb55:	eb 43                	jmp    6fcb9a
  6fcb57:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcb5e:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  6fcb62:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6fcb65:	48 98                	cdqe
  6fcb67:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fcb6e:	48 01 c2             	add    rdx,rax
  6fcb71:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcb78:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  6fcb7c:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6fcb7f:	48 98                	cdqe
  6fcb81:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fcb88:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6fcb8c:	0f b7 80 8a 00 00 00 	movzx  eax,WORD PTR [rax+0x8a]
  6fcb93:	66 89 82 96 00 00 00 	mov    WORD PTR [rdx+0x96],ax
  6fcb9a:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcba1:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  6fcba5:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6fcba8:	48 98                	cdqe
  6fcbaa:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fcbb1:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6fcbb5:	ba 01 00 00 00       	mov    edx,0x1
  6fcbba:	be 01 00 00 00       	mov    esi,0x1
  6fcbbf:	48 89 c7             	mov    rdi,rax
  6fcbc2:	e8 1f 03 05 00       	call   74cee6
  6fcbc7:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcbce:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  6fcbd2:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6fcbd5:	48 98                	cdqe
  6fcbd7:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fcbde:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6fcbe2:	48 89 c7             	mov    rdi,rax
  6fcbe5:	e8 84 fd 04 00       	call   74c96e
  6fcbea:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcbf1:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  6fcbf5:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  6fcbf8:	48 63 d2             	movsxd rdx,edx
  6fcbfb:	48 c1 e2 02          	shl    rdx,0x2
  6fcbff:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  6fcc03:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcc0a:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  6fcc0e:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6fcc11:	48 98                	cdqe
  6fcc13:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fcc1a:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6fcc1e:	8b 80 d0 04 00 00    	mov    eax,DWORD PTR [rax+0x4d0]
  6fcc24:	89 02                	mov    DWORD PTR [rdx],eax
  6fcc26:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcc2d:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  6fcc31:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6fcc34:	48 98                	cdqe
  6fcc36:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fcc3d:	48 01 c2             	add    rdx,rax
  6fcc40:	8b 45 8c             	mov    eax,DWORD PTR [rbp-0x74]
  6fcc43:	89 82 d0 04 00 00    	mov    DWORD PTR [rdx+0x4d0],eax
  6fcc49:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcc50:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  6fcc54:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6fcc57:	48 98                	cdqe
  6fcc59:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fcc60:	48 01 c2             	add    rdx,rax
  6fcc63:	8b 45 84             	mov    eax,DWORD PTR [rbp-0x7c]
  6fcc66:	89 82 d8 04 00 00    	mov    DWORD PTR [rdx+0x4d8],eax
  6fcc6c:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcc73:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  6fcc77:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6fcc7a:	48 98                	cdqe
  6fcc7c:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fcc83:	48 01 c2             	add    rdx,rax
  6fcc86:	8b 45 80             	mov    eax,DWORD PTR [rbp-0x80]
  6fcc89:	89 82 dc 04 00 00    	mov    DWORD PTR [rdx+0x4dc],eax
  6fcc8f:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcc96:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6fcc99:	8d 50 01             	lea    edx,[rax+0x1]
  6fcc9c:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcca3:	89 50 20             	mov    DWORD PTR [rax+0x20],edx
  6fcca6:	83 45 c0 01          	add    DWORD PTR [rbp-0x40],0x1
  6fccaa:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6fccad:	3b 45 b8             	cmp    eax,DWORD PTR [rbp-0x48]
  6fccb0:	0f 9c c0             	setl   al
  6fccb3:	84 c0                	test   al,al
  6fccb5:	0f 85 6f fa ff ff    	jne    6fc72a
  6fccbb:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  6fccbf:	48 89 c7             	mov    rdi,rax
  6fccc2:	e8 7f de db ff       	call   4bab46
  6fccc7:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6fccca:	48 83 c2 28          	add    rdx,0x28
  6fccce:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  6fccd1:	48 89 c7             	mov    rdi,rax
  6fccd4:	ff d2                	call   rdx
  6fccd6:	8d 50 ff             	lea    edx,[rax-0x1]
  6fccd9:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcce0:	89 50 1c             	mov    DWORD PTR [rax+0x1c],edx
  6fcce3:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  6fcce7:	48 89 c7             	mov    rdi,rax
  6fccea:	e8 57 de db ff       	call   4bab46
  6fccef:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6fccf2:	48 83 c2 20          	add    rdx,0x20
  6fccf6:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  6fccf9:	48 89 c7             	mov    rdi,rax
  6fccfc:	ff d2                	call   rdx
  6fccfe:	48 8b 95 78 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x88]
  6fcd05:	89 42 18             	mov    DWORD PTR [rdx+0x18],eax
  6fcd08:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcd0f:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6fcd12:	85 c0                	test   eax,eax
  6fcd14:	74 0e                	je     6fcd24
  6fcd16:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcd1d:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  6fcd20:	85 c0                	test   eax,eax
  6fcd22:	75 0a                	jne    6fcd2e
  6fcd24:	bb 00 00 00 00       	mov    ebx,0x0
  6fcd29:	e9 37 02 00 00       	jmp    6fcf65
  6fcd2e:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcd35:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  6fcd38:	48 98                	cdqe
  6fcd3a:	48 c1 e0 03          	shl    rax,0x3
  6fcd3e:	48 89 c7             	mov    rdi,rax
  6fcd41:	e8 ba 82 c5 00       	call   1355000
  6fcd46:	48 89 c2             	mov    rdx,rax
  6fcd49:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcd50:	48 89 10             	mov    QWORD PTR [rax],rdx
  6fcd53:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcd5a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6fcd5d:	48 85 c0             	test   rax,rax
  6fcd60:	75 0a                	jne    6fcd6c
  6fcd62:	bb 00 00 00 00       	mov    ebx,0x0
  6fcd67:	e9 f9 01 00 00       	jmp    6fcf65
  6fcd6c:	c7 45 c8 00 00 00 00 	mov    DWORD PTR [rbp-0x38],0x0
  6fcd73:	e9 b5 01 00 00       	jmp    6fcf2d
  6fcd78:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcd7f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6fcd82:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  6fcd85:	48 63 d2             	movsxd rdx,edx
  6fcd88:	48 c1 e2 03          	shl    rdx,0x3
  6fcd8c:	48 01 d0             	add    rax,rdx
  6fcd8f:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  6fcd96:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcd9d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6fcda0:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  6fcda3:	48 63 d2             	movsxd rdx,edx
  6fcda6:	48 c1 e2 03          	shl    rdx,0x3
  6fcdaa:	48 8d 1c 10          	lea    rbx,[rax+rdx*1]
  6fcdae:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcdb5:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6fcdb8:	48 98                	cdqe
  6fcdba:	48 c1 e0 02          	shl    rax,0x2
  6fcdbe:	48 89 c7             	mov    rdi,rax
  6fcdc1:	e8 3a 82 c5 00       	call   1355000
  6fcdc6:	48 89 03             	mov    QWORD PTR [rbx],rax
  6fcdc9:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcdd0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6fcdd3:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  6fcdd6:	48 63 d2             	movsxd rdx,edx
  6fcdd9:	48 c1 e2 03          	shl    rdx,0x3
  6fcddd:	48 01 d0             	add    rax,rdx
  6fcde0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6fcde3:	48 85 c0             	test   rax,rax
  6fcde6:	75 0a                	jne    6fcdf2
  6fcde8:	bb 00 00 00 00       	mov    ebx,0x0
  6fcded:	e9 73 01 00 00       	jmp    6fcf65
  6fcdf2:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  6fcdf9:	e9 13 01 00 00       	jmp    6fcf11
  6fcdfe:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  6fce02:	48 89 c7             	mov    rdi,rax
  6fce05:	e8 3c dd db ff       	call   4bab46
  6fce0a:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6fce0d:	48 83 c2 50          	add    rdx,0x50
  6fce11:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6fce14:	48 8b 95 78 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x88]
  6fce1b:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  6fce1e:	8b 4d c8             	mov    ecx,DWORD PTR [rbp-0x38]
  6fce21:	48 63 c9             	movsxd rcx,ecx
  6fce24:	48 c1 e1 03          	shl    rcx,0x3
  6fce28:	48 01 ca             	add    rdx,rcx
  6fce2b:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  6fce2e:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  6fce31:	48 63 c9             	movsxd rcx,ecx
  6fce34:	48 c1 e1 02          	shl    rcx,0x2
  6fce38:	48 8d 3c 0a          	lea    rdi,[rdx+rcx*1]
  6fce3c:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6fce3f:	83 c2 01             	add    edx,0x1
  6fce42:	8b 4d c8             	mov    ecx,DWORD PTR [rbp-0x38]
  6fce45:	8d 71 02             	lea    esi,[rcx+0x2]
  6fce48:	49 89 f8             	mov    r8,rdi
  6fce4b:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  6fce50:	48 89 c7             	mov    rdi,rax
  6fce53:	ff d3                	call   rbx
  6fce55:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fce5c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6fce5f:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  6fce62:	48 63 d2             	movsxd rdx,edx
  6fce65:	48 c1 e2 03          	shl    rdx,0x3
  6fce69:	48 01 d0             	add    rax,rdx
  6fce6c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6fce6f:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6fce72:	48 63 d2             	movsxd rdx,edx
  6fce75:	48 c1 e2 02          	shl    rdx,0x2
  6fce79:	48 01 d0             	add    rax,rdx
  6fce7c:	8b 00                	mov    eax,DWORD PTR [rax]
  6fce7e:	83 f8 ff             	cmp    eax,0xffffffff
  6fce81:	0f 84 85 00 00 00    	je     6fcf0c
  6fce87:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fce8e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6fce91:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  6fce94:	48 63 d2             	movsxd rdx,edx
  6fce97:	48 c1 e2 03          	shl    rdx,0x3
  6fce9b:	48 01 d0             	add    rax,rdx
  6fce9e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6fcea1:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6fcea4:	48 63 d2             	movsxd rdx,edx
  6fcea7:	48 c1 e2 02          	shl    rdx,0x2
  6fceab:	48 01 d0             	add    rax,rdx
  6fceae:	8b 00                	mov    eax,DWORD PTR [rax]
  6fceb0:	85 c0                	test   eax,eax
  6fceb2:	7e 59                	jle    6fcf0d
  6fceb4:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcebb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6fcebe:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  6fcec1:	48 63 d2             	movsxd rdx,edx
  6fcec4:	48 c1 e2 03          	shl    rdx,0x3
  6fcec8:	48 01 d0             	add    rax,rdx
  6fcecb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6fcece:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6fced1:	48 63 d2             	movsxd rdx,edx
  6fced4:	48 c1 e2 02          	shl    rdx,0x2
  6fced8:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  6fcedc:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcee3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6fcee6:	8b 4d c8             	mov    ecx,DWORD PTR [rbp-0x38]
  6fcee9:	48 63 c9             	movsxd rcx,ecx
  6fceec:	48 c1 e1 03          	shl    rcx,0x3
  6fcef0:	48 01 c8             	add    rax,rcx
  6fcef3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6fcef6:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  6fcef9:	48 63 c9             	movsxd rcx,ecx
  6fcefc:	48 c1 e1 02          	shl    rcx,0x2
  6fcf00:	48 01 c8             	add    rax,rcx
  6fcf03:	8b 00                	mov    eax,DWORD PTR [rax]
  6fcf05:	83 e8 01             	sub    eax,0x1
  6fcf08:	89 02                	mov    DWORD PTR [rdx],eax
  6fcf0a:	eb 01                	jmp    6fcf0d
  6fcf0c:	90                   	nop
  6fcf0d:	83 45 cc 01          	add    DWORD PTR [rbp-0x34],0x1
  6fcf11:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcf18:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6fcf1b:	3b 45 cc             	cmp    eax,DWORD PTR [rbp-0x34]
  6fcf1e:	0f 9f c0             	setg   al
  6fcf21:	84 c0                	test   al,al
  6fcf23:	0f 85 d5 fe ff ff    	jne    6fcdfe
  6fcf29:	83 45 c8 01          	add    DWORD PTR [rbp-0x38],0x1
  6fcf2d:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6fcf34:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  6fcf37:	3b 45 c8             	cmp    eax,DWORD PTR [rbp-0x38]
  6fcf3a:	0f 9f c0             	setg   al
  6fcf3d:	84 c0                	test   al,al
  6fcf3f:	0f 85 33 fe ff ff    	jne    6fcd78
  6fcf45:	bb 01 00 00 00       	mov    ebx,0x1
  6fcf4a:	eb 19                	jmp    6fcf65
  6fcf4c:	89 d3                	mov    ebx,edx
  6fcf4e:	49 89 c4             	mov    r12,rax
  6fcf51:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  6fcf55:	48 89 c7             	mov    rdi,rax
  6fcf58:	e8 b7 db db ff       	call   4bab14
  6fcf5d:	4c 89 e0             	mov    rax,r12
  6fcf60:	48 63 d3             	movsxd rdx,ebx
  6fcf63:	eb 0e                	jmp    6fcf73
  6fcf65:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  6fcf69:	48 89 c7             	mov    rdi,rax
  6fcf6c:	e8 a3 db db ff       	call   4bab14
  6fcf71:	eb 1f                	jmp    6fcf92
  6fcf73:	89 d3                	mov    ebx,edx
  6fcf75:	49 89 c4             	mov    r12,rax
  6fcf78:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6fcf7c:	48 89 c7             	mov    rdi,rax
  6fcf7f:	e8 90 db db ff       	call   4bab14
  6fcf84:	4c 89 e0             	mov    rax,r12
  6fcf87:	48 63 d3             	movsxd rdx,ebx
  6fcf8a:	48 89 c7             	mov    rdi,rax
  6fcf8d:	e8 96 e8 d4 ff       	call   44b828
  6fcf92:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6fcf96:	48 89 c7             	mov    rdi,rax
  6fcf99:	e8 76 db db ff       	call   4bab14
  6fcf9e:	89 d8                	mov    eax,ebx
  6fcfa0:	48 83 c4 78          	add    rsp,0x78
  6fcfa4:	5b                   	pop    rbx
  6fcfa5:	41 5c                	pop    r12
  6fcfa7:	41 5d                	pop    r13
  6fcfa9:	41 5e                	pop    r14
  6fcfab:	41 5f                	pop    r15
  6fcfad:	c9                   	leave
  6fcfae:	c3                   	ret
