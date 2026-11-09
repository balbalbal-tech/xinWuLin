  61a554:	55                   	push   rbp
  61a555:	48 89 e5             	mov    rbp,rsp
  61a558:	48 83 ec 30          	sub    rsp,0x30
  61a55c:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  61a560:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  61a564:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  61a568:	48 89 4d d0          	mov    QWORD PTR [rbp-0x30],rcx
  61a56c:	eb 53                	jmp    61a5c1
  61a56e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  61a572:	48 89 c7             	mov    rdi,rax
  61a575:	e8 1c 19 00 00       	call   61be96
  61a57a:	48 89 c1             	mov    rcx,rax
  61a57d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61a581:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  61a585:	48 89 ce             	mov    rsi,rcx
  61a588:	48 89 c7             	mov    rdi,rax
  61a58b:	e8 18 2e e4 ff       	call   45d3a8
  61a590:	83 f0 01             	xor    eax,0x1
  61a593:	84 c0                	test   al,al
  61a595:	74 1a                	je     61a5b1
  61a597:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  61a59b:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  61a59f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  61a5a3:	48 89 c7             	mov    rdi,rax
  61a5a6:	e8 dd f3 ff ff       	call   619988
  61a5ab:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  61a5af:	eb 10                	jmp    61a5c1
  61a5b1:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  61a5b5:	48 89 c7             	mov    rdi,rax
  61a5b8:	e8 b9 f3 ff ff       	call   619976
  61a5bd:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  61a5c1:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  61a5c6:	0f 95 c0             	setne  al
  61a5c9:	84 c0                	test   al,al
  61a5cb:	75 a1                	jne    61a56e
  61a5cd:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  61a5d1:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  61a5d5:	48 89 d6             	mov    rsi,rdx
  61a5d8:	48 89 c7             	mov    rdi,rax
  61a5db:	e8 32 00 00 00       	call   61a612
  61a5e0:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  61a5e4:	c9                   	leave
  61a5e5:	c3                   	ret
