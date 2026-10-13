SO2GameSvrD.unpacked.elf:     file format elf64-x86-64
Disassembly of section .text:
00000000005ba534:
  5ba534:	55                   	push   rbp
  5ba535:	48 89 e5             	mov    rbp,rsp
  5ba538:	41 54                	push   r12
  5ba53a:	53                   	push   rbx
  5ba53b:	48 83 ec 70          	sub    rsp,0x70
  5ba53f:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  5ba543:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba547:	c7 80 fc 0e 00 00 00 	mov    DWORD PTR [rax+0xefc],0x0
  5ba54e:	00 00 00 
  5ba551:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba555:	c7 80 00 0f 00 00 00 	mov    DWORD PTR [rax+0xf00],0x0
  5ba55c:	00 00 00 
  5ba55f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba563:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ba569:	83 f8 0f             	cmp    eax,0xf
  5ba56c:	74 1e                	je     5ba58c
  5ba56e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba572:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ba578:	83 f8 0e             	cmp    eax,0xe
  5ba57b:	74 0f                	je     5ba58c
  5ba57d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba581:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ba587:	83 f8 10             	cmp    eax,0x10
  5ba58a:	75 0a                	jne    5ba596
  5ba58c:	b8 00 00 00 00       	mov    eax,0x0
  5ba591:	e9 3c 05 00 00       	jmp    5baad2
  5ba596:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba59a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ba5a0:	be a8 00 00 00       	mov    esi,0xa8
  5ba5a5:	48 89 c7             	mov    rdi,rax
  5ba5a8:	e8 8d a2 f1 ff       	call   4d483a
  5ba5ad:	83 e0 02             	and    eax,0x2
  5ba5b0:	85 c0                	test   eax,eax
  5ba5b2:	75 15                	jne    5ba5c9
  5ba5b4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba5b8:	be 00 00 40 00       	mov    esi,0x400000
  5ba5bd:	48 89 c7             	mov    rdi,rax
  5ba5c0:	e8 1d a3 f1 ff       	call   4d48e2
  5ba5c5:	85 c0                	test   eax,eax
  5ba5c7:	74 07                	je     5ba5d0
  5ba5c9:	b8 01 00 00 00       	mov    eax,0x1
  5ba5ce:	eb 05                	jmp    5ba5d5
  5ba5d0:	b8 00 00 00 00       	mov    eax,0x0
  5ba5d5:	84 c0                	test   al,al
  5ba5d7:	74 0a                	je     5ba5e3
  5ba5d9:	b8 00 00 00 00       	mov    eax,0x0
  5ba5de:	e9 ef 04 00 00       	jmp    5baad2
  5ba5e3:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba5e7:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5ba5ee:	0f be d0             	movsx  edx,al
  5ba5f1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba5f5:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5ba5fc:	98                   	cwde
  5ba5fd:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5ba603:	b9 00 00 00 00       	mov    ecx,0x0
  5ba608:	89 c6                	mov    esi,eax
  5ba60a:	48 8b 05 0f 33 8d 01 	mov    rax,QWORD PTR [rip+0x18d330f]        # 1e8d920
  5ba611:	48 89 c7             	mov    rdi,rax
  5ba614:	e8 27 5b 10 00       	call   6c0140
  5ba619:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  5ba61d:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  5ba622:	75 0a                	jne    5ba62e
  5ba624:	b8 00 00 00 00       	mov    eax,0x0
  5ba629:	e9 a4 04 00 00       	jmp    5baad2
  5ba62e:	48 8b 05 93 3e 8d 01 	mov    rax,QWORD PTR [rip+0x18d3e93]        # 1e8e4c8
  5ba635:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5ba638:	89 c2                	mov    edx,eax
  5ba63a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba63e:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5ba645:	98                   	cwde
  5ba646:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  5ba64a:	48 81 c1 d8 14 00 00 	add    rcx,0x14d8
  5ba651:	89 c6                	mov    esi,eax
  5ba653:	48 89 cf             	mov    rdi,rcx
  5ba656:	e8 d7 ad 0f 00       	call   6b5432
  5ba65b:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5ba65e:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  5ba662:	7e 0a                	jle    5ba66e
  5ba664:	b8 00 00 00 00       	mov    eax,0x0
  5ba669:	e9 64 04 00 00       	jmp    5baad2
  5ba66e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba672:	48 8d b0 f8 12 00 00 	lea    rsi,[rax+0x12f8]
  5ba679:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba67d:	48 8d 88 f4 12 00 00 	lea    rcx,[rax+0x12f4]
  5ba684:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba688:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5ba68f:	0f be d0             	movsx  edx,al
  5ba692:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba696:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5ba699:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba69d:	49 89 f0             	mov    r8,rsi
  5ba6a0:	89 de                	mov    esi,ebx
  5ba6a2:	48 89 c7             	mov    rdi,rax
  5ba6a5:	e8 cc 60 0e 00       	call   6a0776
  5ba6aa:	85 c0                	test   eax,eax
  5ba6ac:	0f 94 c0             	sete   al
  5ba6af:	84 c0                	test   al,al
  5ba6b1:	74 0a                	je     5ba6bd
  5ba6b3:	b8 00 00 00 00       	mov    eax,0x0
  5ba6b8:	e9 15 04 00 00       	jmp    5baad2
  5ba6bd:	48 c7 45 c0 00 00 00 	mov    QWORD PTR [rbp-0x40],0x0
  5ba6c4:	00 
  5ba6c5:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba6c9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ba6cc:	48 83 c0 10          	add    rax,0x10
  5ba6d0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ba6d3:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ba6d7:	be 04 00 00 00       	mov    esi,0x4
  5ba6dc:	48 89 d7             	mov    rdi,rdx
  5ba6df:	ff d0                	call   rax
  5ba6e1:	83 f8 0e             	cmp    eax,0xe
  5ba6e4:	0f 94 c0             	sete   al
  5ba6e7:	84 c0                	test   al,al
  5ba6e9:	0f 84 3b 02 00 00    	je     5ba92a
  5ba6ef:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba6f3:	48 8d 55 b0          	lea    rdx,[rbp-0x50]
  5ba6f7:	48 8d 4d b4          	lea    rcx,[rbp-0x4c]
  5ba6fb:	48 89 ce             	mov    rsi,rcx
  5ba6fe:	48 89 c7             	mov    rdi,rax
  5ba701:	e8 84 55 04 00       	call   5ffc8a
  5ba706:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba70a:	8b 50 70             	mov    edx,DWORD PTR [rax+0x70]
  5ba70d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba711:	89 90 a8 13 00 00    	mov    DWORD PTR [rax+0x13a8],edx
  5ba717:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  5ba71a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba71e:	89 90 ac 13 00 00    	mov    DWORD PTR [rax+0x13ac],edx
  5ba724:	8b 55 b0             	mov    edx,DWORD PTR [rbp-0x50]
  5ba727:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba72b:	89 90 b0 13 00 00    	mov    DWORD PTR [rax+0x13b0],edx
  5ba731:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba735:	8b 80 f8 12 00 00    	mov    eax,DWORD PTR [rax+0x12f8]
  5ba73b:	89 c1                	mov    ecx,eax
  5ba73d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba741:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  5ba744:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba748:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5ba74b:	89 c6                	mov    esi,eax
  5ba74d:	48 8b 05 94 22 8d 01 	mov    rax,QWORD PTR [rip+0x18d2294]        # 1e8c9e8
  5ba754:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5ba75b:	e8 aa 6c 08 00       	call   64140a
  5ba760:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  5ba763:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  5ba767:	7e 26                	jle    5ba78f
  5ba769:	48 8b 05 58 3d 8d 01 	mov    rax,QWORD PTR [rip+0x18d3d58]        # 1e8e4c8
  5ba770:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5ba777:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  5ba77a:	89 d6                	mov    esi,edx
  5ba77c:	48 89 c7             	mov    rdi,rax
  5ba77f:	e8 aa 0c f0 ff       	call   4bb42e
  5ba784:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5ba788:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  5ba78d:	75 07                	jne    5ba796
  5ba78f:	b8 01 00 00 00       	mov    eax,0x1
  5ba794:	eb 05                	jmp    5ba79b
  5ba796:	b8 00 00 00 00       	mov    eax,0x0
  5ba79b:	84 c0                	test   al,al
  5ba79d:	74 0a                	je     5ba7a9
  5ba79f:	b8 00 00 00 00       	mov    eax,0x0
  5ba7a4:	e9 29 03 00 00       	jmp    5baad2
  5ba7a9:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ba7ad:	48 8d 55 a8          	lea    rdx,[rbp-0x58]
  5ba7b1:	48 8d 4d ac          	lea    rcx,[rbp-0x54]
  5ba7b5:	48 89 ce             	mov    rsi,rcx
  5ba7b8:	48 89 c7             	mov    rdi,rax
  5ba7bb:	e8 ca 54 04 00       	call   5ffc8a
  5ba7c0:	8b 5d ac             	mov    ebx,DWORD PTR [rbp-0x54]
  5ba7c3:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ba7c7:	0f b6 80 94 00 00 00 	movzx  eax,BYTE PTR [rax+0x94]
  5ba7ce:	0f be c0             	movsx  eax,al
  5ba7d1:	be 40 00 00 00       	mov    esi,0x40
  5ba7d6:	89 c7                	mov    edi,eax
  5ba7d8:	e8 a1 d0 01 00       	call   5d787e
  5ba7dd:	89 c2                	mov    edx,eax
  5ba7df:	89 d0                	mov    eax,edx
  5ba7e1:	01 c0                	add    eax,eax
  5ba7e3:	01 d0                	add    eax,edx
  5ba7e5:	c1 e0 05             	shl    eax,0x5
  5ba7e8:	c1 f8 0a             	sar    eax,0xa
  5ba7eb:	89 da                	mov    edx,ebx
  5ba7ed:	29 c2                	sub    edx,eax
  5ba7ef:	89 d0                	mov    eax,edx
  5ba7f1:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5ba7f4:	8b 5d a8             	mov    ebx,DWORD PTR [rbp-0x58]
  5ba7f7:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ba7fb:	0f b6 80 94 00 00 00 	movzx  eax,BYTE PTR [rax+0x94]
  5ba802:	0f be c0             	movsx  eax,al
  5ba805:	be 40 00 00 00       	mov    esi,0x40
  5ba80a:	89 c7                	mov    edi,eax
  5ba80c:	e8 43 d0 01 00       	call   5d7854
  5ba811:	89 c2                	mov    edx,eax
  5ba813:	89 d0                	mov    eax,edx
  5ba815:	01 c0                	add    eax,eax
  5ba817:	01 d0                	add    eax,edx
  5ba819:	c1 e0 05             	shl    eax,0x5
  5ba81c:	c1 f8 0a             	sar    eax,0xa
  5ba81f:	89 da                	mov    edx,ebx
  5ba821:	29 c2                	sub    edx,eax
  5ba823:	89 d0                	mov    eax,edx
  5ba825:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  5ba828:	48 8b 05 39 37 8d 01 	mov    rax,QWORD PTR [rip+0x18d3739]        # 1e8df68
  5ba82f:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5ba832:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba836:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5ba839:	48 98                	cdqe
  5ba83b:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  5ba842:	48 8d 0c 02          	lea    rcx,[rdx+rax*1]
  5ba846:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  5ba849:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ba84c:	89 c6                	mov    esi,eax
  5ba84e:	48 89 cf             	mov    rdi,rcx
  5ba851:	e8 48 f4 11 00       	call   6d9c9e
  5ba856:	0f b6 c0             	movzx  eax,al
  5ba859:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5ba85c:	83 7d ec 01          	cmp    DWORD PTR [rbp-0x14],0x1
  5ba860:	74 1c                	je     5ba87e
  5ba862:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba866:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5ba869:	89 90 b4 13 00 00    	mov    DWORD PTR [rax+0x13b4],edx
  5ba86f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba873:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  5ba876:	89 90 b8 13 00 00    	mov    DWORD PTR [rax+0x13b8],edx
  5ba87c:	eb 1a                	jmp    5ba898
  5ba87e:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  5ba881:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba885:	89 90 b4 13 00 00    	mov    DWORD PTR [rax+0x13b4],edx
  5ba88b:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  5ba88e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba892:	89 90 b8 13 00 00    	mov    DWORD PTR [rax+0x13b8],edx
  5ba898:	48 8b 05 29 3c 8d 01 	mov    rax,QWORD PTR [rip+0x18d3c29]        # 1e8e4c8
  5ba89f:	44 8b 60 1c          	mov    r12d,DWORD PTR [rax+0x1c]
  5ba8a3:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba8a7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ba8aa:	48 83 c0 20          	add    rax,0x20
  5ba8ae:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ba8b1:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5ba8b5:	0f b6 92 8a 13 00 00 	movzx  edx,BYTE PTR [rdx+0x138a]
  5ba8bc:	0f be d2             	movsx  edx,dl
  5ba8bf:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  5ba8c3:	48 8b 5d b8          	mov    rbx,QWORD PTR [rbp-0x48]
  5ba8c7:	be 14 00 00 00       	mov    esi,0x14
  5ba8cc:	48 89 df             	mov    rdi,rbx
  5ba8cf:	ff d0                	call   rax
  5ba8d1:	89 c2                	mov    edx,eax
  5ba8d3:	89 d0                	mov    eax,edx
  5ba8d5:	c1 e0 03             	shl    eax,0x3
  5ba8d8:	01 d0                	add    eax,edx
  5ba8da:	01 c0                	add    eax,eax
  5ba8dc:	41 8d 14 04          	lea    edx,[r12+rax*1]
  5ba8e0:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba8e4:	89 90 bc 13 00 00    	mov    DWORD PTR [rax+0x13bc],edx
  5ba8ea:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba8ee:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5ba8f5:	0f be d0             	movsx  edx,al
  5ba8f8:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba8fc:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5ba903:	98                   	cwde
  5ba904:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  5ba908:	48 8d 99 d8 14 00 00 	lea    rbx,[rcx+0x14d8]
  5ba90f:	41 b9 00 00 00 00    	mov    r9d,0x0
  5ba915:	41 b8 00 00 00 00    	mov    r8d,0x0
  5ba91b:	b9 00 00 00 00       	mov    ecx,0x0
  5ba920:	89 c6                	mov    esi,eax
  5ba922:	48 89 df             	mov    rdi,rbx
  5ba925:	e8 f4 98 0f 00       	call   6b421e
  5ba92a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba92e:	48 89 c7             	mov    rdi,rax
  5ba931:	e8 4a 93 00 00       	call   5c3c80
  5ba936:	85 c0                	test   eax,eax
  5ba938:	0f 94 c0             	sete   al
  5ba93b:	84 c0                	test   al,al
  5ba93d:	74 0a                	je     5ba949
  5ba93f:	b8 00 00 00 00       	mov    eax,0x0
  5ba944:	e9 89 01 00 00       	jmp    5baad2
  5ba949:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba94d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ba950:	48 83 c0 10          	add    rax,0x10
  5ba954:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ba957:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ba95b:	be 06 00 00 00       	mov    esi,0x6
  5ba960:	48 89 d7             	mov    rdi,rdx
  5ba963:	ff d0                	call   rax
  5ba965:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5ba968:	83 7d cc 03          	cmp    DWORD PTR [rbp-0x34],0x3
  5ba96c:	0f 84 8c 00 00 00    	je     5ba9fe
  5ba972:	83 7d cc 07          	cmp    DWORD PTR [rbp-0x34],0x7
  5ba976:	0f 84 82 00 00 00    	je     5ba9fe
  5ba97c:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba980:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ba986:	be 08 01 00 00       	mov    esi,0x108
  5ba98b:	48 89 c7             	mov    rdi,rax
  5ba98e:	e8 a7 9e f1 ff       	call   4d483a
  5ba993:	85 c0                	test   eax,eax
  5ba995:	0f 9f c0             	setg   al
  5ba998:	84 c0                	test   al,al
  5ba99a:	74 23                	je     5ba9bf
  5ba99c:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba9a0:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ba9a6:	b9 01 00 00 00       	mov    ecx,0x1
  5ba9ab:	ba ff ff ff ff       	mov    edx,0xffffffff
  5ba9b0:	be 08 01 00 00       	mov    esi,0x108
  5ba9b5:	48 89 c7             	mov    rdi,rax
  5ba9b8:	e8 23 02 05 00       	call   60abe0
  5ba9bd:	eb 58                	jmp    5baa17
  5ba9bf:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba9c3:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ba9c9:	be 07 01 00 00       	mov    esi,0x107
  5ba9ce:	48 89 c7             	mov    rdi,rax
  5ba9d1:	e8 64 9e f1 ff       	call   4d483a
  5ba9d6:	89 c7                	mov    edi,eax
  5ba9d8:	e8 23 a0 f1 ff       	call   4d4a00
  5ba9dd:	85 c0                	test   eax,eax
  5ba9df:	0f 94 c0             	sete   al
  5ba9e2:	84 c0                	test   al,al
  5ba9e4:	74 30                	je     5baa16
  5ba9e6:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba9ea:	ba 00 00 00 00       	mov    edx,0x0
  5ba9ef:	be 00 00 00 00       	mov    esi,0x0
  5ba9f4:	48 89 c7             	mov    rdi,rax
  5ba9f7:	e8 d0 84 00 00       	call   5c2ecc
  5ba9fc:	eb 19                	jmp    5baa17
  5ba9fe:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5baa02:	ba 00 00 00 00       	mov    edx,0x0
  5baa07:	be 00 00 00 00       	mov    esi,0x0
  5baa0c:	48 89 c7             	mov    rdi,rax
  5baa0f:	e8 b8 84 00 00       	call   5c2ecc
  5baa14:	eb 01                	jmp    5baa17
  5baa16:	90                   	nop
  5baa17:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5baa1b:	0f b6 80 ec 18 00 00 	movzx  eax,BYTE PTR [rax+0x18ec]
  5baa22:	0f be d0             	movsx  edx,al
  5baa25:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5baa29:	89 90 ac 18 00 00    	mov    DWORD PTR [rax+0x18ac],edx
  5baa2f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5baa33:	c7 80 b0 18 00 00 00 	mov    DWORD PTR [rax+0x18b0],0x0
  5baa3a:	00 00 00 
  5baa3d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5baa41:	48 89 c7             	mov    rdi,rax
  5baa44:	e8 a5 f4 ef ff       	call   4b9eee
  5baa49:	85 c0                	test   eax,eax
  5baa4b:	74 0e                	je     5baa5b
  5baa4d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5baa51:	48 89 c7             	mov    rdi,rax
  5baa54:	e8 3b 51 04 00       	call   5ffb94
  5baa59:	eb 0c                	jmp    5baa67
  5baa5b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5baa5f:	48 89 c7             	mov    rdi,rax
  5baa62:	e8 95 3c 01 00       	call   5ce6fc
  5baa67:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  5baa6b:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  5baa70:	74 4a                	je     5baabc
  5baa72:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5baa76:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5baa7d:	0f be d0             	movsx  edx,al
  5baa80:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5baa84:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5baa8b:	0f bf d8             	movsx  ebx,ax
  5baa8e:	48 8b 75 c0          	mov    rsi,QWORD PTR [rbp-0x40]
  5baa92:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  5baa96:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5baa9a:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  5baaa1:	ff 
  5baaa2:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  5baaa9:	41 b9 00 00 00 00    	mov    r9d,0x0
  5baaaf:	49 89 f0             	mov    r8,rsi
  5baab2:	89 de                	mov    esi,ebx
  5baab4:	48 89 c7             	mov    rdi,rax
  5baab7:	e8 f6 58 f2 ff       	call   4e03b2
  5baabc:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5baac0:	be 0e 00 00 00       	mov    esi,0xe
  5baac5:	48 89 c7             	mov    rdi,rax
  5baac8:	e8 f9 03 ff ff       	call   5aaec6
  5baacd:	b8 01 00 00 00       	mov    eax,0x1
  5baad2:	48 83 c4 70          	add    rsp,0x70
  5baad6:	5b                   	pop    rbx
  5baad7:	41 5c                	pop    r12
  5baad9:	c9                   	leave
  5baada:	c3                   	ret
