  6cabd4:	55                   	push   rbp
  6cabd5:	48 89 e5             	mov    rbp,rsp
  6cabd8:	48 83 ec 30          	sub    rsp,0x30
  6cabdc:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  6cabe0:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  6cabe4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6cabe8:	48 89 c7             	mov    rdi,rax
  6cabeb:	e8 90 05 00 00       	call   6cb180
  6cabf0:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6cabf4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6cabf8:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  6cabfc:	48 89 d6             	mov    rsi,rdx
  6cabff:	48 89 c7             	mov    rdi,rax
  6cac02:	e8 a5 05 00 00       	call   6cb1ac
  6cac07:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  6cac0b:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  6cac0f:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  6cac13:	48 89 d6             	mov    rsi,rdx
  6cac16:	48 89 c7             	mov    rdi,rax
  6cac19:	e8 aa a3 e2 ff       	call   4f4fc8
  6cac1e:	84 c0                	test   al,al
  6cac20:	74 07                	je     6cac29
  6cac22:	b8 00 00 00 00       	mov    eax,0x0
  6cac27:	eb 05                	jmp    6cac2e
  6cac29:	b8 01 00 00 00       	mov    eax,0x1
  6cac2e:	c9                   	leave
  6cac2f:	c3                   	ret
