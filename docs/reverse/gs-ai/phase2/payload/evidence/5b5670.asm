
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005b5670:
  5b5670:	55                   	push   rbp
  5b5671:	48 89 e5             	mov    rbp,rsp
  5b5674:	53                   	push   rbx
  5b5675:	48 83 ec 68          	sub    rsp,0x68
  5b5679:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  5b567d:	48 89 75 a0          	mov    QWORD PTR [rbp-0x60],rsi
  5b5681:	89 55 9c             	mov    DWORD PTR [rbp-0x64],edx
  5b5684:	89 4d 98             	mov    DWORD PTR [rbp-0x68],ecx
  5b5687:	44 89 45 94          	mov    DWORD PTR [rbp-0x6c],r8d
  5b568b:	44 89 4d 90          	mov    DWORD PTR [rbp-0x70],r9d
  5b568f:	c7 45 c0 00 00 00 00 	mov    DWORD PTR [rbp-0x40],0x0
  5b5696:	e9 49 07 00 00       	jmp    5b5de4
  5b569b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b569f:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b56a5:	be 12 00 00 00       	mov    esi,0x12
  5b56aa:	48 89 c7             	mov    rdi,rax
  5b56ad:	e8 88 f1 f1 ff       	call   4d483a
  5b56b2:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  5b56b5:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b56b9:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b56bf:	be 15 00 00 00       	mov    esi,0x15
  5b56c4:	48 89 c7             	mov    rdi,rax
  5b56c7:	e8 6e f1 f1 ff       	call   4d483a
  5b56cc:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  5b56cf:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b56d3:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b56d9:	be 13 00 00 00       	mov    esi,0x13
  5b56de:	48 89 c7             	mov    rdi,rax
  5b56e1:	e8 54 f1 f1 ff       	call   4d483a
  5b56e6:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5b56e9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b56ed:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b56f3:	be 14 00 00 00       	mov    esi,0x14
  5b56f8:	48 89 c7             	mov    rdi,rax
  5b56fb:	e8 3a f1 f1 ff       	call   4d483a
  5b5700:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5b5703:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b5707:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b570d:	be 16 00 00 00       	mov    esi,0x16
  5b5712:	48 89 c7             	mov    rdi,rax
  5b5715:	e8 20 f1 f1 ff       	call   4d483a
  5b571a:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  5b571d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b5721:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b5727:	83 f8 0d             	cmp    eax,0xd
  5b572a:	74 13                	je     5b573f
  5b572c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b5730:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b5736:	83 f8 07             	cmp    eax,0x7
  5b5739:	0f 85 dd 00 00 00    	jne    5b581c
  5b573f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b5743:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  5b5749:	48 8b 05 78 8d 8d 01 	mov    rax,QWORD PTR [rip+0x18d8d78]        # 1e8e4c8
  5b5750:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b5757:	89 d6                	mov    esi,edx
  5b5759:	48 89 c7             	mov    rdi,rax
  5b575c:	e8 cd 5c f0 ff       	call   4bb42e
  5b5761:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5b5765:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  5b576a:	74 21                	je     5b578d
  5b576c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5b5770:	48 89 c7             	mov    rdi,rax
  5b5773:	e8 52 47 f0 ff       	call   4b9eca
  5b5778:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5b577c:	8b 92 ec 00 00 00    	mov    edx,DWORD PTR [rdx+0xec]
  5b5782:	39 d0                	cmp    eax,edx
  5b5784:	75 07                	jne    5b578d
  5b5786:	b8 01 00 00 00       	mov    eax,0x1
  5b578b:	eb 05                	jmp    5b5792
  5b578d:	b8 00 00 00 00       	mov    eax,0x0
  5b5792:	84 c0                	test   al,al
  5b5794:	0f 84 82 00 00 00    	je     5b581c
  5b579a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5b579e:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b57a4:	be 12 00 00 00       	mov    esi,0x12
  5b57a9:	48 89 c7             	mov    rdi,rax
  5b57ac:	e8 89 f0 f1 ff       	call   4d483a
  5b57b1:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  5b57b4:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5b57b8:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b57be:	be 15 00 00 00       	mov    esi,0x15
  5b57c3:	48 89 c7             	mov    rdi,rax
  5b57c6:	e8 6f f0 f1 ff       	call   4d483a
  5b57cb:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  5b57ce:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5b57d2:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b57d8:	be 13 00 00 00       	mov    esi,0x13
  5b57dd:	48 89 c7             	mov    rdi,rax
  5b57e0:	e8 55 f0 f1 ff       	call   4d483a
  5b57e5:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5b57e8:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5b57ec:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b57f2:	be 14 00 00 00       	mov    esi,0x14
  5b57f7:	48 89 c7             	mov    rdi,rax
  5b57fa:	e8 3b f0 f1 ff       	call   4d483a
  5b57ff:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5b5802:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5b5806:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b580c:	be 16 00 00 00       	mov    esi,0x16
  5b5811:	48 89 c7             	mov    rdi,rax
  5b5814:	e8 21 f0 f1 ff       	call   4d483a
  5b5819:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  5b581c:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b581f:	48 63 d0             	movsxd rdx,eax
  5b5822:	48 89 d0             	mov    rax,rdx
  5b5825:	48 c1 e0 03          	shl    rax,0x3
  5b5829:	48 01 d0             	add    rax,rdx
  5b582c:	48 c1 e0 03          	shl    rax,0x3
  5b5830:	48 89 c3             	mov    rbx,rax
  5b5833:	48 03 5d a0          	add    rbx,QWORD PTR [rbp-0x60]
  5b5837:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b583a:	48 63 d0             	movsxd rdx,eax
  5b583d:	48 89 d0             	mov    rax,rdx
  5b5840:	48 c1 e0 03          	shl    rax,0x3
  5b5844:	48 01 d0             	add    rax,rdx
  5b5847:	48 c1 e0 03          	shl    rax,0x3
  5b584b:	48 03 45 a0          	add    rax,QWORD PTR [rbp-0x60]
  5b584f:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  5b5852:	89 c1                	mov    ecx,eax
  5b5854:	0f af 4d 98          	imul   ecx,DWORD PTR [rbp-0x68]
  5b5858:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5b585d:	89 c8                	mov    eax,ecx
  5b585f:	f7 ea                	imul   edx
  5b5861:	c1 fa 05             	sar    edx,0x5
  5b5864:	89 c8                	mov    eax,ecx
  5b5866:	c1 f8 1f             	sar    eax,0x1f
  5b5869:	89 d1                	mov    ecx,edx
  5b586b:	29 c1                	sub    ecx,eax
  5b586d:	89 c8                	mov    eax,ecx
  5b586f:	f2 0f 2a c8          	cvtsi2sd xmm1,eax
  5b5873:	f2 0f 2a 55 18       	cvtsi2sd xmm2,DWORD PTR [rbp+0x18]
  5b5878:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b587b:	48 63 d0             	movsxd rdx,eax
  5b587e:	48 89 d0             	mov    rax,rdx
  5b5881:	48 c1 e0 03          	shl    rax,0x3
  5b5885:	48 01 d0             	add    rax,rdx
  5b5888:	48 c1 e0 03          	shl    rax,0x3
  5b588c:	48 03 45 a0          	add    rax,QWORD PTR [rbp-0x60]
  5b5890:	8b 40 34             	mov    eax,DWORD PTR [rax+0x34]
  5b5893:	f2 0f 2a c0          	cvtsi2sd xmm0,eax
  5b5897:	f2 0f 59 c2          	mulsd  xmm0,xmm2
  5b589b:	f2 0f 10 15 1d e1 dd 	movsd  xmm2,QWORD PTR [rip+0xdde11d]        # 13939c0
  5b58a2:	00 
  5b58a3:	f2 0f 5e c2          	divsd  xmm0,xmm2
  5b58a7:	f2 0f 10 15 09 e1 dd 	movsd  xmm2,QWORD PTR [rip+0xdde109]        # 13939b8
  5b58ae:	00 
  5b58af:	f2 0f 58 d0          	addsd  xmm2,xmm0
  5b58b3:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b58b6:	48 63 d0             	movsxd rdx,eax
  5b58b9:	48 89 d0             	mov    rax,rdx
  5b58bc:	48 c1 e0 03          	shl    rax,0x3
  5b58c0:	48 01 d0             	add    rax,rdx
  5b58c3:	48 c1 e0 03          	shl    rax,0x3
  5b58c7:	48 03 45 a0          	add    rax,QWORD PTR [rbp-0x60]
  5b58cb:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  5b58ce:	89 c1                	mov    ecx,eax
  5b58d0:	0f af 4d c4          	imul   ecx,DWORD PTR [rbp-0x3c]
  5b58d4:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5b58d9:	89 c8                	mov    eax,ecx
  5b58db:	f7 ea                	imul   edx
  5b58dd:	c1 fa 05             	sar    edx,0x5
  5b58e0:	89 c8                	mov    eax,ecx
  5b58e2:	c1 f8 1f             	sar    eax,0x1f
  5b58e5:	89 d6                	mov    esi,edx
  5b58e7:	29 c6                	sub    esi,eax
  5b58e9:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b58ec:	48 63 d0             	movsxd rdx,eax
  5b58ef:	48 89 d0             	mov    rax,rdx
  5b58f2:	48 c1 e0 03          	shl    rax,0x3
  5b58f6:	48 01 d0             	add    rax,rdx
  5b58f9:	48 c1 e0 03          	shl    rax,0x3
  5b58fd:	48 03 45 a0          	add    rax,QWORD PTR [rbp-0x60]
  5b5901:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  5b5904:	89 c1                	mov    ecx,eax
  5b5906:	0f af 4d c8          	imul   ecx,DWORD PTR [rbp-0x38]
  5b590a:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5b590f:	89 c8                	mov    eax,ecx
  5b5911:	f7 ea                	imul   edx
  5b5913:	c1 fa 05             	sar    edx,0x5
  5b5916:	89 c8                	mov    eax,ecx
  5b5918:	c1 f8 1f             	sar    eax,0x1f
  5b591b:	89 d1                	mov    ecx,edx
  5b591d:	29 c1                	sub    ecx,eax
  5b591f:	89 c8                	mov    eax,ecx
  5b5921:	01 c6                	add    esi,eax
  5b5923:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b5926:	48 63 d0             	movsxd rdx,eax
  5b5929:	48 89 d0             	mov    rax,rdx
  5b592c:	48 c1 e0 03          	shl    rax,0x3
  5b5930:	48 01 d0             	add    rax,rdx
  5b5933:	48 c1 e0 03          	shl    rax,0x3
  5b5937:	48 03 45 a0          	add    rax,QWORD PTR [rbp-0x60]
  5b593b:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5b593e:	89 c1                	mov    ecx,eax
  5b5940:	0f af 4d cc          	imul   ecx,DWORD PTR [rbp-0x34]
  5b5944:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5b5949:	89 c8                	mov    eax,ecx
  5b594b:	f7 ea                	imul   edx
  5b594d:	c1 fa 05             	sar    edx,0x5
  5b5950:	89 c8                	mov    eax,ecx
  5b5952:	c1 f8 1f             	sar    eax,0x1f
  5b5955:	89 d1                	mov    ecx,edx
  5b5957:	29 c1                	sub    ecx,eax
  5b5959:	89 c8                	mov    eax,ecx
  5b595b:	01 c6                	add    esi,eax
  5b595d:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b5960:	48 63 d0             	movsxd rdx,eax
  5b5963:	48 89 d0             	mov    rax,rdx
  5b5966:	48 c1 e0 03          	shl    rax,0x3
  5b596a:	48 01 d0             	add    rax,rdx
  5b596d:	48 c1 e0 03          	shl    rax,0x3
  5b5971:	48 03 45 a0          	add    rax,QWORD PTR [rbp-0x60]
  5b5975:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  5b5978:	89 c1                	mov    ecx,eax
  5b597a:	0f af 4d d0          	imul   ecx,DWORD PTR [rbp-0x30]
  5b597e:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5b5983:	89 c8                	mov    eax,ecx
  5b5985:	f7 ea                	imul   edx
  5b5987:	c1 fa 05             	sar    edx,0x5
  5b598a:	89 c8                	mov    eax,ecx
  5b598c:	c1 f8 1f             	sar    eax,0x1f
  5b598f:	89 d1                	mov    ecx,edx
  5b5991:	29 c1                	sub    ecx,eax
  5b5993:	89 c8                	mov    eax,ecx
  5b5995:	01 c6                	add    esi,eax
  5b5997:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b599a:	48 63 d0             	movsxd rdx,eax
  5b599d:	48 89 d0             	mov    rax,rdx
  5b59a0:	48 c1 e0 03          	shl    rax,0x3
  5b59a4:	48 01 d0             	add    rax,rdx
  5b59a7:	48 c1 e0 03          	shl    rax,0x3
  5b59ab:	48 03 45 a0          	add    rax,QWORD PTR [rbp-0x60]
  5b59af:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  5b59b2:	89 c1                	mov    ecx,eax
  5b59b4:	0f af 4d d4          	imul   ecx,DWORD PTR [rbp-0x2c]
  5b59b8:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5b59bd:	89 c8                	mov    eax,ecx
  5b59bf:	f7 ea                	imul   edx
  5b59c1:	c1 fa 05             	sar    edx,0x5
  5b59c4:	89 c8                	mov    eax,ecx
  5b59c6:	c1 f8 1f             	sar    eax,0x1f
  5b59c9:	89 d1                	mov    ecx,edx
  5b59cb:	29 c1                	sub    ecx,eax
  5b59cd:	89 c8                	mov    eax,ecx
  5b59cf:	8d 04 06             	lea    eax,[rsi+rax*1]
  5b59d2:	f2 0f 2a c0          	cvtsi2sd xmm0,eax
  5b59d6:	f2 0f 59 c2          	mulsd  xmm0,xmm2
  5b59da:	f2 0f 58 c8          	addsd  xmm1,xmm0
  5b59de:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b59e1:	48 63 d0             	movsxd rdx,eax
  5b59e4:	48 89 d0             	mov    rax,rdx
  5b59e7:	48 c1 e0 03          	shl    rax,0x3
  5b59eb:	48 01 d0             	add    rax,rdx
  5b59ee:	48 c1 e0 03          	shl    rax,0x3
  5b59f2:	48 03 45 a0          	add    rax,QWORD PTR [rbp-0x60]
  5b59f6:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  5b59f9:	89 c1                	mov    ecx,eax
  5b59fb:	0f af 4d 94          	imul   ecx,DWORD PTR [rbp-0x6c]
  5b59ff:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5b5a04:	89 c8                	mov    eax,ecx
  5b5a06:	f7 ea                	imul   edx
  5b5a08:	c1 fa 05             	sar    edx,0x5
  5b5a0b:	89 c8                	mov    eax,ecx
  5b5a0d:	c1 f8 1f             	sar    eax,0x1f
  5b5a10:	89 d1                	mov    ecx,edx
  5b5a12:	29 c1                	sub    ecx,eax
  5b5a14:	89 c8                	mov    eax,ecx
  5b5a16:	f2 0f 2a c0          	cvtsi2sd xmm0,eax
  5b5a1a:	f2 0f 58 c8          	addsd  xmm1,xmm0
  5b5a1e:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b5a21:	48 63 d0             	movsxd rdx,eax
  5b5a24:	48 89 d0             	mov    rax,rdx
  5b5a27:	48 c1 e0 03          	shl    rax,0x3
  5b5a2b:	48 01 d0             	add    rax,rdx
  5b5a2e:	48 c1 e0 03          	shl    rax,0x3
  5b5a32:	48 03 45 a0          	add    rax,QWORD PTR [rbp-0x60]
  5b5a36:	8b 40 38             	mov    eax,DWORD PTR [rax+0x38]
  5b5a39:	f2 0f 2a c0          	cvtsi2sd xmm0,eax
  5b5a3d:	f2 0f 58 c1          	addsd  xmm0,xmm1
  5b5a41:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  5b5a45:	89 43 44             	mov    DWORD PTR [rbx+0x44],eax
  5b5a48:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  5b5a4f:	83 7d 28 00          	cmp    DWORD PTR [rbp+0x28],0x0
  5b5a53:	75 07                	jne    5b5a5c
  5b5a55:	c7 45 d8 02 00 00 00 	mov    DWORD PTR [rbp-0x28],0x2
  5b5a5c:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b5a5f:	48 63 d0             	movsxd rdx,eax
  5b5a62:	48 89 d0             	mov    rax,rdx
  5b5a65:	48 c1 e0 03          	shl    rax,0x3
  5b5a69:	48 01 d0             	add    rax,rdx
  5b5a6c:	48 c1 e0 03          	shl    rax,0x3
  5b5a70:	48 89 c3             	mov    rbx,rax
  5b5a73:	48 03 5d a0          	add    rbx,QWORD PTR [rbp-0x60]
  5b5a77:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b5a7a:	48 63 d0             	movsxd rdx,eax
  5b5a7d:	48 89 d0             	mov    rax,rdx
  5b5a80:	48 c1 e0 03          	shl    rax,0x3
  5b5a84:	48 01 d0             	add    rax,rdx
  5b5a87:	48 c1 e0 03          	shl    rax,0x3
  5b5a8b:	48 03 45 a0          	add    rax,QWORD PTR [rbp-0x60]
  5b5a8f:	8b 48 44             	mov    ecx,DWORD PTR [rax+0x44]
  5b5a92:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b5a95:	48 63 d0             	movsxd rdx,eax
  5b5a98:	48 89 d0             	mov    rax,rdx
  5b5a9b:	48 c1 e0 03          	shl    rax,0x3
  5b5a9f:	48 01 d0             	add    rax,rdx
  5b5aa2:	48 c1 e0 03          	shl    rax,0x3
  5b5aa6:	48 03 45 a0          	add    rax,QWORD PTR [rbp-0x60]
  5b5aaa:	8b 50 3c             	mov    edx,DWORD PTR [rax+0x3c]
  5b5aad:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b5ab1:	48 8d b8 28 19 00 00 	lea    rdi,[rax+0x1928]
  5b5ab8:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5b5abb:	41 89 c8             	mov    r8d,ecx
  5b5abe:	89 d1                	mov    ecx,edx
  5b5ac0:	89 c2                	mov    edx,eax
  5b5ac2:	8b 75 10             	mov    esi,DWORD PTR [rbp+0x10]
  5b5ac5:	e8 84 c6 70 00       	call   cc214e
  5b5aca:	89 43 44             	mov    DWORD PTR [rbx+0x44],eax
  5b5acd:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b5ad0:	48 63 d0             	movsxd rdx,eax
  5b5ad3:	48 89 d0             	mov    rax,rdx
  5b5ad6:	48 c1 e0 03          	shl    rax,0x3
  5b5ada:	48 01 d0             	add    rax,rdx
  5b5add:	48 c1 e0 03          	shl    rax,0x3
  5b5ae1:	48 03 45 a0          	add    rax,QWORD PTR [rbp-0x60]
  5b5ae5:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  5b5ae8:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  5b5aeb:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  5b5aee:	85 c0                	test   eax,eax
  5b5af0:	0f 8e 8c 00 00 00    	jle    5b5b82
  5b5af6:	8b 4d bc             	mov    ecx,DWORD PTR [rbp-0x44]
  5b5af9:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b5afc:	48 63 d0             	movsxd rdx,eax
  5b5aff:	48 89 d0             	mov    rax,rdx
  5b5b02:	48 c1 e0 03          	shl    rax,0x3
  5b5b06:	48 01 d0             	add    rax,rdx
  5b5b09:	48 c1 e0 03          	shl    rax,0x3
  5b5b0d:	48 03 45 a0          	add    rax,QWORD PTR [rbp-0x60]
  5b5b11:	8b 50 3c             	mov    edx,DWORD PTR [rax+0x3c]
  5b5b14:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b5b18:	48 8d 98 28 19 00 00 	lea    rbx,[rax+0x1928]
  5b5b1f:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5b5b22:	41 89 c8             	mov    r8d,ecx
  5b5b25:	89 d1                	mov    ecx,edx
  5b5b27:	89 c2                	mov    edx,eax
  5b5b29:	8b 75 10             	mov    esi,DWORD PTR [rbp+0x10]
  5b5b2c:	48 89 df             	mov    rdi,rbx
  5b5b2f:	e8 1a c6 70 00       	call   cc214e
  5b5b34:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  5b5b37:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b5b3a:	48 63 d0             	movsxd rdx,eax
  5b5b3d:	48 89 d0             	mov    rax,rdx
  5b5b40:	48 c1 e0 03          	shl    rax,0x3
  5b5b44:	48 01 d0             	add    rax,rdx
  5b5b47:	48 c1 e0 03          	shl    rax,0x3
  5b5b4b:	48 89 c3             	mov    rbx,rax
  5b5b4e:	48 03 5d a0          	add    rbx,QWORD PTR [rbp-0x60]
  5b5b52:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b5b55:	48 63 d0             	movsxd rdx,eax
  5b5b58:	48 89 d0             	mov    rax,rdx
  5b5b5b:	48 c1 e0 03          	shl    rax,0x3
  5b5b5f:	48 01 d0             	add    rax,rdx
  5b5b62:	48 c1 e0 03          	shl    rax,0x3
  5b5b66:	48 03 45 a0          	add    rax,QWORD PTR [rbp-0x60]
  5b5b6a:	48 8d 50 44          	lea    rdx,[rax+0x44]
  5b5b6e:	48 8d 45 bc          	lea    rax,[rbp-0x44]
  5b5b72:	48 89 c6             	mov    rsi,rax
  5b5b75:	48 89 d7             	mov    rdi,rdx
  5b5b78:	e8 ee 25 02 00       	call   5d816b
  5b5b7d:	8b 00                	mov    eax,DWORD PTR [rax]
  5b5b7f:	89 43 44             	mov    DWORD PTR [rbx+0x44],eax
  5b5b82:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  5b5b89:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b5b8d:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b5b93:	83 f8 0d             	cmp    eax,0xd
  5b5b96:	74 2b                	je     5b5bc3
  5b5b98:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b5b9c:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5b5ba3:	98                   	cwde
  5b5ba4:	2b 45 90             	sub    eax,DWORD PTR [rbp-0x70]
  5b5ba7:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5b5baa:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  5b5bae:	79 13                	jns    5b5bc3
  5b5bb0:	8b 45 20             	mov    eax,DWORD PTR [rbp+0x20]
  5b5bb3:	01 45 dc             	add    DWORD PTR [rbp-0x24],eax
  5b5bb6:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  5b5bba:	7e 07                	jle    5b5bc3
  5b5bbc:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  5b5bc3:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b5bc6:	48 63 d0             	movsxd rdx,eax
  5b5bc9:	48 89 d0             	mov    rax,rdx
  5b5bcc:	48 c1 e0 03          	shl    rax,0x3
  5b5bd0:	48 01 d0             	add    rax,rdx
  5b5bd3:	48 c1 e0 03          	shl    rax,0x3
  5b5bd7:	48 89 c3             	mov    rbx,rax
  5b5bda:	48 03 5d a0          	add    rbx,QWORD PTR [rbp-0x60]
  5b5bde:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b5be1:	48 63 d0             	movsxd rdx,eax
  5b5be4:	48 89 d0             	mov    rax,rdx
  5b5be7:	48 c1 e0 03          	shl    rax,0x3
  5b5beb:	48 01 d0             	add    rax,rdx
  5b5bee:	48 c1 e0 03          	shl    rax,0x3
  5b5bf2:	48 03 45 a0          	add    rax,QWORD PTR [rbp-0x60]
  5b5bf6:	8b 00                	mov    eax,DWORD PTR [rax]
  5b5bf8:	89 c1                	mov    ecx,eax
  5b5bfa:	0f af 4d 98          	imul   ecx,DWORD PTR [rbp-0x68]
  5b5bfe:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5b5c03:	89 c8                	mov    eax,ecx
  5b5c05:	f7 ea                	imul   edx
  5b5c07:	c1 fa 05             	sar    edx,0x5
  5b5c0a:	89 c8                	mov    eax,ecx
  5b5c0c:	c1 f8 1f             	sar    eax,0x1f
  5b5c0f:	89 d1                	mov    ecx,edx
  5b5c11:	29 c1                	sub    ecx,eax
  5b5c13:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b5c16:	48 63 d0             	movsxd rdx,eax
  5b5c19:	48 89 d0             	mov    rax,rdx
  5b5c1c:	48 c1 e0 03          	shl    rax,0x3
  5b5c20:	48 01 d0             	add    rax,rdx
  5b5c23:	48 c1 e0 03          	shl    rax,0x3
  5b5c27:	48 03 45 a0          	add    rax,QWORD PTR [rbp-0x60]
  5b5c2b:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  5b5c2e:	0f af 45 dc          	imul   eax,DWORD PTR [rbp-0x24]
  5b5c32:	8d 34 01             	lea    esi,[rcx+rax*1]
  5b5c35:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b5c38:	48 63 d0             	movsxd rdx,eax
  5b5c3b:	48 89 d0             	mov    rax,rdx
  5b5c3e:	48 c1 e0 03          	shl    rax,0x3
  5b5c42:	48 01 d0             	add    rax,rdx
  5b5c45:	48 c1 e0 03          	shl    rax,0x3
  5b5c49:	48 03 45 a0          	add    rax,QWORD PTR [rbp-0x60]
  5b5c4d:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  5b5c50:	89 c1                	mov    ecx,eax
  5b5c52:	0f af 4d 18          	imul   ecx,DWORD PTR [rbp+0x18]
  5b5c56:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5b5c5b:	89 c8                	mov    eax,ecx
  5b5c5d:	f7 ea                	imul   edx
  5b5c5f:	c1 fa 05             	sar    edx,0x5
  5b5c62:	89 c8                	mov    eax,ecx
  5b5c64:	c1 f8 1f             	sar    eax,0x1f
  5b5c67:	89 d1                	mov    ecx,edx
  5b5c69:	29 c1                	sub    ecx,eax
  5b5c6b:	89 c8                	mov    eax,ecx
  5b5c6d:	8d 0c 06             	lea    ecx,[rsi+rax*1]
  5b5c70:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b5c73:	48 63 d0             	movsxd rdx,eax
  5b5c76:	48 89 d0             	mov    rax,rdx
  5b5c79:	48 c1 e0 03          	shl    rax,0x3
  5b5c7d:	48 01 d0             	add    rax,rdx
  5b5c80:	48 c1 e0 03          	shl    rax,0x3
  5b5c84:	48 03 45 a0          	add    rax,QWORD PTR [rbp-0x60]
  5b5c88:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5b5c8b:	0f af c8             	imul   ecx,eax
  5b5c8e:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5b5c93:	89 c8                	mov    eax,ecx
  5b5c95:	f7 ea                	imul   edx
  5b5c97:	c1 fa 05             	sar    edx,0x5
  5b5c9a:	89 c8                	mov    eax,ecx
  5b5c9c:	c1 f8 1f             	sar    eax,0x1f
  5b5c9f:	89 d1                	mov    ecx,edx
  5b5ca1:	29 c1                	sub    ecx,eax
  5b5ca3:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b5ca6:	48 63 d0             	movsxd rdx,eax
  5b5ca9:	48 89 d0             	mov    rax,rdx
  5b5cac:	48 c1 e0 03          	shl    rax,0x3
  5b5cb0:	48 01 d0             	add    rax,rdx
  5b5cb3:	48 c1 e0 03          	shl    rax,0x3
  5b5cb7:	48 03 45 a0          	add    rax,QWORD PTR [rbp-0x60]
  5b5cbb:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  5b5cbe:	8d 04 01             	lea    eax,[rcx+rax*1]
  5b5cc1:	89 43 40             	mov    DWORD PTR [rbx+0x40],eax
  5b5cc4:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b5cc8:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b5cce:	83 f8 0d             	cmp    eax,0xd
  5b5cd1:	0f 85 cb 00 00 00    	jne    5b5da2
  5b5cd7:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b5cdb:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  5b5ce1:	48 8b 05 e0 87 8d 01 	mov    rax,QWORD PTR [rip+0x18d87e0]        # 1e8e4c8
  5b5ce8:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b5cef:	89 d6                	mov    esi,edx
  5b5cf1:	48 89 c7             	mov    rdi,rax
  5b5cf4:	e8 35 57 f0 ff       	call   4bb42e
  5b5cf9:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5b5cfd:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5b5d02:	74 21                	je     5b5d25
  5b5d04:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5b5d08:	48 89 c7             	mov    rdi,rax
  5b5d0b:	e8 ba 41 f0 ff       	call   4b9eca
  5b5d10:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5b5d14:	8b 92 ec 00 00 00    	mov    edx,DWORD PTR [rdx+0xec]
  5b5d1a:	39 d0                	cmp    eax,edx
  5b5d1c:	75 07                	jne    5b5d25
  5b5d1e:	b8 01 00 00 00       	mov    eax,0x1
  5b5d23:	eb 05                	jmp    5b5d2a
  5b5d25:	b8 00 00 00 00       	mov    eax,0x0
  5b5d2a:	84 c0                	test   al,al
  5b5d2c:	74 12                	je     5b5d40
  5b5d2e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5b5d32:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5b5d39:	98                   	cwde
  5b5d3a:	2b 45 90             	sub    eax,DWORD PTR [rbp-0x70]
  5b5d3d:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5b5d40:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  5b5d44:	79 13                	jns    5b5d59
  5b5d46:	8b 45 20             	mov    eax,DWORD PTR [rbp+0x20]
  5b5d49:	01 45 dc             	add    DWORD PTR [rbp-0x24],eax
  5b5d4c:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  5b5d50:	7e 07                	jle    5b5d59
  5b5d52:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  5b5d59:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b5d5c:	48 63 d0             	movsxd rdx,eax
  5b5d5f:	48 89 d0             	mov    rax,rdx
  5b5d62:	48 c1 e0 03          	shl    rax,0x3
  5b5d66:	48 01 d0             	add    rax,rdx
  5b5d69:	48 c1 e0 03          	shl    rax,0x3
  5b5d6d:	48 89 c1             	mov    rcx,rax
  5b5d70:	48 03 4d a0          	add    rcx,QWORD PTR [rbp-0x60]
  5b5d74:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b5d77:	48 63 d0             	movsxd rdx,eax
  5b5d7a:	48 89 d0             	mov    rax,rdx
  5b5d7d:	48 c1 e0 03          	shl    rax,0x3
  5b5d81:	48 01 d0             	add    rax,rdx
  5b5d84:	48 c1 e0 03          	shl    rax,0x3
  5b5d88:	48 03 45 a0          	add    rax,QWORD PTR [rbp-0x60]
  5b5d8c:	8b 58 40             	mov    ebx,DWORD PTR [rax+0x40]
  5b5d8f:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  5b5d92:	89 d0                	mov    eax,edx
  5b5d94:	c1 e0 02             	shl    eax,0x2
  5b5d97:	01 d0                	add    eax,edx
  5b5d99:	c1 e0 02             	shl    eax,0x2
  5b5d9c:	8d 04 03             	lea    eax,[rbx+rax*1]
  5b5d9f:	89 41 40             	mov    DWORD PTR [rcx+0x40],eax
  5b5da2:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b5da5:	48 63 d0             	movsxd rdx,eax
  5b5da8:	48 89 d0             	mov    rax,rdx
  5b5dab:	48 c1 e0 03          	shl    rax,0x3
  5b5daf:	48 01 d0             	add    rax,rdx
  5b5db2:	48 c1 e0 03          	shl    rax,0x3
  5b5db6:	48 03 45 a0          	add    rax,QWORD PTR [rbp-0x60]
  5b5dba:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  5b5dbd:	85 c0                	test   eax,eax
  5b5dbf:	79 1f                	jns    5b5de0
  5b5dc1:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b5dc4:	48 63 d0             	movsxd rdx,eax
  5b5dc7:	48 89 d0             	mov    rax,rdx
  5b5dca:	48 c1 e0 03          	shl    rax,0x3
  5b5dce:	48 01 d0             	add    rax,rdx
  5b5dd1:	48 c1 e0 03          	shl    rax,0x3
  5b5dd5:	48 03 45 a0          	add    rax,QWORD PTR [rbp-0x60]
  5b5dd9:	c7 40 40 00 00 00 00 	mov    DWORD PTR [rax+0x40],0x0
  5b5de0:	83 45 c0 01          	add    DWORD PTR [rbp-0x40],0x1
  5b5de4:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5b5de7:	3b 45 9c             	cmp    eax,DWORD PTR [rbp-0x64]
  5b5dea:	0f 9c c0             	setl   al
  5b5ded:	84 c0                	test   al,al
  5b5def:	0f 85 a6 f8 ff ff    	jne    5b569b
  5b5df5:	48 83 c4 68          	add    rsp,0x68
  5b5df9:	5b                   	pop    rbx
  5b5dfa:	c9                   	leave
  5b5dfb:	c3                   	ret
