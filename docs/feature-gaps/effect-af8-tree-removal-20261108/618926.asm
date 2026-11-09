  618926:	55                   	push   rbp
  618927:	48 89 e5             	mov    rbp,rsp
  61892a:	48 83 ec 20          	sub    rsp,0x20
  61892e:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  618932:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  618936:	48 83 c0 08          	add    rax,0x8
  61893a:	48 89 c2             	mov    rdx,rax
  61893d:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  618941:	48 89 d6             	mov    rsi,rdx
  618944:	48 89 c7             	mov    rdi,rax
  618947:	e8 c6 1c 00 00       	call   61a612
  61894c:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  618950:	c9                   	leave
  618951:	c3                   	ret
