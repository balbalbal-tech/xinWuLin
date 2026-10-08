
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000005b5670 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83da2>:
  5b5670:	55                   	push   %rbp
  5b5671:	48 89 e5             	mov    %rsp,%rbp
  5b5674:	53                   	push   %rbx
  5b5675:	48 83 ec 68          	sub    $0x68,%rsp
  5b5679:	48 89 7d a8          	mov    %rdi,-0x58(%rbp)
  5b567d:	48 89 75 a0          	mov    %rsi,-0x60(%rbp)
  5b5681:	89 55 9c             	mov    %edx,-0x64(%rbp)
  5b5684:	89 4d 98             	mov    %ecx,-0x68(%rbp)
  5b5687:	44 89 45 94          	mov    %r8d,-0x6c(%rbp)
  5b568b:	44 89 4d 90          	mov    %r9d,-0x70(%rbp)
  5b568f:	c7 45 c0 00 00 00 00 	movl   $0x0,-0x40(%rbp)
  5b5696:	e9 49 07 00 00       	jmp    5b5de4 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x84516>
  5b569b:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  5b569f:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5b56a5:	be 12 00 00 00       	mov    $0x12,%esi
  5b56aa:	48 89 c7             	mov    %rax,%rdi
  5b56ad:	e8 88 f1 f1 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5b56b2:	89 45 c4             	mov    %eax,-0x3c(%rbp)
  5b56b5:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  5b56b9:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5b56bf:	be 15 00 00 00       	mov    $0x15,%esi
  5b56c4:	48 89 c7             	mov    %rax,%rdi
  5b56c7:	e8 6e f1 f1 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5b56cc:	89 45 c8             	mov    %eax,-0x38(%rbp)
  5b56cf:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  5b56d3:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5b56d9:	be 13 00 00 00       	mov    $0x13,%esi
  5b56de:	48 89 c7             	mov    %rax,%rdi
  5b56e1:	e8 54 f1 f1 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5b56e6:	89 45 cc             	mov    %eax,-0x34(%rbp)
  5b56e9:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  5b56ed:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5b56f3:	be 14 00 00 00       	mov    $0x14,%esi
  5b56f8:	48 89 c7             	mov    %rax,%rdi
  5b56fb:	e8 3a f1 f1 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5b5700:	89 45 d0             	mov    %eax,-0x30(%rbp)
  5b5703:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  5b5707:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5b570d:	be 16 00 00 00       	mov    $0x16,%esi
  5b5712:	48 89 c7             	mov    %rax,%rdi
  5b5715:	e8 20 f1 f1 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5b571a:	89 45 d4             	mov    %eax,-0x2c(%rbp)
  5b571d:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  5b5721:	8b 80 5c 01 00 00    	mov    0x15c(%rax),%eax
  5b5727:	83 f8 0d             	cmp    $0xd,%eax
  5b572a:	74 13                	je     5b573f <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83e71>
  5b572c:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  5b5730:	8b 80 5c 01 00 00    	mov    0x15c(%rax),%eax
  5b5736:	83 f8 07             	cmp    $0x7,%eax
  5b5739:	0f 85 dd 00 00 00    	jne    5b581c <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83f4e>
  5b573f:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  5b5743:	8b 90 e8 00 00 00    	mov    0xe8(%rax),%edx
  5b5749:	48 8b 05 78 8d 8d 01 	mov    0x18d8d78(%rip),%rax        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b5750:	48 8b 80 e8 a9 12 00 	mov    0x12a9e8(%rax),%rax
  5b5757:	89 d6                	mov    %edx,%esi
  5b5759:	48 89 c7             	mov    %rax,%rdi
  5b575c:	e8 cd 5c f0 ff       	call   4bb42e <KSmartReleasePtr<ITabFile>::~KSmartReleasePtr()@@Base+0x91a>
  5b5761:	48 89 45 e0          	mov    %rax,-0x20(%rbp)
  5b5765:	48 83 7d e0 00       	cmpq   $0x0,-0x20(%rbp)
  5b576a:	74 21                	je     5b578d <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83ebf>
  5b576c:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  5b5770:	48 89 c7             	mov    %rax,%rdi
  5b5773:	e8 52 47 f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b5778:	48 8b 55 a8          	mov    -0x58(%rbp),%rdx
  5b577c:	8b 92 ec 00 00 00    	mov    0xec(%rdx),%edx
  5b5782:	39 d0                	cmp    %edx,%eax
  5b5784:	75 07                	jne    5b578d <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83ebf>
  5b5786:	b8 01 00 00 00       	mov    $0x1,%eax
  5b578b:	eb 05                	jmp    5b5792 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83ec4>
  5b578d:	b8 00 00 00 00       	mov    $0x0,%eax
  5b5792:	84 c0                	test   %al,%al
  5b5794:	0f 84 82 00 00 00    	je     5b581c <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83f4e>
  5b579a:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  5b579e:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5b57a4:	be 12 00 00 00       	mov    $0x12,%esi
  5b57a9:	48 89 c7             	mov    %rax,%rdi
  5b57ac:	e8 89 f0 f1 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5b57b1:	89 45 c4             	mov    %eax,-0x3c(%rbp)
  5b57b4:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  5b57b8:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5b57be:	be 15 00 00 00       	mov    $0x15,%esi
  5b57c3:	48 89 c7             	mov    %rax,%rdi
  5b57c6:	e8 6f f0 f1 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5b57cb:	89 45 c8             	mov    %eax,-0x38(%rbp)
  5b57ce:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  5b57d2:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5b57d8:	be 13 00 00 00       	mov    $0x13,%esi
  5b57dd:	48 89 c7             	mov    %rax,%rdi
  5b57e0:	e8 55 f0 f1 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5b57e5:	89 45 cc             	mov    %eax,-0x34(%rbp)
  5b57e8:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  5b57ec:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5b57f2:	be 14 00 00 00       	mov    $0x14,%esi
  5b57f7:	48 89 c7             	mov    %rax,%rdi
  5b57fa:	e8 3b f0 f1 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5b57ff:	89 45 d0             	mov    %eax,-0x30(%rbp)
  5b5802:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  5b5806:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5b580c:	be 16 00 00 00       	mov    $0x16,%esi
  5b5811:	48 89 c7             	mov    %rax,%rdi
  5b5814:	e8 21 f0 f1 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5b5819:	89 45 d4             	mov    %eax,-0x2c(%rbp)
  5b581c:	8b 45 c0             	mov    -0x40(%rbp),%eax
  5b581f:	48 63 d0             	movslq %eax,%rdx
  5b5822:	48 89 d0             	mov    %rdx,%rax
  5b5825:	48 c1 e0 03          	shl    $0x3,%rax
  5b5829:	48 01 d0             	add    %rdx,%rax
  5b582c:	48 c1 e0 03          	shl    $0x3,%rax
  5b5830:	48 89 c3             	mov    %rax,%rbx
  5b5833:	48 03 5d a0          	add    -0x60(%rbp),%rbx
  5b5837:	8b 45 c0             	mov    -0x40(%rbp),%eax
  5b583a:	48 63 d0             	movslq %eax,%rdx
  5b583d:	48 89 d0             	mov    %rdx,%rax
  5b5840:	48 c1 e0 03          	shl    $0x3,%rax
  5b5844:	48 01 d0             	add    %rdx,%rax
  5b5847:	48 c1 e0 03          	shl    $0x3,%rax
  5b584b:	48 03 45 a0          	add    -0x60(%rbp),%rax
  5b584f:	8b 40 30             	mov    0x30(%rax),%eax
  5b5852:	89 c1                	mov    %eax,%ecx
  5b5854:	0f af 4d 98          	imul   -0x68(%rbp),%ecx
  5b5858:	ba 1f 85 eb 51       	mov    $0x51eb851f,%edx
  5b585d:	89 c8                	mov    %ecx,%eax
  5b585f:	f7 ea                	imul   %edx
  5b5861:	c1 fa 05             	sar    $0x5,%edx
  5b5864:	89 c8                	mov    %ecx,%eax
  5b5866:	c1 f8 1f             	sar    $0x1f,%eax
  5b5869:	89 d1                	mov    %edx,%ecx
  5b586b:	29 c1                	sub    %eax,%ecx
  5b586d:	89 c8                	mov    %ecx,%eax
  5b586f:	f2 0f 2a c8          	cvtsi2sd %eax,%xmm1
  5b5873:	f2 0f 2a 55 18       	cvtsi2sdl 0x18(%rbp),%xmm2
  5b5878:	8b 45 c0             	mov    -0x40(%rbp),%eax
  5b587b:	48 63 d0             	movslq %eax,%rdx
  5b587e:	48 89 d0             	mov    %rdx,%rax
  5b5881:	48 c1 e0 03          	shl    $0x3,%rax
  5b5885:	48 01 d0             	add    %rdx,%rax
  5b5888:	48 c1 e0 03          	shl    $0x3,%rax
  5b588c:	48 03 45 a0          	add    -0x60(%rbp),%rax
  5b5890:	8b 40 34             	mov    0x34(%rax),%eax
  5b5893:	f2 0f 2a c0          	cvtsi2sd %eax,%xmm0
  5b5897:	f2 0f 59 c2          	mulsd  %xmm2,%xmm0
  5b589b:	f2 0f 10 15 1d e1 dd 	movsd  0xdde11d(%rip),%xmm2        # 13939c0 <KPlayer::ms_nDailyTaskGroup@@Base+0x304c0>
  5b58a2:	00 
  5b58a3:	f2 0f 5e c2          	divsd  %xmm2,%xmm0
  5b58a7:	f2 0f 10 15 09 e1 dd 	movsd  0xdde109(%rip),%xmm2        # 13939b8 <KPlayer::ms_nDailyTaskGroup@@Base+0x304b8>
  5b58ae:	00 
  5b58af:	f2 0f 58 d0          	addsd  %xmm0,%xmm2
  5b58b3:	8b 45 c0             	mov    -0x40(%rbp),%eax
  5b58b6:	48 63 d0             	movslq %eax,%rdx
  5b58b9:	48 89 d0             	mov    %rdx,%rax
  5b58bc:	48 c1 e0 03          	shl    $0x3,%rax
  5b58c0:	48 01 d0             	add    %rdx,%rax
  5b58c3:	48 c1 e0 03          	shl    $0x3,%rax
  5b58c7:	48 03 45 a0          	add    -0x60(%rbp),%rax
  5b58cb:	8b 40 14             	mov    0x14(%rax),%eax
  5b58ce:	89 c1                	mov    %eax,%ecx
  5b58d0:	0f af 4d c4          	imul   -0x3c(%rbp),%ecx
  5b58d4:	ba 1f 85 eb 51       	mov    $0x51eb851f,%edx
  5b58d9:	89 c8                	mov    %ecx,%eax
  5b58db:	f7 ea                	imul   %edx
  5b58dd:	c1 fa 05             	sar    $0x5,%edx
  5b58e0:	89 c8                	mov    %ecx,%eax
  5b58e2:	c1 f8 1f             	sar    $0x1f,%eax
  5b58e5:	89 d6                	mov    %edx,%esi
  5b58e7:	29 c6                	sub    %eax,%esi
  5b58e9:	8b 45 c0             	mov    -0x40(%rbp),%eax
  5b58ec:	48 63 d0             	movslq %eax,%rdx
  5b58ef:	48 89 d0             	mov    %rdx,%rax
  5b58f2:	48 c1 e0 03          	shl    $0x3,%rax
  5b58f6:	48 01 d0             	add    %rdx,%rax
  5b58f9:	48 c1 e0 03          	shl    $0x3,%rax
  5b58fd:	48 03 45 a0          	add    -0x60(%rbp),%rax
  5b5901:	8b 40 18             	mov    0x18(%rax),%eax
  5b5904:	89 c1                	mov    %eax,%ecx
  5b5906:	0f af 4d c8          	imul   -0x38(%rbp),%ecx
  5b590a:	ba 1f 85 eb 51       	mov    $0x51eb851f,%edx
  5b590f:	89 c8                	mov    %ecx,%eax
  5b5911:	f7 ea                	imul   %edx
  5b5913:	c1 fa 05             	sar    $0x5,%edx
  5b5916:	89 c8                	mov    %ecx,%eax
  5b5918:	c1 f8 1f             	sar    $0x1f,%eax
  5b591b:	89 d1                	mov    %edx,%ecx
  5b591d:	29 c1                	sub    %eax,%ecx
  5b591f:	89 c8                	mov    %ecx,%eax
  5b5921:	01 c6                	add    %eax,%esi
  5b5923:	8b 45 c0             	mov    -0x40(%rbp),%eax
  5b5926:	48 63 d0             	movslq %eax,%rdx
  5b5929:	48 89 d0             	mov    %rdx,%rax
  5b592c:	48 c1 e0 03          	shl    $0x3,%rax
  5b5930:	48 01 d0             	add    %rdx,%rax
  5b5933:	48 c1 e0 03          	shl    $0x3,%rax
  5b5937:	48 03 45 a0          	add    -0x60(%rbp),%rax
  5b593b:	8b 40 1c             	mov    0x1c(%rax),%eax
  5b593e:	89 c1                	mov    %eax,%ecx
  5b5940:	0f af 4d cc          	imul   -0x34(%rbp),%ecx
  5b5944:	ba 1f 85 eb 51       	mov    $0x51eb851f,%edx
  5b5949:	89 c8                	mov    %ecx,%eax
  5b594b:	f7 ea                	imul   %edx
  5b594d:	c1 fa 05             	sar    $0x5,%edx
  5b5950:	89 c8                	mov    %ecx,%eax
  5b5952:	c1 f8 1f             	sar    $0x1f,%eax
  5b5955:	89 d1                	mov    %edx,%ecx
  5b5957:	29 c1                	sub    %eax,%ecx
  5b5959:	89 c8                	mov    %ecx,%eax
  5b595b:	01 c6                	add    %eax,%esi
  5b595d:	8b 45 c0             	mov    -0x40(%rbp),%eax
  5b5960:	48 63 d0             	movslq %eax,%rdx
  5b5963:	48 89 d0             	mov    %rdx,%rax
  5b5966:	48 c1 e0 03          	shl    $0x3,%rax
  5b596a:	48 01 d0             	add    %rdx,%rax
  5b596d:	48 c1 e0 03          	shl    $0x3,%rax
  5b5971:	48 03 45 a0          	add    -0x60(%rbp),%rax
  5b5975:	8b 40 20             	mov    0x20(%rax),%eax
  5b5978:	89 c1                	mov    %eax,%ecx
  5b597a:	0f af 4d d0          	imul   -0x30(%rbp),%ecx
  5b597e:	ba 1f 85 eb 51       	mov    $0x51eb851f,%edx
  5b5983:	89 c8                	mov    %ecx,%eax
  5b5985:	f7 ea                	imul   %edx
  5b5987:	c1 fa 05             	sar    $0x5,%edx
  5b598a:	89 c8                	mov    %ecx,%eax
  5b598c:	c1 f8 1f             	sar    $0x1f,%eax
  5b598f:	89 d1                	mov    %edx,%ecx
  5b5991:	29 c1                	sub    %eax,%ecx
  5b5993:	89 c8                	mov    %ecx,%eax
  5b5995:	01 c6                	add    %eax,%esi
  5b5997:	8b 45 c0             	mov    -0x40(%rbp),%eax
  5b599a:	48 63 d0             	movslq %eax,%rdx
  5b599d:	48 89 d0             	mov    %rdx,%rax
  5b59a0:	48 c1 e0 03          	shl    $0x3,%rax
  5b59a4:	48 01 d0             	add    %rdx,%rax
  5b59a7:	48 c1 e0 03          	shl    $0x3,%rax
  5b59ab:	48 03 45 a0          	add    -0x60(%rbp),%rax
  5b59af:	8b 40 24             	mov    0x24(%rax),%eax
  5b59b2:	89 c1                	mov    %eax,%ecx
  5b59b4:	0f af 4d d4          	imul   -0x2c(%rbp),%ecx
  5b59b8:	ba 1f 85 eb 51       	mov    $0x51eb851f,%edx
  5b59bd:	89 c8                	mov    %ecx,%eax
  5b59bf:	f7 ea                	imul   %edx
  5b59c1:	c1 fa 05             	sar    $0x5,%edx
  5b59c4:	89 c8                	mov    %ecx,%eax
  5b59c6:	c1 f8 1f             	sar    $0x1f,%eax
  5b59c9:	89 d1                	mov    %edx,%ecx
  5b59cb:	29 c1                	sub    %eax,%ecx
  5b59cd:	89 c8                	mov    %ecx,%eax
  5b59cf:	8d 04 06             	lea    (%rsi,%rax,1),%eax
  5b59d2:	f2 0f 2a c0          	cvtsi2sd %eax,%xmm0
  5b59d6:	f2 0f 59 c2          	mulsd  %xmm2,%xmm0
  5b59da:	f2 0f 58 c8          	addsd  %xmm0,%xmm1
  5b59de:	8b 45 c0             	mov    -0x40(%rbp),%eax
  5b59e1:	48 63 d0             	movslq %eax,%rdx
  5b59e4:	48 89 d0             	mov    %rdx,%rax
  5b59e7:	48 c1 e0 03          	shl    $0x3,%rax
  5b59eb:	48 01 d0             	add    %rdx,%rax
  5b59ee:	48 c1 e0 03          	shl    $0x3,%rax
  5b59f2:	48 03 45 a0          	add    -0x60(%rbp),%rax
  5b59f6:	8b 40 28             	mov    0x28(%rax),%eax
  5b59f9:	89 c1                	mov    %eax,%ecx
  5b59fb:	0f af 4d 94          	imul   -0x6c(%rbp),%ecx
  5b59ff:	ba 1f 85 eb 51       	mov    $0x51eb851f,%edx
  5b5a04:	89 c8                	mov    %ecx,%eax
  5b5a06:	f7 ea                	imul   %edx
  5b5a08:	c1 fa 05             	sar    $0x5,%edx
  5b5a0b:	89 c8                	mov    %ecx,%eax
  5b5a0d:	c1 f8 1f             	sar    $0x1f,%eax
  5b5a10:	89 d1                	mov    %edx,%ecx
  5b5a12:	29 c1                	sub    %eax,%ecx
  5b5a14:	89 c8                	mov    %ecx,%eax
  5b5a16:	f2 0f 2a c0          	cvtsi2sd %eax,%xmm0
  5b5a1a:	f2 0f 58 c8          	addsd  %xmm0,%xmm1
  5b5a1e:	8b 45 c0             	mov    -0x40(%rbp),%eax
  5b5a21:	48 63 d0             	movslq %eax,%rdx
  5b5a24:	48 89 d0             	mov    %rdx,%rax
  5b5a27:	48 c1 e0 03          	shl    $0x3,%rax
  5b5a2b:	48 01 d0             	add    %rdx,%rax
  5b5a2e:	48 c1 e0 03          	shl    $0x3,%rax
  5b5a32:	48 03 45 a0          	add    -0x60(%rbp),%rax
  5b5a36:	8b 40 38             	mov    0x38(%rax),%eax
  5b5a39:	f2 0f 2a c0          	cvtsi2sd %eax,%xmm0
  5b5a3d:	f2 0f 58 c1          	addsd  %xmm1,%xmm0
  5b5a41:	f2 0f 2c c0          	cvttsd2si %xmm0,%eax
  5b5a45:	89 43 44             	mov    %eax,0x44(%rbx)
  5b5a48:	c7 45 d8 00 00 00 00 	movl   $0x0,-0x28(%rbp)
  5b5a4f:	83 7d 28 00          	cmpl   $0x0,0x28(%rbp)
  5b5a53:	75 07                	jne    5b5a5c <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x8418e>
  5b5a55:	c7 45 d8 02 00 00 00 	movl   $0x2,-0x28(%rbp)
  5b5a5c:	8b 45 c0             	mov    -0x40(%rbp),%eax
  5b5a5f:	48 63 d0             	movslq %eax,%rdx
  5b5a62:	48 89 d0             	mov    %rdx,%rax
  5b5a65:	48 c1 e0 03          	shl    $0x3,%rax
  5b5a69:	48 01 d0             	add    %rdx,%rax
  5b5a6c:	48 c1 e0 03          	shl    $0x3,%rax
  5b5a70:	48 89 c3             	mov    %rax,%rbx
  5b5a73:	48 03 5d a0          	add    -0x60(%rbp),%rbx
  5b5a77:	8b 45 c0             	mov    -0x40(%rbp),%eax
  5b5a7a:	48 63 d0             	movslq %eax,%rdx
  5b5a7d:	48 89 d0             	mov    %rdx,%rax
  5b5a80:	48 c1 e0 03          	shl    $0x3,%rax
  5b5a84:	48 01 d0             	add    %rdx,%rax
  5b5a87:	48 c1 e0 03          	shl    $0x3,%rax
  5b5a8b:	48 03 45 a0          	add    -0x60(%rbp),%rax
  5b5a8f:	8b 48 44             	mov    0x44(%rax),%ecx
  5b5a92:	8b 45 c0             	mov    -0x40(%rbp),%eax
  5b5a95:	48 63 d0             	movslq %eax,%rdx
  5b5a98:	48 89 d0             	mov    %rdx,%rax
  5b5a9b:	48 c1 e0 03          	shl    $0x3,%rax
  5b5a9f:	48 01 d0             	add    %rdx,%rax
  5b5aa2:	48 c1 e0 03          	shl    $0x3,%rax
  5b5aa6:	48 03 45 a0          	add    -0x60(%rbp),%rax
  5b5aaa:	8b 50 3c             	mov    0x3c(%rax),%edx
  5b5aad:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  5b5ab1:	48 8d b8 28 19 00 00 	lea    0x1928(%rax),%rdi
  5b5ab8:	8b 45 d8             	mov    -0x28(%rbp),%eax
  5b5abb:	41 89 c8             	mov    %ecx,%r8d
  5b5abe:	89 d1                	mov    %edx,%ecx
