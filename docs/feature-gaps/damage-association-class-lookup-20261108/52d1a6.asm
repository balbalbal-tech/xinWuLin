  52d1a6:	55                   	push   rbp
  52d1a7:	48 89 e5             	mov    rbp,rsp
  52d1aa:	48 83 ec 10          	sub    rsp,0x10
  52d1ae:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  52d1b2:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  52d1b6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  52d1ba:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  52d1be:	48 89 d6             	mov    rsi,rdx
  52d1c1:	48 89 c7             	mov    rdi,rax
  52d1c4:	e8 b1 0b 00 00       	call   52dd7a
  52d1c9:	c9                   	leave
  52d1ca:	c3                   	ret
