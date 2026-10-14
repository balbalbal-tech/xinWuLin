
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006ce6a4:
  6ce6a4:	55                   	push   rbp
  6ce6a5:	48 89 e5             	mov    rbp,rsp
  6ce6a8:	53                   	push   rbx
  6ce6a9:	48 83 ec 78          	sub    rsp,0x78
  6ce6ad:	48 89 7d 88          	mov    QWORD PTR [rbp-0x78],rdi
  6ce6b1:	89 75 84             	mov    DWORD PTR [rbp-0x7c],esi
  6ce6b4:	48 c7 45 90 00 00 00 	mov    QWORD PTR [rbp-0x70],0x0
  6ce6bb:	00 
  6ce6bc:	48 c7 45 98 00 00 00 	mov    QWORD PTR [rbp-0x68],0x0
  6ce6c3:	00 
  6ce6c4:	c7 45 a4 00 00 00 00 	mov    DWORD PTR [rbp-0x5c],0x0
  6ce6cb:	48 c7 45 a8 00 00 00 	mov    QWORD PTR [rbp-0x58],0x0
  6ce6d2:	00 
  6ce6d3:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6ce6d7:	48 83 c0 08          	add    rax,0x8
  6ce6db:	48 89 c7             	mov    rdi,rax
  6ce6de:	e8 c5 3c e2 ff       	call   4f23a8
  6ce6e3:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  6ce6e7:	e9 b7 02 00 00       	jmp    6ce9a3
  6ce6ec:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6ce6f0:	48 89 c7             	mov    rdi,rax
  6ce6f3:	e8 14 3c e2 ff       	call   4f230c
  6ce6f8:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  6ce6fc:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6ce700:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6ce703:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  6ce706:	48 8b 05 bb fd 7b 01 	mov    rax,QWORD PTR [rip+0x17bfdbb]        # 1e8e4c8
  6ce70d:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6ce714:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6ce717:	89 d6                	mov    esi,edx
  6ce719:	48 89 c7             	mov    rdi,rax
  6ce71c:	e8 0d cd de ff       	call   4bb42e
  6ce721:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  6ce725:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6ce729:	48 89 c7             	mov    rdi,rax
  6ce72c:	e8 bd b7 de ff       	call   4b9eee
  6ce731:	85 c0                	test   eax,eax
  6ce733:	75 2e                	jne    6ce763
  6ce735:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6ce739:	8b 80 40 18 00 00    	mov    eax,DWORD PTR [rax+0x1840]
  6ce73f:	83 f8 ff             	cmp    eax,0xffffffff
  6ce742:	74 1f                	je     6ce763
  6ce744:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6ce748:	8b 90 40 18 00 00    	mov    edx,DWORD PTR [rax+0x1840]
  6ce74e:	48 8b 05 73 fd 7b 01 	mov    rax,QWORD PTR [rip+0x17bfd73]        # 1e8e4c8
  6ce755:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  6ce758:	39 c2                	cmp    edx,eax
  6ce75a:	7d 07                	jge    6ce763
  6ce75c:	b8 01 00 00 00       	mov    eax,0x1
  6ce761:	eb 05                	jmp    6ce768
  6ce763:	b8 00 00 00 00       	mov    eax,0x0
  6ce768:	84 c0                	test   al,al
  6ce76a:	0f 84 1b 01 00 00    	je     6ce88b
  6ce770:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6ce774:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  6ce77a:	83 f8 0d             	cmp    eax,0xd
  6ce77d:	75 14                	jne    6ce793
  6ce77f:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6ce782:	89 c6                	mov    esi,eax
  6ce784:	48 8b 05 95 f1 7b 01 	mov    rax,QWORD PTR [rip+0x17bf195]        # 1e8d920
  6ce78b:	48 89 c7             	mov    rdi,rax
  6ce78e:	e8 03 10 28 00       	call   94f796
  6ce793:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6ce797:	48 89 c7             	mov    rdi,rax
  6ce79a:	e8 d7 0b f0 ff       	call   5cf376
  6ce79f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6ce7a3:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  6ce7a9:	83 f8 07             	cmp    eax,0x7
  6ce7ac:	0f 85 ba 00 00 00    	jne    6ce86c
  6ce7b2:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6ce7b6:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  6ce7bc:	85 c0                	test   eax,eax
  6ce7be:	0f 8e a8 00 00 00    	jle    6ce86c
  6ce7c4:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6ce7c8:	8b 80 48 13 00 00    	mov    eax,DWORD PTR [rax+0x1348]
  6ce7ce:	85 c0                	test   eax,eax
  6ce7d0:	0f 84 96 00 00 00    	je     6ce86c
  6ce7d6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6ce7da:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  6ce7e0:	48 8b 05 e1 fc 7b 01 	mov    rax,QWORD PTR [rip+0x17bfce1]        # 1e8e4c8
  6ce7e7:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6ce7ee:	89 d6                	mov    esi,edx
  6ce7f0:	48 89 c7             	mov    rdi,rax
  6ce7f3:	e8 36 cc de ff       	call   4bb42e
  6ce7f8:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  6ce7fc:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  6ce801:	74 31                	je     6ce834
  6ce803:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6ce807:	8b 98 ec 00 00 00    	mov    ebx,DWORD PTR [rax+0xec]
  6ce80d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6ce811:	48 89 c7             	mov    rdi,rax
  6ce814:	e8 b1 b6 de ff       	call   4b9eca
  6ce819:	39 c3                	cmp    ebx,eax
  6ce81b:	75 17                	jne    6ce834
  6ce81d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6ce821:	48 89 c7             	mov    rdi,rax
  6ce824:	e8 c5 b6 de ff       	call   4b9eee
  6ce829:	85 c0                	test   eax,eax
  6ce82b:	74 07                	je     6ce834
  6ce82d:	b8 01 00 00 00       	mov    eax,0x1
  6ce832:	eb 05                	jmp    6ce839
  6ce834:	b8 00 00 00 00       	mov    eax,0x0
  6ce839:	84 c0                	test   al,al
  6ce83b:	74 2f                	je     6ce86c
  6ce83d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6ce841:	48 89 c7             	mov    rdi,rax
  6ce844:	e8 4b 13 f3 ff       	call   5ffb94
  6ce849:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  6ce84d:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  6ce852:	74 18                	je     6ce86c
  6ce854:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6ce858:	8b 90 48 13 00 00    	mov    edx,DWORD PTR [rax+0x1348]
  6ce85e:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6ce862:	89 d6                	mov    esi,edx
  6ce864:	48 89 c7             	mov    rdi,rax
  6ce867:	e8 72 10 46 00       	call   b2f8de
  6ce86c:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6ce86f:	ba 01 00 00 00       	mov    edx,0x1
  6ce874:	89 c6                	mov    esi,eax
  6ce876:	48 8b 05 4b fc 7b 01 	mov    rax,QWORD PTR [rip+0x17bfc4b]        # 1e8e4c8
  6ce87d:	48 8d 78 28          	lea    rdi,[rax+0x28]
  6ce881:	e8 9e ba df ff       	call   4ca324
  6ce886:	e9 10 01 00 00       	jmp    6ce99b
  6ce88b:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6ce88f:	8b 80 70 1f 00 00    	mov    eax,DWORD PTR [rax+0x1f70]
  6ce895:	89 c2                	mov    edx,eax
  6ce897:	c1 ea 1f             	shr    edx,0x1f
  6ce89a:	8d 04 02             	lea    eax,[rdx+rax*1]
  6ce89d:	d1 f8                	sar    eax,1
  6ce89f:	3b 45 a4             	cmp    eax,DWORD PTR [rbp-0x5c]
  6ce8a2:	0f 85 e3 00 00 00    	jne    6ce98b
  6ce8a8:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6ce8ac:	8b 80 70 1f 00 00    	mov    eax,DWORD PTR [rax+0x1f70]
  6ce8b2:	83 e0 01             	and    eax,0x1
  6ce8b5:	84 c0                	test   al,al
  6ce8b7:	0f 84 ce 00 00 00    	je     6ce98b
  6ce8bd:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6ce8c1:	48 05 c0 01 00 00    	add    rax,0x1c0
  6ce8c7:	be c1 00 00 00       	mov    esi,0xc1
  6ce8cc:	48 89 c7             	mov    rdi,rax
  6ce8cf:	e8 66 5f e0 ff       	call   4d483a
  6ce8d4:	83 e0 02             	and    eax,0x2
  6ce8d7:	85 c0                	test   eax,eax
  6ce8d9:	75 5d                	jne    6ce938
  6ce8db:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6ce8df:	48 89 c7             	mov    rdi,rax
  6ce8e2:	e8 07 b6 de ff       	call   4b9eee
  6ce8e7:	85 c0                	test   eax,eax
  6ce8e9:	75 46                	jne    6ce931
  6ce8eb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6ce8ef:	be 05 00 00 00       	mov    esi,0x5
  6ce8f4:	48 89 c7             	mov    rdi,rax
  6ce8f7:	e8 0a 60 e0 ff       	call   4d4906
  6ce8fc:	85 c0                	test   eax,eax
  6ce8fe:	75 15                	jne    6ce915
  6ce900:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6ce904:	be 06 00 00 00       	mov    esi,0x6
  6ce909:	48 89 c7             	mov    rdi,rax
  6ce90c:	e8 f5 5f e0 ff       	call   4d4906
  6ce911:	85 c0                	test   eax,eax
  6ce913:	74 1c                	je     6ce931
  6ce915:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6ce919:	8b 80 58 13 00 00    	mov    eax,DWORD PTR [rax+0x1358]
  6ce91f:	85 c0                	test   eax,eax
  6ce921:	7f 15                	jg     6ce938
  6ce923:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6ce927:	8b 80 5c 13 00 00    	mov    eax,DWORD PTR [rax+0x135c]
  6ce92d:	85 c0                	test   eax,eax
  6ce92f:	7f 07                	jg     6ce938
  6ce931:	b8 01 00 00 00       	mov    eax,0x1
  6ce936:	eb 05                	jmp    6ce93d
  6ce938:	b8 00 00 00 00       	mov    eax,0x0
  6ce93d:	84 c0                	test   al,al
  6ce93f:	74 4a                	je     6ce98b
  6ce941:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6ce945:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  6ce94b:	83 f8 0e             	cmp    eax,0xe
  6ce94e:	75 1c                	jne    6ce96c
  6ce950:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6ce954:	48 89 c6             	mov    rsi,rax
  6ce957:	48 8b 05 8a e0 7b 01 	mov    rax,QWORD PTR [rip+0x17be08a]        # 1e8c9e8
  6ce95e:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  6ce965:	e8 80 c3 f7 ff       	call   64acea
  6ce96a:	eb 1f                	jmp    6ce98b
  6ce96c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6ce970:	ba ff ff ff ff       	mov    edx,0xffffffff
  6ce975:	48 89 c6             	mov    rsi,rax
  6ce978:	48 8b 05 69 e0 7b 01 	mov    rax,QWORD PTR [rip+0x17be069]        # 1e8c9e8
  6ce97f:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  6ce986:	e8 23 b8 f7 ff       	call   64a1ae
  6ce98b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6ce98f:	48 89 c7             	mov    rdi,rax
  6ce992:	e8 fd b6 ed ff       	call   5aa094
  6ce997:	83 45 a4 01          	add    DWORD PTR [rbp-0x5c],0x1
  6ce99b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6ce99f:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  6ce9a3:	48 83 7d 90 00       	cmp    QWORD PTR [rbp-0x70],0x0
  6ce9a8:	0f 95 c0             	setne  al
  6ce9ab:	84 c0                	test   al,al
  6ce9ad:	0f 85 39 fd ff ff    	jne    6ce6ec
  6ce9b3:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6ce9b7:	8b 80 70 1f 00 00    	mov    eax,DWORD PTR [rax+0x1f70]
  6ce9bd:	8d 50 01             	lea    edx,[rax+0x1]
  6ce9c0:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6ce9c4:	89 90 70 1f 00 00    	mov    DWORD PTR [rax+0x1f70],edx
  6ce9ca:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6ce9ce:	8b 98 70 1f 00 00    	mov    ebx,DWORD PTR [rax+0x1f70]
  6ce9d4:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6ce9d8:	48 83 c0 08          	add    rax,0x8
  6ce9dc:	48 89 c7             	mov    rdi,rax
  6ce9df:	e8 48 db e5 ff       	call   52c52c
  6ce9e4:	01 c0                	add    eax,eax
  6ce9e6:	39 c3                	cmp    ebx,eax
  6ce9e8:	0f 9d c0             	setge  al
  6ce9eb:	84 c0                	test   al,al
  6ce9ed:	74 0e                	je     6ce9fd
  6ce9ef:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6ce9f3:	c7 80 70 1f 00 00 00 	mov    DWORD PTR [rax+0x1f70],0x0
  6ce9fa:	00 00 00 
