  4f3770:	55                   	push   rbp
  4f3771:	48 89 e5             	mov    rbp,rsp
  4f3774:	53                   	push   rbx
  4f3775:	48 83 ec 48          	sub    rsp,0x48
  4f3779:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  4f377d:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  4f3781:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  4f3785:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  4f3789:	48 89 d6             	mov    rsi,rdx
  4f378c:	48 89 c7             	mov    rdi,rax
  4f378f:	e8 14 21 00 00       	call   4f58a8
  4f3794:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  4f3798:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  4f379c:	48 89 c7             	mov    rdi,rax
  4f379f:	e8 da 00 00 00       	call   4f387e
  4f37a4:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  4f37a8:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  4f37ac:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  4f37b0:	48 89 d6             	mov    rsi,rdx
  4f37b3:	48 89 c7             	mov    rdi,rax
  4f37b6:	e8 49 02 00 00       	call   4f3a04
  4f37bb:	84 c0                	test   al,al
  4f37bd:	75 38                	jne    4f37f7
  4f37bf:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  4f37c3:	48 89 c7             	mov    rdi,rax
  4f37c6:	e8 1d 21 00 00       	call   4f58e8
  4f37cb:	48 89 c3             	mov    rbx,rax
  4f37ce:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  4f37d2:	48 89 c7             	mov    rdi,rax
  4f37d5:	e8 f4 20 00 00       	call   4f58ce
  4f37da:	88 45 df             	mov    BYTE PTR [rbp-0x21],al
  4f37dd:	48 8b 4d b0          	mov    rcx,QWORD PTR [rbp-0x50]
  4f37e1:	48 8d 45 df          	lea    rax,[rbp-0x21]
  4f37e5:	48 89 da             	mov    rdx,rbx
  4f37e8:	48 89 ce             	mov    rsi,rcx
  4f37eb:	48 89 c7             	mov    rdi,rax
  4f37ee:	e8 ad 12 f7 ff       	call   464aa0
  4f37f3:	84 c0                	test   al,al
  4f37f5:	74 07                	je     4f37fe
  4f37f7:	b8 01 00 00 00       	mov    eax,0x1
  4f37fc:	eb 05                	jmp    4f3803
  4f37fe:	b8 00 00 00 00       	mov    eax,0x0
  4f3803:	84 c0                	test   al,al
  4f3805:	74 39                	je     4f3840
  4f3807:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  4f380e:	48 8d 55 ec          	lea    rdx,[rbp-0x14]
  4f3812:	48 8b 4d b0          	mov    rcx,QWORD PTR [rbp-0x50]
  4f3816:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4f381a:	48 89 ce             	mov    rsi,rcx
  4f381d:	48 89 c7             	mov    rdi,rax
  4f3820:	e8 d9 20 00 00       	call   4f58fe
  4f3825:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  4f3829:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  4f382d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  4f3831:	48 89 ce             	mov    rsi,rcx
  4f3834:	48 89 c7             	mov    rdi,rax
  4f3837:	e8 ee 20 00 00       	call   4f592a
  4f383c:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  4f3840:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  4f3844:	48 89 c7             	mov    rdi,rax
  4f3847:	e8 9c 20 00 00       	call   4f58e8
  4f384c:	48 83 c0 04          	add    rax,0x4
  4f3850:	48 83 c4 48          	add    rsp,0x48
  4f3854:	5b                   	pop    rbx
  4f3855:	c9                   	leave
  4f3856:	c3                   	ret
