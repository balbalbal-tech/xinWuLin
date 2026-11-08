  4f67a8:	55                   	push   rbp
  4f67a9:	48 89 e5             	mov    rbp,rsp
  4f67ac:	48 83 ec 20          	sub    rsp,0x20
  4f67b0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4f67b4:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4f67b8:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  4f67bc:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  4f67c0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f67c4:	48 89 d6             	mov    rsi,rdx
  4f67c7:	48 89 c7             	mov    rdi,rax
  4f67ca:	e8 cf 36 00 00       	call   4f9e9e
  4f67cf:	c9                   	leave
  4f67d0:	c3                   	ret
