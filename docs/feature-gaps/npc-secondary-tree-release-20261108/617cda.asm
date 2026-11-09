  617cda:	55                   	push   rbp
  617cdb:	48 89 e5             	mov    rbp,rsp
  617cde:	48 83 ec 20          	sub    rsp,0x20
  617ce2:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  617ce6:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  617cea:	eb 49                	jmp    617d35
  617cec:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  617cf0:	48 89 c7             	mov    rdi,rax
  617cf3:	e8 be 1d 00 00       	call   619ab6
  617cf8:	48 89 c2             	mov    rdx,rax
  617cfb:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  617cff:	48 89 d6             	mov    rsi,rdx
  617d02:	48 89 c7             	mov    rdi,rax
  617d05:	e8 d0 ff ff ff       	call   617cda
  617d0a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  617d0e:	48 89 c7             	mov    rdi,rax
  617d11:	e8 b2 1d 00 00       	call   619ac8
  617d16:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  617d1a:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  617d1e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  617d22:	48 89 d6             	mov    rsi,rdx
  617d25:	48 89 c7             	mov    rdi,rax
  617d28:	e8 ad 1d 00 00       	call   619ada
  617d2d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  617d31:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  617d35:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  617d3a:	0f 95 c0             	setne  al
  617d3d:	84 c0                	test   al,al
  617d3f:	75 ab                	jne    617cec
  617d41:	c9                   	leave
  617d42:	c3                   	ret
