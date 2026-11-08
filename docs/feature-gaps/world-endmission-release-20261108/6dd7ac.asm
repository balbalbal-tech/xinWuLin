  6dd7ac:	55                   	push   rbp
  6dd7ad:	48 89 e5             	mov    rbp,rsp
  6dd7b0:	41 54                	push   r12
  6dd7b2:	53                   	push   rbx
  6dd7b3:	48 81 ec 40 01 00 00 	sub    rsp,0x140
  6dd7ba:	48 89 bd b8 fe ff ff 	mov    QWORD PTR [rbp-0x148],rdi
  6dd7c1:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  6dd7c8:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  6dd7cb:	83 f8 ff             	cmp    eax,0xffffffff
  6dd7ce:	0f 84 e0 01 00 00    	je     6dd9b4
  6dd7d4:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  6dd7db:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  6dd7de:	83 f8 ff             	cmp    eax,0xffffffff
  6dd7e1:	0f 84 d0 01 00 00    	je     6dd9b7
  6dd7e7:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  6dd7ee:	e9 08 01 00 00       	jmp    6dd8fb
  6dd7f3:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  6dd7fa:	48 05 c0 00 00 00    	add    rax,0xc0
  6dd800:	be 01 00 00 00       	mov    esi,0x1
  6dd805:	48 89 c7             	mov    rdi,rax
  6dd808:	e8 d1 72 00 00       	call   6e4ade
  6dd80d:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  6dd811:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6dd815:	48 89 c7             	mov    rdi,rax
  6dd818:	e8 1f 1d 10 00       	call   7df53c
  6dd81d:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  6dd820:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  6dd825:	0f 84 d0 00 00 00    	je     6dd8fb
  6dd82b:	48 8b 05 66 c7 7a 01 	mov    rax,QWORD PTR [rip+0x17ac766]        # 1e89f98
  6dd832:	48 89 c7             	mov    rdi,rax
  6dd835:	e8 0c d3 dd ff       	call   4bab46
  6dd83a:	48 89 c3             	mov    rbx,rax
  6dd83d:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  6dd840:	48 83 c0 38          	add    rax,0x38
  6dd844:	4c 8b 20             	mov    r12,QWORD PTR [rax]
  6dd847:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6dd84b:	48 89 c7             	mov    rdi,rax
  6dd84e:	e8 e9 1c 10 00       	call   7df53c
  6dd853:	83 c0 01             	add    eax,0x1
  6dd856:	48 8d 95 c0 fe ff ff 	lea    rdx,[rbp-0x140]
  6dd85d:	41 b9 04 01 00 00    	mov    r9d,0x104
  6dd863:	49 89 d0             	mov    r8,rdx
  6dd866:	48 8d 0d c3 21 cf 00 	lea    rcx,[rip+0xcf21c3]        # 13cfa30
  6dd86d:	ba 02 00 00 00       	mov    edx,0x2
  6dd872:	89 c6                	mov    esi,eax
  6dd874:	48 89 df             	mov    rdi,rbx
  6dd877:	41 ff d4             	call   r12
  6dd87a:	0f b6 85 c0 fe ff ff 	movzx  eax,BYTE PTR [rbp-0x140]
  6dd881:	84 c0                	test   al,al
  6dd883:	74 4a                	je     6dd8cf
  6dd885:	48 8d 9d c0 fe ff ff 	lea    rbx,[rbp-0x140]
  6dd88c:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6dd890:	b9 00 00 00 00       	mov    ecx,0x0
  6dd895:	48 8d 15 ea 23 cf 00 	lea    rdx,[rip+0xcf23ea]        # 13cfc86
  6dd89c:	48 89 de             	mov    rsi,rbx
  6dd89f:	48 89 c7             	mov    rdi,rax
  6dd8a2:	e8 bd 0e 10 00       	call   7de764
  6dd8a7:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  6dd8ae:	48 05 c0 00 00 00    	add    rax,0xc0
  6dd8b4:	be 01 00 00 00       	mov    esi,0x1
  6dd8b9:	48 89 c7             	mov    rdi,rax
  6dd8bc:	e8 1d 72 00 00       	call   6e4ade
  6dd8c1:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6dd8c5:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6dd8c9:	48 3b 45 d0          	cmp    rax,QWORD PTR [rbp-0x30]
  6dd8cd:	75 2b                	jne    6dd8fa
  6dd8cf:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6dd8d3:	48 89 c7             	mov    rdi,rax
  6dd8d6:	e8 23 21 10 00       	call   7df9fe
  6dd8db:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  6dd8e2:	48 8d 90 c0 00 00 00 	lea    rdx,[rax+0xc0]
  6dd8e9:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6dd8ed:	48 89 c6             	mov    rsi,rax
  6dd8f0:	48 89 d7             	mov    rdi,rdx
  6dd8f3:	e8 22 72 00 00       	call   6e4b1a
  6dd8f8:	eb 01                	jmp    6dd8fb
  6dd8fa:	90                   	nop
  6dd8fb:	8b 5d cc             	mov    ebx,DWORD PTR [rbp-0x34]
  6dd8fe:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  6dd905:	48 05 c0 00 00 00    	add    rax,0xc0
  6dd90b:	48 89 c7             	mov    rdi,rax
  6dd90e:	e8 c5 96 e1 ff       	call   4f6fd8
  6dd913:	39 c3                	cmp    ebx,eax
  6dd915:	0f 92 c0             	setb   al
  6dd918:	84 c0                	test   al,al
  6dd91a:	0f 85 d3 fe ff ff    	jne    6dd7f3
  6dd920:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  6dd927:	eb 27                	jmp    6dd950
  6dd929:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  6dd930:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6dd934:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  6dd937:	48 98                	cdqe
  6dd939:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6dd940:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6dd944:	48 89 c7             	mov    rdi,rax
  6dd947:	e8 d2 42 ff ff       	call   6d1c1e
  6dd94c:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  6dd950:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  6dd957:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  6dd95a:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  6dd95d:	0f 9f c0             	setg   al
  6dd960:	84 c0                	test   al,al
  6dd962:	75 c5                	jne    6dd929
  6dd964:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  6dd96b:	48 83 c0 38          	add    rax,0x38
  6dd96f:	48 89 c7             	mov    rdi,rax
  6dd972:	e8 5d 21 01 00       	call   6efad4
  6dd977:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  6dd97e:	c7 40 08 ff ff ff ff 	mov    DWORD PTR [rax+0x8],0xffffffff
  6dd985:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  6dd98c:	c7 40 0c ff ff ff ff 	mov    DWORD PTR [rax+0xc],0xffffffff
  6dd993:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  6dd99a:	c7 40 10 ff ff ff ff 	mov    DWORD PTR [rax+0x10],0xffffffff
  6dd9a1:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  6dd9a8:	c7 80 b8 0a 00 00 00 	mov    DWORD PTR [rax+0xab8],0x0
  6dd9af:	00 00 00 
  6dd9b2:	eb 04                	jmp    6dd9b8
  6dd9b4:	90                   	nop
  6dd9b5:	eb 01                	jmp    6dd9b8
  6dd9b7:	90                   	nop
  6dd9b8:	48 81 c4 40 01 00 00 	add    rsp,0x140
  6dd9bf:	5b                   	pop    rbx
  6dd9c0:	41 5c                	pop    r12
  6dd9c2:	c9                   	leave
  6dd9c3:	c3                   	ret
