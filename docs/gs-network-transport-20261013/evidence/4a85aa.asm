Disassembly of section .text:

00000000004a85aa:
  4a85aa:	55                   	push   rbp
  4a85ab:	48 89 e5             	mov    rbp,rsp
  4a85ae:	41 54                	push   r12
  4a85b0:	53                   	push   rbx
  4a85b1:	48 81 ec 90 00 00 00 	sub    rsp,0x90
  4a85b8:	48 89 bd 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rdi
  4a85bf:	48 89 b5 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rsi
  4a85c6:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  4a85cd:	48 8b 40 58          	mov    rax,QWORD PTR [rax+0x58]
  4a85d1:	48 83 f8 04          	cmp    rax,0x4
  4a85d5:	0f 94 c0             	sete   al
  4a85d8:	0f b6 c0             	movzx  eax,al
  4a85db:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  4a85de:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  4a85e5:	48 8b 40 58          	mov    rax,QWORD PTR [rax+0x58]
  4a85e9:	48 83 f8 02          	cmp    rax,0x2
  4a85ed:	0f 94 c0             	sete   al
  4a85f0:	0f b6 c0             	movzx  eax,al
  4a85f3:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  4a85f6:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  4a85fd:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  4a8601:	48 85 c0             	test   rax,rax
  4a8604:	74 14                	je     4a861a
  4a8606:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  4a860a:	74 07                	je     4a8613
  4a860c:	b8 05 00 00 00       	mov    eax,0x5
  4a8611:	eb 05                	jmp    4a8618
  4a8613:	b8 03 00 00 00       	mov    eax,0x3
  4a8618:	eb 0b                	jmp    4a8625
  4a861a:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  4a8621:	48 8b 40 58          	mov    rax,QWORD PTR [rax+0x58]
  4a8625:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  4a8628:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  4a862f:	48 8b 40 58          	mov    rax,QWORD PTR [rax+0x58]
  4a8633:	48 83 f8 04          	cmp    rax,0x4
  4a8637:	76 24                	jbe    4a865d
  4a8639:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  4a8640:	48 8b 40 58          	mov    rax,QWORD PTR [rax+0x58]
  4a8644:	48 89 c2             	mov    rdx,rax
  4a8647:	48 8d 35 a1 4b eb 00 	lea    rsi,[rip+0xeb4ba1]        # 135d1ef
  4a864e:	bf 03 00 00 00       	mov    edi,0x3
  4a8653:	b8 00 00 00 00       	mov    eax,0x0
  4a8658:	e8 3f 7c ab 00       	call   f6029c
  4a865d:	c7 45 c8 ff ff ff ff 	mov    DWORD PTR [rbp-0x38],0xffffffff
  4a8664:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  4a866b:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  4a8672:	00 
  4a8673:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  4a867a:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  4a8681:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  4a8684:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  4a8687:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  4a868e:	00 
  4a868f:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  4a8696:	00 
  4a8697:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  4a869e:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  4a86a1:	83 f8 ff             	cmp    eax,0xffffffff
  4a86a4:	0f 84 6e 02 00 00    	je     4a8918
  4a86aa:	48 83 bd 60 ff ff ff 	cmp    QWORD PTR [rbp-0xa0],0x0
  4a86b1:	00 
  4a86b2:	0f 84 60 02 00 00    	je     4a8918
  4a86b8:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  4a86bf:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  4a86c6:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  4a86cd:	ba 40 00 00 00       	mov    edx,0x40
  4a86d2:	be 00 00 00 00       	mov    esi,0x0
  4a86d7:	48 89 c7             	mov    rdi,rax
  4a86da:	e8 89 2b fa ff       	call   44b268
  4a86df:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  4a86e6:	48 8d 58 30          	lea    rbx,[rax+0x30]
  4a86ea:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  4a86f1:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  4a86f4:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  4a86f7:	48 8d 95 70 ff ff ff 	lea    rdx,[rbp-0x90]
  4a86fe:	49 89 d8             	mov    r8,rbx
  4a8701:	89 c6                	mov    esi,eax
  4a8703:	bf 00 00 00 00       	mov    edi,0x0
  4a8708:	e8 37 eb ff ff       	call   4a7244
  4a870d:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  4a8710:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  4a8714:	7f 0b                	jg     4a8721
  4a8716:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  4a8719:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  4a871c:	e9 f7 01 00 00       	jmp    4a8918
  4a8721:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  4a8725:	74 1f                	je     4a8746
  4a8727:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  4a872e:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  4a8732:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4a8736:	8b 10                	mov    edx,DWORD PTR [rax]
  4a8738:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  4a873b:	89 d1                	mov    ecx,edx
  4a873d:	29 c1                	sub    ecx,eax
  4a873f:	89 c8                	mov    eax,ecx
  4a8741:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  4a8744:	eb 25                	jmp    4a876b
  4a8746:	83 7d c0 00          	cmp    DWORD PTR [rbp-0x40],0x0
  4a874a:	0f 84 c7 01 00 00    	je     4a8917
  4a8750:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  4a8757:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  4a875b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4a875f:	0f b7 00             	movzx  eax,WORD PTR [rax]
  4a8762:	0f b7 c0             	movzx  eax,ax
  4a8765:	2b 45 c4             	sub    eax,DWORD PTR [rbp-0x3c]
  4a8768:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  4a876b:	81 7d d8 00 00 04 00 	cmp    DWORD PTR [rbp-0x28],0x40000
  4a8772:	76 36                	jbe    4a87aa
  4a8774:	4c 8d 0d 75 4d eb 00 	lea    r9,[rip+0xeb4d75]        # 135d4f0
  4a877b:	41 b8 85 04 00 00    	mov    r8d,0x485
  4a8781:	48 8d 0d 58 48 eb 00 	lea    rcx,[rip+0xeb4858]        # 135cfe0
  4a8788:	48 8d 15 7a 4a eb 00 	lea    rdx,[rip+0xeb4a7a]        # 135d209
  4a878f:	48 8d 35 9a 48 eb 00 	lea    rsi,[rip+0xeb489a]        # 135d030
  4a8796:	bf 07 00 00 00       	mov    edi,0x7
  4a879b:	b8 00 00 00 00       	mov    eax,0x0
  4a87a0:	e8 f7 7a ab 00       	call   f6029c
  4a87a5:	e9 6e 01 00 00       	jmp    4a8918
  4a87aa:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  4a87ad:	89 c7                	mov    edi,eax
  4a87af:	e8 94 a6 ff ff       	call   4a2e48
  4a87b4:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  4a87b8:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  4a87bd:	0f 84 55 01 00 00    	je     4a8918
  4a87c3:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  4a87ca:	4c 8d 60 30          	lea    r12,[rax+0x30]
  4a87ce:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4a87d2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a87d5:	48 83 c0 20          	add    rax,0x20
  4a87d9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a87dc:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4a87e0:	48 89 d7             	mov    rdi,rdx
  4a87e3:	ff d0                	call   rax
  4a87e5:	89 c3                	mov    ebx,eax
  4a87e7:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4a87eb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a87ee:	48 83 c0 18          	add    rax,0x18
  4a87f2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a87f5:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4a87f9:	48 89 d7             	mov    rdi,rdx
  4a87fc:	ff d0                	call   rax
  4a87fe:	48 89 c2             	mov    rdx,rax
  4a8801:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  4a8808:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  4a880b:	4d 89 e0             	mov    r8,r12
  4a880e:	89 d9                	mov    ecx,ebx
  4a8810:	89 c6                	mov    esi,eax
  4a8812:	bf 00 00 00 00       	mov    edi,0x0
  4a8817:	e8 28 ea ff ff       	call   4a7244
  4a881c:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  4a881f:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  4a8823:	7f 0c                	jg     4a8831
  4a8825:	c7 45 c8 ff ff ff ff 	mov    DWORD PTR [rbp-0x38],0xffffffff
  4a882c:	e9 e7 00 00 00       	jmp    4a8918
  4a8831:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  4a8838:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4a883c:	48 89 10             	mov    QWORD PTR [rax],rdx
  4a883f:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  4a8846:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a8849:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a884c:	48 83 c0 08          	add    rax,0x8
  4a8850:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a8853:	48 8b 95 60 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa0]
  4a885a:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  4a885d:	48 89 d7             	mov    rdi,rdx
  4a8860:	ff d0                	call   rax
  4a8862:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  4a8869:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  4a886d:	48 85 c0             	test   rax,rax
  4a8870:	0f 84 98 00 00 00    	je     4a890e
  4a8876:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  4a887d:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  4a8881:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  4a8888:	48 8d 48 1c          	lea    rcx,[rax+0x1c]
  4a888c:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  4a8890:	74 0a                	je     4a889c
  4a8892:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4a8896:	48 83 c0 04          	add    rax,0x4
  4a889a:	eb 08                	jmp    4a88a4
  4a889c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4a88a0:	48 83 c0 02          	add    rax,0x2
  4a88a4:	48 89 ce             	mov    rsi,rcx
  4a88a7:	48 89 c7             	mov    rdi,rax
  4a88aa:	ff d2                	call   rdx
  4a88ac:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  4a88af:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  4a88b3:	74 59                	je     4a890e
  4a88b5:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  4a88bc:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  4a88bf:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  4a88c3:	74 0d                	je     4a88d2
  4a88c5:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4a88c9:	0f b6 40 04          	movzx  eax,BYTE PTR [rax+0x4]
  4a88cd:	0f b6 c0             	movzx  eax,al
  4a88d0:	eb 0b                	jmp    4a88dd
  4a88d2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4a88d6:	0f b6 40 02          	movzx  eax,BYTE PTR [rax+0x2]
  4a88da:	0f b6 c0             	movzx  eax,al
  4a88dd:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  4a88e4:	41 89 c8             	mov    r8d,ecx
  4a88e7:	89 c1                	mov    ecx,eax
  4a88e9:	48 8d 35 38 49 eb 00 	lea    rsi,[rip+0xeb4938]        # 135d228
  4a88f0:	bf 03 00 00 00       	mov    edi,0x3
  4a88f5:	b8 00 00 00 00       	mov    eax,0x0
  4a88fa:	e8 9d 79 ab 00       	call   f6029c
  4a88ff:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  4a8903:	74 09                	je     4a890e
  4a8905:	c7 45 c8 fd ff ff ff 	mov    DWORD PTR [rbp-0x38],0xfffffffd
  4a890c:	eb 0a                	jmp    4a8918
  4a890e:	c7 45 c8 01 00 00 00 	mov    DWORD PTR [rbp-0x38],0x1
  4a8915:	eb 01                	jmp    4a8918
  4a8917:	90                   	nop
  4a8918:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  4a891d:	74 1f                	je     4a893e
  4a891f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4a8923:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a8926:	48 83 c0 10          	add    rax,0x10
  4a892a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a892d:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4a8931:	48 89 d7             	mov    rdi,rdx
  4a8934:	ff d0                	call   rax
  4a8936:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  4a893d:	00 
  4a893e:	83 7d c8 01          	cmp    DWORD PTR [rbp-0x38],0x1
  4a8942:	74 0d                	je     4a8951
  4a8944:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  4a894b:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  4a894e:	89 50 1c             	mov    DWORD PTR [rax+0x1c],edx
  4a8951:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  4a8954:	48 81 c4 90 00 00 00 	add    rsp,0x90
  4a895b:	5b                   	pop    rbx
  4a895c:	41 5c                	pop    r12
  4a895e:	c9                   	leave
  4a895f:	c3                   	ret
