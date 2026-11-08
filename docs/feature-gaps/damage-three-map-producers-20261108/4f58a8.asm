  4f58a8:	55                   	push   rbp
  4f58a9:	48 89 e5             	mov    rbp,rsp
  4f58ac:	48 83 ec 10          	sub    rsp,0x10
  4f58b0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4f58b4:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4f58b8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f58bc:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  4f58c0:	48 89 d6             	mov    rsi,rdx
  4f58c3:	48 89 c7             	mov    rdi,rax
  4f58c6:	e8 55 35 00 00       	call   4f8e20
  4f58cb:	c9                   	leave
  4f58cc:	c3                   	ret
