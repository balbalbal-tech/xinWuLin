  b3c88a:	55                   	push   rbp
  b3c88b:	48 89 e5             	mov    rbp,rsp
  b3c88e:	48 83 ec 30          	sub    rsp,0x30
  b3c892:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  b3c896:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  b3c89a:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  b3c89e:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  b3c8a2:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  b3c8a6:	48 89 d6             	mov    rsi,rdx
  b3c8a9:	48 89 c7             	mov    rdi,rax
  b3c8ac:	e8 c3 01 00 00       	call   b3ca74
  b3c8b1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  b3c8b5:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  b3c8b9:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  b3c8bd:	48 89 ce             	mov    rsi,rcx
  b3c8c0:	48 89 c7             	mov    rdi,rax
  b3c8c3:	e8 c8 01 00 00       	call   b3ca90
  b3c8c8:	c9                   	leave
  b3c8c9:	c3                   	ret
