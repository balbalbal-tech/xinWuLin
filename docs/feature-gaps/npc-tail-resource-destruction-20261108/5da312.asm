  5da312:	55                   	push   rbp
  5da313:	48 89 e5             	mov    rbp,rsp
  5da316:	48 83 ec 10          	sub    rsp,0x10
  5da31a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5da31e:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  5da322:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5da326:	48 89 c7             	mov    rdi,rax
  5da329:	e8 12 03 00 00       	call   5da640
  5da32e:	c9                   	leave
  5da32f:	c3                   	ret
