  6189a8:	55                   	push   rbp
  6189a9:	48 89 e5             	mov    rbp,rsp
  6189ac:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6189b0:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  6189b4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6189b8:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6189bb:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6189bf:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6189c2:	48 39 c2             	cmp    rdx,rax
  6189c5:	0f 94 c0             	sete   al
  6189c8:	c9                   	leave
  6189c9:	c3                   	ret
