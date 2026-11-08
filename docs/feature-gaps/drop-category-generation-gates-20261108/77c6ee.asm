  77c6ee:	55                   	push   rbp
  77c6ef:	48 89 e5             	mov    rbp,rsp
  77c6f2:	53                   	push   rbx
  77c6f3:	48 83 ec 68          	sub    rsp,0x68
  77c6f7:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  77c6fb:	48 89 75 a0          	mov    QWORD PTR [rbp-0x60],rsi
  77c6ff:	89 55 9c             	mov    DWORD PTR [rbp-0x64],edx
  77c702:	f2 0f 2a 45 9c       	cvtsi2sd xmm0,DWORD PTR [rbp-0x64]
  77c707:	f2 0f 11 45 b0       	movsd  QWORD PTR [rbp-0x50],xmm0
  77c70c:	48 83 7d a0 00       	cmp    QWORD PTR [rbp-0x60],0x0
  77c711:	74 11                	je     77c724
  77c713:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  77c717:	48 89 c7             	mov    rdi,rax
  77c71a:	e8 67 08 fd ff       	call   74cf86
  77c71f:	83 f8 0e             	cmp    eax,0xe
  77c722:	7e 07                	jle    77c72b
  77c724:	b8 01 00 00 00       	mov    eax,0x1
  77c729:	eb 05                	jmp    77c730
  77c72b:	b8 00 00 00 00       	mov    eax,0x0
  77c730:	84 c0                	test   al,al
  77c732:	74 0e                	je     77c742
  77c734:	f2 0f 10 45 b0       	movsd  xmm0,QWORD PTR [rbp-0x50]
  77c739:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  77c73d:	e9 90 02 00 00       	jmp    77c9d2
  77c742:	c7 45 b8 05 00 00 00 	mov    DWORD PTR [rbp-0x48],0x5
  77c749:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  77c74d:	48 89 c7             	mov    rdi,rax
  77c750:	e8 f1 09 fd ff       	call   74d146
  77c755:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  77c758:	81 7d bc 00 13 22 52 	cmp    DWORD PTR [rbp-0x44],0x52221300
  77c75f:	0f 86 f5 01 00 00    	jbe    77c95a
  77c765:	c7 45 c0 00 00 00 00 	mov    DWORD PTR [rbp-0x40],0x0
  77c76c:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  77c773:	c7 45 c8 00 00 00 00 	mov    DWORD PTR [rbp-0x38],0x0
  77c77a:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  77c781:	eb 24                	jmp    77c7a7
  77c783:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  77c786:	89 d0                	mov    eax,edx
  77c788:	01 c0                	add    eax,eax
  77c78a:	01 d0                	add    eax,edx
  77c78c:	48 98                	cdqe
  77c78e:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  77c795:	00
  77c796:	48 8d 05 23 13 c7 00 	lea    rax,[rip+0xc71323]        # 13edac0
  77c79d:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  77c7a0:	01 45 c8             	add    DWORD PTR [rbp-0x38],eax
  77c7a3:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  77c7a7:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  77c7aa:	3b 45 b8             	cmp    eax,DWORD PTR [rbp-0x48]
  77c7ad:	0f 9c c0             	setl   al
  77c7b0:	84 c0                	test   al,al
  77c7b2:	75 cf                	jne    77c783
  77c7b4:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  77c7bb:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  77c7be:	89 c7                	mov    edi,eax
  77c7c0:	e8 01 61 7e 00       	call   f628c6
  77c7c5:	83 c0 01             	add    eax,0x1
  77c7c8:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  77c7cb:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  77c7d2:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  77c7d9:	eb 51                	jmp    77c82c
  77c7db:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  77c7de:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  77c7e1:	7e 25                	jle    77c808
  77c7e3:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  77c7e6:	89 d0                	mov    eax,edx
  77c7e8:	01 c0                	add    eax,eax
  77c7ea:	01 d0                	add    eax,edx
  77c7ec:	48 98                	cdqe
  77c7ee:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  77c7f5:	00
  77c7f6:	48 8d 05 c3 12 c7 00 	lea    rax,[rip+0xc712c3]        # 13edac0
  77c7fd:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  77c800:	03 45 d4             	add    eax,DWORD PTR [rbp-0x2c]
  77c803:	3b 45 d0             	cmp    eax,DWORD PTR [rbp-0x30]
  77c806:	7d 33                	jge    77c83b
  77c808:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  77c80b:	89 d0                	mov    eax,edx
  77c80d:	01 c0                	add    eax,eax
  77c80f:	01 d0                	add    eax,edx
  77c811:	48 98                	cdqe
  77c813:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  77c81a:	00
  77c81b:	48 8d 05 9e 12 c7 00 	lea    rax,[rip+0xc7129e]        # 13edac0
  77c822:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  77c825:	01 45 d4             	add    DWORD PTR [rbp-0x2c],eax
  77c828:	83 45 cc 01          	add    DWORD PTR [rbp-0x34],0x1
  77c82c:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  77c82f:	3b 45 b8             	cmp    eax,DWORD PTR [rbp-0x48]
  77c832:	0f 9c c0             	setl   al
  77c835:	84 c0                	test   al,al
  77c837:	75 a2                	jne    77c7db
  77c839:	eb 01                	jmp    77c83c
  77c83b:	90                   	nop
  77c83c:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  77c83f:	89 d0                	mov    eax,edx
  77c841:	01 c0                	add    eax,eax
  77c843:	01 d0                	add    eax,edx
  77c845:	83 c0 01             	add    eax,0x1
  77c848:	48 98                	cdqe
  77c84a:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  77c851:	00
  77c852:	48 8d 05 67 12 c7 00 	lea    rax,[rip+0xc71267]        # 13edac0
  77c859:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  77c85c:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  77c85f:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  77c862:	89 d0                	mov    eax,edx
  77c864:	01 c0                	add    eax,eax
  77c866:	01 d0                	add    eax,edx
  77c868:	83 c0 02             	add    eax,0x2
  77c86b:	48 98                	cdqe
  77c86d:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  77c874:	00
  77c875:	48 8d 05 44 12 c7 00 	lea    rax,[rip+0xc71244]        # 13edac0
  77c87c:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  77c87f:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  77c882:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  77c885:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  77c888:	8d 04 02             	lea    eax,[rdx+rax*1]
  77c88b:	f2 0f 2a c0          	cvtsi2sd xmm0,eax
  77c88f:	f2 0f 10 0d a9 25 c7 	movsd  xmm1,QWORD PTR [rip+0xc725a9]        # 13eee40
  77c896:	00
  77c897:	f2 0f 5e c1          	divsd  xmm0,xmm1
  77c89b:	f2 0f 11 45 d8       	movsd  QWORD PTR [rbp-0x28],xmm0
  77c8a0:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  77c8a3:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  77c8a6:	89 d1                	mov    ecx,edx
  77c8a8:	29 c1                	sub    ecx,eax
  77c8aa:	89 c8                	mov    eax,ecx
  77c8ac:	f2 0f 2a c0          	cvtsi2sd xmm0,eax
  77c8b0:	f2 0f 10 0d 88 25 c7 	movsd  xmm1,QWORD PTR [rip+0xc72588]        # 13eee40
  77c8b7:	00
  77c8b8:	f2 0f 5e c1          	divsd  xmm0,xmm1
  77c8bc:	f2 0f 11 45 e0       	movsd  QWORD PTR [rbp-0x20],xmm0
  77c8c1:	f2 0f 10 45 b0       	movsd  xmm0,QWORD PTR [rbp-0x50]
  77c8c6:	f2 0f 59 45 d8       	mulsd  xmm0,QWORD PTR [rbp-0x28]
  77c8cb:	f2 0f 10 0d 75 25 c7 	movsd  xmm1,QWORD PTR [rip+0xc72575]        # 13eee48
  77c8d2:	00
  77c8d3:	f2 0f 5e c1          	divsd  xmm0,xmm1
  77c8d7:	f2 0f 10 4d b0       	movsd  xmm1,QWORD PTR [rbp-0x50]
  77c8dc:	f2 0f 58 c1          	addsd  xmm0,xmm1
  77c8e0:	f2 0f 11 45 b0       	movsd  QWORD PTR [rbp-0x50],xmm0
  77c8e5:	f2 0f 10 45 b0       	movsd  xmm0,QWORD PTR [rbp-0x50]
  77c8ea:	f2 0f 58 c0          	addsd  xmm0,xmm0
  77c8ee:	f2 0f 59 45 e0       	mulsd  xmm0,QWORD PTR [rbp-0x20]
  77c8f3:	f2 0f 10 0d 4d 25 c7 	movsd  xmm1,QWORD PTR [rip+0xc7254d]        # 13eee48
  77c8fa:	00
  77c8fb:	f2 0f 5e c1          	divsd  xmm0,xmm1
  77c8ff:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  77c903:	83 c0 01             	add    eax,0x1
  77c906:	89 c7                	mov    edi,eax
  77c908:	e8 b9 5f 7e 00       	call   f628c6
  77c90d:	89 c0                	mov    eax,eax
  77c90f:	48 85 c0             	test   rax,rax
  77c912:	78 07                	js     77c91b
  77c914:	f2 48 0f 2a c0       	cvtsi2sd xmm0,rax
  77c919:	eb 15                	jmp    77c930
  77c91b:	48 89 c2             	mov    rdx,rax
  77c91e:	48 d1 ea             	shr    rdx,1
  77c921:	83 e0 01             	and    eax,0x1
  77c924:	48 09 c2             	or     rdx,rax
  77c927:	f2 48 0f 2a c2       	cvtsi2sd xmm0,rdx
  77c92c:	f2 0f 58 c0          	addsd  xmm0,xmm0
  77c930:	f2 0f 10 4d b0       	movsd  xmm1,QWORD PTR [rbp-0x50]
  77c935:	f2 0f 59 4d e0       	mulsd  xmm1,QWORD PTR [rbp-0x20]
  77c93a:	f2 0f 10 15 0e 25 c7 	movsd  xmm2,QWORD PTR [rip+0xc7250e]        # 13eee50
  77c941:	00
  77c942:	f2 0f 5e ca          	divsd  xmm1,xmm2
  77c946:	f2 0f 58 c1          	addsd  xmm0,xmm1
  77c94a:	f2 0f 10 4d b0       	movsd  xmm1,QWORD PTR [rbp-0x50]
  77c94f:	f2 0f 58 c1          	addsd  xmm0,xmm1
  77c953:	f2 0f 11 45 b0       	movsd  QWORD PTR [rbp-0x50],xmm0
  77c958:	eb 6f                	jmp    77c9c9
  77c95a:	8b 4d 9c             	mov    ecx,DWORD PTR [rbp-0x64]
  77c95d:	ba 67 66 66 66       	mov    edx,0x66666667
  77c962:	89 c8                	mov    eax,ecx
  77c964:	f7 ea                	imul   edx
  77c966:	c1 fa 03             	sar    edx,0x3
  77c969:	89 c8                	mov    eax,ecx
  77c96b:	c1 f8 1f             	sar    eax,0x1f
  77c96e:	29 c2                	sub    edx,eax
  77c970:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  77c973:	29 d0                	sub    eax,edx
  77c975:	89 c3                	mov    ebx,eax
  77c977:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  77c97a:	8d 0c 00             	lea    ecx,[rax+rax*1]
  77c97d:	ba 67 66 66 66       	mov    edx,0x66666667
  77c982:	89 c8                	mov    eax,ecx
  77c984:	f7 ea                	imul   edx
  77c986:	c1 fa 03             	sar    edx,0x3
  77c989:	89 c8                	mov    eax,ecx
  77c98b:	c1 f8 1f             	sar    eax,0x1f
  77c98e:	89 d1                	mov    ecx,edx
  77c990:	29 c1                	sub    ecx,eax
  77c992:	89 c8                	mov    eax,ecx
  77c994:	83 c0 01             	add    eax,0x1
  77c997:	89 c7                	mov    edi,eax
  77c999:	e8 28 5f 7e 00       	call   f628c6
  77c99e:	8d 04 03             	lea    eax,[rbx+rax*1]
  77c9a1:	89 c0                	mov    eax,eax
  77c9a3:	48 85 c0             	test   rax,rax
  77c9a6:	78 07                	js     77c9af
  77c9a8:	f2 48 0f 2a c0       	cvtsi2sd xmm0,rax
  77c9ad:	eb 15                	jmp    77c9c4
  77c9af:	48 89 c2             	mov    rdx,rax
  77c9b2:	48 d1 ea             	shr    rdx,1
  77c9b5:	83 e0 01             	and    eax,0x1
  77c9b8:	48 09 c2             	or     rdx,rax
  77c9bb:	f2 48 0f 2a c2       	cvtsi2sd xmm0,rdx
  77c9c0:	f2 0f 58 c0          	addsd  xmm0,xmm0
  77c9c4:	f2 0f 11 45 b0       	movsd  QWORD PTR [rbp-0x50],xmm0
  77c9c9:	f2 0f 10 45 b0       	movsd  xmm0,QWORD PTR [rbp-0x50]
  77c9ce:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  77c9d2:	48 83 c4 68          	add    rsp,0x68
  77c9d6:	5b                   	pop    rbx
  77c9d7:	c9                   	leave
  77c9d8:	c3                   	ret
