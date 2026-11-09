  60c60c:	55                   	push   rbp
  60c60d:	48 89 e5             	mov    rbp,rsp
  60c610:	53                   	push   rbx
  60c611:	48 81 ec b8 00 00 00 	sub    rsp,0xb8
  60c618:	48 89 bd 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],rdi
  60c61f:	89 b5 74 ff ff ff    	mov    DWORD PTR [rbp-0x8c],esi
  60c625:	48 89 95 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rdx
  60c62c:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  60c633:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  60c63a:	48 89 c7             	mov    rdi,rax
  60c63d:	e8 66 5d ee ff       	call   4f23a8
  60c642:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  60c646:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60c64d:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60c654:	48 89 c7             	mov    rdi,rax
  60c657:	e8 38 35 ff ff       	call   5ffb94
  60c65c:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  60c660:	e9 7d 03 00 00       	jmp    60c9e2
  60c665:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c669:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c66c:	85 c0                	test   eax,eax
  60c66e:	75 15                	jne    60c685
  60c670:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c674:	48 89 c7             	mov    rdi,rax
  60c677:	e8 90 5c ee ff       	call   4f230c
  60c67c:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  60c680:	e9 5d 03 00 00       	jmp    60c9e2
  60c685:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c689:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  60c68c:	8b 85 74 ff ff ff    	mov    eax,DWORD PTR [rbp-0x8c]
  60c692:	39 c2                	cmp    edx,eax
  60c694:	74 79                	je     60c70f
  60c696:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c69a:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c69d:	89 c6                	mov    esi,eax
  60c69f:	48 8b 05 7a 12 88 01 	mov    rax,QWORD PTR [rip+0x188127a]        # 1e8d920
  60c6a6:	48 89 c7             	mov    rdi,rax
  60c6a9:	e8 60 ad fc ff       	call   5d740e
  60c6ae:	85 c0                	test   eax,eax
  60c6b0:	74 64                	je     60c716
  60c6b2:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c6b6:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c6b9:	89 c6                	mov    esi,eax
  60c6bb:	48 8b 05 5e 12 88 01 	mov    rax,QWORD PTR [rip+0x188125e]        # 1e8d920
  60c6c2:	48 89 c7             	mov    rdi,rax
  60c6c5:	e8 10 a0 00 00       	call   6166da
  60c6ca:	3b 85 74 ff ff ff    	cmp    eax,DWORD PTR [rbp-0x8c]
  60c6d0:	74 3d                	je     60c70f
  60c6d2:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c6d6:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c6d9:	89 c6                	mov    esi,eax
  60c6db:	48 8b 05 3e 12 88 01 	mov    rax,QWORD PTR [rip+0x188123e]        # 1e8d920
  60c6e2:	48 89 c7             	mov    rdi,rax
  60c6e5:	e8 66 ab fc ff       	call   5d7250
  60c6ea:	83 f8 0a             	cmp    eax,0xa
  60c6ed:	75 27                	jne    60c716
  60c6ef:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c6f3:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c6f6:	89 c6                	mov    esi,eax
  60c6f8:	48 8b 05 21 12 88 01 	mov    rax,QWORD PTR [rip+0x1881221]        # 1e8d920
  60c6ff:	48 89 c7             	mov    rdi,rax
  60c702:	e8 95 ac fc ff       	call   5d739c
  60c707:	3b 85 74 ff ff ff    	cmp    eax,DWORD PTR [rbp-0x8c]
  60c70d:	75 07                	jne    60c716
  60c70f:	b8 01 00 00 00       	mov    eax,0x1
  60c714:	eb 05                	jmp    60c71b
  60c716:	b8 00 00 00 00       	mov    eax,0x0
  60c71b:	84 c0                	test   al,al
  60c71d:	0f 84 af 02 00 00    	je     60c9d2
  60c723:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c727:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c72a:	89 c6                	mov    esi,eax
  60c72c:	48 8b 05 ed 11 88 01 	mov    rax,QWORD PTR [rip+0x18811ed]        # 1e8d920
  60c733:	48 89 c7             	mov    rdi,rax
  60c736:	e8 15 ab fc ff       	call   5d7250
  60c73b:	83 f8 19             	cmp    eax,0x19
  60c73e:	75 0e                	jne    60c74e
  60c740:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  60c745:	74 07                	je     60c74e
  60c747:	b8 01 00 00 00       	mov    eax,0x1
  60c74c:	eb 05                	jmp    60c753
  60c74e:	b8 00 00 00 00       	mov    eax,0x0
  60c753:	84 c0                	test   al,al
  60c755:	0f 84 bd 00 00 00    	je     60c818
  60c75b:	48 c7 45 a0 00 00 00 	mov    QWORD PTR [rbp-0x60],0x0
  60c762:	00 
  60c763:	48 c7 45 a8 00 00 00 	mov    QWORD PTR [rbp-0x58],0x0
  60c76a:	00 
  60c76b:	48 c7 45 b0 00 00 00 	mov    QWORD PTR [rbp-0x50],0x0
  60c772:	00 
  60c773:	48 c7 45 b8 00 00 00 	mov    QWORD PTR [rbp-0x48],0x0
  60c77a:	00 
  60c77b:	48 c7 45 80 00 00 00 	mov    QWORD PTR [rbp-0x80],0x0
  60c782:	00 
  60c783:	48 c7 45 88 00 00 00 	mov    QWORD PTR [rbp-0x78],0x0
  60c78a:	00 
  60c78b:	48 c7 45 90 00 00 00 	mov    QWORD PTR [rbp-0x70],0x0
  60c792:	00 
  60c793:	48 c7 45 98 00 00 00 	mov    QWORD PTR [rbp-0x68],0x0
  60c79a:	00 
  60c79b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c79f:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c7a2:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  60c7a6:	89 c6                	mov    esi,eax
  60c7a8:	48 8b 05 71 11 88 01 	mov    rax,QWORD PTR [rip+0x1881171]        # 1e8d920
  60c7af:	48 89 c7             	mov    rdi,rax
  60c7b2:	e8 97 9e 00 00       	call   61664e
  60c7b7:	85 c0                	test   eax,eax
  60c7b9:	0f 95 c0             	setne  al
  60c7bc:	84 c0                	test   al,al
  60c7be:	74 58                	je     60c818
  60c7c0:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c7c4:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  60c7c7:	48 8b 05 f2 09 88 01 	mov    rax,QWORD PTR [rip+0x18809f2]        # 1e8d1c0
  60c7ce:	48 8d 98 00 39 02 00 	lea    rbx,[rax+0x23900]
  60c7d5:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
  60c7d9:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  60c7dd:	48 89 de             	mov    rsi,rbx
  60c7e0:	48 89 c7             	mov    rdi,rax
  60c7e3:	b8 00 00 00 00       	mov    eax,0x0
  60c7e8:	e8 cb f7 e3 ff       	call   44bfb8
  60c7ed:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60c7f1:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  60c7f7:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  60c7fb:	48 89 d1             	mov    rcx,rdx
  60c7fe:	ba 3b 00 00 00       	mov    edx,0x3b
  60c803:	89 c6                	mov    esi,eax
  60c805:	48 8b 05 dc 01 88 01 	mov    rax,QWORD PTR [rip+0x18801dc]        # 1e8c9e8
  60c80c:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  60c813:	e8 42 1a 04 00       	call   64e25a
  60c818:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  60c81d:	0f 84 c7 00 00 00    	je     60c8ea
  60c823:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  60c82a:	e9 8c 00 00 00       	jmp    60c8bb
  60c82f:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  60c832:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60c839:	48 63 d2             	movsxd rdx,edx
  60c83c:	48 81 c2 c8 02 00 00 	add    rdx,0x2c8
  60c843:	8b 54 90 08          	mov    edx,DWORD PTR [rax+rdx*4+0x8]
  60c847:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c84b:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c84e:	39 c2                	cmp    edx,eax
  60c850:	75 65                	jne    60c8b7
  60c852:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  60c855:	48 98                	cdqe
  60c857:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  60c85e:	00 
  60c85f:	48 8d 05 5a 19 d9 00 	lea    rax,[rip+0xd9195a]        # 139e1c0
  60c866:	8b 14 02             	mov    edx,DWORD PTR [rdx+rax*1]
  60c869:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60c86d:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  60c874:	41 b9 00 00 00 00    	mov    r9d,0x0
  60c87a:	41 b8 00 00 00 00    	mov    r8d,0x0
  60c880:	b9 00 00 00 00       	mov    ecx,0x0
  60c885:	48 89 c6             	mov    rsi,rax
  60c888:	48 8b 05 59 01 88 01 	mov    rax,QWORD PTR [rip+0x1880159]        # 1e8c9e8
  60c88f:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  60c896:	e8 c5 fc 03 00       	call   64c560
  60c89b:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  60c89e:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60c8a5:	48 63 d2             	movsxd rdx,edx
  60c8a8:	48 81 c2 c8 02 00 00 	add    rdx,0x2c8
  60c8af:	c7 44 90 08 00 00 00 	mov    DWORD PTR [rax+rdx*4+0x8],0x0
  60c8b6:	00 
  60c8b7:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  60c8bb:	83 7d ec 09          	cmp    DWORD PTR [rbp-0x14],0x9
  60c8bf:	0f 9e c0             	setle  al
  60c8c2:	84 c0                	test   al,al
  60c8c4:	0f 85 65 ff ff ff    	jne    60c82f
  60c8ca:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c8ce:	48 8d 50 18          	lea    rdx,[rax+0x18]
  60c8d2:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60c8d9:	48 05 f8 0a 00 00    	add    rax,0xaf8
  60c8df:	48 89 d6             	mov    rsi,rdx
  60c8e2:	48 89 c7             	mov    rdi,rax
  60c8e5:	e8 44 a6 00 00       	call   616f2e
  60c8ea:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  60c8f1:	00 
  60c8f2:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c8f6:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c8f9:	89 c2                	mov    edx,eax
  60c8fb:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60c902:	89 d6                	mov    esi,edx
  60c904:	48 89 c7             	mov    rdi,rax
  60c907:	e8 2a 22 00 00       	call   60eb36
  60c90c:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c910:	0f b6 40 36          	movzx  eax,BYTE PTR [rax+0x36]
  60c914:	84 c0                	test   al,al
  60c916:	74 6f                	je     60c987
  60c918:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c91c:	c6 40 36 00          	mov    BYTE PTR [rax+0x36],0x0
  60c920:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c924:	8b 70 38             	mov    esi,DWORD PTR [rax+0x38]
  60c927:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c92b:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c92e:	89 c1                	mov    ecx,eax
  60c930:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c934:	0f b6 40 34          	movzx  eax,BYTE PTR [rax+0x34]
  60c938:	0f be d0             	movsx  edx,al
  60c93b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c93f:	48 8d 58 3c          	lea    rbx,[rax+0x3c]
  60c943:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60c94a:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60c951:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  60c958:	00 
  60c959:	48 c7 44 24 08 00 00 	mov    QWORD PTR [rsp+0x8],0x0
  60c960:	00 00 
  60c962:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  60c969:	41 89 f1             	mov    r9d,esi
  60c96c:	41 89 c8             	mov    r8d,ecx
  60c96f:	89 d1                	mov    ecx,edx
  60c971:	48 89 da             	mov    rdx,rbx
  60c974:	48 89 c6             	mov    rsi,rax
  60c977:	48 8b 05 6a 00 88 01 	mov    rax,QWORD PTR [rip+0x188006a]        # 1e8c9e8
  60c97e:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60c982:	e8 77 42 10 00       	call   710bfe
  60c987:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c98b:	48 89 c7             	mov    rdi,rax
  60c98e:	e8 79 59 ee ff       	call   4f230c
  60c993:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  60c997:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c99b:	48 89 c7             	mov    rdi,rax
  60c99e:	e8 a1 59 ee ff       	call   4f2344
  60c9a3:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  60c9a8:	74 17                	je     60c9c1
  60c9aa:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c9ae:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60c9b1:	48 83 c0 08          	add    rax,0x8
  60c9b5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60c9b8:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  60c9bc:	48 89 d7             	mov    rdi,rdx
  60c9bf:	ff d0                	call   rax
  60c9c1:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  60c9c5:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  60c9c9:	c7 45 cc 01 00 00 00 	mov    DWORD PTR [rbp-0x34],0x1
  60c9d0:	eb 10                	jmp    60c9e2
  60c9d2:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c9d6:	48 89 c7             	mov    rdi,rax
  60c9d9:	e8 2e 59 ee ff       	call   4f230c
  60c9de:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  60c9e2:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  60c9e7:	0f 95 c0             	setne  al
  60c9ea:	84 c0                	test   al,al
  60c9ec:	0f 85 73 fc ff ff    	jne    60c665
  60c9f2:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  60c9f5:	48 81 c4 b8 00 00 00 	add    rsp,0xb8
  60c9fc:	5b                   	pop    rbx
  60c9fd:	c9                   	leave
  60c9fe:	c3                   	ret
