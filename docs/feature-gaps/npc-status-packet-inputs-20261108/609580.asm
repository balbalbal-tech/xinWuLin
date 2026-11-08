  609580:	55                   	push   rbp
  609581:	48 89 e5             	mov    rbp,rsp
  609584:	53                   	push   rbx
  609585:	48 83 ec 68          	sub    rsp,0x68
  609589:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  60958d:	c7 45 c0 00 00 00 00 	mov    DWORD PTR [rbp-0x40],0x0
  609594:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  60959b:	c7 45 d4 78 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x78
  6095a2:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6095a6:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  6095ad:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  6095b3:	83 f8 07             	cmp    eax,0x7
  6095b6:	0f 85 03 01 00 00    	jne    6096bf
  6095bc:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6095c0:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  6095c7:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  6095cd:	85 c0                	test   eax,eax
  6095cf:	0f 8e ea 00 00 00    	jle    6096bf
  6095d5:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6095d9:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  6095e0:	8b 80 48 13 00 00    	mov    eax,DWORD PTR [rax+0x1348]
  6095e6:	85 c0                	test   eax,eax
  6095e8:	0f 8e d1 00 00 00    	jle    6096bf
  6095ee:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6095f2:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  6095f9:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  6095ff:	48 8b 05 c2 4e 88 01 	mov    rax,QWORD PTR [rip+0x1884ec2]        # 1e8e4c8
  609606:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  60960d:	89 d6                	mov    esi,edx
  60960f:	48 89 c7             	mov    rdi,rax
  609612:	e8 17 1e eb ff       	call   4bb42e
  609617:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  60961b:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  609620:	74 28                	je     60964a
  609622:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  609626:	48 89 c7             	mov    rdi,rax
  609629:	e8 9c 08 eb ff       	call   4b9eca
  60962e:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  609632:	48 8b 92 90 0a 00 00 	mov    rdx,QWORD PTR [rdx+0xa90]
  609639:	8b 92 ec 00 00 00    	mov    edx,DWORD PTR [rdx+0xec]
  60963f:	39 d0                	cmp    eax,edx
  609641:	75 07                	jne    60964a
  609643:	b8 01 00 00 00       	mov    eax,0x1
  609648:	eb 05                	jmp    60964f
  60964a:	b8 00 00 00 00       	mov    eax,0x0
  60964f:	84 c0                	test   al,al
  609651:	0f 84 94 04 00 00    	je     609aeb
  609657:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60965b:	48 05 c0 01 00 00    	add    rax,0x1c0
  609661:	be 2a 00 00 00       	mov    esi,0x2a
  609666:	48 89 c7             	mov    rdi,rax
  609669:	e8 cc b1 ec ff       	call   4d483a
  60966e:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  609672:	89 82 a8 00 00 00    	mov    DWORD PTR [rdx+0xa8],eax
  609678:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60967c:	48 05 c0 01 00 00    	add    rax,0x1c0
  609682:	be 2d 00 00 00       	mov    esi,0x2d
  609687:	48 89 c7             	mov    rdi,rax
  60968a:	e8 ab b1 ec ff       	call   4d483a
  60968f:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  609693:	89 82 b4 00 00 00    	mov    DWORD PTR [rdx+0xb4],eax
  609699:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60969d:	48 05 c0 01 00 00    	add    rax,0x1c0
  6096a3:	be 9f 00 00 00       	mov    esi,0x9f
  6096a8:	48 89 c7             	mov    rdi,rax
  6096ab:	e8 8a b1 ec ff       	call   4d483a
  6096b0:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  6096b4:	89 82 7c 02 00 00    	mov    DWORD PTR [rdx+0x27c],eax
  6096ba:	e9 33 04 00 00       	jmp    609af2
  6096bf:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6096c3:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  6096ca:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  6096d0:	83 f8 05             	cmp    eax,0x5
  6096d3:	74 35                	je     60970a
  6096d5:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6096d9:	8b 80 b8 00 00 00    	mov    eax,DWORD PTR [rax+0xb8]
  6096df:	6b c0 64             	imul   eax,eax,0x64
  6096e2:	8d 88 10 27 00 00    	lea    ecx,[rax+0x2710]
  6096e8:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  6096ed:	89 c8                	mov    eax,ecx
  6096ef:	f7 ea                	imul   edx
  6096f1:	c1 fa 05             	sar    edx,0x5
  6096f4:	89 c8                	mov    eax,ecx
  6096f6:	c1 f8 1f             	sar    eax,0x1f
  6096f9:	29 c2                	sub    edx,eax
  6096fb:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6096ff:	89 90 b4 00 00 00    	mov    DWORD PTR [rax+0xb4],edx
  609705:	e9 e8 03 00 00       	jmp    609af2
  60970a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60970e:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  609715:	48 89 c7             	mov    rdi,rax
  609718:	e8 77 64 ff ff       	call   5ffb94
  60971d:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  609721:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  609726:	0f 84 c2 03 00 00    	je     609aee
  60972c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  609730:	48 05 a8 03 00 00    	add    rax,0x3a8
  609736:	be 02 00 00 00       	mov    esi,0x2
  60973b:	48 89 c7             	mov    rdi,rax
  60973e:	e8 39 02 16 00       	call   76997c
  609743:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  609746:	83 7d b8 00          	cmp    DWORD PTR [rbp-0x48],0x0
  60974a:	74 54                	je     6097a0
  60974c:	48 8b 05 75 4d 88 01 	mov    rax,QWORD PTR [rip+0x1884d75]        # 1e8e4c8
  609753:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  60975a:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  60975d:	89 d6                	mov    esi,edx
  60975f:	48 89 c7             	mov    rdi,rax
  609762:	e8 19 a7 ee ff       	call   4f3e80
  609767:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  60976b:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  609770:	74 2e                	je     6097a0
  609772:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  609776:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  60977d:	66 85 c0             	test   ax,ax
  609780:	74 1e                	je     6097a0
  609782:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  609786:	0f b6 80 81 05 00 00 	movzx  eax,BYTE PTR [rax+0x581]
  60978d:	84 c0                	test   al,al
  60978f:	74 0f                	je     6097a0
  609791:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  609795:	0f b7 80 84 00 00 00 	movzx  eax,WORD PTR [rax+0x84]
  60979c:	98                   	cwde
  60979d:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6097a0:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6097a4:	8b 50 48             	mov    edx,DWORD PTR [rax+0x48]
  6097a7:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6097ab:	8b 40 50             	mov    eax,DWORD PTR [rax+0x50]
  6097ae:	01 c2                	add    edx,eax
  6097b0:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6097b4:	8b 40 54             	mov    eax,DWORD PTR [rax+0x54]
  6097b7:	01 c2                	add    edx,eax
  6097b9:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6097bd:	8b 40 58             	mov    eax,DWORD PTR [rax+0x58]
  6097c0:	01 c2                	add    edx,eax
  6097c2:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6097c6:	8b 40 4c             	mov    eax,DWORD PTR [rax+0x4c]
  6097c9:	8d 04 02             	lea    eax,[rdx+rax*1]
  6097cc:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  6097cf:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6097d3:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  6097da:	0f b6 80 d4 00 00 00 	movzx  eax,BYTE PTR [rax+0xd4]
  6097e1:	84 c0                	test   al,al
  6097e3:	75 03                	jne    6097e8
  6097e5:	d1 7d b4             	sar    DWORD PTR [rbp-0x4c],1
  6097e8:	f2 0f 2a 45 b4       	cvtsi2sd xmm0,DWORD PTR [rbp-0x4c]
  6097ed:	f2 0f 10 0d 4b 4a d9 	movsd  xmm1,QWORD PTR [rip+0xd94a4b]        # 139e240
  6097f4:	00
  6097f5:	66 0f 28 d0          	movapd xmm2,xmm0
  6097f9:	f2 0f 5e d1          	divsd  xmm2,xmm1
  6097fd:	66 0f 28 ca          	movapd xmm1,xmm2
  609801:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  609805:	8b 50 4c             	mov    edx,DWORD PTR [rax+0x4c]
  609808:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60980c:	8b 80 68 01 00 00    	mov    eax,DWORD PTR [rax+0x168]
  609812:	83 c0 64             	add    eax,0x64
  609815:	89 d1                	mov    ecx,edx
  609817:	0f af c8             	imul   ecx,eax
  60981a:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  60981f:	89 c8                	mov    eax,ecx
  609821:	f7 ea                	imul   edx
  609823:	c1 fa 05             	sar    edx,0x5
  609826:	89 c8                	mov    eax,ecx
  609828:	c1 f8 1f             	sar    eax,0x1f
  60982b:	89 d1                	mov    ecx,edx
  60982d:	29 c1                	sub    ecx,eax
  60982f:	89 c8                	mov    eax,ecx
  609831:	f2 0f 2a c0          	cvtsi2sd xmm0,eax
  609835:	f2 0f 10 15 0b 4a d9 	movsd  xmm2,QWORD PTR [rip+0xd94a0b]        # 139e248
  60983c:	00
  60983d:	f2 0f 5e c2          	divsd  xmm0,xmm2
  609841:	f2 0f 58 c8          	addsd  xmm1,xmm0
  609845:	f2 0f 2a 45 c0       	cvtsi2sd xmm0,DWORD PTR [rbp-0x40]
  60984a:	f2 0f 58 c1          	addsd  xmm0,xmm1
  60984e:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  609852:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  609855:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  609859:	8b 80 ac 00 00 00    	mov    eax,DWORD PTR [rax+0xac]
  60985f:	83 c0 64             	add    eax,0x64
  609862:	89 c1                	mov    ecx,eax
  609864:	0f af 4d ac          	imul   ecx,DWORD PTR [rbp-0x54]
  609868:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  60986d:	89 c8                	mov    eax,ecx
  60986f:	f7 ea                	imul   edx
  609871:	c1 fa 05             	sar    edx,0x5
  609874:	89 c8                	mov    eax,ecx
  609876:	c1 f8 1f             	sar    eax,0x1f
  609879:	29 c2                	sub    edx,eax
  60987b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60987f:	8b 80 b0 00 00 00    	mov    eax,DWORD PTR [rax+0xb0]
  609885:	8d 04 02             	lea    eax,[rdx+rax*1]
  609888:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  60988b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60988f:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  609896:	be 02 00 00 00       	mov    esi,0x2
  60989b:	48 89 c7             	mov    rdi,rax
  60989e:	e8 3f b0 ec ff       	call   4d48e2
  6098a3:	85 c0                	test   eax,eax
  6098a5:	0f 95 c0             	setne  al
  6098a8:	84 c0                	test   al,al
  6098aa:	74 0d                	je     6098b9
  6098ac:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6098b0:	8b 80 08 06 00 00    	mov    eax,DWORD PTR [rax+0x608]
  6098b6:	01 45 ac             	add    DWORD PTR [rbp-0x54],eax
  6098b9:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6098bd:	48 05 a8 03 00 00    	add    rax,0x3a8
  6098c3:	be 0a 00 00 00       	mov    esi,0xa
  6098c8:	48 89 c7             	mov    rdi,rax
  6098cb:	e8 ac 00 16 00       	call   76997c
  6098d0:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  6098d3:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  6098d7:	7e 3f                	jle    609918
  6098d9:	48 8b 05 e8 4b 88 01 	mov    rax,QWORD PTR [rip+0x1884be8]        # 1e8e4c8
  6098e0:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  6098e7:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  6098ea:	89 d6                	mov    esi,edx
  6098ec:	48 89 c7             	mov    rdi,rax
  6098ef:	e8 8c a5 ee ff       	call   4f3e80
  6098f4:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6098f8:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  6098fd:	74 19                	je     609918
  6098ff:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  609903:	8b 90 0c 06 00 00    	mov    edx,DWORD PTR [rax+0x60c]
  609909:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60990d:	0f b7 40 74          	movzx  eax,WORD PTR [rax+0x74]
  609911:	98                   	cwde
  609912:	0f af c2             	imul   eax,edx
  609915:	01 45 ac             	add    DWORD PTR [rbp-0x54],eax
  609918:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60991c:	8b 50 4c             	mov    edx,DWORD PTR [rax+0x4c]
  60991f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  609923:	8b 80 60 01 00 00    	mov    eax,DWORD PTR [rax+0x160]
  609929:	83 c0 64             	add    eax,0x64
  60992c:	89 d1                	mov    ecx,edx
  60992e:	0f af c8             	imul   ecx,eax
  609931:	ba d3 4d 62 10       	mov    edx,0x10624dd3
  609936:	89 c8                	mov    eax,ecx
  609938:	f7 ea                	imul   edx
  60993a:	c1 fa 05             	sar    edx,0x5
  60993d:	89 c8                	mov    eax,ecx
  60993f:	c1 f8 1f             	sar    eax,0x1f
  609942:	89 d1                	mov    ecx,edx
  609944:	29 c1                	sub    ecx,eax
  609946:	89 c8                	mov    eax,ecx
  609948:	89 c3                	mov    ebx,eax
  60994a:	03 5d d4             	add    ebx,DWORD PTR [rbp-0x2c]
  60994d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  609951:	8b 48 58             	mov    ecx,DWORD PTR [rax+0x58]
  609954:	ba 93 24 49 92       	mov    edx,0x92492493
  609959:	89 c8                	mov    eax,ecx
  60995b:	f7 ea                	imul   edx
  60995d:	8d 04 0a             	lea    eax,[rdx+rcx*1]
  609960:	89 c2                	mov    edx,eax
  609962:	c1 fa 02             	sar    edx,0x2
  609965:	89 c8                	mov    eax,ecx
  609967:	c1 f8 1f             	sar    eax,0x1f
  60996a:	89 d1                	mov    ecx,edx
  60996c:	29 c1                	sub    ecx,eax
  60996e:	89 c8                	mov    eax,ecx
  609970:	8d 04 03             	lea    eax,[rbx+rax*1]
  609973:	6b c8 64             	imul   ecx,eax,0x64
  609976:	ba 89 88 88 88       	mov    edx,0x88888889
  60997b:	89 c8                	mov    eax,ecx
  60997d:	f7 ea                	imul   edx
  60997f:	8d 04 0a             	lea    eax,[rdx+rcx*1]
  609982:	89 c2                	mov    edx,eax
  609984:	c1 fa 06             	sar    edx,0x6
  609987:	89 c8                	mov    eax,ecx
  609989:	c1 f8 1f             	sar    eax,0x1f
  60998c:	89 d1                	mov    ecx,edx
  60998e:	29 c1                	sub    ecx,eax
  609990:	89 c8                	mov    eax,ecx
  609992:	89 45 a8             	mov    DWORD PTR [rbp-0x58],eax
  609995:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  609999:	8b 90 bc 00 00 00    	mov    edx,DWORD PTR [rax+0xbc]
  60999f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6099a3:	8b 80 20 02 00 00    	mov    eax,DWORD PTR [rax+0x220]
  6099a9:	39 c2                	cmp    edx,eax
  6099ab:	7e 1d                	jle    6099ca
  6099ad:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6099b1:	8b 90 bc 00 00 00    	mov    edx,DWORD PTR [rax+0xbc]
  6099b7:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6099bb:	8b 80 20 02 00 00    	mov    eax,DWORD PTR [rax+0x220]
  6099c1:	89 d1                	mov    ecx,edx
  6099c3:	29 c1                	sub    ecx,eax
  6099c5:	89 c8                	mov    eax,ecx
  6099c7:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  6099ca:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6099ce:	8b 80 b8 00 00 00    	mov    eax,DWORD PTR [rax+0xb8]
  6099d4:	83 c0 64             	add    eax,0x64
  6099d7:	2b 45 c4             	sub    eax,DWORD PTR [rbp-0x3c]
  6099da:	89 c1                	mov    ecx,eax
  6099dc:	0f af 4d a8          	imul   ecx,DWORD PTR [rbp-0x58]
  6099e0:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  6099e5:	89 c8                	mov    eax,ecx
  6099e7:	f7 ea                	imul   edx
  6099e9:	c1 fa 05             	sar    edx,0x5
  6099ec:	89 c8                	mov    eax,ecx
  6099ee:	c1 f8 1f             	sar    eax,0x1f
  6099f1:	89 d1                	mov    ecx,edx
  6099f3:	29 c1                	sub    ecx,eax
  6099f5:	89 c8                	mov    eax,ecx
  6099f7:	89 45 a8             	mov    DWORD PTR [rbp-0x58],eax
  6099fa:	81 7d a8 fa 00 00 00 	cmp    DWORD PTR [rbp-0x58],0xfa
  609a01:	7e 07                	jle    609a0a
  609a03:	c7 45 a8 fa 00 00 00 	mov    DWORD PTR [rbp-0x58],0xfa
  609a0a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  609a0e:	8b 48 58             	mov    ecx,DWORD PTR [rax+0x58]
  609a11:	ba 67 66 66 66       	mov    edx,0x66666667
  609a16:	89 c8                	mov    eax,ecx
  609a18:	f7 ea                	imul   edx
  609a1a:	c1 fa 02             	sar    edx,0x2
  609a1d:	89 c8                	mov    eax,ecx
  609a1f:	c1 f8 1f             	sar    eax,0x1f
  609a22:	29 c2                	sub    edx,eax
  609a24:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  609a28:	8b 80 70 01 00 00    	mov    eax,DWORD PTR [rax+0x170]
  609a2e:	83 c0 64             	add    eax,0x64
  609a31:	89 d1                	mov    ecx,edx
  609a33:	0f af c8             	imul   ecx,eax
  609a36:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  609a3b:	89 c8                	mov    eax,ecx
  609a3d:	f7 ea                	imul   edx
  609a3f:	c1 fa 05             	sar    edx,0x5
  609a42:	89 c8                	mov    eax,ecx
  609a44:	c1 f8 1f             	sar    eax,0x1f
  609a47:	89 d1                	mov    ecx,edx
  609a49:	29 c1                	sub    ecx,eax
  609a4b:	89 c8                	mov    eax,ecx
  609a4d:	8d 50 01             	lea    edx,[rax+0x1]
  609a50:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  609a54:	8b 80 a4 03 00 00    	mov    eax,DWORD PTR [rax+0x3a4]
  609a5a:	8d 04 02             	lea    eax,[rdx+rax*1]
  609a5d:	89 45 b0             	mov    DWORD PTR [rbp-0x50],eax
  609a60:	83 7d ac 00          	cmp    DWORD PTR [rbp-0x54],0x0
  609a64:	7f 07                	jg     609a6d
  609a66:	c7 45 ac 01 00 00 00 	mov    DWORD PTR [rbp-0x54],0x1
  609a6d:	83 7d a8 00          	cmp    DWORD PTR [rbp-0x58],0x0
  609a71:	7f 07                	jg     609a7a
  609a73:	c7 45 a8 01 00 00 00 	mov    DWORD PTR [rbp-0x58],0x1
  609a7a:	83 7d b0 00          	cmp    DWORD PTR [rbp-0x50],0x0
  609a7e:	79 07                	jns    609a87
  609a80:	c7 45 b0 00 00 00 00 	mov    DWORD PTR [rbp-0x50],0x0
  609a87:	83 7d b0 64          	cmp    DWORD PTR [rbp-0x50],0x64
  609a8b:	7e 07                	jle    609a94
  609a8d:	c7 45 b0 64 00 00 00 	mov    DWORD PTR [rbp-0x50],0x64
  609a94:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  609a98:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  609a9b:	89 90 a8 00 00 00    	mov    DWORD PTR [rax+0xa8],edx
  609aa1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  609aa5:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  609aa8:	89 90 b4 00 00 00    	mov    DWORD PTR [rax+0xb4],edx
  609aae:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  609ab2:	8b 55 b0             	mov    edx,DWORD PTR [rbp-0x50]
  609ab5:	89 90 7c 02 00 00    	mov    DWORD PTR [rax+0x27c],edx
  609abb:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  609ac0:	74 2f                	je     609af1
  609ac2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  609ac6:	48 89 c7             	mov    rdi,rax
  609ac9:	e8 0e 04 eb ff       	call   4b9edc
  609ace:	b9 00 00 00 00       	mov    ecx,0x0
  609ad3:	89 c2                	mov    edx,eax
  609ad5:	be 02 00 00 00       	mov    esi,0x2
  609ada:	48 8b 05 67 17 88 01 	mov    rax,QWORD PTR [rip+0x1881767]        # 1e8b248
  609ae1:	48 89 c7             	mov    rdi,rax
  609ae4:	e8 f1 66 50 00       	call   b101da
  609ae9:	eb 07                	jmp    609af2
  609aeb:	90                   	nop
  609aec:	eb 04                	jmp    609af2
  609aee:	90                   	nop
  609aef:	eb 01                	jmp    609af2
  609af1:	90                   	nop
  609af2:	48 83 c4 68          	add    rsp,0x68
  609af6:	5b                   	pop    rbx
  609af7:	c9                   	leave
  609af8:	c3                   	ret
