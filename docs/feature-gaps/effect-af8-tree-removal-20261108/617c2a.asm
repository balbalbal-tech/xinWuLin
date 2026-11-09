  617c2a:	55                   	push   rbp
  617c2b:	48 89 e5             	mov    rbp,rsp
  617c2e:	48 83 ec 20          	sub    rsp,0x20
  617c32:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  617c36:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  617c3a:	eb 49                	jmp    617c85
  617c3c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  617c40:	48 89 c7             	mov    rdi,rax
  617c43:	e8 2e 1d 00 00       	call   619976
  617c48:	48 89 c2             	mov    rdx,rax
  617c4b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  617c4f:	48 89 d6             	mov    rsi,rdx
  617c52:	48 89 c7             	mov    rdi,rax
  617c55:	e8 d0 ff ff ff       	call   617c2a
  617c5a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  617c5e:	48 89 c7             	mov    rdi,rax
  617c61:	e8 22 1d 00 00       	call   619988
  617c66:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  617c6a:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  617c6e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  617c72:	48 89 d6             	mov    rsi,rdx
  617c75:	48 89 c7             	mov    rdi,rax
  617c78:	e8 1d 1d 00 00       	call   61999a
  617c7d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  617c81:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  617c85:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  617c8a:	0f 95 c0             	setne  al
  617c8d:	84 c0                	test   al,al
  617c8f:	75 ab                	jne    617c3c
  617c91:	c9                   	leave
  617c92:	c3                   	ret
